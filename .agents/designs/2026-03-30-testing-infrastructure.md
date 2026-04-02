# 技術設計：前後端測試基礎設施（xUnit + Vitest）

**規格文件：** `.agents/specs/2026-03-27-testing-infrastructure.md`
**設計日期：** 2026-03-30
**預估開發時間：** 2.5 天

## 架構概覽

測試基礎設施分為後端（xUnit）與前端（Vitest）兩條獨立開發線，可完全平行進行。

**後端測試架構：**
```
backend/
├── DreamJournal.API/           （現有）
├── DreamJournal.Tests/         （新增）
│   ├── DreamJournal.Tests.csproj
│   ├── Services/
│   │   ├── DreamServiceTests.cs
│   │   └── DreamServiceAnalyzeTests.cs
│   └── Controllers/
│       └── DreamsControllerTests.cs
└── DreamJournal.sln            （更新，加入測試專案）
```

**前端測試架構：**
```
frontend/
├── vitest.config.ts            （新增）
├── src/
│   ├── test/
│   │   └── setup.ts            （新增，jest-dom setup）
│   ├── components/dream/
│   │   ├── DreamCard.tsx       （現有）
│   │   ├── DreamCard.test.tsx  （新增）
│   │   ├── EmotionBadge.tsx    （現有）
│   │   ├── EmotionBadge.test.tsx （新增）
│   │   ├── DreamTypeBadge.tsx  （現有）
│   │   └── DreamTypeBadge.test.tsx （新增）
│   └── types/
│       ├── dream.ts            （現有）
│       └── dream.test.ts       （新增，Zod schema 測試）
└── package.json                （更新，加入 test script 和 devDependencies）
```

## 資料庫變更

無（測試使用 InMemory provider，不涉及真實 DB schema 變更）

## 後端 API 變更

無（測試不修改 API 邏輯，只新增測試專案）

## 後端測試設計

### 新增專案：DreamJournal.Tests.csproj

**NuGet 套件：**
```xml
<PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.*" />
<PackageReference Include="xunit" Version="2.*" />
<PackageReference Include="xunit.runner.visualstudio" Version="2.*" />
<PackageReference Include="Microsoft.EntityFrameworkCore.InMemory" Version="8.*" />
<PackageReference Include="NSubstitute" Version="5.*" />
<PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="8.*" />
```

選擇 **NSubstitute** 而非 Moq：NSubstitute API 語法更簡潔，且對 .NET 8 native AOT 友好。

**專案引用：**
```xml
<ProjectReference Include="..\DreamJournal.API\DreamJournal.API.csproj" />
```

**WebApplicationFactory 注意事項：**
`Program.cs` 目前為 top-level statements，需確認 `Program` 類別可被測試專案存取。若不可見，需在 `DreamJournal.API.csproj` 加入：
```xml
<ItemGroup>
  <InternalsVisibleTo Include="DreamJournal.Tests" />
</ItemGroup>
```
或在 `Program.cs` 末尾加入 `public partial class Program { }`。

### DreamServiceTests.cs

測試策略：使用 `Microsoft.EntityFrameworkCore.InMemory` 建立真實的 `DreamDbContext`，測試 `DreamService` 的實際 DB 操作邏輯（InMemory 而非 Mock DbContext）。`IAnthropicService` 使用 NSubstitute mock。

**測試案例：**
- `GetAllAsync_ReturnsAllDreams`：建立 2 筆記錄，驗證回傳數量與排序（DreamDate 降冪）
- `GetByIdAsync_ExistingId_ReturnsDream`：插入一筆，用 ShortId 查詢，驗證欄位映射正確
- `GetByIdAsync_NonExistingId_ReturnsNull`：查詢不存在的 ID，驗證回傳 null
- `CreateAsync_ValidRequest_CreatesDream`：建立夢境，驗證 ShortId 為 non-empty、欄位正確儲存
- `UpdateAsync_ExistingId_UpdatesDream`：建立後更新，驗證欄位變更
- `UpdateAsync_NonExistingId_ReturnsNull`：更新不存在 ID，驗證回傳 null
- `DeleteAsync_ExistingId_ReturnsTrue`：刪除後驗證 DB 中已無該記錄
- `DeleteAsync_NonExistingId_ReturnsFalse`：驗證回傳 false

