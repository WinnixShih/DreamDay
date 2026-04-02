# 功能規格：用戶認證系統（JWT）

> **Backlog ID：** BL-003
> **撰寫日期：** 2026-03-27
> **PM：** PM Agent

---

## 背景與動機

DreamLog 目前是**單用戶、無認證**的應用程式。所有 API 端點完全公開，任何人都可以讀取、修改、刪除所有夢境記錄。這意味著：

1. **無法上線**：真實用戶無法安全使用 — 資料沒有隔離，A 用戶可以看到 B 用戶的私密夢境
2. **社群功能缺失一環**：探索頁（Explore）已完成，但「分享給誰看」的概念需要用戶身份才能實現
3. **個人化 AI（BL-008）的前提**：AI 學習夢境歷史需要知道「這是誰的夢境」

JWT 認證是 DreamLog 從 demo 走向真實產品的關鍵里程碑。

---

## 用戶故事

- 作為**新訪客**，我希望能用 Email + 密碼註冊帳號，以便擁有自己的夢境記錄空間
- 作為**已註冊用戶**，我希望能用 Email + 密碼登入，以便存取我的夢境記錄
- 作為**已登入用戶**，我希望我的夢境記錄是私密的（預設），以便保護個人隱私
- 作為**已登入用戶**，我希望只能看到和編輯自己的夢境，以便資料不被他人修改
- 作為**已登入用戶**，我希望登出後無法再存取受保護的資源，以便帳號安全
- 作為**訪客**，我希望能瀏覽探索頁（公開分享的夢境），以便在不登入的情況下了解平台

---

## 驗收條件

### 後端 API
- [ ] 新增 `POST /api/auth/register`：接受 email + password，建立用戶帳號，回傳 JWT token
- [ ] 新增 `POST /api/auth/login`：驗證 email + password，回傳 JWT token + refresh token
- [ ] 新增 `POST /api/auth/refresh`：用 refresh token 換取新的 JWT token
- [ ] 新增 `POST /api/auth/logout`：使 refresh token 失效
- [ ] 所有 `/api/dreams` 端點需要有效 JWT token（Authorization: Bearer）
- [ ] `GET /api/dreams` 只回傳**當前用戶**的夢境
- [ ] 夢境 CRUD 操作有用戶所有權驗證（不能修改他人夢境，回傳 403）
- [ ] 探索頁端點（公開 Feed）不需要認證，仍可匿名存取
- [ ] 密碼儲存使用 bcrypt/Argon2 雜湊，**不儲存明文密碼**
- [ ] JWT token 有效期限：15 分鐘；Refresh token 有效期限：7 天

### 資料庫
- [ ] 新增 `Users` 資料表：Id（NanoID）、Email（unique）、PasswordHash、CreatedAt、UpdatedAt
- [ ] `Dreams` 資料表新增 `UserId` 外鍵（nullable 用於 migration 過渡期）
- [ ] EF Core migration 成功套用

### 前端
- [ ] 新增 `/login` 頁面：Email + 密碼表單，登入後跳轉首頁
- [ ] 新增 `/register` 頁面：Email + 密碼 + 確認密碼表單，註冊後自動登入並跳轉首頁
- [ ] JWT token 儲存在記憶體（React state/context）或 httpOnly cookie
- [ ] Axios instance 自動附加 Authorization header
- [ ] Token 過期時自動使用 refresh token 換取新 token（silent refresh）
- [ ] 未登入用戶嘗試訪問 `/`、`/dreams/*` 時，自動跳轉 `/login`
- [ ] Navbar 顯示目前登入用戶的 Email 及登出按鈕
- [ ] 登出後清除 token，跳轉 `/login`

### 安全性
- [ ] Refresh token 只存在 httpOnly cookie（防止 XSS 竊取）
- [ ] API 的 CORS 設定限縮（不允許任意來源）
- [ ] 密碼長度至少 8 字元，前後端均做驗證
- [ ] 登入失敗不洩漏「用戶不存在」或「密碼錯誤」的區別（統一回傳「帳號或密碼錯誤」）

---

## 範圍界定

