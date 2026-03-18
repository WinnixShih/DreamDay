# Community Features Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在現有夢境 CRUD + AI 分析的基礎上，新增 AI 自動標籤、匿名分享、探索 Feed、相似夢境推薦、社群集體洞察四大模組。

**Architecture:** 後端在現有 `Dreams` 表新增 3 個欄位，透過 EF Core Migration 部署；新增 `CommunityService` 處理統計邏輯，`DreamService` 擴充分享與共鳴方法。前端新增 5 個 hooks、5 個元件、1 個新頁面，並修改 `DreamDetailPage`。

**Tech Stack:** ASP.NET Core 8、EF Core 8 + Npgsql (PostgreSQL TEXT[])、React 18 + TypeScript、TanStack Query v5、Tailwind CSS。

**Spec:** `docs/superpowers/specs/2026-03-18-community-features-design.md`

---

## File Map

### Backend — 修改

| 檔案 | 變更 |
|------|------|
| `backend/DreamJournal.API/Models/Dream.cs` | 新增 Tags、IsPublic、ResonanceCount 屬性 |
| `backend/DreamJournal.API/Data/DreamDbContext.cs` | 新增 TEXT[] EF Core 設定 |
| `backend/DreamJournal.API/DTOs/DreamResponse.cs` | 新增 Tags、IsPublic、ResonanceCount |
| `backend/DreamJournal.API/Services/IAnthropicService.cs` | 新增 GenerateTagsAsync 方法 |
| `backend/DreamJournal.API/Services/AnthropicService.cs` | 實作 GenerateTagsAsync |
| `backend/DreamJournal.API/Services/IDreamService.cs` | 新增 4 個社群方法 |
| `backend/DreamJournal.API/Services/DreamService.cs` | 實作 4 個社群方法，更新 ToResponse |
| `backend/DreamJournal.API/Controllers/DreamsController.cs` | 新增 4 個 endpoints |
| `backend/DreamJournal.API/Program.cs` | 註冊 ICommunityService |

### Backend — 新增

| 檔案 | 說明 |
|------|------|
| `backend/DreamJournal.API/DTOs/PublicDreamResponse.cs` | 公開 Feed 的回應 DTO |
| `backend/DreamJournal.API/DTOs/CommunityInsightsResponse.cs` | 社群統計回應 DTO |
| `backend/DreamJournal.API/Services/ICommunityService.cs` | 社群統計 service 介面 |
| `backend/DreamJournal.API/Services/CommunityService.cs` | 社群統計 service 實作 |
| `backend/DreamJournal.API/Controllers/CommunityController.cs` | `/api/community/insights` |
| `backend/DreamJournal.API/Migrations/AddCommunityFields.cs` | EF Core migration（由指令產生） |

### Frontend — 修改

| 檔案 | 變更 |
|------|------|
| `frontend/src/types/dream.ts` | 更新 Dream interface，新增 PublicDream、CommunityInsights types |
| `frontend/src/api/dreams.ts` | 新增 4 個 API 函式 |
| `frontend/src/hooks/queryKeys.ts` | 新增 public、similar、insights 鍵 |
| `frontend/src/hooks/index.ts` | export 新 hooks |
| `frontend/src/pages/DreamDetailPage.tsx` | 新增 Tags、分享 toggle、SimilarDreams 區塊 |
| `frontend/src/components/layout/Navbar.tsx` | 新增「探索」連結 |
| `frontend/src/App.tsx` | 新增 `/explore` 路由 |

### Frontend — 新增

| 檔案 | 說明 |
|------|------|
| `frontend/src/api/community.ts` | `getCommunityInsights` API 函式 |
| `frontend/src/hooks/usePublicDreams.ts` | 公開 Feed query |
| `frontend/src/hooks/useShareDream.ts` | 分享 mutation |
| `frontend/src/hooks/useResonate.ts` | 共鳴 mutation（樂觀更新） |
| `frontend/src/hooks/useSimilarDreams.ts` | 相似夢境 query |
| `frontend/src/hooks/useCommunityInsights.ts` | 社群統計 query |
| `frontend/src/components/dream/TagBadge.tsx` | 單個 Tag 膠囊元件 |
| `frontend/src/components/dream/TagList.tsx` | Tags 群組 + 產生按鈕 |
| `frontend/src/components/dream/PublicDreamCard.tsx` | 公開 Feed 卡片（含共鳴按鈕） |
| `frontend/src/components/dream/InsightsBanner.tsx` | 社群洞察橫幅 |
| `frontend/src/components/dream/SimilarDreams.tsx` | 相似夢境推薦區塊 |
| `frontend/src/pages/ExplorePage.tsx` | 探索頁 |

---

## Task 1：資料模型 + DB Migration

**Files:**
- Modify: `backend/DreamJournal.API/Models/Dream.cs`
- Modify: `backend/DreamJournal.API/Data/DreamDbContext.cs`
- Create migration via CLI

- [ ] **Step 1：更新 Dream 模型，新增三個欄位**

開啟 `backend/DreamJournal.API/Models/Dream.cs`，在 `Analysis` 欄位後新增：

```csharp
public string[] Tags { get; set; } = [];
public bool IsPublic { get; set; } = false;
public int ResonanceCount { get; set; } = 0;
```

- [ ] **Step 2：在 DreamDbContext 設定 TEXT[] 欄位型別**

開啟 `backend/DreamJournal.API/Data/DreamDbContext.cs`，在 `OnModelCreating` 的 `builder.Entity<Dream>` 區塊內，`e.Property(x => x.DreamType)...` 這行之後新增：