### DreamServiceAnalyzeTests.cs

**測試案例：**
- `AnalyzeAsync_ExistingDream_CallsAnthropicAndSavesResult`：mock `IAnthropicService.AnalyzeDreamAsync` 回傳固定字串，驗證該字串被存入 `dream.Analysis`
- `AnalyzeAsync_NonExistingDream_ReturnsNull`：驗證回傳 null，且不呼叫 Anthropic
- `ShareDreamAsync_NewPublicDream_GeneratesTags`：mock `GenerateTagsAsync` 回傳 tags，驗證 `IsPublic = true` 且 tags 被儲存
- `ShareDreamAsync_AlreadyPublic_TogglesBack`：驗證 `IsPublic` 被設回 false

### DreamsControllerTests.cs

測試策略：使用 `WebApplicationFactory<Program>` + InMemory DB，做 HTTP 層的整合測試。需替換 DI 中的 DbContext（使用 InMemory）和 IAnthropicService（mock）。

**WebApplicationFactory 設定：**
```csharp
class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // 移除真實 DbContext，換成 InMemory
            services.RemoveAll<DbContextOptions<DreamDbContext>>();
            services.AddDbContext<DreamDbContext>(opts =>
                opts.UseInMemoryDatabase("TestDb"));
            // Mock Anthropic
            services.RemoveAll<IAnthropicService>();
            services.AddScoped<IAnthropicService>(_ =>
                Substitute.For<IAnthropicService>());
        });
    }
}
```

**測試案例：**
- `GET /api/dreams` → 200 OK，回傳空陣列
- `POST /api/dreams` 帶合法 body → 201 Created，回傳正確 DreamResponse 格式
- `GET /api/dreams/{id}` 存在 → 200 OK
- `GET /api/dreams/{id}` 不存在 → 404 NotFound
- `DELETE /api/dreams/{id}` 存在 → 204 NoContent

## 前端測試設計

### vitest.config.ts

```typescript
import { defineConfig } from 'vitest/config'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  test: {
    environment: 'jsdom',
    setupFiles: ['./src/test/setup.ts'],
    globals: true,
  },
})
```

### src/test/setup.ts

```typescript
import '@testing-library/jest-dom'
```

### package.json 更新

新增 `devDependencies`：
- `vitest`
- `@vitest/coverage-v8`（覆蓋率報告）
- `@testing-library/react`
- `@testing-library/user-event`
- `@testing-library/jest-dom`
- `jsdom`

新增 scripts：
```json
"test": "vitest",
"test:run": "vitest run",
"test:coverage": "vitest run --coverage"
```

CI 中執行：`npm run test:run`（非 watch mode）

### DreamCard.test.tsx

**測試策略：** 提供 mock `Dream` object，用 `render()` 渲染後用 `@testing-library` 查詢 DOM。

**測試案例：**
- 渲染後標題文字正確顯示
- 渲染後日期格式正確
- EmotionBadge 顯示對應的中文標籤
- DreamTypeBadge 顯示對應的中文標籤
- 有 analysis 時，Analysis Panel 相關文字可見

### EmotionBadge.test.tsx

**測試案例：** 對所有 `DreamEmotion` 值（`Happy`, `Peaceful`, `Anxious`, `Fearful`, `Excited`, `Neutral`）逐一驗證：
- 顯示正確的中文標籤（對照 `EMOTION_LABELS`）
- 包含預期的 CSS class（用 `toHaveClass` 或 `className` 斷言）

### DreamTypeBadge.test.tsx