### 包含（In Scope）
- 用戶帳號系統（Email + 密碼）
- JWT Access Token + Refresh Token 機制
- 所有夢境 API 的認證保護
- 用戶所有權隔離（用戶只能操作自己的夢境）
- 前端登入/註冊頁面及 Auth context
- Protected routes（未登入重新導向）
- Navbar 顯示登入狀態

### 不包含（Out of Scope）
- 第三方 OAuth（Google/GitHub 登入）— 未來功能
- Email 驗證（確認信）— 未來功能
- 密碼重設（忘記密碼）— 未來功能
- 管理員角色 / RBAC — 未來功能
- 2FA（雙因素認證）— 未來功能
- 帳號刪除功能 — 未來功能
- 多設備同時登入的管理介面

---

## 設計參考

### 資料庫結構變更

```sql
-- 新增 Users 資料表
CREATE TABLE "Users" (
    "Id"           VARCHAR(21) PRIMARY KEY,  -- NanoID
    "Email"        VARCHAR(320) UNIQUE NOT NULL,
    "PasswordHash" VARCHAR(100) NOT NULL,    -- bcrypt hash
    "CreatedAt"    TIMESTAMPTZ NOT NULL,
    "UpdatedAt"    TIMESTAMPTZ NOT NULL
);

-- Dreams 加入 UserId
ALTER TABLE "Dreams" ADD COLUMN "UserId" VARCHAR(21) REFERENCES "Users"("Id");
```

### API 設計

```
POST /api/auth/register
Body: { email: string, password: string }
Response 201: { token: string, user: { id, email } }

POST /api/auth/login
Body: { email: string, password: string }
Response 200: { token: string, user: { id, email } }
Set-Cookie: refreshToken=xxx; HttpOnly; SameSite=Strict

POST /api/auth/refresh
Cookie: refreshToken=xxx
Response 200: { token: string }

POST /api/auth/logout
Cookie: refreshToken=xxx
Response 204: (清除 cookie)
```

### 前端路由結構

```
/                   → PrivateRoute → DreamListPage
/dreams/new         → PrivateRoute → CreateDreamPage
/dreams/:id         → PublicRoute（公開夢境可訪問）
/dreams/:id/edit    → PrivateRoute + OwnerRoute → EditDreamPage
/explore            → PublicRoute → ExplorePage（無需登入）
/login              → PublicRoute → LoginPage
/register           → PublicRoute → RegisterPage
```

### Auth Context 設計

```typescript
interface AuthContext {
  user: { id: string; email: string } | null
  token: string | null
  login: (email: string, password: string) => Promise<void>
  register: (email: string, password: string) => Promise<void>
  logout: () => void
  isAuthenticated: boolean
}
```

---

## 優先級與複雜度

- **優先級：** P0（必做，上線前提）
- **預估複雜度：** Large（> 3 天）
  - 後端：User model + Migration + Auth service + JWT 邏輯 + 保護現有 API（約 2 天）
  - 前端：Auth context + 登入/註冊頁 + Protected routes + Token 管理（約 1.5 天）
  - 測試覆蓋 + 安全審查（約 1 天）
  - 總計約 4-5 天

---

## 依賴關係

- **強依賴：**
  - BL-002（測試基礎設施）：認證是安全敏感功能，必須有測試覆蓋才能安全交付
- **建議先完成：**
  - BL-001（CI Pipeline）：確保認證相關的每個 PR 都有自動驗證
- **後續解鎖：**
  - BL-006（夢境模式分析）：需要知道「用戶」才能分析個人夢境歷史
  - BL-008（個人化 AI）：強依賴認證系統
  - BL-009（夢境匯出）：需要知道「匯出哪個用戶的資料」

---

## 備註

- JWT Secret 必須從環境變數讀取，不能 hardcode，加入 `appsettings.Development.json.example`
- 現有夢境資料的遷移策略：`UserId` 初期設為 nullable，migration 後可用腳本指定一個 admin 用戶
- 社群探索頁（`/explore`）設計上應維持**無需登入可訪問**，維持社群發現性
- 考慮在 swagger 中加入 JWT Bearer 認證支援，方便 API 測試