```csharp
e.Property(x => x.Tags)
    .HasColumnType("text[]")
    .HasDefaultValueSql("'{}'");
e.Property(x => x.ResonanceCount).HasDefaultValue(0);
e.Property(x => x.IsPublic).HasDefaultValue(false);
```

- [ ] **Step 3：產生 EF Core Migration**

在 `backend/DreamJournal.API/` 目錄執行：

```bash
cd backend/DreamJournal.API
dotnet ef migrations add AddCommunityFields
```

預期：在 `Migrations/` 目錄產生新的 migration 檔，內容應包含 `Tags text[]`、`IsPublic boolean`、`ResonanceCount integer`。

- [ ] **Step 4：套用 Migration**

```bash
dotnet ef database update
```

預期：輸出 `Applying migration '..._AddCommunityFields'`，無錯誤。

- [ ] **Step 5：驗證 build 通過**

```bash
dotnet build
```

預期：`Build succeeded. 0 Warning(s). 0 Error(s).`

- [ ] **Step 6：Commit**

```bash
git add backend/DreamJournal.API/Models/Dream.cs \
        backend/DreamJournal.API/Data/DreamDbContext.cs \
        backend/DreamJournal.API/Migrations/
git commit -m "feat: 新增社群欄位 DB migration（Tags、IsPublic、ResonanceCount）"
```

---

## Task 2：新增 DTOs + 更新 DreamResponse

**Files:**
- Modify: `backend/DreamJournal.API/DTOs/DreamResponse.cs`
- Create: `backend/DreamJournal.API/DTOs/PublicDreamResponse.cs`
- Create: `backend/DreamJournal.API/DTOs/CommunityInsightsResponse.cs`

- [ ] **Step 1：更新 DreamResponse，加入新欄位**

開啟 `backend/DreamJournal.API/DTOs/DreamResponse.cs`，在 `Analysis` 之後新增：

```csharp
public string[] Tags { get; set; } = [];
public bool IsPublic { get; set; }
public int ResonanceCount { get; set; }
```

- [ ] **Step 2：建立 PublicDreamResponse.cs**

建立 `backend/DreamJournal.API/DTOs/PublicDreamResponse.cs`：

```csharp
using DreamJournal.API.Models;

namespace DreamJournal.API.DTOs;

public class PublicDreamResponse
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateOnly DreamDate { get; set; }
    public DreamEmotion Emotion { get; set; }
    public DreamType DreamType { get; set; }
    public string[] Tags { get; set; } = [];
    public int ResonanceCount { get; set; }
}
```

- [ ] **Step 3：建立 CommunityInsightsResponse.cs**

建立 `backend/DreamJournal.API/DTOs/CommunityInsightsResponse.cs`：

```csharp
namespace DreamJournal.API.DTOs;

public class CommunityInsightsResponse
{
    public List<string> TopTags { get; set; } = [];
    public Dictionary<string, double> EmotionDistribution { get; set; } = [];
    public Dictionary<string, double> DreamTypeDistribution { get; set; } = [];
    public int TotalPublicDreams { get; set; }
}
```

- [ ] **Step 4：驗證 build 通過**

```bash
dotnet build
```

- [ ] **Step 5：Commit**

```bash
git add backend/DreamJournal.API/DTOs/
git commit -m "feat: 新增 PublicDreamResponse、CommunityInsightsResponse DTOs，更新 DreamResponse"
```

---

## Task 3：AI 自動標籤（GenerateTagsAsync）

**Files:**
- Modify: `backend/DreamJournal.API/Services/IAnthropicService.cs`
- Modify: `backend/DreamJournal.API/Services/AnthropicService.cs`

- [ ] **Step 1：在介面新增 GenerateTagsAsync**

開啟 `backend/DreamJournal.API/Services/IAnthropicService.cs`，在現有方法後新增：

```csharp
Task<string[]> GenerateTagsAsync(string title, string content);
```

- [ ] **Step 2：在 AnthropicService 實作 GenerateTagsAsync**

開啟 `backend/DreamJournal.API/Services/AnthropicService.cs`，在 `AnalyzeDreamAsync` 方法後新增：

```csharp
public async Task<string[]> GenerateTagsAsync(string title, string content)
{
    var prompt = $"""
        請從以下夢境內容萃取 3–5 個核心主題關鍵字，用繁體中文，單詞形式（如：飛行、追逐、家人），以逗號分隔回傳，不要其他文字。
        夢境標題：{title}
        夢境內容：{content}
        """;

    var client = new AnthropicClient(_apiKey);
    var parameters = new MessageParameters
    {
        Messages = new List<Message> { new Message(RoleType.User, prompt) },
        MaxTokens = 100,
        Model = "claude-sonnet-4-20250514", // 與 AnalyzeDreamAsync 使用相同字串
        Stream = false
    };

    var result = await client.Messages.GetClaudeMessageAsync(parameters);
    var raw = ((TextContent)result.Content[0]).Text;

    return raw
        .Split(new[] { '，', ',' }, StringSplitOptions.RemoveEmptyEntries)
        .Select(t => t.Trim())
        .Where(t => !string.IsNullOrWhiteSpace(t))
        .Take(5)
        .ToArray();
}
```

- [ ] **Step 3：驗證 build 通過**

```bash
dotnet build
```

- [ ] **Step 4：Commit**

```bash
git add backend/DreamJournal.API/Services/IAnthropicService.cs \
        backend/DreamJournal.API/Services/AnthropicService.cs
git commit -m "feat: 新增 GenerateTagsAsync，AI 自動萃取夢境主題標籤"
```

---

## Task 4：DreamService 社群方法

**Files:**
- Modify: `backend/DreamJournal.API/Services/IDreamService.cs`
- Modify: `backend/DreamJournal.API/Services/DreamService.cs`

