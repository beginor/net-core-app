# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this directory.

## 概览

本目录包含仓储接口（`I...Repository.cs`）和实现（`...Repository.cs`），为 API 层提供数据访问能力。

## 基类与依赖

- 常规仓储继承 `Disposable`（`Beginor.AppFx.Core`），实现对应接口；构造参数以 `ISession session` 为主，按需附加（如 `IDistributedCache`、`CommonOption`、`IHostEnvironment`、`IFileProvider`）。不再使用 `HibernateRepository<,>` 基类和 AutoMapper。
- `IdentityRepository` 自行管理 Session，构造参数：`ISessionFactory factory`，实现时调用 `factory.OpenSession()`。
- 复杂查询优先使用 Dapper + SQL（如递归 CTE），简单查询使用 NHibernate.Linq。

## 开发约定

- 常规仓储接口继承 `IDisposable`（`IIdentityRepository` 例外，不继承），不再继承 `IRepository<Model, long>`；基类曾提供的 CRUD（`SaveAsync`、`GetByIdAsync`、`UpdateAsync`、`DeleteAsync`、`ExistAsync` 等）在接口中按控制器实际用到的方法显式声明。
- 接口方法签名以 Model 为入参/出参，不直接暴露 Entity，但特殊情况下可例外（如 `GetByBusinessIdAsync`、`GetEntityByIdAsync`）。
- Entity 与 Model 的转换使用实体 partial 文件上的 `entity.ToModel()`（实例方法）与 `XxxEntity.FromModel(entity, model)`（静态方法）（见 `../Entities/CLAUDE.md`），不再使用 AutoMapper。
- `SaveAsync` / `UpdateAsync` 返回映射后的 Model（`Task<Model>`），控制器用返回值作为响应，不再依赖 model 原地回填（`AppUserTokenRepository` 的 `SaveTokenForUserAsync` / `UpdateTokenForUserAsync` 仍回填 `Id`、`UpdatedAt`）。
- 新增方法时遵循以下模式：
  - 按 id 读取用 `session.GetAsync`（返回 null 表示不存在），`session.LoadAsync` 返回代理，仅用于确定存在的实体（如 `UpdateAsync` 前已做存在性检查）。
  - 存在性检查用 `session.Query<Entity>().AnyAsync(x => x.Id == id)`。
  - 删除前 `GetAsync` 判空，删除后 `FlushAsync()` + `session.Clear()`。
  - 操作完成后调用 `session.FlushAsync(token)` 和 `session.Clear()`，`token` 沿方法链路传递。
  - 涉及用户审计字段的，从 `ClaimsPrincipal` 取用户：`user.GetUserId()` 配合 `session.LoadAsync<AppUserEntity>`。
- 需要软删除的仓储（如 `AppNavItemRepository`、`AppOrganizeUnitRepository`）通过设置 `IsDeleted = true` 实现（配合实体的 `Where = "is_deleted = false"` 过滤）；其余仓储直接物理删除。
- 带本地事务的写操作（如 `AppAttachmentRepository.SaveAsync`、`AppOrganizeUnitRepository` 的编码级联更新）：`session.BeginTransaction()`，成功提交、异常回滚，文件移动等副作用放在事务提交之后。
- 仓储在 DI 中按 `t.Name.EndsWith("Repository")` 约定注册为 Scoped（见 `../ServiceCollectionExtensions.cs`）。
- 复杂查询（如树形结构、权限过滤、菜单递归）使用 Dapper + SQL，保持与现有风格一致。