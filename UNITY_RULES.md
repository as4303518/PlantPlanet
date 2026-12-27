# PlantPlanet Unity / MCP 專案開發規範

> 本檔與 `AIFeedback/` 回報日誌**僅適用於 Unity / MCP 專案開發任務**；純 Notion 企劃編輯、討論或一般文件整理不套用本檔規則。

## 1. CoplayDev Unity MCP 專屬操作規範
- **操作前確認編輯器狀態**：修改任何場景物件（GameObject）或元件屬性前，必須先確認 Unity Editor **不在 Play Mode**（否則退出 Play Mode 後改動會被還原）。
- **修改 C# 後必須等重新編譯完成**：每次新增或修改 `.cs` 腳本後，必須先等待 Unity 完成 Domain Reload / 重新編譯，再執行後續的場景操作或掛載元件。
- **Console 檢查**：驗證 Unity 編譯或執行結果時，優先透過可用的 Unity MCP 讀取 Console；有錯誤先處理與本次工作相關的問題。若 MCP 無法讀取 Console，直接詢問使用者或請對方提供 Console 訊息，並清楚告知尚未完成的驗證。
- **MCP 工具使用邊界**：
  - 優先使用專用的 MCP 工具操作場景、元件、Prefab 與資產，避免直接用文字編輯器暴力修改 `.unity` 或 `.prefab` YAML 檔。
  - 若使用動態執行程式碼功能（`execute_code`），留意僅支援 C# 6 語法限制，避免使用新版 C# 語法糖。
  - 刪除任何場景物件、Prefab 或修改 `ProjectSettings/` 前，必須先取得使用者明確同意。

## 2. Unity C# 與資產安全紅線
- 嚴禁擅自刪除或手動改寫 `.meta` 檔與 GUID；移動或重命名資產須透過 Unity API / MCP 處理。
- 修改 `[SerializeField]` 或 `public` 序列化欄位名稱前，先提示可能造成 Inspector 參照遺失，並優先加上 `[FormerlySerializedAs]`。
- 對 `UnityEngine.Object` 派生類別避免使用 `?.`、`??`（可能繞過 Unity 的 fake null 檢查），改用明確 `if (obj != null)`。
- 避免在 `Update` / `FixedUpdate` 新增每幀 GC 配置（如反覆 `GetComponent`、LINQ、字串拼接），除非為一次性除錯且事後移除。

## 3. 工作與止損原則
- **先讀後改**：動手前先讀目標腳本與 `AIFeedback/INDEX.md`；禁止順手重構與本次任務無關的檔案。
- **改動清單**：結束時列出異動檔案；僅在有破壞性變更或尚未完成實測驗證時，補充注意事項。
- **重試上限**：同一問題於單輪內連續嘗試 **2～3 次** 仍失敗或陷入循環報錯時，立即停手（必要時還原至改動前狀態），依 `AIFeedback/README.md` 寫入 `Rev-Audit-1`（無前單時）或 `Rev-Audit-(N+1)`（接手前單時）交由人工或下一個 AI 接手。

## 4. AI 回報與日誌觸發
- 日誌格式、命名與滾動交接規則統一依 `AIFeedback/README.md` 執行。
- 符合「任務完成、開發中斷、卡關需人工、健檢提問題、修復成功、修復失敗／部分失敗／已還原需交接、變更程式架構或本地資料規格」時，於 `AIFeedback/` 新增獨立 `.md` 檔並同步更新 `AIFeedback/INDEX.md`（單純修改 Notion 企劃頁不觸發寫檔）。
- 啟動新 Unity / MCP 開發任務時，**只讀取 `AIFeedback/INDEX.md` 與最多 3 份相關的近期紀錄**，禁止掃描 `AIFeedback/archive/`。