- [ ] **Step 1：在 IDreamService 新增 4 個社群方法**

開啟 `backend/DreamJournal.API/Services/IDreamService.cs`，更新為：

```csharp
using DreamJournal.API.DTOs;

namespace DreamJournal.API.Services;

public interface IDreamService
{
    Task<List<DreamResponse>> GetAllAsync();
    Task<DreamResponse?> GetByIdAsync(string id);
    Task<DreamResponse> CreateAsync(CreateDreamRequest request);
    Task<DreamResponse?> UpdateAsync(string id, UpdateDreamRequest request);
    Task<bool> DeleteAsync(string id);
    Task<DreamResponse?> AnalyzeAsync(string id);

    // Community
    Task<List<PublicDreamResponse>> GetPublicDreamsAsync(string? tag = null);
    Task<DreamResponse?> ShareDreamAsync(string id);
    Task<PublicDreamResponse?> ResonateDreamAsync(string id);
    Task<List<PublicDreamResponse>> GetSimilarDreamsAsync(string id);
}
```

- [ ] **Step 2：更新 DreamService.ToResponse 以包含新欄位**

開啟 `backend/DreamJournal.API/Services/DreamService.cs`，找到 `ToResponse` 方法，更新為：

```csharp
private static DreamResponse ToResponse(Dream dream) => new()
{
    Id = dream.ShortId,
    Title = dream.Title,
    Content = dream.Content,
    DreamDate = dream.DreamDate,
    Emotion = dream.Emotion,
    DreamType = dream.DreamType,
    Analysis = dream.Analysis,
    Tags = dream.Tags,
    IsPublic = dream.IsPublic,
    ResonanceCount = dream.ResonanceCount,
    CreatedAt = dream.CreatedAt,
    UpdatedAt = dream.UpdatedAt
};
```

- [ ] **Step 3：在 DreamService 新增 ToPublicResponse 靜態方法**

在 `ToResponse` 方法後新增：

```csharp
private static PublicDreamResponse ToPublicResponse(Dream dream) => new()
{
    Id = dream.ShortId,
    Title = dream.Title,
    Content = dream.Content,
    DreamDate = dream.DreamDate,
    Emotion = dream.Emotion,
    DreamType = dream.DreamType,
    Tags = dream.Tags,
    ResonanceCount = dream.ResonanceCount
};
```

- [ ] **Step 4：實作 GetPublicDreamsAsync**

在 `AnalyzeAsync` 方法後新增：

```csharp
public async Task<List<PublicDreamResponse>> GetPublicDreamsAsync(string? tag = null)
{
    var query = _db.Dreams.Where(d => d.IsPublic);

    if (!string.IsNullOrWhiteSpace(tag))
        query = query.Where(d => d.Tags.Contains(tag));

    var dreams = await query
        .OrderByDescending(d => d.CreatedAt)
        .Take(50)
        .ToListAsync();

    return dreams.Select(ToPublicResponse).ToList();
}
```

- [ ] **Step 5：實作 ShareDreamAsync**

依照 spec 的狀態表（無 Tags 時才觸發產生；回私人時 Tags 保留）：

```csharp
public async Task<DreamResponse?> ShareDreamAsync(string id)
{
    var dream = await _db.Dreams.FirstOrDefaultAsync(d => d.ShortId == id);
    if (dream is null) return null;

    if (!dream.IsPublic)
    {
        // 公開：若無 Tags 則自動產生
        if (dream.Tags.Length == 0)
            dream.Tags = await _anthropic.GenerateTagsAsync(dream.Title, dream.Content);

        dream.IsPublic = true;
    }
    else
    {
        // 取消公開：Tags 保留
        dream.IsPublic = false;
    }

    await _db.SaveChangesAsync();
    return ToResponse(dream);
}
```

- [ ] **Step 6：實作 ResonateDreamAsync**

```csharp
public async Task<PublicDreamResponse?> ResonateDreamAsync(string id)
{
    var dream = await _db.Dreams.FirstOrDefaultAsync(d => d.ShortId == id && d.IsPublic);
    if (dream is null) return null;

    dream.ResonanceCount++;
    await _db.SaveChangesAsync();
    return ToPublicResponse(dream);
}
```

- [ ] **Step 7：實作 GetSimilarDreamsAsync**

```csharp
public async Task<List<PublicDreamResponse>> GetSimilarDreamsAsync(string id)
{
    var dream = await _db.Dreams.FirstOrDefaultAsync(d => d.ShortId == id);
    if (dream is null || dream.Tags.Length == 0) return [];

    // 取公開夢境（排除自身）
    var candidates = await _db.Dreams
        .Where(d => d.IsPublic && d.ShortId != id)
        .ToListAsync();

    return candidates
        .Select(d => (Dream: d, Score: d.Tags.Intersect(dream.Tags).Count()))
        .Where(x => x.Score > 0)
        .OrderByDescending(x => x.Score)
        .Take(3)
        .Select(x => ToPublicResponse(x.Dream))
        .ToList();
}
```

- [ ] **Step 8：驗證 build 通過**

```bash
dotnet build
```

預期：`Build succeeded. 0 Warning(s). 0 Error(s).`

- [ ] **Step 9：Commit**

```bash
git add backend/DreamJournal.API/Services/
git commit -m "feat: 新增 DreamService 社群方法（Share、Resonate、GetPublic、GetSimilar）"
```

---

## Task 5：CommunityService + CommunityController

**Files:**
- Create: `backend/DreamJournal.API/Services/ICommunityService.cs`
- Create: `backend/DreamJournal.API/Services/CommunityService.cs`
- Create: `backend/DreamJournal.API/Controllers/CommunityController.cs`
- Modify: `backend/DreamJournal.API/Program.cs`

