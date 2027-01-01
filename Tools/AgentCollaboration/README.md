# PlantPlanet 協作腳本

## 動態交接模式

建議使用 `route.py`。總監由 Codex CLI 對話擔任，每輪依回報選擇下一位承接者。角色名稱可隨任務新增，同名角色會續接同一個 CLI 對話。總監確認完成後結束，遇到阻塞或達到步數上限會保存狀態。這些 CLI 對話不保證出現在桌面側欄，也不會喚醒目前的桌面對話。

```powershell
python Tools/AgentCollaboration/route.py --task-file Tools/AgentCollaboration/task.txt --writable-role 程式
```

先建立任務文件，並以 `--writable-role` 指定可寫入的角色名稱。未指定的角色保持唯讀。若使用「開發」作角色名稱，需指定 `--writable-role 開發`。可重複指定。總監保持唯讀。預設最多派工 20 輪，使用 `--max-steps` 調整。已暫停的工作可用下列方式續接，沿用原有寫入權限。

```powershell
python Tools/AgentCollaboration/route.py --resume-run 'Tools/AgentCollaboration/runs/route-執行編號'
```

每輪紀錄及對話 ID 存於該目錄的 `state.json`，CLI 輸出另存於同目錄。中斷後續接前請先確認先前角色是否已修改檔案。總監的完成判定依賴角色提供的證據，Unity 編譯及執行驗證仍需另行完成。角色無法自行操作 Unity 場景。此模式使用 Codex CLI，無需 Antigravity。以下為先前的 Antigravity 固定流程說明。

這個工具以 Python 3.10 以上版本執行，無額外套件。它依序呼叫 Antigravity CLI 與 Codex CLI，將每一階段的回覆交給下一個角色。執行前需安裝並登入兩個 CLI。

## 角色與流程

1. 你在 Codex 對話提出需求，由總企劃整理成 UTF-8 任務文件。
2. Antigravity 開發角色先分析，提出美術需求。
3. 如有需求，Antigravity 美術角色製作素材並回報路徑。沒有美術需求就跳過。
4. Antigravity 開發角色收到交接內容後實作。
5. Codex 測試角色以唯讀模式檢查程式與證據。發現問題時交給開發修正並重測。
6. Codex 企劃審查角色比對原始需求與測試證據。未通過時可交回開發修正。
7. 腳本將交接紀錄寫入 `runs/<執行編號>/handoffs.json`，供目前對話中的總企劃讀取並向你回報。

各次 Antigravity 呼叫和 Codex 審查都是獨立工作階段，透過交接紀錄傳遞上下文。腳本不會直接喚醒目前的 Codex 對話。若要無人值守地通知目前對話，需另外設計並授權 Codex 應用程式的通知流程。此工具沒有建立排程。

## 使用方式

在專案根目錄執行以下指令。

```powershell
python Tools/AgentCollaboration/coordinate.py --check
Copy-Item Tools/AgentCollaboration/task.example.txt Tools/AgentCollaboration/task.txt
# 編輯 task.txt，填入已確認的需求與驗收標準
python Tools/AgentCollaboration/coordinate.py --task-file Tools/AgentCollaboration/task.txt
```

如果 CLI 不在 PATH，可用 `--agy` 和 `--codex` 指定原生執行檔的完整路徑。Antigravity 的預設位置也會檢查 `%LOCALAPPDATA%\agy\bin\agy.exe`。`--timeout` 設定每階段秒數，預設 900。`--max-fixes` 設定最多修正輪數，預設 2。

## 邊界與限制

- Codex 測試與企劃使用唯讀沙箱。Antigravity 分析使用 `plan` 模式，開發與美術使用 `accept-edits`，可能仍有登入或命令核准需求。逾時會停止流程。
- 角色的檔案範圍由提示詞約束，Antigravity 的編輯權限沒有由此腳本隔離。執行前請檢查工作樹並保留現有修改，避免同時開啟其他寫入工作。
- 腳本不操作 Unity 場景、Prefab 或 ProjectSettings。需要編輯器操作、編譯確認或 Play Mode 測試時，應由總企劃透過 Unity MCP 依 AGENTS.md 完成。測試角色無法透過此腳本驗證 Unity 執行結果。
- 角色回覆為 `blocked`、輸出格式不符、執行失敗或修正次數用盡時，流程停止。檢查執行目錄的交接與 stdout/stderr 紀錄。紀錄可能包含專案內容，預設不納入 Git。
- 目前無自動產圖服務整合。美術角色只能使用 Antigravity 當下可用的工具，無法製作時應回報阻塞。

## 離線驗證

```powershell
python -m unittest discover -s Tools/AgentCollaboration -p 'test_*.py'
```

測試使用模擬回覆，不會呼叫模型或修改遊戲內容。

## 本機驗證結果

已確認本機 Codex CLI 提供 `exec`、`--json` 和 `resume`。本次執行環境的唯讀模型呼叫因無法存取使用者 `.codex` 狀態資料庫而失敗，尚未驗證完整模型往返。請在具有正常 Codex 登入與狀態目錄存取權的終端機執行。Antigravity CLI 尚未找到，需安裝後再驗證整個流程。
