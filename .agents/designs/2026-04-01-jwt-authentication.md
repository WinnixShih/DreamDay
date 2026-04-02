# 技術設計：用戶認證系統（JWT）

**規格文件：** `.agents/specs/2026-03-27-jwt-authentication.md`
**設計日期：** 2026-04-01
**預估開發時間：** 4-5 天

---

## 架構概覽

```
[前端 React]
    ↓ POST /api/auth/register | /login
[AuthController]
    ↓ 驗證 email/password
[IAuthService / AuthService]
    ↓ bcrypt 雜湊 / JWT 簽發
[Users DbSet]      [RefreshTokens DbSet]
    ↓
[PostgreSQL]

登入成功後：
- Access Token (15min) → 回傳 JSON body
- Refresh Token (7天)  → Set-Cookie httpOnly

後續 API 呼叫：
[前端 Axios]
    → Authorization: Bearer {accessToken}
[DreamsController] → [Authorize] → ClaimsPrincipal
    → DreamService (UserId 過濾)
```

---

## 資料庫變更

### 新增表格：Users

```sql
CREATE TABLE "Users" (
    "Id"           UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "ShortId"      VARCHAR(21) NOT NULL UNIQUE,  -- NanoID (對外 ID)
    "Email"        VARCHAR(320) UNIQUE NOT NULL,
    "PasswordHash" VARCHAR(100) NOT NULL,          -- BCrypt hash
    "CreatedAt"    TIMESTAMPTZ NOT NULL DEFAULT now(),
    "UpdatedAt"    TIMESTAMPTZ NOT NULL DEFAULT now()
);
```

### 新增表格：RefreshTokens

```sql
CREATE TABLE "RefreshTokens" (
    "Id"        UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "UserId"    UUID NOT NULL REFERENCES "Users"("Id") ON DELETE CASCADE,
    "Token"     VARCHAR(256) NOT NULL UNIQUE,  -- 隨機 token hash
    "ExpiresAt" TIMESTAMPTZ NOT NULL,
    "RevokedAt" TIMESTAMPTZ,                   -- NULL = 有效
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT now()
);
```

### 修改表格：Dreams（新增欄位）

```sql
ALTER TABLE "Dreams"
    ADD COLUMN "UserId" UUID REFERENCES "Users"("Id") ON DELETE SET NULL;
-- nullable 用於過渡期，現有資料 UserId = NULL
```

### Migration 名稱

`AddUserAuthentication` — 執行：
```bash
cd backend/DreamJournal.API
dotnet ef migrations add AddUserAuthentication
dotnet ef database update
```

---

## 後端 API 變更

### 新增 Endpoints（AuthController）

| Method | Path | Request Body | Response | 說明 |
|--------|------|-------------|----------|------|
| POST | `/api/auth/register` | `{ email, password }` | 201 `{ token, user }` | 建立帳號 + 簽發 JWT |
| POST | `/api/auth/login` | `{ email, password }` | 200 `{ token, user }` + Set-Cookie | 登入 |
| POST | `/api/auth/refresh` | Cookie: refreshToken | 200 `{ token }` | 換新 access token |
| POST | `/api/auth/logout` | Cookie: refreshToken | 204 | 撤銷 refresh token |
| GET  | `/api/auth/me` | (Authorization header) | 200 `{ id, email }` | 取得當前用戶 |

### 修改 Endpoints（DreamsController）

| Endpoint | 變更 | 說明 |
|----------|------|------|
| `GET /api/dreams` | 加 `[Authorize]`，過濾 UserId | 只回傳當前用戶的夢境 |
| `GET /api/dreams/{id}` | 加 `[Authorize]`，檢查所有權 | 非所有者回傳 403 |
| `POST /api/dreams` | 加 `[Authorize]`，設定 UserId | 建立時綁定用戶 |
| `PUT /api/dreams/{id}` | 加 `[Authorize]`，檢查所有權 | 403 if not owner |
| `DELETE /api/dreams/{id}` | 加 `[Authorize]`，檢查所有權 | 403 if not owner |
| `POST /api/dreams/{id}/analyze` | 加 `[Authorize]`，檢查所有權 | 403 if not owner |
| `GET /api/dreams/public` | 保持 `[AllowAnonymous]` | 無需認證 |
| `POST /api/dreams/{id}/share` | 加 `[Authorize]`，檢查所有權 | 403 if not owner |
| `POST /api/dreams/{id}/resonate` | 保持 `[AllowAnonymous]` | 任何人可共鳴 |
| `GET /api/dreams/{id}/similar` | 保持 `[AllowAnonymous]` | 公開端點 |

### 新增 Services

| 服務 | 方法 | 說明 |
|------|------|------|
| `IAuthService` | `RegisterAsync(email, password)` | 建立用戶、回傳 AuthResult |
| `IAuthService` | `LoginAsync(email, password)` | 驗證、回傳 AuthResult |
| `IAuthService` | `RefreshAsync(refreshToken)` | 換新 access token |
| `IAuthService` | `LogoutAsync(refreshToken)` | 撤銷 refresh token |
| `IJwtService` | `GenerateAccessToken(userId, email)` | 簽發 JWT（15min） |
| `IJwtService` | `GenerateRefreshToken()` | 產生隨機 refresh token |
| `IJwtService` | `ValidateRefreshToken(token)` | 驗證 refresh token |