- [ ] **Step 1：建立 ICommunityService.cs**

```csharp
using DreamJournal.API.DTOs;

namespace DreamJournal.API.Services;

public interface ICommunityService
{
    Task<CommunityInsightsResponse> GetInsightsAsync();
}
```

- [ ] **Step 2：建立 CommunityService.cs**

```csharp
using DreamJournal.API.Data;
using DreamJournal.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DreamJournal.API.Services;

public class CommunityService : ICommunityService
{
    private readonly DreamDbContext _db;

    public CommunityService(DreamDbContext db)
    {
        _db = db;
    }

    public async Task<CommunityInsightsResponse> GetInsightsAsync()
    {
        var cutoff = DateTime.UtcNow.AddDays(-7);

        var publicDreams = await _db.Dreams
            .Where(d => d.IsPublic)
            .ToListAsync();

        var recentPublic = publicDreams
            .Where(d => d.CreatedAt >= cutoff)
            .ToList();

        // 熱門 Tags（近 7 天）
        var topTags = recentPublic
            .SelectMany(d => d.Tags)
            .GroupBy(t => t)
            .OrderByDescending(g => g.Count())
            .Take(10)
            .Select(g => g.Key)
            .ToList();

        // 情緒分布（全部公開）
        var total = publicDreams.Count;
        var emotionDist = publicDreams
            .GroupBy(d => d.Emotion.ToString())
            .ToDictionary(g => g.Key, g => total > 0 ? Math.Round((double)g.Count() / total, 4) : 0.0);

        // 夢境類型分布（全部公開）
        var typeDist = publicDreams
            .GroupBy(d => d.DreamType.ToString())
            .ToDictionary(g => g.Key, g => total > 0 ? Math.Round((double)g.Count() / total, 4) : 0.0);

        return new CommunityInsightsResponse
        {
            TopTags = topTags,
            EmotionDistribution = emotionDist,
            DreamTypeDistribution = typeDist,
            TotalPublicDreams = total
        };
    }
}
```

- [ ] **Step 3：建立 CommunityController.cs**

```csharp
using DreamJournal.API.DTOs;
using DreamJournal.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace DreamJournal.API.Controllers;

[ApiController]
[Route("api/community")]
public class CommunityController : ControllerBase
{
    private readonly ICommunityService _community;

    public CommunityController(ICommunityService community)
    {
        _community = community;
    }

    [HttpGet("insights")]
    public async Task<ActionResult<CommunityInsightsResponse>> GetInsights()
    {
        return Ok(await _community.GetInsightsAsync());
    }
}
```

- [ ] **Step 4：在 Program.cs 註冊 ICommunityService**

開啟 `backend/DreamJournal.API/Program.cs`，在 `AddScoped<IAnthropicService>` 那行之後新增：

```csharp
builder.Services.AddScoped<ICommunityService, CommunityService>();
```

- [ ] **Step 5：驗證 build 通過**

```bash
dotnet build
```

- [ ] **Step 6：Commit**

```bash
git add backend/DreamJournal.API/Services/ICommunityService.cs \
        backend/DreamJournal.API/Services/CommunityService.cs \
        backend/DreamJournal.API/Controllers/CommunityController.cs \
        backend/DreamJournal.API/Program.cs
git commit -m "feat: 新增 CommunityService 與 CommunityController（社群洞察統計）"
```

---

## Task 6：DreamsController 新增社群 Endpoints

**Files:**
- Modify: `backend/DreamJournal.API/Controllers/DreamsController.cs`

- [ ] **Step 1：新增 4 個 endpoints**

開啟 `backend/DreamJournal.API/Controllers/DreamsController.cs`，在現有 `Analyze` action 之後新增：

```csharp
[HttpGet("public")]
public async Task<ActionResult<List<PublicDreamResponse>>> GetPublic([FromQuery] string? tag = null)
{
    return Ok(await _dreams.GetPublicDreamsAsync(tag));
}

[HttpPost("{id}/share")]
public async Task<ActionResult<DreamResponse>> Share(string id)
{
    var dream = await _dreams.ShareDreamAsync(id);
    return dream is null ? NotFound() : Ok(dream);
}

[HttpPost("{id}/resonate")]
public async Task<ActionResult<PublicDreamResponse>> Resonate(string id)
{
    var dream = await _dreams.ResonateDreamAsync(id);
    return dream is null ? NotFound() : Ok(dream);
}

[HttpGet("{id}/similar")]
public async Task<ActionResult<List<PublicDreamResponse>>> GetSimilar(string id)
{
    return Ok(await _dreams.GetSimilarDreamsAsync(id));
}
```

- [ ] **Step 2：驗證 build 通過並快速人工測試**

```bash
dotnet build
dotnet run
```

啟動後開啟 `http://localhost:5000/swagger`，確認以下 endpoints 出現在 Swagger UI：
- `GET /api/dreams/public`
- `POST /api/dreams/{id}/share`
- `POST /api/dreams/{id}/resonate`
- `GET /api/dreams/{id}/similar`
- `GET /api/community/insights`

- [ ] **Step 3：Commit**

```bash
git add backend/DreamJournal.API/Controllers/DreamsController.cs
git commit -m "feat: DreamsController 新增社群 endpoints（public、share、resonate、similar）"
```

---

## Task 7：前端 Types + API 層

**Files:**
- Modify: `frontend/src/types/dream.ts`
- Modify: `frontend/src/api/dreams.ts`
- Create: `frontend/src/api/community.ts`

