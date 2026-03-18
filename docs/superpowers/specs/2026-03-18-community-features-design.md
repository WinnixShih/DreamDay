# DreamLog — 社群功能設計文件

**日期：** 2026-03-18
**方向：** AI × 社群融合（方向 B）
**背景：** 在現有夢境 CRUD + AI 分析的基礎上，新增匿名社群功能，以 AI 自動標籤驅動社群體驗。

---

## 目標

- 讓使用者可以匿名分享夢境，探索他人的夢境
- 用 AI 自動產生主題標籤，驅動分類與推薦
- 創造「原來不只我這樣夢」的共鳴感
- 提升作品集技術深度（AI + 社群整合）

---

## 功能模組

### 模組 1：AI 自動標籤（Auto-Tagging）

AI 分析夢境內容後，自動萃取 3–5 個繁體中文主題關鍵字（單詞形式，如：飛行、追逐、家人）。

- 使用獨立 prompt，與現有 AI 分析（`AnalyzeAsync`）分開
- 使用者可單獨觸發產生 Tags，不需完整分析
- Tags 儲存於 DB，作為社群分類的基礎

**Prompt：**
```
請從以下夢境內容萃取 3–5 個核心主題關鍵字，用繁體中文，單詞形式（如：飛行、追逐、家人），以逗號分隔回傳，不要其他文字。
夢境標題：{title}
夢境內容：{content}
```

---

### 模組 2：匿名分享 + 探索 Feed

每則夢境可由使用者選擇「公開分享」，進入匿名公開 Feed。

- 公開內容不顯示任何使用者資訊
- 探索頁依 AI Tag 分類篩選
- 其他使用者可按「共鳴」（ResonanceCount +1）

---

### 模組 3：相似夢境推薦

在已分享夢境的詳情頁底部，顯示 3 則 Tag 相似的公開夢境。

- 相似度計算：Tag 交集數量最多的夢境優先
- 僅從已公開的夢境中選取

---

### 模組 4：社群集體洞察

探索頁頂部的統計橫幅，呈現：

- 本週熱門 Tags Top 10
- 情緒分布（%）
- 夢境類型分布（%）
- 總公開夢境數

---

## 資料庫變更

`Dreams` 表新增 3 個欄位（EF Core Migration）：

| 欄位 | 型別 | 預設值 | 說明 |
|------|------|--------|------|
| `Tags` | `TEXT[]` | `'{}'` | AI 產生的主題標籤 |
| `IsPublic` | `BOOLEAN` | `false` | 是否匿名公開 |
| `ResonanceCount` | `INT` | `0` | 累計共鳴數 |

**EF Core 設定（`DreamDbContext.OnModelCreating`）：**
```csharp
entity.Property(d => d.Tags)
    .HasColumnType("text[]")
    .HasDefaultValueSql("'{}'");
```

---

## 後端 API

### 新增 Endpoints

| Method | Path | 說明 |
|--------|------|------|
| `GET` | `/api/dreams/public?tag=飛行` | 公開 Feed，tag 為可選篩選，回傳最多 50 筆（flat array，無分頁 envelope），依 `CreatedAt` 降序排列 |
| `POST` | `/api/dreams/{id}/share` | 切換公開/私人（詳見下方狀態表） |
| `POST` | `/api/dreams/{id}/resonate` | 對公開夢境按共鳴，ResonanceCount +1；若目標夢境 `IsPublic = false` 回傳 `404` |
| `GET` | `/api/dreams/{id}/similar` | 依 Tag 相似度找 3 則相似公開夢境 |
| `GET` | `/api/community/insights` | 社群統計資料（`CommunityController`） |

**`/api/dreams/{id}/share` 狀態行為：**

| 目前狀態 | 操作 | 新狀態 | Tag 產生 |
|---------|------|--------|---------|
| 私人，無 Tags | 公開 | Public | 自動產生 |
| 私人，已有 Tags | 公開 | Public | 略過（已存在） |
| 公開 | 取消公開 | Private | Tags 保留，不清除 |

### 新增 DTOs

**`DreamResponse`（現有，新增欄位）：**
- `Tags: string[]`
- `IsPublic: bool`
- `ResonanceCount: int`

**新增 `PublicDreamResponse`：**
- `Id`, `Title`, `Content`, `DreamDate`, `Emotion`, `DreamType`, `Tags`, `ResonanceCount`
- 不含 `IsPublic`（在公開 Feed 中永遠為 true）、不含任何使用者識別資訊

**新增 `CommunityInsightsResponse`：**
- `TopTags: string[]`（Top 10，基於過去 7 天 `CreatedAt`）
- `EmotionDistribution: Dictionary<string, double>`
- `DreamTypeDistribution: Dictionary<string, double>`
- `TotalPublicDreams: int`

> **「本週」定義**：以 UTC `CreatedAt` 往前滾動 7 天，不使用日曆週或 `DreamDate`。

### 新增 Services & Controllers

- `IAnthropicService.GenerateTagsAsync(title, content)` → `string[]`
  - AI 回傳解析：以 `，` 或 `,` 分割，trim 空白，取前 5 個，忽略空字串
  - 若解析後為空陣列（AI 回傳異常），仍正常儲存空陣列並繼續分享流程，不拋出錯誤
