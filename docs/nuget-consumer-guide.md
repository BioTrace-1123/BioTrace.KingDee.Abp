# 消费方集成指南（NuGet）

本文说明如何在**其他 ABP 宿主项目**中引用本模块发布的 NuGet 包，并完成金蝶 K/3 Cloud WebAPI 与权限配置。

> 演示宿主实现见 [`host/BioTrace.KingDee.Abp.HttpApi.Host`](../host/BioTrace.KingDee.Abp.HttpApi.Host/AbpHttpApiHostModule.cs)。演示 Host 额外包含 Identity/OpenIddict 与演示账户 Seed，**不属于** NuGet 消费契约。

## 前置条件

| 项 | 要求 |
|---|---|
| .NET SDK | 10（见 `global.json`） |
| ABP | 10.4.x |
| 认证 | 宿主自行配置（OpenIddict / Identity 等） |
| 金蝶 | 云星空 K/3 Cloud WebAPI 访问凭证 |

## 安装 NuGet 包

```xml
<ItemGroup>
  <PackageReference Include="BioTrace.KingDee.Abp.AspNetCore" Version="1.0.0" />
  <PackageReference Include="BioTrace.KingDee.Abp.HttpApi" Version="1.0.0" />
</ItemGroup>
```

> 本模块当前为纯 HTTP 集成，**无持久化实体**，消费方不必引用 `BioTrace.KingDee.Abp.EntityFrameworkCore`。若将来模块增加实体，再按需引用并将 DbContext 映射到宿主的 `ConnectionStrings:Default`。

## 模块依赖

在宿主 `HttpApiHostModule` 上添加：

```csharp
[DependsOn(
    typeof(KingDeeAbpAspNetCoreModule),
    typeof(AbpHttpApiModule))]
public class MyAppHttpApiHostModule : AbpModule { }
```

## 配置

### 金蝶 API（必需）

```json
{
  "KingDee": {
    "ServerUrl": "https://your-kingdee-server/k3cloud/",
    "AcctId": "your-acct-id",
    "AppId": "your-app-id",
    "AppSecret": "your-app-secret",
    "UserName": "Administrator",
    "Lcid": 2052,
    "AuthMode": "ThirdPartyAuth"
  }
}
```

| 配置项 | 说明 |
|--------|------|
| `AuthMode: ThirdPartyAuth` | 使用 `X-KDApi-*` 请求头（推荐） |
| `AuthMode: ValidateUser` | 用户名密码登录，需配置 `Password` |
| `AuthMode: LoginByAppSecret` | AppId/AppSecret 会话登录 |

金蝶 ERP 业务数据在金蝶服务器上，通过 `KingDee:ServerUrl` 调用 WebAPI 访问，**不需要**也**不应**配置 `ConnectionStrings:KingDee`。

### 多租户 Setting（推荐）

在宿主启用 ABP 多租户后，可为每个租户配置金蝶连接（键名见 `KingDeeSettingNames`）：

| Setting | 说明 |
|---------|------|
| `KingDee.ServerUrl` | 租户金蝶站点（覆盖全局） |
| `KingDee.AcctId` | 账套 ID |
| `KingDee.AuthMode` | `ThirdPartyAuth` / `ValidateUser` / `LoginByAppSecret` |
| `KingDee.AppId` / `KingDee.AppSecret` | 第三方认证 |
| `KingDee.UserName` / `KingDee.Password` | 用户认证 |

`IKingDeeApiClientFactory` 按 `ICurrentTenant` 解析连接；未配置租户 Setting 时回退 `appsettings` 全局 `KingDee` 节。

## 权限

模块通过 `AbpKingDeePermissionDefinitionProvider` 声明 `Abp.KingDee.*` 权限；**授予权限由消费方宿主负责**（例如在 `IDataSeedContributor` 中）：

| 权限 | 能力 |
|------|------|
| `Abp.KingDee.Admin` | 全部金蝶 API |
| `Abp.KingDee.Api.Query` | 单据查询 |
| `Abp.KingDee.Api.Save` | 保存 |
| `Abp.KingDee.Api.Submit` | 提交 |
| `Abp.KingDee.Api.Audit` | 审核 |
| `Abp.KingDee.Api.Push` / `.UnAudit` / `.Delete` / `.BatchSave` | 下推 / 反审核 / 删除 / 批量保存 |
| `Abp.KingDee.Forms.SalesOrder.*` 等 | 单据域服务细粒度权限 |

```csharp
await _permissionManager.SetForRoleAsync("admin", AbpKingDeePermissions.Admin, true);
```

## 单据域服务

注入 `IKingDeeSalesOrderAppService`、`IKingDeePurchaseOrderAppService` 等（见 `KingDee/Forms`），内部通过 `IKingDeeApiClientFactory` 调用金蝶并解析 `KingDeeSaveResponseParser` 等响应结构。

## HTTP API

| 端点 | 说明 |
|------|------|
| `POST /api/abp/kingdee/dynamic-form/execute-bill-query` | 单据查询 |
| `POST /api/abp/kingdee/dynamic-form/save` | 保存 |
| `POST /api/abp/kingdee/dynamic-form/batch-save` | 批量保存 |
| `POST /api/abp/kingdee/dynamic-form/submit` | 提交 |
| `POST /api/abp/kingdee/dynamic-form/audit` | 审核 |
| `POST /api/abp/kingdee/dynamic-form/un-audit` | 反审核 |
| `POST /api/abp/kingdee/dynamic-form/push` | 下推 |
| `POST /api/abp/kingdee/dynamic-form/invoke` | 自定义调用 |

## 冒烟测试

```bash
export KINGDEE_SERVER_URL=https://your-server/k3cloud/
export KINGDEE_ACCT_ID=your-acct
export KINGDEE_APP_ID=... KINGDEE_APP_SECRET=...
./scripts/test-smoke.sh
```

## 常见问题

| 现象 | 处理 |
|------|------|
| `KingDeeServerUrlNotConfigured` | 配置 `KingDee:ServerUrl` |
| `KingDeeAuthenticationFailed` | 检查账套 ID、AppId/AppSecret 或用户名密码 |
| API 403 | 检查角色是否授予 `Abp.KingDee.Api.*` 权限 |

配置模板见 [appsettings.consumer.example.json](./appsettings.consumer.example.json)。