- [ ] **Step 1：更新 Dream interface，新增 PublicDream、CommunityInsights**

開啟 `frontend/src/types/dream.ts`，更新 `Dream` interface：

```ts
export interface Dream {
  id: string
  title: string
  content: string
  dreamDate: string
  emotion: DreamEmotion
  dreamType: DreamType
  analysis: string | null
  tags: string[]
  isPublic: boolean
  resonanceCount: number
  createdAt: string
  updatedAt: string
}
```

在 `DreamFormData` export 之後新增：

```ts
export interface PublicDream {
  id: string
  title: string
  content: string
  dreamDate: string
  emotion: DreamEmotion
  dreamType: DreamType
  tags: string[]
  resonanceCount: number
}

export interface CommunityInsights {
  topTags: string[]
  emotionDistribution: Record<string, number>
  dreamTypeDistribution: Record<string, number>
  totalPublicDreams: number
}
```

- [ ] **Step 2：在 api/dreams.ts 新增社群 API 函式**

開啟 `frontend/src/api/dreams.ts`，在檔案頂部 import 後新增 `PublicDream` 的 import：

```ts
import type { Dream, DreamFormData, PublicDream } from '../types/dream'
```

在 `analyzeDream` 之後新增：

```ts
export const getPublicDreams = async (tag?: string): Promise<PublicDream[]> => {
  const { data } = await client.get<PublicDream[]>('/dreams/public', {
    params: tag ? { tag } : undefined,
  })
  return data
}

export const shareDream = async (id: string): Promise<Dream> => {
  const { data } = await client.post<Dream>(`/dreams/${id}/share`)
  return data
}

export const resonateDream = async (id: string): Promise<PublicDream> => {
  const { data } = await client.post<PublicDream>(`/dreams/${id}/resonate`)
  return data
}

export const getSimilarDreams = async (id: string): Promise<PublicDream[]> => {
  const { data } = await client.get<PublicDream[]>(`/dreams/${id}/similar`)
  return data
}
```

- [ ] **Step 3：建立 frontend/src/api/community.ts**

```ts
import type { CommunityInsights } from '../types/dream'
import client from './client'

export const getCommunityInsights = async (): Promise<CommunityInsights> => {
  const { data } = await client.get<CommunityInsights>('/community/insights')
  return data
}
```

- [ ] **Step 4：驗證 TypeScript 編譯通過**

```bash
cd frontend
npm run build
```

預期：無 TypeScript 錯誤。

- [ ] **Step 5：Commit**

```bash
git add frontend/src/types/dream.ts \
        frontend/src/api/dreams.ts \
        frontend/src/api/community.ts
git commit -m "feat: 前端新增 PublicDream/CommunityInsights types 及社群 API 函式"
```

---

## Task 8：Query Keys + 5 個新 Hooks

**Files:**
- Modify: `frontend/src/hooks/queryKeys.ts`
- Create: `frontend/src/hooks/usePublicDreams.ts`
- Create: `frontend/src/hooks/useShareDream.ts`
- Create: `frontend/src/hooks/useResonate.ts`
- Create: `frontend/src/hooks/useSimilarDreams.ts`
- Create: `frontend/src/hooks/useCommunityInsights.ts`
- Modify: `frontend/src/hooks/index.ts`

- [ ] **Step 1：更新 queryKeys.ts**

開啟 `frontend/src/hooks/queryKeys.ts`，完整替換為：

```ts
export const dreamKeys = {
  all: ['dreams'] as const,
  detail: (id: string) => ['dreams', id] as const,
  public: (tag?: string) => ['dreams', 'public', tag ?? ''] as const,
  similar: (id: string) => ['dreams', 'similar', id] as const,
  insights: () => ['community', 'insights'] as const,
}
```

- [ ] **Step 2：建立 usePublicDreams.ts**

```ts
import { useQuery } from '@tanstack/react-query'
import { getPublicDreams } from '../api/dreams'
import { dreamKeys } from './queryKeys'

export function usePublicDreams(tag?: string) {
  return useQuery({
    queryKey: dreamKeys.public(tag),
    queryFn: () => getPublicDreams(tag),
  })
}
```

- [ ] **Step 3：建立 useShareDream.ts**

```ts
import { useMutation, useQueryClient } from '@tanstack/react-query'
import { shareDream } from '../api/dreams'
import { dreamKeys } from './queryKeys'

export function useShareDream(id: string) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: () => shareDream(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: dreamKeys.detail(id) })
      queryClient.invalidateQueries({ queryKey: dreamKeys.public() })
    },
  })
}
```

- [ ] **Step 4：建立 useResonate.ts（含樂觀更新）**

```ts
import { useMutation, useQueryClient } from '@tanstack/react-query'
import type { PublicDream } from '../types/dream'
import { resonateDream } from '../api/dreams'
import { dreamKeys } from './queryKeys'

export function useResonate(tag?: string) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (id: string) => resonateDream(id),
    onMutate: async (id: string) => {
      await queryClient.cancelQueries({ queryKey: dreamKeys.public(tag) })
      const previous = queryClient.getQueryData<PublicDream[]>(dreamKeys.public(tag))
      queryClient.setQueryData<PublicDream[]>(dreamKeys.public(tag), (old) =>
        old?.map((d) => d.id === id ? { ...d, resonanceCount: d.resonanceCount + 1 } : d)
      )
      return { previous }
    },
    onError: (_err, _id, context) => {
      if (context?.previous)
        queryClient.setQueryData(dreamKeys.public(tag), context.previous)
    },
  })
}
```

- [ ] **Step 5：建立 useSimilarDreams.ts**

