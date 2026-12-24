# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this directory.

## 概览

本目录包含所有 NHibernate 实体类，使用 `NHibernate.Mapping.Attributes` 进行 ORM 映射。
实体与 Model 的转换通过每个实体的 partial 文件手写实现。

## 开发约定

添加新的实体类时，务必遵守下面的约定：

- 项目已启用 nullable；实体属性按 `[Property(NotNull = ...)]` 标注：`NotNull = false` 的引用类型声明为 `T?`，`NotNull = true` 的引用类型声明为非空并初始化为 `= null!`（NHibernate 通过反射赋值），集合字段可空时声明为 `T[]?`。
- 主键统一继承 `BaseEntity<long>` ，使用 `long` 类型，生成策略为 `trigger-identity`；身份相关实体（`AppUserEntity`、`AppRoleEntity`）例外，分别继承 `NHIdentityUser` / `NHIdentityRole`（`string` 主键，JoinedSubclass 映射）。
- 关联字段使用 `ManyToOne`，默认 Lazy 加载；多对多关联使用 `Bag` + `Key` + `ManyToMany` 映射到中间表（如 `AppUserEntity.OrganizeUnits` ↔ `app_user_organize_units`）；`NotNull = true` 的必填关联设置 `NotFound = NotFoundMode.Exception`，允许为空的关联使用 `NotFound = NotFoundMode.Ignore`。
- 需要软删除的表在 `[Class]` 上设置 `Where = "is_deleted = false"`。
- 数组类型字段（如 `Roles`、`Privileges`）映射为 PostgreSQL 数组，声明为 `Type = "string[]"`。

## 实体与 Model 的转换约定

- 每个实体对应一个 `XxxEntity.partial.cs` 文件，实体主类必须声明为 `partial`；`FromModel(source, origin = null)` 的 `origin` 参数声明为 `XxxEntity?`。
- 转换方法分两类：`ToModel()`、`ToIdName()` 是 `virtual` 实例方法（NHibernate 创建实体 proxy 时要求所有公共实例方法可重写，否则抛出 `InvalidProxyTypeException`）；`FromModel(source, origin = null)` 既可创建新实体也可更新已有实体，`origin` 为 `null` 时创建，否则更新并返回实体。`FromIdName(model)` 仅用于创建 ID-名称实体，没有对应的更新方法。需要 ID-名称对的实体提供 `ToIdName()` 与 `FromIdName(model)`（对应 `StringIdNameEntity`）；仅单向映射的实体（如 `AppLogEntity`）只实现 `ToModel()`。
- Id 转换：Model 的 Id 是字符串，实体是 `long`。`ToModel()` 用 `ToString()`；`FromModel(source, origin = null)` 仅在 `origin == null`（创建）时映射 Id，更新时保留原主键；映射前必须先判空再 `long.TryParse`，解析失败保持默认值，不要直接 `long.Parse`。
- 由仓储或调用方赋值的字段（如 `Creator`、`CreatedAt`、`Updater`、`UpdatedAt`、`IsDeleted`、`User`、`Code`）不在 `FromModel(source, origin = null)` 中映射，并在方法内用注释说明。
- 特殊派生字段（如 `AppUserEntity.DisplayName` 由 `Surname + GivenName` 拼成）在转换方法中手写，不依赖命名约定。
- 新增或修改映射后，同步更新 `test/Test/Data/ModelMappingTest.cs` 中的对应断言。
