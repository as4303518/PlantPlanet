# PlantPlanet 專案協作指引

## 1. 遊戲企劃參考與架構邊界
- 遊戲企劃首頁：[殖米星球（PlantPlanet）](https://app.notion.com/p/44036e7239c7813dbf0fea0c8c853f1a)。處理玩法、建築、資源、故事或 Unity 實作時，先讀取相關 Notion 子頁，再核對專案中的程式與資料：
  - 故事、星球與遊戲流程
  - 核心機制與工作者
  - 建築與資源目錄
  - Unity 現況與升級準備
- 企劃依據以使用者最新確認的決定為優先；Notion 內容可能隨討論更新，若無法存取，先依本地程式與已提供的企劃進行可確認的工作，並說明缺少的參考資料。
- 維持 Data / View 分離（例如 `planetData` 背景模擬邏輯與 `planetView` 表現層解耦），避免在 View 層塞入核心狀態計算。
- Unity 版本以專案 `ProjectSettings/ProjectVersion.txt` 為準，勿自行升級引擎或套件版本。

## 2. 更新後確認問題
- 每次更新企劃或 Notion 後，檢查是否仍有影響玩法或實作的未確認事項。若有，於回覆最後提出具體問題；若無，簡短告知目前沒有需要詢問的問題。
- 避免重問已確認的事項，優先詢問最影響設計的問題。

## 3. 操作方式限制
- 禁止使用 Computer Use 或其他桌面 UI 自動操作工具。
- 優先使用專用 MCP 工具與專案檔案完成工作；遇到需要使用者協助或確認的問題時，直接詢問使用者。

## 4. CoplayDev Unity MCP 專屬操作規範
- **操作前確認編輯器狀態**：修改任何場景物件（GameObject）或元件屬性前，必須先確認 Unity Editor **不在 Play Mode**（否則退出 Play Mode 後改動會被還原）。
- **修改 C# 後必須等重新編譯完成**：每次新增或修改 `.cs` 腳本後，必須先等待 Unity 完成 Domain Reload / 重新編譯，再執行後續的場景操作或掛載元件。
- **Console 檢查**：驗證 Unity 編譯或執行結果時，優先透過可用的 Unity MCP 讀取 Console；有錯誤先處理與本次工作相關的問題。若 MCP 無法讀取 Console，直接詢問使用者或請對方提供 Console 訊息，並清楚告知尚未完成的驗證。
- **MCP 工具使用邊界**：
  - 優先使用專用的 MCP 工具操作場景、元件、Prefab 與資產，避免直接用文字編輯器暴力修改 `.unity` 或 `.prefab` YAML 檔。
  - 若使用動態執行程式碼功能（`execute_code`），留意僅支援 C# 6 語法限制，避免使用新版 C# 語法糖。
  - 刪除任何場景物件、Prefab 或修改 `ProjectSettings/` 前，必須先取得使用者明確同意。

## 5. Unity C# 與資產安全紅線
- 嚴禁擅自刪除或手動改寫 `.meta` 檔與 GUID；移動或重命名資產須透過 Unity API / MCP 處理。
- 修改 `[SerializeField]` 或 `public` 序列化欄位名稱前，先提示可能造成 Inspector 參照遺失，並優先加上 `[FormerlySerializedAs]`。
- 對 `UnityEngine.Object` 派生類別避免使用 `?.`、`??`（可能繞過 Unity 的 fake null 檢查），改用明確 `if (obj != null)`。
- 避免在 `Update` / `FixedUpdate` 新增每幀 GC 配置（如反覆 `GetComponent`、LINQ、字串拼接），除非為一次性除錯且事後移除。

## 6. 工作與止損原則
- **先讀後改**：動手前先讀目標腳本與 `AIFeedback/INDEX.md`；禁止順手重構與本次任務無關的檔案。
- **改動清單**：結束時列出異動檔案；僅在有破壞性變更或尚未完成實測驗證時，補充注意事項。
- **重試上限**：同一問題於單輪內連續嘗試 **2～3 次** 仍失敗或陷入循環報錯時，立即停手（必要時還原至改動前狀態），依 `AIFeedback/README.md` 寫入 `Rev-Audit-1`（無前單時）或 `Rev-Audit-(N+1)`（接手前單時）交由人工或下一個 AI 接手。

## 7. AI 回報與日誌觸發
- 日誌格式、命名與滾動交接規則統一依 `AIFeedback/README.md` 執行。
- 符合「任務完成、開發中斷、卡關需人工、健檢提問題、修復成功、修復失敗／部分失敗／已還原需交接、變更架構或規格」時，於 `AIFeedback/` 新增獨立 `.md` 檔並同步更新 `AIFeedback/INDEX.md`。
- 啟動新任務時，**只讀取 `AIFeedback/INDEX.md` 與最多 3 份相關的近期紀錄**，禁止掃描 `AIFeedback/archive/`。