```ts
import { useQuery } from '@tanstack/react-query'
import { getSimilarDreams } from '../api/dreams'
import { dreamKeys } from './queryKeys'

export function useSimilarDreams(id: string, enabled: boolean) {
  return useQuery({
    queryKey: dreamKeys.similar(id),
    queryFn: () => getSimilarDreams(id),
    enabled,
  })
}
```

- [ ] **Step 6：建立 useCommunityInsights.ts**

```ts
import { useQuery } from '@tanstack/react-query'
import { getCommunityInsights } from '../api/community'
import { dreamKeys } from './queryKeys'

export function useCommunityInsights() {
  return useQuery({
    queryKey: dreamKeys.insights(),
    queryFn: getCommunityInsights,
  })
}
```

- [ ] **Step 7：更新 hooks/index.ts，export 新 hooks**

開啟 `frontend/src/hooks/index.ts`，在現有 export 後新增：

```ts
export { usePublicDreams } from './usePublicDreams'
export { useShareDream } from './useShareDream'
export { useResonate } from './useResonate'
export { useSimilarDreams } from './useSimilarDreams'
export { useCommunityInsights } from './useCommunityInsights'
```

- [ ] **Step 8：驗證 TypeScript 編譯通過**

```bash
npm run build
```

- [ ] **Step 9：Commit**

```bash
git add frontend/src/hooks/
git commit -m "feat: 新增社群 hooks（usePublicDreams、useShareDream、useResonate、useSimilarDreams、useCommunityInsights）"
```

---

## Task 9：TagBadge + TagList 元件

**Files:**
- Create: `frontend/src/components/dream/TagBadge.tsx`
- Create: `frontend/src/components/dream/TagList.tsx`

- [ ] **Step 1：建立 TagBadge.tsx**

```tsx
interface TagBadgeProps {
  tag: string
  onClick?: () => void
  active?: boolean
}

export function TagBadge({ tag, onClick, active = false }: TagBadgeProps) {
  const base = 'inline-block px-3 py-1 rounded-full text-sm transition-colors'
  const style = active
    ? 'bg-accent text-white'
    : 'bg-purple-950 text-purple-300 hover:bg-purple-900'

  return (
    <span
      className={`${base} ${style} ${onClick ? 'cursor-pointer' : ''}`}
      onClick={onClick}
    >
      #{tag}
    </span>
  )
}
```

- [ ] **Step 2：建立 TagList.tsx**

```tsx
import { TagBadge } from './TagBadge'
import { Button } from '../ui/Button'

interface TagListProps {
  tags: string[]
  onGenerate?: () => void
  isGenerating?: boolean
  onTagClick?: (tag: string) => void
  activeTag?: string
}

export function TagList({ tags, onGenerate, isGenerating, onTagClick, activeTag }: TagListProps) {
  if (tags.length === 0 && onGenerate) {
    return (
      <Button variant="secondary" onClick={onGenerate} disabled={isGenerating}>
        {isGenerating ? '產生中...' : '✨ 產生 AI 標籤'}
      </Button>
    )
  }

  return (
    <div className="flex flex-wrap gap-2">
      {tags.map((tag) => (
        <TagBadge
          key={tag}
          tag={tag}
          onClick={onTagClick ? () => onTagClick(tag) : undefined}
          active={activeTag === tag}
        />
      ))}
    </div>
  )
}
```

- [ ] **Step 3：驗證 build 通過**

```bash
npm run build
```

- [ ] **Step 4：Commit**

```bash
git add frontend/src/components/dream/TagBadge.tsx \
        frontend/src/components/dream/TagList.tsx
git commit -m "feat: 新增 TagBadge、TagList 元件"
```

---

## Task 10：PublicDreamCard + InsightsBanner + SimilarDreams 元件

**Files:**
- Create: `frontend/src/components/dream/PublicDreamCard.tsx`
- Create: `frontend/src/components/dream/InsightsBanner.tsx`
- Create: `frontend/src/components/dream/SimilarDreams.tsx`

- [ ] **Step 1：建立 PublicDreamCard.tsx**

```tsx
import type { PublicDream } from '../../types/dream'
import { EMOTION_LABELS, DREAM_TYPE_LABELS } from '../../types/dream'
import { EmotionBadge } from './EmotionBadge'
import { DreamTypeBadge } from './DreamTypeBadge'
import { TagBadge } from './TagBadge'

interface PublicDreamCardProps {
  dream: PublicDream
  onResonate: (id: string) => void
  isResonating?: boolean
  onTagClick?: (tag: string) => void
}

export function PublicDreamCard({ dream, onResonate, isResonating, onTagClick }: PublicDreamCardProps) {
  return (
    <div className="bg-surface border border-border rounded-xl p-5 space-y-3">
      <div className="flex items-center gap-2 flex-wrap">
        <DreamTypeBadge type={dream.dreamType} />
        <EmotionBadge emotion={dream.emotion} />
        {dream.tags.map((tag) => (
          <TagBadge key={tag} tag={tag} onClick={onTagClick ? () => onTagClick(tag) : undefined} />
        ))}
      </div>

      <h3 className="text-white font-semibold text-lg">{dream.title}</h3>
      <p className="text-gray-300 text-sm line-clamp-3">{dream.content}</p>

      <div className="flex items-center justify-between pt-1">
        <span className="text-gray-500 text-xs">{dream.dreamDate}</span>
        <button
          onClick={() => onResonate(dream.id)}
          disabled={isResonating}
          className="flex items-center gap-1.5 text-purple-400 hover:text-purple-300 text-sm transition-colors disabled:opacity-50"
        >
          💜 共鳴 {dream.resonanceCount}
        </button>
      </div>
    </div>
  )
}
```

