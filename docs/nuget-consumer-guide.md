# 消费方集成指南（NuGet）

本文说明如何在**其他 ABP 宿主项目**中引用本模块发布的 NuGet 包，并完成金蝶 K/3 Cloud WebAPI、数据库与权限配置。

> 演示宿主实现见 [`host/BioTrace.KingDee.Abp.HttpApi.Host`](../host/BioTrace.KingDee.Abp.HttpApi.Host/AbpHttpApiHostModule.cs)。

## 前置条件

| 项 | 要求 |
|---|---|
| .NET SDK | 10（见 `global.json`） |
| ABP | 10.4.x |
| 数据库 | PostgreSQL 15+ |
| 认证 | OpenIddict（宿主 JWT 保护 ABP API） |
| 金蝶 | 云星空 K/3 Cloud WebAPI 访问凭证 |

## 安装 NuGet 包

```xml
<ItemGroup>
  <PackageReference Include="BioTrace.KingDee.Abp.AspNetCore" Version="1.0.0" />
  <PackageReference Include="BioTrace.KingDee.Abp.HttpApi" Version="1.0.0" />
  <PackageReference Include="BioTrace.KingDee.Abp.EntityFrameworkCore" Version="1.0.0" />
</ItemGroup>
```

## 模块依赖

在宿主 `HttpApiHostModule` 上添加：

```csharp
[DependsOn(
    typeof(KingDeeAbpAspNetCoreModule),
    typeof(AbpHttpApiModule),
    typeof(AbpEntityFrameworkCoreModule))]
public class MyAppHttpApiHostModule : AbpModule { }
```

## 配置

### 连接字符串

```json
{
  "ConnectionStrings": {
    "Abp": "Host=localhost;Port=5432;Database=MyApp_Abp;...",
    "KingDee": "Host=localhost;Port=5432;Database=MyApp_KingDee;..."
  }
}
```

- `Abp`：Identity / OpenIddict / PermissionManagement
- `KingDee`：本模块审计/扩展数据（连接名见 `KingDeeAbpDbProperties.ConnectionStringName`）

### 金蝶 API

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

## 权限

授予角色 `Abp.KingDee.*` 权限后，用户可调用对应金蝶 API 代理端点：

| 权限 | 能力 |
|------|------|
| `Abp.KingDee.Admin` | 全部金蝶 API |
| `Abp.KingDee.Api.Query` | 单据查询 |
| `Abp.KingDee.Api.Save` | 保存 |
| `Abp.KingDee.Api.Submit` | 提交 |
| `Abp.KingDee.Api.Audit` | 审核 |
| `Abp.KingDee.Api.Invoke` | 自定义 API |

```csharp
await _permissionManager.SetForRoleAsync("admin", AbpKingDeePermissions.Admin, true);
```

## HTTP API

| 端点 | 说明 |
|------|------|
| `POST /api/abp/kingdee/dynamic-form/execute-bill-query` | 单据查询 |
| `POST /api/abp/kingdee/dynamic-form/save` | 保存 |
| `POST /api/abp/kingdee/dynamic-form/submit` | 提交 |
| `POST /api/abp/kingdee/dynamic-form/audit` | 审核 |
| `POST /api/abp/kingdee/dynamic-form/invoke` | 自定义调用 |

## 常见问题

| 现象 | 处理 |
|------|------|
| `KingDeeServerUrlNotConfigured` | 配置 `KingDee:ServerUrl` |
| `KingDeeAuthenticationFailed` | 检查账套 ID、AppId/AppSecret 或用户名密码 |
| API 403 | 检查角色是否授予 `Abp.KingDee.Api.*` 权限 |

配置模板见 [appsettings.consumer.example.json](./appsettings.consumer.example.json)。
