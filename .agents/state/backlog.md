# 產品 Backlog

> 由 PM Agent 維護。最後更新：2026-04-02（人工盤點 code，修正完成狀態）
>
> **狀態說明：**
> - `backlog`：已加入，尚未有規格
> - `spec-ready`：PM 已撰寫規格，等待 CEO/PM approve
> - `approved`：批准開發，等待 Architect 做技術設計
> - `in-sprint`：已進入 sprint-board
> - `done`：已完成並 merge

---

## P0 — 必做（影響穩定性/安全性）

| ID | 功能 | 狀態 | 規格文件 | 備註 |
|----|------|------|---------|------|
| BL-001 | GitHub Actions CI Pipeline | `done` | [2026-03-27-ci-pipeline.md](../specs/2026-03-27-ci-pipeline.md) | `.github/workflows/ci.yml` 已存在 |
| BL-002 | 前後端測試基礎設施（xUnit + Vitest） | `done` | [2026-03-27-testing-infrastructure.md](../specs/2026-03-27-testing-infrastructure.md) | 前端 6 個測試檔、後端 5 個測試檔均已存在 |
| BL-003 | 用戶認證系統（JWT + 多用戶） | `done` | [2026-03-27-jwt-authentication.md](../specs/2026-03-27-jwt-authentication.md) | 已完成（AuthController, AuthService, LoginPage, useAuth 均已實作） |

---

## P1 — 重要（明顯提升用戶體驗）

| ID | 功能 | 狀態 | 規格文件 | 備註 |
|----|------|------|---------|------|
| BL-004 | 情緒趨勢圖（30 天折線圖） | `spec-ready` | [2026-03-30-emotion-trend-chart.md](../specs/2026-03-30-emotion-trend-chart.md) | Direction C 核心；需 Chart 套件 |
| BL-005 | 夢境日曆視圖 | `backlog` | — | 高需求 UX 功能；按日期瀏覽 |
| BL-006 | 夢境模式分析（AI 偵測重複主題） | `backlog` | — | 差異化 AI 功能 |
| BL-012 | 我的夢境導航入口 + 篩選功能 | `backlog` | — | Navbar 加「我的夢境」連結；DreamListPage 加時間範圍與夢境類型 inline filter chips；前端 client-side 過濾 |

---

## P2 — 增強（有價值但非緊急）

| ID | 功能 | 狀態 | 規格文件 | 備註 |
|----|------|------|---------|------|
| BL-007 | 評論/回覆系統 | `backlog` | — | 社群互動深化 |
| BL-013 | 共鳴一人一次限制 | `backlog` | — | 目前可重複點擊無限共鳴；需後端防重複（user+dream 唯一限制）+ 前端按鈕顯示已共鳴狀態 |
| BL-008 | 個人化 AI（學習夢境歷史） | `backlog` | — | 需要用戶認證先完成 |
| BL-009 | 夢境匯出（PDF / JSON） | `backlog` | — | 用戶資料擁有權 |

---

## P3 — Nice-to-have（不緊急）

| ID | 功能 | 狀態 | 規格文件 | 備註 |
|----|------|------|---------|------|
| BL-010 | 深色/淺色主題切換 | `backlog` | — | 目前固定 dark theme |
| BL-011 | PWA 支援 | `backlog` | — | 行動端安裝體驗 |

---

## 已完成功能（供參考）

| 功能 | 完成日期 | 說明 |
|------|---------|------|
| 用戶認證系統（JWT + 多用戶） | 2026-04 | AuthController, AuthService, LoginPage, RegisterPage, useAuth, PrivateRoute |
| GitHub Actions CI Pipeline | 2026-04 | .github/workflows/ci.yml |
| 前後端測試基礎設施 | 2026-04 | xUnit 後端 5 檔、Vitest 前端 6 檔 |
| 夢境 CRUD | 2026-03 | 完整增刪改查 |
| AI 心理分析 | 2026-03 | Claude API 一鍵分析 |
| AI 自動標籤 | 2026-03 | 分享時自動產生 3-5 個 tag |
| 匿名分享 | 2026-03 | 可切換公開/私密 |
| 探索 Feed | 2026-03 | 公開夢境列表 + tag 篩選 |
| 共鳴功能 | 2026-03 | 類似 Like 的互動 |
| 相似夢境推薦 | 2026-03 | 基於 tag 交集 |
| 社群洞察橫幅 | 2026-03 | 熱門 tag、情緒分布、統計數據 |

---

## PM 筆記

下次 PM 執行時，請優先：
1. 追蹤 BL-003 認證系統進度（所有個人化功能的前提）
2. 為 BL-012 撰寫完整規格（CEO 已確認需求方向）
3. 為 BL-005（夢境日曆視圖）撰寫規格
4. 考慮 BL-006（AI 模式分析）的規格
