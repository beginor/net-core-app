using System;
using Beginor.AppFx.Core;
using NHibernate.Mapping.Attributes;

namespace Beginor.NetCoreApp.Data.Entities;

/// <summary>用户凭证</summary>
[Class(Schema = "public", Table = "app_user_tokens")]
public partial class AppUserTokenEntity : BaseEntity<long> {

    /// <summary>凭证id</summary>
    [Id(Name = "Id", Column = "id", Type = "long", Generator = "trigger-identity")]
    public override long Id { get { return base.Id; } set { base.Id = value; } }

    /// <summary>用户id</summary>
    [ManyToOne(Name = "User", Column = "user_id", ClassType = typeof(AppUserEntity), NotNull = true, NotFound = NotFoundMode.Exception)]
    public virtual AppUserEntity User { get; set; } = null!;

    /// <summary>凭证名称</summary>
    [Property(Name = "Name", Column = "name", Type = "string", NotNull = true, Length = 16)]
    public virtual string Name { get; set; } = null!;

    /// <summary>凭证值</summary>
    [Property(Name = "Value", Column = "value", Type = "string", NotNull = true, Length = 32)]
    public virtual string Value { get; set; } = null!;

    /// <summary>凭证角色</summary>
    [Property(Name = "Roles", Column = "roles", Type = "string[]", NotNull = false)]
    public virtual string[]? Roles { get; set; }

    /// <summary>凭证权限</summary>
    [Property(Name = "Privileges", Column = "privileges", Type = "string[]", NotNull = false)]
    public virtual string[]? Privileges { get; set; }

    /// <summary>允许的 url 地址</summary>
    [Property(Name = "Urls", Column = "urls", Type = "string[]", NotNull = false)]
    public virtual string[]? Urls { get; set; }

    /// <summary>过期时间</summary>
    [Property(Name = "ExpiresAt", Column = "expires_at", Type = "timestamp", NotNull = false)]
    public virtual DateTime? ExpiresAt { get; set; }

    /// <summary>更新时间</summary>
    [Property(Name = "UpdatedAt", Column = "updated_at", Type = "timestamp", NotNull = true)]
    public virtual DateTime UpdatedAt { get; set; }
}