**測試案例：** 對所有 `DreamType` 值（`Normal`, `Nightmare`, `LucidDream`）逐一驗證：
- 顯示正確的中文標籤（對照 `DREAM_TYPE_LABELS`）

### dream.test.ts（Zod Schema）

**測試案例：**
- 合法 input（所有欄位填寫正確）→ `parse()` 不拋錯
- `title` 為空字串 → 驗證失敗，error 包含 `title` 欄位
- `title` 超過 200 字 → 驗證失敗
- `content` 為空字串 → 驗證失敗
- `dreamDate` 為空字串 → 驗證失敗
- `emotion` 使用不合法值（如 `"Unknown"`）→ 驗證失敗
- `dreamType` 使用不合法值 → 驗證失敗

## 技術決策

1. **InMemory DbContext 而非 Mock DbContext**：Mock DbContext 需要大量 setup（mock LINQ、SaveChanges 等），InMemory provider 更能測試真實的 EF Core 行為，同時不需要真實 DB
2. **NSubstitute 而非 Moq**：NSubstitute 4.x/5.x 語法更簡潔，支援 .NET 8，社群活躍度高
3. **WebApplicationFactory 用於 Controller 測試**：直接測試 HTTP pipeline（routing、model binding、action filter），比 Unit test Controller 更有價值
4. **jsdom 而非 happy-dom**：`@testing-library` 官方文件以 jsdom 為主，相容性更好
5. **不引入 MSW**：本次只測試元件渲染行為（不依賴 API），暫不需要 MSW；hooks 的 API mock 測試留待未來
6. **vitest globals: true**：讓 `describe`/`it`/`expect` 可全域使用，減少 import 樣板程式碼；TypeScript 需加入 `"types": ["vitest/globals"]` 到 `tsconfig.app.json`

## CI 整合

BL-002 完成後，更新 `.github/workflows/ci.yml`：

**後端 Job 新增步驟：**
```yaml
- name: Run backend tests
  run: dotnet test --no-build --verbosity normal
  working-directory: backend
```
（working-directory 改為 `backend/`，讓 test runner 找到 `DreamJournal.Tests`）

**前端 Job 新增步驟：**
```yaml
- name: Run frontend tests
  run: npm run test:run
  working-directory: frontend
```

## 風險與注意事項

1. **`Program.cs` top-level statements**：`WebApplicationFactory<Program>` 需要 `Program` 型別為 public，top-level statements 預設產生的 `Program` 為 internal。需加入 `public partial class Program { }` 到 `Program.cs` 末尾
2. **InMemory 每個測試隔離**：每個測試方法需使用不同的 database name（或在 `IDisposable.Dispose` 中清理），避免測試間資料污染
3. **appsettings.Development.json 不存在**：`WebApplicationFactory` 預設使用 Development 環境，但連線字串已被替換為 InMemory，不影響；需確認 `AnthropicService` 讀取 `IConfiguration` 時 key 不存在不會在 DI 注冊階段拋錯
4. **Zod v4 API**：`package.json` 顯示使用 `zod@^4.3.6`（Zod v4），需確認 `dreamSchema.parse()` / `safeParse()` API 無 breaking change（v4 API 基本相容 v3）
5. **前端 tsconfig 需更新**：加入 `"types": ["vitest/globals"]` 以避免 TypeScript 找不到 `describe`/`it` 型別定義

## 任務依賴關係

```
TASK-002（後端 xUnit 設定）─→ TASK-003（後端測試撰寫）
TASK-004（前端 Vitest 設定）─→ TASK-005（前端測試撰寫）

TASK-003 完成後 ─→ 更新 CI（TASK-006，更新 .github/workflows/ci.yml）
TASK-005 完成後 ─→ 更新 CI（TASK-006）

TASK-006 依賴：TASK-001（CI 基礎設定）+ TASK-003 + TASK-005
```

TASK-002 與 TASK-004 可完全平行。
