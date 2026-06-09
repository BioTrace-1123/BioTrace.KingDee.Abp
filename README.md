# BioTrace.KingDee.Abp

基于 [ABP Framework](https://abp.io/) 的可复用 **Application Module**，用于在宿主应用中通过 **金蝶云星空 K/3 Cloud WebAPI** 与金蝶 ERP 系统交互。

## 技术栈

- .NET 10
- ABP 10.4（DDD 模块模板）
- Entity Framework Core + PostgreSQL
- 金蝶 K/3 Cloud WebAPI（`HttpClient`，不依赖 `Kingdee.BOS.WebApi.Client.dll`）

## 解决方案结构

```
src/
  BioTrace.KingDee.Abp.Domain.Shared
  BioTrace.KingDee.Abp.Domain
  BioTrace.KingDee.Abp.Application.Contracts   # IKingDeeDynamicFormAppService、权限定义
  BioTrace.KingDee.Abp.Application             # KingDeeDynamicFormAppService
  BioTrace.KingDee.Abp.EntityFrameworkCore     # 可选：模块实体 DbContext 占位（演示 Host 用）
  BioTrace.KingDee.Abp.AspNetCore              # KingDeeApiClient、HttpClient 注册
  BioTrace.KingDee.Abp.HttpApi                 # REST API 控制器
  BioTrace.KingDee.Abp.HttpApi.Client
  BioTrace.KingDee.Abp.Installer
host/
  BioTrace.KingDee.Abp.HttpApi.Host            # 本地验证宿主（OpenIddict + Swagger）
test/
  BioTrace.KingDee.Abp.*.Tests
```

## 宿主集成清单

1. 在宿主启动模块上添加依赖：

   ```csharp
   [DependsOn(typeof(KingDeeAbpAspNetCoreModule), typeof(AbpHttpApiModule))]
   ```

2. 在 `appsettings.json` 中配置金蝶 API（模块通过 HTTP 访问金蝶，**不需要**单独的 `ConnectionStrings:KingDee`）：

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

   消费方使用自己的 `ConnectionStrings:Default`（或项目约定名称）存放 Identity、Permission 等业务数据；详见 [docs/nuget-consumer-guide.md](docs/nuget-consumer-guide.md)。

3. 在宿主 `IDataSeedContributor` 中为角色授予 `Abp.KingDee.*` 权限（模块仅声明权限，不创建用户/角色）。

### 认证模式

| 模式 | 说明 |
|------|------|
| `ThirdPartyAuth`（推荐） | 使用 `X-KDApi-*` 请求头，需在金蝶后台配置第三方授权 |
| `ValidateUser` | 传统用户名密码登录，通过 Cookie 维持会话 |

## 提供的 API

通过 `IKingDeeDynamicFormAppService` / HTTP API 暴露金蝶标准接口：

| 方法 | 金蝶接口 | 权限 |
|------|----------|------|
| `ExecuteBillQueryAsync` | `DynamicFormService.ExecuteBillQuery` | `Abp.KingDee.Api.Query` |
| `ViewAsync` | `DynamicFormService.View` | `Abp.KingDee.Api.View` |
| `SaveAsync` | `DynamicFormService.Save` | `Abp.KingDee.Api.Save` |
| `SubmitAsync` | `DynamicFormService.Submit` | `Abp.KingDee.Api.Submit` |
| `AuditAsync` | `DynamicFormService.Audit` | `Abp.KingDee.Api.Audit` |
| `UnAuditAsync` / `DeleteAsync` / `BatchSaveAsync` / `PushAsync` | 对应 kdsvc | 同名 `Abp.KingDee.Api.*` 权限 |
| `InvokeAsync` | 自定义 `.common.kdsvc` 路径 | `Abp.KingDee.Api.Invoke` |

单据域服务（`IKingDeeSalesOrderAppService` 等 7 个）提供强类型 Save/Submit/Push，详见 `Application.Contracts/KingDee/Forms/`。

多租户金蝶凭据通过 ABP **Setting Management**（`KingDee.ServerUrl` 等）按租户覆盖全局 `KingDee` 配置节。

HTTP 路由前缀：`/api/abp/kingdee/dynamic-form/*`

## 本地运行 Host

敏感配置（数据库、金蝶账号）通过**环境变量**注入，不要写入 `appsettings.Development.json`。

```bash
cp .env.example .env
# 编辑 .env 填写 ConnectionStrings__Default、KingDee__* 等

docker compose up -d
dotnet run --project host/BioTrace.KingDee.Abp.HttpApi.Host
```

Development 环境下 Host 会自动加载仓库根目录或项目目录下的 `.env`（已 gitignore）；F5 调试同样通过 `.vscode/launch.json` 的 `envFile` 读取。已设置的环境变量优先于 `.env` 文件。

- Swagger：`https://localhost:44390/swagger`
- 演示账户：`admin` / `1q2w3E*`（`Abp.KingDee.Admin`）

## 使用 Dev Container

1. 在 Cursor 中 **Rebuild and Reopen in Container**
2. 按 **F5** 启动 **Launch HttpApi.Host (HTTPS)**
3. 访问 `https://localhost:44390/swagger`

容器内演示 Host 通过 `ConnectionStrings__Default` 环境变量连接 Compose 中的 `postgres` 服务（Identity / OpenIddict / PermissionManagement）。

## 开发命令

```bash
dotnet restore BioTrace.KingDee.Abp.slnx
dotnet build BioTrace.KingDee.Abp.slnx
dotnet test BioTrace.KingDee.Abp.slnx --filter "Category!=Integration&Category!=Smoke"
./scripts/test-integration.sh
./scripts/test-smoke.sh   # 需配置 KINGDEE_SERVER_URL 等环境变量
```

## 许可证

MIT License