- [ ] **Step 2：建立 InsightsBanner.tsx**

```tsx
import type { CommunityInsights } from '../../types/dream'
import { EMOTION_LABELS, DREAM_TYPE_LABELS } from '../../types/dream'

interface InsightsBannerProps {
  insights: CommunityInsights
}

export function InsightsBanner({ insights }: InsightsBannerProps) {
  const topEmotion = Object.entries(insights.emotionDistribution)
    .sort(([, a], [, b]) => b - a)[0]

  return (
    <div className="bg-surface border border-border rounded-xl p-5 space-y-3">
      <h2 className="text-accent font-semibold text-sm uppercase tracking-wider">本週夢境脈動</h2>

      <div className="flex flex-wrap gap-2">
        {insights.topTags.slice(0, 8).map((tag) => (
          <span key={tag} className="bg-purple-950 text-purple-300 px-2.5 py-1 rounded-full text-xs">
            #{tag}
          </span>
        ))}
      </div>

      <div className="flex gap-6 text-sm text-gray-400">
        <span>
          共 <strong className="text-white">{insights.totalPublicDreams}</strong> 則公開夢境
        </span>
        {topEmotion && (
          <span>
            最多人感受到{' '}
            <strong className="text-white">
              {EMOTION_LABELS[topEmotion[0] as keyof typeof EMOTION_LABELS] ?? topEmotion[0]}
            </strong>
            {' '}（{Math.round(topEmotion[1] * 100)}%）
          </span>
        )}
      </div>
    </div>
  )
}
```

- [ ] **Step 3：建立 SimilarDreams.tsx**

```tsx
import type { PublicDream } from '../../types/dream'
import { DreamTypeBadge } from './DreamTypeBadge'
import { TagBadge } from './TagBadge'

interface SimilarDreamsProps {
  dreams: PublicDream[]
}

export function SimilarDreams({ dreams }: SimilarDreamsProps) {
  if (dreams.length === 0) return null

  return (
    <div className="space-y-3">
      <h3 className="text-gray-400 text-sm font-medium">也有人做過類似的夢</h3>
      {dreams.map((dream) => (
        <div key={dream.id} className="bg-surface border border-border rounded-lg p-4 space-y-2">
          <div className="flex items-center gap-2 flex-wrap">
            <DreamTypeBadge type={dream.dreamType} />
            {dream.tags.map((tag) => (
              <TagBadge key={tag} tag={tag} />
            ))}
          </div>
          <p className="text-white text-sm font-medium">{dream.title}</p>
          <p className="text-gray-400 text-xs line-clamp-2">{dream.content}</p>
          <p className="text-purple-500 text-xs">💜 {dream.resonanceCount} 人共鳴</p>
        </div>
      ))}
    </div>
  )
}
```

- [ ] **Step 4：驗證 build 通過**

```bash
npm run build
```

- [ ] **Step 5：Commit**

```bash
git add frontend/src/components/dream/PublicDreamCard.tsx \
        frontend/src/components/dream/InsightsBanner.tsx \
        frontend/src/components/dream/SimilarDreams.tsx
git commit -m "feat: 新增 PublicDreamCard、InsightsBanner、SimilarDreams 元件"
```

---

## Task 11：更新 DreamDetailPage

**Files:**
- Modify: `frontend/src/pages/DreamDetailPage.tsx`

> **先讀取現有 DreamDetailPage.tsx 再修改**，確保了解目前結構。

- [ ] **Step 1：讀取現有 DreamDetailPage.tsx**

確認頁面目前結構：AI 分析區塊在哪裡、如何呼叫 `useAnalyzeDream`。

- [ ] **Step 2：在 DreamDetailPage 新增 Tags 區塊**

在 AI 分析區塊之前，加入 Tags 顯示與產生功能。使用 `useShareDream`（分享時自動產生 Tags），結合 `TagList` 元件：

```tsx
// import 新增
import { TagList } from '../components/dream/TagList'
import { SimilarDreams } from '../components/dream/SimilarDreams'
import { useShareDream } from '../hooks/useShareDream'
import { useSimilarDreams } from '../hooks/useSimilarDreams'

// 在元件內新增
const shareMutation = useShareDream(id!)
const { data: similar = [] } = useSimilarDreams(id!, dream?.isPublic ?? false)

// Tags 區塊（放在 Analysis 區塊上方）：
// 注意：MVP 設計中，「產生 AI 標籤」按鈕（私人且無 Tags 狀態）會同時觸發分享，
// 因為 Tags 是在公開時自動產生的。按下後夢境會變為公開且產生 Tags。
<div className="space-y-2">
  <h3 className="text-gray-400 text-sm font-medium">主題標籤</h3>
  <TagList
    tags={dream.tags}
    onGenerate={dream.isPublic ? undefined : () => shareMutation.mutate()}
    isGenerating={shareMutation.isPending}
  />
</div>
```

- [ ] **Step 3：新增「分享」toggle**

在 Tags 區塊下方新增分享切換按鈕：

```tsx
<button
  onClick={() => shareMutation.mutate()}
  disabled={shareMutation.isPending}
  className={`flex items-center gap-2 text-sm px-4 py-2 rounded-lg border transition-colors ${
    dream.isPublic
      ? 'border-purple-500 text-purple-400 hover:bg-purple-950'
      : 'border-gray-600 text-gray-400 hover:border-purple-500 hover:text-purple-400'
  }`}
>
  {dream.isPublic ? '🌐 已公開分享' : '🔒 私人（點擊分享）'}
</button>
```

- [ ] **Step 4：新增 SimilarDreams 區塊**

在 Analysis 區塊之後（頁面底部）新增：

