using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.FileProviders;
using Beginor.AppFx.Core;
using NHibernate;
using NHibernate.Linq;
using Beginor.NetCoreApp.Common;
using Beginor.NetCoreApp.Data.Entities;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Data.Repositories;

/// <summary>应用存储仓储实现</summary>
public partial class AppStorageRepository(
    ISession session,
    IDistributedCache cache,
    CommonOption commonOption,
    IFileProvider fileProvider
) : Disposable, IAppStorageRepository {

    protected override void Dispose(bool disposing) {
        if (disposing) {
            // disable managed resource here;
        }
        base.Dispose(disposing);
    }

    /// <summary>搜索 应用存储 ，返回分页结果。</summary>
    public async Task<PaginatedResponseModel<AppStorageModel>> SearchAsync(
        AppStorageSearchModel model,
        CancellationToken token = default
    ) {
        var query = session.Query<AppStorageEntity>();
        var keywords = model.Keywords;
        if (keywords.IsNotNullOrEmpty()) {
            query = query.Where(
                f => f.AliasName!.Contains(keywords!) || f.RootFolder!.Contains(keywords!)
            );
        }
        var total = await query.LongCountAsync(token);
        var data = await query.OrderByDescending(e => e.Id)
            .Skip(model.Skip).Take(model.Take)
            .ToListAsync(token);
        return new PaginatedResponseModel<AppStorageModel> {
            Total = total,
            Data = data.Select(x => x.ToModel()).ToList(),
            Skip = model.Skip,
            Take = model.Take
        };
    }

    public async Task<AppStorageBrowseModel?> GetFolderContentAsync(AppStorageBrowseModel model, CancellationToken token = default) {
        var storage = await GetFromCacheByAliasAsync(model.Alias!, token);
        if (storage == null) {
            return null;
        }
        var rootFolder = storage.RootFolder;
        if (rootFolder.StartsWith("!")) {
            var fullPath = Path.Combine(rootFolder.Substring(1), model.Path);
            var dirContent = fileProvider.GetDirectoryContents(fullPath);
            if (!dirContent.Exists) {
                return null;
            }
            model.Folders = dirContent.Where(f => f.IsDirectory).Select(f => f.Name).ToArray();
            model.Files = dirContent.Where(f => !f.IsDirectory).Select(f => f.Name).ToArray();
        }
        else {
            var dirInfo = new DirectoryInfo(Path.Combine(storage.RootFolder, model.Path));
            if (!dirInfo.Exists) {
                return null;
            }
            model.Folders = dirInfo.EnumerateDirectories().Select(x => x.Name).ToArray();
            model.Files = dirInfo.EnumerateFiles(model.Filter).Select(x => x.Name).ToArray();
        }
        return model;
    }

    public async Task<Stream?> GetFileContentAsync(string alias, string path, CancellationToken token = default) {
        Argument.NotNullOrEmpty(alias, nameof(alias));
        Argument.NotNullOrEmpty(path, nameof(path));
        var storage = await GetFromCacheByAliasAsync(alias, token);
        if (storage == null) {
            return null;
        }
        var rootFolder = storage.RootFolder;
        if (rootFolder.StartsWith("!")) {
            var fullPath = Path.Combine(rootFolder.Substring(1), path);
            var fileInfo = fileProvider.GetFileInfo(fullPath);
            return fileInfo.Exists ? fileInfo.CreateReadStream() : null;
        }
        else {
            var fullPath = Path.Combine(storage.RootFolder, path.TrimStartDirectorySeparatorChar());
            var fileInfo = new FileInfo(fullPath);
            return fileInfo.Exists ? fileInfo.OpenRead() : null;
        }
    }

    public async Task<string> GetPhysicalPathAsync(string fullPath, CancellationToken token = default) {
        var idx = fullPath.IndexOf(':');
        if (idx == -1) {
            throw new ArgumentException($"{fullPath} does not contain an alias!");
        }
        var alias = fullPath.Substring(0, idx);
        var subPath = fullPath.Substring(idx + 1);
        var storage = await GetFromCacheByAliasAsync(alias, token);
        if (storage == null) {
            return string.Empty;
        }
        var rootFolder = storage.RootFolder;
        if (rootFolder.StartsWith("!")) {
            var path = Path.Combine(
                storage.RootFolder.Substring(1),
                subPath.TrimStartDirectorySeparatorChar()
            );
            if (fileProvider is CompositeFileProvider compositeFileProvider) {
                foreach (var provider in compositeFileProvider.FileProviders) {
                    if (provider is not PhysicalFileProvider physicalFileProvider) {
                        continue;
                    }
                    var fileInfo = physicalFileProvider.GetFileInfo(path);
                    if (fileInfo.Exists) {
                        return fileInfo.PhysicalPath!;
                    }
                }
            }
        }
        else {
            return Path.Combine(
                rootFolder,
                subPath.TrimStartDirectorySeparatorChar()
            );
        }
        return string.Empty;
    }

    public async Task SaveAsync(AppStorageModel model, CancellationToken token = default) {
        var entity = new AppStorageEntity();
        entity.FromModel(model);
        await session.SaveAsync(entity, token);
        await session.FlushAsync(token);
        session.Clear();
        model.Id = entity.Id.ToString();
    }

    public async Task DeleteAsync(long id, CancellationToken token = default) {
        var entity = await session.GetAsync<AppStorageEntity>(id, token);
        if (entity != null) {
            await session.DeleteAsync(entity, token);
            await session.FlushAsync(token);
            session.Clear();
        }
    }

    public async Task<AppStorageModel?> GetByIdAsync(long id, CancellationToken token = default) {
        var entity = await session.GetAsync<AppStorageEntity>(id, token);
        return entity?.ToModel();
    }

    public async Task UpdateAsync(long id, AppStorageModel model, CancellationToken token = default) {
        var entity = await session.LoadAsync<AppStorageEntity>(id, token);
        entity.FromModel(model);
        entity.Id = id;
        await session.UpdateAsync(entity, token);
        await session.FlushAsync(token);
        session.Clear();
    }

    public async Task<bool> ExistAsync(long id, CancellationToken token = default) {
        return await session.Query<AppStorageEntity>()
            .AnyAsync(x => x.Id == id, token);
    }

    private async Task<AppStorageEntity?> GetFromCacheByAliasAsync(string alias, CancellationToken token = default) {
        var key = string.Format(CacheKeyFormat.Storage, alias);
        var cachedStorage = await cache.GetAsync<AppStorageEntity>(key, token);
        if (cachedStorage == null) {
            var storage = await session.Query<AppStorageEntity>().FirstOrDefaultAsync(
                x => x.AliasName == alias,
                token
            );
            if (storage == null) {
                return null;
            }
            cachedStorage = storage.Clone();
            await cache.SetAsync(
                key,
                cachedStorage,
                commonOption.Cache.MemoryExpiration
            );
        }
        return cachedStorage;
    }

}
