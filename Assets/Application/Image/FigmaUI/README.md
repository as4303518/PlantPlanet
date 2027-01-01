# 殖米星球（PlantPlanet）｜Unity UI 原子化切圖素材包

本目錄由 Figma 規格檔《[殖米星球 PlantPlanet｜UI 頁面規格](https://www.figma.com/design/iskaLw0ezKn6BMwtO8wM9h)》重新拆層匯出，專為 **Unity UI（UGUI / TextMeshPro / 多語系 / 9-Slice）** 設計。

- **零寫死動態數值**：不包含 `5/5`、`120`、`01:45`、`80%`、`Lv.2` 等假資料，全部交由 Unity `TextMeshPro` 與程式綁定。
- **零多語系文字烤死**：所有按鈕、底框、膠囊、頁籤、下拉選單皆為純淨無字底圖（僅保留不需翻譯的通用徽章 `NEW` 與閒置符號 `Zzz`）。
- **純透明去框圖示**：所有系統、材料、食物、動物、建築、商店、造型與寵物 Icon 皆已去除背景方框／圓框，且未解鎖項目已還原 `100%` 亮度，由 Unity 動態控制暗化或換框。
- **動態零件與世界精靈圖分層對齊**：倍速圓盤、腳下圓形狀態環（附 `360°` 純白填色環）、頭頂對話雲（純白空雲＋獨立角標）、7 態工人米蟲（統一 `144×144` 畫布對齊）、星球底與歸正火箭皆可直接組裝與程式驅動。

---

## 資料夾結構（`Sprites/` 共 193 張原子素材）

```text
D:\Notion\Images\UI\
├── Sprites\                             # ★ 直接放入 Unity Assets/Art/UI/ 的原子化素材（193 張・透明底）
│   ├── 01_Frames_9Slice\                # 無字、無外陰影溢邊的 9-Slice 底板（48 張・@2x）
│   │   ├── Panels\                      # 彈窗、底部抽屜、內區塊、狀態卡片、下拉框、稀有度道具格（21 張）
│   │   ├── Buttons\                     # 3D 主按鈕（金／綠）、次要框鈕、實心鈕、禁用態、底部導覽卡底、圓角方鈕底（15 張）
│   │   └── Pills_Badges\                # 資源膠囊、倒數條／Buff 膠囊、實心標籤、紅點、以及 badge_pill_new（12 張）
│   ├── 02_Controls\                     # 基礎互動控制項零件（23 張・@2x）
│   │   ├── Checkboxes\                  # 勾選框已勾／未勾（2 張）
│   │   ├── CircleButtons\               # 圓形按鈕底：灰／青／金／紅／禁用（5 張）
│   │   ├── Sliders_Bars\                # 滑桿軌道、5 色填色條、3 色拉鈕、捲軸軌道與滑塊（12 張）
│   │   └── Tabs_Toggles\                # 分段切換器底槽／滑塊（無字）、派工加減器外框（4 張）
│   ├── 03_Icons\                        # 純透明去框圖示（78 張・@2x–@4x）
│   │   ├── System\                      # 體力、鑄幣、導覽 5 鈕、設定、探索星球、播放／暫停／重玩／退出、＋／－／✕／箭頭／資訊／警告／黑洞點／米利頭像（31 張）
│   │   ├── Materials\                   # 原木、石頭、木板、石板、強化木板、木炭 ＋ 產線綠加號／紅減號角標（8 張）
│   │   ├── Foods\                       # 麵包、漿果、烤串、黃金果（已去框並修正截斷，4 張）
│   │   ├── Animals\                     # 雞、牛、豬、羊、鴨 ＋ 副產物開關牛奶瓶（7 張）
│   │   ├── Buildings\                   # 伐木場、採石場、合成台、歌舞廳 UI 縮圖（4 張）
│   │   ├── Shop_Lab\                    # 支援包、建材箱、便當盒、鑄幣禮包、裝飾、研究室建築藍圖（12 張）
│   │   ├── Cosmetics\                   # 6 款角色造型（純圖示、全亮度，6 張）
│   │   └── Pets\                        # 5 款隨行寵物 ＋ 不帶寵物圖示（純圖示、全亮度，6 張）
│   ├── 04_HUD_Parts\                    # 關卡動態 HUD 拆分零件（8 張・@2x）
│   │   └── RadialDial\                  # 左側進度弧底與漸層、右側倍速軌底與填色、倍速圓點（無數字）、中心鈕底、暫停圖示（8 張）
│   └── 05_WorldSprites\                 # 場上世界空間精靈圖（36 張・@3x）
│       ├── Characters\                  # 大廳米利（去陰影）、船長帽米利、獨立腳底陰影、抹抹、星星、7 態工人米蟲（統一 144×144，12 張）
│       ├── CircularStatus\              # 腳下圓形 UI（統一 228×228）：底盤、外/內環底軌、外/內環純白 360° 填色環、閒置虛線環 ＋ 4 枚中心圖示（10 張）
│       ├── ThoughtClouds\               # 純白空對話雲底框 ＋ 6 枚獨立狀態角標（紅!、綠+、黃↑、紅禁止、紫鎖、藍Zzz，7 張）
│       └── PlanetObjects\               # 純淨 8 地塊星球底（去火箭與樹）、獨立圓樹、獨立棕櫚樹、歸正 0° 火箭、伐木場、採石場、封鎖建築（7 張）
└── ReferenceScreens\                    # 全頁組版參考圖（55 張，不打進 Unity Build）
```

---

## Unity 9-Slice 邊距設定參考（Sprite Editor → Border）

> 單位皆為匯出圖像素（`Left, Bottom, Right, Top`），可依實際需求微調 ±2 px。

| 素材群組 | 圖片尺寸（px） | 建議 Border `(L, B, R, T)` | 備註 |
| --- | --- | --- | --- |
| `panel_modal_navy_*` | `144 × 144` | `(44, 44, 44, 44)` | 通用彈窗外框（`R=20 @1x`） |
| `panel_sheet_bottom_*` | `144 × 144` | `(48, 8, 48, 48)` | 底部面板（僅上方圓角） |
| `panel_section_dark` / `panel_card_*` / `panel_dropdown_bg` | `128 × 128` | `(32, 32, 32, 32)` | 內區塊、清單卡片、下拉容器 |
| `panel_dropdown_row_hover` | `96 × 64` | `(20, 20, 20, 20)` | 下拉選項高亮列 |
| `slot_item_*` | `96 × 96` | `(24, 24, 24, 24)` | 道具／稀有度外框格 |
| `btn_primary_gold_3d` / `btn_primary_green_3d` | `160 × 106` | `(36, 46, 36, 36)` | 含底部 3D 立體厚邊（`10px`） |
| `btn_dock_card_3d` | `144 × 154` | `(36, 46, 36, 36)` | 大廳底部導覽卡底（含 3D 厚邊） |
| `btn_icon_squircle_3d` | `88 × 96` | `(32, 40, 32, 32)` | 圓角方圖示鈕底（含 3D 厚邊） |
| `btn_secondary_*` / `btn_solid_*` / `btn_danger_*` / `btn_disabled` | `144 × 84` | `(28, 28, 28, 28)` | 通用平面／框線按鈕 |
| `pill_hud_resource_3d` | `144 × 78` | `(38, 42, 38, 36)` | 資源膠囊底（搭左圖示＋中間 TMP＋右 `circle_btn_gold`＋`icon_plus_dark`） |
| `pill_navy_*` / `pill_solid_*` / `pill_timer_*` | `136 × 60` | `(30, 28, 30, 28)` | 全圓角膠囊底，水平任意拉伸 |
| `slider_track_bg` / `slider_fill_*` | `128 × 20` | `(10, 8, 10, 8)` | 水平滑桿與進度條 |
| `scrollbar_track` / `scrollbar_thumb_*` | `16 × 96` | `(6, 10, 6, 10)` | 垂直捲軸 |
| `segmented_track_bg` / `segmented_thumb_*` / `stepper_container_gold` | `144 × 72` 等 | `(36, 30, 36, 30)` | 分段開關與加減器外框 |

---

## Unity 組裝與匯入建議

1. **Texture Type**：全選 `Sprites/` → 設為 **`Sprite (2D and UI)`**，關閉 `Generate Mip Maps`，`Filter Mode = Bilinear`。
2. **動態圓形進度條（`CircularStatus` & `RadialDial`）**：
   - `CircularStatus/` 內的 `ring_base_disc`、`ring_outer_track`、`ring_outer_fill_white`、`ring_inner_track`、`ring_inner_fill_white` 皆為同尺寸 **`228×228`**，直接疊放即可精準對齊。
   - 將 `ring_outer_fill_white` 與 `ring_inner_fill_white` 的 Image 設為 **`Image Type = Filled` → `Fill Method = Radial 360` → `Fill Origin = Top` → `Clockwise`**，透過 `fillAmount` 控制進度、`color` 動態切換綠／黃／紅／青色。
   - `RadialDial/` 內的弧線與中心鈕底皆為同尺寸 **`296×296`**，疊放對齊；播放／暫停可切換 `03_Icons/System/icon_play_white.png` 與 `dial_center_icon_pause.png`，倍速數字由 `TextMeshPro` 疊在 `dial_speed_dot_inactive` / `dial_speed_dot_active` 上。
3. **頭頂對話雲（`ThoughtClouds`）**：
   - 底圖使用 `cloud_bubble_base.png`，中央放入任意 `03_Icons/` 材料／食物／建築圖示，右上角疊放 `cloud_badge_*` 即可動態組合所有異常與工作狀態。
4. **工人角色對齊（`worker_mili_*`）**：
   - 7 張狀態圖皆統一為 **`144×144`** 且身體位置與腳底基準完全一致，在 Unity Sprite Editor 將 Pivot 設為 **`Bottom`（0.5, 0.1）** 即可無縫切換狀態不跳動。