- `IDreamService.ShareDreamAsync(id)` → `DreamResponse`
- `IDreamService.ResonateDreamAsync(id)` → `PublicDreamResponse`
- `IDreamService.GetSimilarDreamsAsync(id)` → `PublicDreamResponse[]`
- `IDreamService.GetPublicDreamsAsync(tag?)` → `PublicDreamResponse[]`
- `ICommunityService.GetInsightsAsync()` → `CommunityInsightsResponse`

**新增 `CommunityController`**，負責 `/api/community/insights`。

**`Program.cs` 新增 DI 註冊：**
```csharp
builder.Services.AddScoped<ICommunityService, CommunityService>();
```

---

## 前端

### 新增頁面

| 路由 | 頁面 | 說明 |
|------|------|------|
| `/explore` | `ExplorePage` | 社群洞察橫幅 + Tag 篩選 + 公開 Feed |

### 修改頁面

- **`DreamDetailPage`**：新增 Tags 區塊、分享 toggle、相似夢境推薦區塊
- **`Navbar`**：新增「探索」連結

### 新增元件

| 元件 | 說明 |
|------|------|
| `TagBadge` | 單個 Tag 的紫色膠囊顯示元件 |
| `TagList` | Tags 群組 + 「產生 Tags」按鈕 |
| `PublicDreamCard` | 公開 Feed 的夢境卡片（含共鳴按鈕） |
| `InsightsBanner` | 探索頁頂部的本週統計橫幅 |
| `SimilarDreams` | 相似夢境推薦區塊（3 則卡片） |

### Query Keys（`src/hooks/queryKeys.ts`）

擴充現有 `dreamKeys`，新增：
```ts
public: (tag?: string) => ['dreams', 'public', tag ?? ''] as const,
similar: (id: string) => ['dreams', 'similar', id] as const,
insights: () => ['community', 'insights'] as const,
```

### `useShareDream` 快取失效策略

成功後 invalidate：
- `dreamKeys.detail(id)` — 更新個人詳情頁的 `isPublic` / `tags`
- `dreamKeys.public()` — 公開 Feed 須重新載入（新增或移除一筆）

### `useResonate` 樂觀更新目標

樂觀更新 `dreamKeys.public(tag)` 快取中對應 id 的 `resonanceCount +1`；`onError` 以 `context.previousData` 回滾。

### 新增 / 修改 TypeScript Types（`src/types/dream.ts`）

**修改現有 `Dream` interface，新增：**
```ts
tags: string[]
isPublic: boolean
resonanceCount: number
```
> `dreamFormSchema`（Zod）**不需要**新增這些欄位，它們不是使用者填寫的表單欄位。

**新增 `PublicDream` interface：**
```ts
interface PublicDream {
  id: string
  title: string
  content: string
  dreamDate: string
  emotion: DreamEmotion
  dreamType: DreamType
  tags: string[]
  resonanceCount: number
}
```

### 新增 API 函式（`src/api/dreams.ts` + `src/api/community.ts`）

`src/api/dreams.ts` 新增：
```ts
getPublicDreams(tag?: string): Promise<PublicDream[]>
shareDream(id: string): Promise<Dream>
resonateDream(id: string): Promise<PublicDream>
getSimilarDreams(id: string): Promise<PublicDream[]>
```

新增 `src/api/community.ts`：
```ts
getCommunityInsights(): Promise<CommunityInsights>
```

### 新增 Hooks

| Hook | 說明 |
|------|------|
| `usePublicDreams(tag?)` | 公開 Feed，支援 tag 篩選 |
| `useShareDream(id)` | 切換公開/私人 + 產生 Tags |
| `useResonate(id)` | 按共鳴（樂觀更新：ResonanceCount +1；onError 回滾至前一個快照） |
| `useSimilarDreams(id)` | 相似夢境推薦 |
| `useCommunityInsights()` | 社群統計資料 |

---

## 設計決策

| 決策 | 說明 |
|------|------|
| Tags 獨立觸發 | 不綁在 AI 分析上，節省 token，使用者可自由控制 |
| 分享時自動產生 Tags | 若尚未有 Tags，切換公開時自動觸發，確保 Feed 有分類資料 |
| ResonanceCount 直接計數 | 無需獨立 Resonances 表，簡單夠用，不需防重複按（MVP 階段） |
| 相似度用 Tag 交集 | 不用向量 embedding，實作簡單，效果對 MVP 夠用 |
| 匿名完全不記錄來源 | 公開夢境 response 不含任何用戶識別欄位 |

---

## 實作順序建議

1. DB Migration（新增 3 欄位）
2. AI `GenerateTagsAsync` + Tags 相關 API
3. 分享 / 公開 Feed API
4. 共鳴 + 相似夢境 API
5. 社群洞察 API
6. 前端元件（TagBadge、TagList、PublicDreamCard、InsightsBanner、SimilarDreams）
7. DreamDetailPage 修改（Tags + 分享 + 相似夢境）
8. ExplorePage
9. Navbar 更新