### 新增/修改 DTOs

| DTO | 說明 |
|-----|------|
| `RegisterRequest` | `{ Email, Password }` |
| `LoginRequest` | `{ Email, Password }` |
| `AuthResponse` | `{ Token, User: { Id, Email } }` |
| `UserInfo` | `{ Id (ShortId), Email }` |

### 修改 DreamService

- `GetAllAsync(userId)` — 加入 userId 參數，過濾 `UserId == userId`
- `CreateAsync(request, userId)` — 建立時設定 `UserId`
- `GetByIdAsync(id, userId?)` — 驗證所有權（userId 為 null 時僅查公開）
- 其餘 mutating 方法加 userId 參數，做所有權驗證

---

## 前端變更

### 新增頁面

| 路由 | 元件 | 說明 |
|------|------|------|
| `/login` | `LoginPage` | `src/pages/LoginPage.tsx` |
| `/register` | `RegisterPage` | `src/pages/RegisterPage.tsx` |

### 新增元件

| 元件 | 路徑 | 說明 |
|------|------|------|
| `PrivateRoute` | `src/components/auth/PrivateRoute.tsx` | 未登入時重導 `/login` |
| `AuthProvider` | `src/context/AuthContext.tsx` | 提供 auth state + actions |

### 新增 Hooks

| Hook | 說明 |
|------|------|
| `useAuth()` | 消費 AuthContext（user, token, login, register, logout） |
| `useLogin` | TanStack Query mutation，呼叫 POST /api/auth/login |
| `useRegister` | TanStack Query mutation，呼叫 POST /api/auth/register |

### 新增 API 函式

| 函式 | 路徑 | 說明 |
|------|------|------|
| `authApi.login()` | `src/api/auth.ts` | POST /api/auth/login |
| `authApi.register()` | `src/api/auth.ts` | POST /api/auth/register |
| `authApi.refresh()` | `src/api/auth.ts` | POST /api/auth/refresh |
| `authApi.logout()` | `src/api/auth.ts` | POST /api/auth/logout |

### 修改 Axios Client

`src/api/client.ts` 需要：
1. Request interceptor：自動附加 `Authorization: Bearer {token}`
2. Response interceptor：401 時嘗試 silent refresh，失敗則跳轉 `/login`

### 修改 Router（App.tsx / main.tsx）

```
/ → PrivateRoute → DreamListPage
/dreams/new → PrivateRoute → CreateDreamPage
/dreams/:id → DreamDetailPage（public，但 edit 按鈕需登入）
/dreams/:id/edit → PrivateRoute + 所有權檢查 → EditDreamPage
/explore → ExplorePage（public）
/login → LoginPage（已登入則跳首頁）
/register → RegisterPage（已登入則跳首頁）
```

### 修改 Navbar

- 顯示目前登入用戶 email
- 新增登出按鈕

---

## 技術決策

### 1. NuGet 套件選擇

- **JWT：** `Microsoft.AspNetCore.Authentication.JwtBearer` (8.x) — 官方，零額外依賴
- **密碼雜湊：** `BCrypt.Net-Next` (4.x) — 業界標準，work factor 可調整

### 2. Token 儲存策略

- **Access Token：** 存在 React `useState`（記憶體），不存 localStorage/sessionStorage（防 XSS）
- **Refresh Token：** httpOnly cookie（防 JS 存取），SameSite=Strict（防 CSRF）
- **頁面重整問題：** 重整時 access token 消失 → 自動呼叫 `/api/auth/refresh` 取得新 token（若 cookie 存在）

### 3. 用戶 ID 設計

沿用現有模式：
- 內部：UUID（PostgreSQL Primary Key）
- 對外：ShortId（NanoID, 21字元）— API 回傳 ShortId

### 4. Dream 所有權過渡策略

現有夢境 `UserId = NULL`，處理方式：
- **讀取：** `UserId == NULL` 的夢境僅可透過 public 端點訪問
- **不遷移：** 避免破壞現有公開分享功能

### 5. RefreshToken 撤銷

使用 `RevokedAt` 欄位（soft delete）而非直接刪除，方便稽核。定期清理過期 token 的 job 留待後續。

---

## 風險與注意事項

1. **Breaking Change：** `DreamService.GetAllAsync()` 加入 userId 參數會破壞現有測試 — 需要同步更新測試
2. **JWT Secret 管理：** 必須從環境變數注入（`Jwt:Secret`），不得 hardcode，長度至少 32 字元
3. **CORS 調整：** 啟用 credentials（cookie）需要 `AllowCredentials()` + 明確指定 origin（不能用 `*`）
4. **Swagger 更新：** 需加入 JWT Bearer 認證支援（SecurityDefinition）
5. **現有測試更新：** DreamService/Controller 測試需要調整 mock，加入 userId 參數

---

## 任務依賴關係

```
TASK-007 (DB Migration)
    ↓
TASK-008 (後端 Auth API) ──── 可平行 ──── TASK-009 (保護 Dream API)
    ↓                                          ↓
TASK-010 (前端 Auth)  ←─────────────────────────
    ↓
TASK-011 (Auth 測試)
```

**平行開發說明：**
- TASK-007 完成後，TASK-008 和 TASK-009 可同步開始（共享 Migration）
- TASK-010 需要 TASK-008 的 API endpoint 完成
- TASK-011 在 TASK-008 + TASK-010 都完成後進行