```tsx
{dream.isPublic && <SimilarDreams dreams={similar} />}
```

- [ ] **Step 5：驗證 build 通過**

```bash
npm run build
```

- [ ] **Step 6：Commit**

```bash
git add frontend/src/pages/DreamDetailPage.tsx
git commit -m "feat: DreamDetailPage 新增 Tags 顯示、分享 toggle、相似夢境推薦"
```

---

## Task 12：ExplorePage

**Files:**
- Create: `frontend/src/pages/ExplorePage.tsx`

- [ ] **Step 1：建立 ExplorePage.tsx**

```tsx
import { useState } from 'react'
import { InsightsBanner } from '../components/dream/InsightsBanner'
import { PublicDreamCard } from '../components/dream/PublicDreamCard'
import { TagBadge } from '../components/dream/TagBadge'
import { Spinner } from '../components/ui/Spinner'
import { usePublicDreams } from '../hooks/usePublicDreams'
import { useResonate } from '../hooks/useResonate'
import { useCommunityInsights } from '../hooks/useCommunityInsights'

export function ExplorePage() {
  const [activeTag, setActiveTag] = useState<string | undefined>()

  const { data: insights } = useCommunityInsights()
  const { data: dreams = [], isLoading } = usePublicDreams(activeTag)
  const resonateMutation = useResonate(activeTag)

  const handleTagClick = (tag: string) => {
    setActiveTag((prev) => (prev === tag ? undefined : tag))
  }

  return (
    <div className="max-w-2xl mx-auto space-y-6 px-4 py-8">
      <h1 className="text-2xl font-bold text-white">探索夢境</h1>

      {insights && <InsightsBanner insights={insights} />}

      {/* Tag 篩選 */}
      {insights && insights.topTags.length > 0 && (
        <div className="flex flex-wrap gap-2">
          {activeTag && (
            <button
              onClick={() => setActiveTag(undefined)}
              className="text-xs text-gray-500 hover:text-gray-300 px-2"
            >
              × 清除篩選
            </button>
          )}
          {insights.topTags.map((tag) => (
            <TagBadge
              key={tag}
              tag={tag}
              onClick={() => handleTagClick(tag)}
              active={activeTag === tag}
            />
          ))}
        </div>
      )}

      {/* Feed */}
      {isLoading ? (
        <div className="flex justify-center py-12">
          <Spinner />
        </div>
      ) : dreams.length === 0 ? (
        <p className="text-gray-500 text-center py-12">還沒有公開的夢境</p>
      ) : (
        <div className="space-y-4">
          {dreams.map((dream) => (
            <PublicDreamCard
              key={dream.id}
              dream={dream}
              onResonate={(id) => resonateMutation.mutate(id)}
              isResonating={resonateMutation.isPending}
              onTagClick={handleTagClick}
            />
          ))}
        </div>
      )}
    </div>
  )
}
```

- [ ] **Step 2：驗證 build 通過**

```bash
npm run build
```

- [ ] **Step 3：Commit**

```bash
git add frontend/src/pages/ExplorePage.tsx
git commit -m "feat: 新增 ExplorePage（公開 Feed + Tag 篩選 + 社群洞察橫幅）"
```

---

## Task 13：Navbar + App 路由

**Files:**
- Modify: `frontend/src/components/layout/Navbar.tsx`
- Modify: `frontend/src/App.tsx`

> **先讀取 Navbar.tsx 和 App.tsx**，確認現有結構後再修改。

- [ ] **Step 1：讀取 Navbar.tsx 和 App.tsx 現有內容**

確認目前 Navbar 如何設定連結，App.tsx 路由結構為何。

- [ ] **Step 2：在 Navbar 新增「探索」連結**

在現有 Logo 或導覽連結旁，新增：

```tsx
<NavLink
  to="/explore"
  className={({ isActive }) =>
    isActive ? 'text-white font-medium' : 'text-gray-400 hover:text-white transition-colors'
  }
>
  探索
</NavLink>
```

- [ ] **Step 3：在 App.tsx 新增 /explore 路由**

找到現有 `createBrowserRouter` 的 children，新增：

```tsx
import { ExplorePage } from './pages/ExplorePage'

// 在 children 陣列中新增：
{ path: 'explore', element: <ExplorePage /> }
```

- [ ] **Step 4：端對端手動驗證**

啟動前後端，確認完整流程：

```bash
# Terminal 1
cd backend/DreamJournal.API && dotnet run

# Terminal 2
cd frontend && npm run dev
```

驗證清單：
- [ ] 進入某則夢境詳情頁，點「分享」→ toggle 變成「已公開分享」，Tags 自動產生
- [ ] 進入探索頁 `/explore`，看到已分享的夢境卡片
- [ ] 點 Tag 篩選，Feed 更新
- [ ] 點「共鳴」按鈕，數字立即 +1（樂觀更新）
- [ ] 在有 Tags 的已分享夢境詳情頁底部，看到「相似夢境」（需先分享至少 2 則有相同 Tags 的夢境，否則結果為空）
- [ ] 社群洞察橫幅顯示熱門 Tags 與情緒分布

- [ ] **Step 5：最終 build 確認**

```bash
cd frontend && npm run build && npm run lint
cd backend/DreamJournal.API && dotnet build
```

- [ ] **Step 6：Final Commit**

```bash
git add frontend/src/components/layout/Navbar.tsx \
        frontend/src/App.tsx
git commit -m "feat: 新增探索頁路由與 Navbar 導覽連結，完成社群功能實作"
```

---

## 實作完成後

所有 Task 完成後，執行 `superpowers:finishing-a-development-branch` skill 決定如何整合（PR 或直接 merge）。
