# NuGet 发布指南

本文说明 `BioTrace.KingDee.Abp` 如何通过 **Git tag** 触发版本化 NuGet 发布。

## 版本约定

| 项 | 规则 |
|---|---|
| Git tag | `v{Major}.{Minor}.{Patch}`，如 `v1.2.0`；预发布可加后缀 `v1.2.0-rc.1` |
| 包版本 | 与 tag 去掉 `v` 后一致，由 `common.props` 的 `<Version>` 定义 |
| 发布锚点 | tag 打在 **`main`** 分支上 release/hotfix 合并提交 |
| 不可变 | 同一版本 tag 只发布一次；修复用新 patch tag |

## 可发布包（`src/`）

- `BioTrace.KingDee.Abp.Domain.Shared`
- `BioTrace.KingDee.Abp.Domain`
- `BioTrace.KingDee.Abp.Application.Contracts`
- `BioTrace.KingDee.Abp.Application`
- `BioTrace.KingDee.Abp.EntityFrameworkCore`
- `BioTrace.KingDee.Abp.AspNetCore`
- `BioTrace.KingDee.Abp.HttpApi`
- `BioTrace.KingDee.Abp.HttpApi.Client`
- `BioTrace.KingDee.Abp.Installer`

`host/`、`test/` 通过 `Directory.Build.props` 设置 `IsPackable=false`，不会被打包。

## 发布流程（Git Flow）

### 正式版

```bash
git checkout develop && git pull
git checkout -b release/1.2.0

# 在 release 分支更新 common.props 中的 <Version>1.2.0</Version>
# 合并前：dotnet build && dotnet test

git push -u origin release/1.2.0
# PR → main，合并后：

git checkout main && git pull
git tag -a v1.2.0 -m "Release 1.2.0"
git push origin v1.2.0

# 同一 release 分支合并回 develop
```

推送 tag 后，`.github/workflows/release.yml` 自动：校验 tag → 对齐版本 → 测试 → pack → 推送 NuGet。

### 热修复

```bash
git checkout main && git checkout -b hotfix/fix-xxx
# 修复、更新 common.props 为 1.2.1
# PR → main，打 tag v1.2.1，再合并 develop
```

## 本地验证

```bash
chmod +x scripts/validate-release-tag.sh scripts/pack-nuget.sh

./scripts/validate-release-tag.sh v1.2.0
dotnet restore BioTrace.KingDee.Abp.slnx
dotnet build BioTrace.KingDee.Abp.slnx -c Release
./scripts/pack-nuget.sh -c Release -o ./artifacts
```

## CI / 发布目标

| Workflow | 触发 | 作用 |
|---|---|---|
| `ci.yml` | PR、分支推送 | 构建 + 单元测 + 集成测 |
| `release.yml` | `v*` tag 推送 | 打包并发布 NuGet |

发布目标：

1. **GitHub Packages**（使用 `GITHUB_TOKEN`）
2. **nuget.org**（使用 [Trusted Publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing) OIDC，**无需**长期 `NUGET_API_KEY`）

### nuget.org Trusted Publishing 一次性配置

在 [nuget.org → Trusted Publishing](https://www.nuget.org/manage/trustedpublishing) 创建策略：

| 字段 | 值 |
|---|---|
| Policy Name | `biotrace_github`（任意易识别名称） |
| Package Owner | 你的 NuGet 用户名（如 `a1mu`） |
| Repository Owner | `BioTrace-1123` |
| Repository | `BioTrace.KingDee.Abp` |
| Workflow File | `release.yml` |
| Environment | 留空 |

在 GitHub 仓库 **Settings → Secrets and variables → Actions** 添加：

| Secret | 值 |
|---|---|
| `NUGET_USER` | NuGet **用户名**（个人资料名，不是邮箱），如 `a1mu` |

workflow 通过 `NuGet/login@v1` 用 OIDC 换取短期 Key 后推送到 nuget.org。若登录失败，检查 Trusted Publishing 策略是否与仓库、workflow 文件名完全一致。

消费方引用 GitHub Packages 时在 `nuget.config` 添加源：

```xml
<packageSources>
  <add key="github" value="https://nuget.pkg.github.com/BioTrace-1123/index.json" />
</packageSources>
```

## 发布前检查清单

- [ ] nuget.org Trusted Publishing 策略已创建（Repository / Workflow 与上表一致）
- [ ] GitHub Secret `NUGET_USER` 已配置
- [ ] `release/*` 或 `hotfix/*` 已更新 `common.props` 版本
- [ ] CI 通过（`build-and-test`、`integration-tests`）
- [ ] PR 已合并到 `main`
- [ ] Tag 格式正确且打在 `main` 合并提交上
- [ ] `docs/nuget-consumer-guide.md` 中示例版本已更新（如需要）
