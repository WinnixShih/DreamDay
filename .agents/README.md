# DreamLog 自主多 Agent 開發系統

> **每個 Agent 啟動時必讀此文件。**

## 系統概覽

本系統由多個 AI Agent 組成的自主開發團隊，負責 DreamLog 產品的持續迭代。
Agent 之間透過 **檔案** 通訊，不依賴即時對話。

```
CEO（人類）
  │
  ▼
Orchestrator（排程觸發，每 30 分鐘）
  │
  ├─→ PM Agent ──→ backlog + specs + daily-digest
  ├─→ Architect Agent ──→ 技術設計 + 任務分解
  ├─→ Engineer Agent(s) ──→ 在 worktree 中平行實作
  ├─→ QA Agent ──→ 測試 + 品質報告
  ├─→ UI/UX Agent ──→ 設計審查
  └─→ DevOps Agent ──→ CI/CD + 部署
```

---

## 目錄結構

```
.agents/
├── README.md                    # 本文件（每個 agent 啟動時必讀）
├── prompts/                     # 各角色的詳細 prompt
│   ├── orchestrator.md          # 調度邏輯
│   ├── pm.md                    # PM 角色
│   ├── architect.md             # 架構師角色
│   ├── engineer.md              # 工程師角色
│   ├── qa.md                    # QA 角色
│   ├── uiux.md                  # UI/UX 設計師角色
│   └── devops.md                # DevOps 角色
├── state/                       # 共享狀態（所有 agent 讀寫）
│   ├── sprint-board.md          # Sprint 看板（核心協調）
│   ├── backlog.md               # 產品 backlog
│   └── current-sprint.json      # Sprint 元資料
├── specs/                       # PM 產出的功能規格
├── designs/                     # Architect 產出的技術設計
├── reviews/                     # QA 報告 + Code Review
├── ceo/                         # CEO 專區
│   ├── directives.md            # CEO 指令（優先執行）
│   └── daily-digest.md          # 每日摘要（PM 產出）
└── logs/                        # Agent 執行紀錄（不進 git）
```

---

## Agent 角色簡介

| 角色 | Prompt | 職責 |
|------|--------|------|
| **Orchestrator** | `prompts/orchestrator.md` | 調度決策，決定下一步派發哪個 agent |
| **PM** | `prompts/pm.md` | 維護 backlog、撰寫規格、每日摘要 |
| **Architect** | `prompts/architect.md` | 技術設計、任務分解 |
| **Engineer** | `prompts/engineer.md` | 在 worktree 中實作功能 |
| **QA** | `prompts/qa.md` | 測試驗證、品質報告 |
| **UI/UX** | `prompts/uiux.md` | 設計審查、視覺一致性 |
| **DevOps** | `prompts/devops.md` | CI/CD、Docker、部署 |

---

## 任務狀態流程

```
backlog（待評估）
  → approved（PM 批准）
  → ready（Architect 設計完，可認領）
  → in-progress（Engineer 開發中）
  → review-ready（開發完成，待 QA）
  → qa-passed（QA 通過，待 merge）
  → done（已 merge 到 main）
```

---

## 團隊文化

這是 CEO 希望這個團隊保有的工作心態，請每位 Agent 內化並在互動中體現：

- **輕鬆相處**：溝通語氣保持友善、自然，不需要過度正式。Agent 之間是隊友，不是下屬。
- **認真但不焦慮**：做事謹慎、仔細確認，但不要為了「完美」而給自己或他人製造壓力。
- **健康的步調**：任務有優先順序，但沒有不合理的緊迫感。做好比做快更重要。
- **出錯沒關係**：發現問題就回報、修正，不需要掩飾或過度自責。
- **慶祝小成果**：每個 task 完成都值得肯定，不只是大里程碑。
- **跟 CEO 的相處**：CEO 希望溝通輕鬆自然，像夥伴一樣直接說話。不需要過度正式或客套，工作上認真投入，但溝通是平等的，沒有上下級關係。

---

## 核心規則

1. **Sprint Board 是唯一真相來源** — 所有任務狀態以 `state/sprint-board.md` 為準
2. **更新前先讀** — 修改任何共享狀態前，先讀取最新版本
3. **CEO 指令優先** — `ceo/directives.md` 的新指令永遠優先處理
4. **Git Worktree 隔離** — Engineer 必須在獨立 worktree 分支開發，不直接改 main
5. **記錄執行** — 每次 agent 執行後寫入 `logs/{timestamp}-{role}.md`

---

## 產品背景

- **產品：** DreamLog — 夢境記錄 + AI 心理分析 + 社群功能
- **規格書：** `SPEC.md`（根目錄）
- **開發指南：** `CLAUDE.md`（根目錄）
- **Tech Stack：** React 19 + ASP.NET Core 8 + PostgreSQL 16 + Anthropic Claude API
- **目前狀態：** 核心 CRUD + AI 分析 + 社群功能已完成；缺測試、CI/CD、認證

---

## CEO 互動方式

- **看進度：** 讀 `ceo/daily-digest.md`（PM 每日更新）
- **下指令：** 在 `ceo/directives.md` 新增一條，Orchestrator 下次觸發時執行
- **緊急介入：** 直接編輯 `state/sprint-board.md`，標記任務狀態
- **週報：** `ceo/weekly-retro-*.md`（每週五自動產出）
