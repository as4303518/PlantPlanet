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

## 4. Unity / MCP 專案開發規範（按需讀取）
- 僅在本次任務涉及 Unity / MCP 專案開發（修改 `.cs` 腳本、操作 Unity Editor / MCP、調整場景 / Prefab / 資產、檢查編譯與 Console 或調整本地程式架構）時，**動手前先讀取並遵守 `UNITY_RULES.md`**。
- 純 Notion 企劃編輯、討論或一般文件任務**無需讀取 `UNITY_RULES.md`，也不要讀取或寫入 `AIFeedback/` 日誌**。