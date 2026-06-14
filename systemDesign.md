# 《地下貓貓帝國》MVP 系統設計文件

## 1. 文件資訊

| 項目     | 內容                                 |
| ------ | ---------------------------------- |
| 遊戲名稱   | 地下貓貓帝國                             |
| 類型     | 2D 放置經營 / 地下基地格子建設                 |
| 引擎     | Unity                              |
| 視角     | 2D UI + 格子基地                       |
| 平台     | PC 優先，未來可移植手機                      |
| 美術策略   | 低美術成本，以 UI、方塊、icon、文字事件為主          |
| MVP 目標 | 做出一個可存檔、可離線收益、可升級、可擴張、有隨機事件的放置經營原型 |

---

# 2. 遊戲核心概念

玩家從一個小型地下貓咪基地開始，透過收集「罐罐」、招募「礦工貓」、升級房間、解鎖格子、建造新設施，逐步擴張成地下貓咪帝國。

核心體驗不是操作技巧，而是：

* 數字成長
* 基地擴張
* 升級決策
* 隨機事件
* 放置收益
* 輕鬆荒謬的貓咪世界觀

---

# 3. MVP 範圍

## 3.1 MVP 必做功能

| 系統    | MVP 內容                  |
| ----- | ----------------------- |
| 資源系統  | 罐罐數量、每秒產量、點擊收益          |
| 貓咪系統  | 招募礦工貓、貓咪上限、招募成本遞增       |
| 房間系統  | 礦坑、宿舍、指揮所、倉庫、研究室        |
| 地圖系統  | 3x3 地下基地格子              |
| 升級系統  | 房間升級、升級成本、效果變化          |
| 建造系統  | 解鎖格子、空地建造房間             |
| 事件系統  | 5 個隨機事件、事件選項、數值影響       |
| 存檔系統  | 本地存檔、讀檔、離線收益            |
| UI 系統 | 資源列、基地格子、房間詳情、操作按鈕、事件彈窗 |

## 3.2 MVP 不做功能

| 功能          | 不做原因          |
| ----------- | ------------- |
| 多種貓咪職業      | 會增加平衡與 UI 複雜度 |
| 成就系統        | MVP 非必要       |
| 任務系統        | 等核心循環穩定後再加    |
| Prestige 重生 | 需要中後期內容支撐     |
| 複雜動畫        | 不符合低美術成本目標    |
| 商店課金        | MVP 不考慮       |
| 雲端存檔        | 先用本地存檔即可      |

---

# 4. 核心玩法循環

```text
玩家點擊取得罐罐
        ↓
累積足夠罐罐
        ↓
招募礦工貓 / 升級房間
        ↓
每秒產量提高
        ↓
解鎖新格子 / 建造新房間
        ↓
觸發隨機事件
        ↓
獲得獎勵或承受懲罰
        ↓
產出更多罐罐
```

---

# 5. 遊戲資料結構

## 5.1 主要資源

### ResourceState

| 欄位                         | 型別     | 說明        |
| -------------------------- | ------ | --------- |
| cans                       | double | 目前罐罐數量    |
| cansPerSecond              | double | 目前每秒總產量   |
| clickPower                 | double | 每次點擊獲得的罐罐 |
| globalProductionMultiplier | double | 全局產量倍率    |

### 初始值

| 欄位                         | 初始值 |
| -------------------------- | --: |
| cans                       |   0 |
| cansPerSecond              |   1 |
| clickPower                 |   1 |
| globalProductionMultiplier | 1.0 |

---

## 5.2 貓咪資料

### CatState

| 欄位                    | 型別     | 說明         |
| --------------------- | ------ | ---------- |
| minerCatCount         | int    | 礦工貓數量      |
| catCapacity           | int    | 貓咪上限       |
| nextRecruitCost       | double | 下一隻貓的招募成本  |
| productionPerMinerCat | double | 每隻礦工貓提供的產量 |

### 初始值

| 欄位                    | 初始值 |
| --------------------- | --: |
| minerCatCount         |   0 |
| catCapacity           |   5 |
| nextRecruitCost       |  10 |
| productionPerMinerCat | 0.5 |

---

## 5.3 房間資料

### RoomType

```csharp
public enum RoomType
{
    None,
    Mine,
    Dormitory,
    CommandCenter,
    Warehouse,
    ResearchLab
}
```

### RoomState

| 欄位        | 型別       | 說明      |
| --------- | -------- | ------- |
| roomId    | string   | 房間唯一 ID |
| roomType  | RoomType | 房間類型    |
| level     | int      | 房間等級    |
| maxLevel  | int      | 最大等級    |
| gridIndex | int      | 所在格子位置  |
| isBuilt   | bool     | 是否已建造   |

---

## 5.4 格子資料

### GridCellState

| 欄位         | 型別       | 說明         |
| ---------- | -------- | ---------- |
| index      | int      | 格子序號，0 到 8 |
| isUnlocked | bool     | 是否已解鎖      |
| roomType   | RoomType | 此格子的房間類型   |
| roomLevel  | int      | 此格子的房間等級   |

### 3x3 格子索引

```text
0 | 1 | 2
---------
3 | 4 | 5
---------
6 | 7 | 8
```

### 初始格子狀態

| Index | 狀態  | 房間    |
| ----: | --- | ----- |
|     0 | 已解鎖 | 罐罐礦坑  |
|     1 | 已解鎖 | 貓咪宿舍  |
|     2 | 已解鎖 | 空地    |
|     3 | 已解鎖 | 空地    |
|     4 | 已解鎖 | 貓貓指揮所 |
|     5 | 已解鎖 | 空地    |
|     6 | 鎖定  | 無     |
|     7 | 鎖定  | 無     |
|     8 | 鎖定  | 無     |

---

# 6. 系統架構

## 6.1 Manager 分層

| Manager         | 職責                     |
| --------------- | ---------------------- |
| GameManager     | 控制遊戲初始化、Update 流程、系統協調 |
| ResourceManager | 管理罐罐、點擊收益、每秒產量         |
| CatManager      | 管理礦工貓數量、招募、貓咪上限        |
| RoomManager     | 管理房間資料、升級、效果計算         |
| GridManager     | 管理地下基地格子、解鎖、建造         |
| EventManager    | 管理隨機事件觸發、選項、結果         |
| SaveManager     | 管理本地存檔、讀檔、離線收益         |
| UIManager       | 管理所有 UI 顯示與按鈕狀態        |
| NumberFormatter | 數字格式化，例如 1.23K、4.56M   |

---

## 6.2 建議資料夾結構

```text
Assets
├── Scenes
│   └── MainScene.unity
├── Scripts
│   ├── Core
│   │   └── GameManager.cs
│   ├── Managers
│   │   ├── ResourceManager.cs
│   │   ├── CatManager.cs
│   │   ├── RoomManager.cs
│   │   ├── GridManager.cs
│   │   ├── EventManager.cs
│   │   ├── SaveManager.cs
│   │   └── UIManager.cs
│   ├── Data
│   │   ├── RoomData.cs
│   │   ├── EventData.cs
│   │   ├── SaveData.cs
│   │   └── Enums.cs
│   ├── UI
│   │   ├── RoomCellUI.cs
│   │   ├── RoomDetailPanel.cs
│   │   ├── EventPopupUI.cs
│   │   └── FloatingTextUI.cs
│   └── Utility
│       └── NumberFormatter.cs
├── Prefabs
│   ├── UI
│   │   ├── RoomCell.prefab
│   │   ├── EventPopup.prefab
│   │   └── FloatingText.prefab
│   └── Rooms
├── ScriptableObjects
│   ├── Rooms
│   └── Events
└── Art
    ├── Icons
    └── UI
```

---

# 7. 場景與 UI 設計

## 7.1 MainScene 結構

```text
MainScene
├── GameManagers
│   ├── GameManager
│   ├── ResourceManager
│   ├── CatManager
│   ├── RoomManager
│   ├── GridManager
│   ├── EventManager
│   ├── SaveManager
│   └── UIManager
├── Canvas
│   ├── TopBar
│   ├── BaseGridPanel
│   ├── RoomDetailPanel
│   ├── ActionPanel
│   ├── EventPopupPanel
│   └── ToastPanel
└── EventSystem
```

---

## 7.2 TopBar

顯示玩家核心狀態。

```text
罐罐：1.23K
產量：12.5 / 秒
貓咪：4 / 10
```

### UI 元件

| 元件                | 類型       |
| ----------------- | -------- |
| CansText          | TMP_Text |
| CansPerSecondText | TMP_Text |
| CatCountText      | TMP_Text |

---

## 7.3 BaseGridPanel

顯示 3x3 地下基地。

每個格子是一個 `RoomCellUI` prefab。

### RoomCellUI 顯示內容

```text
[房間名稱]
Lv. 2
+3 / 秒
```

### 格子狀態表現

| 狀態  | UI 表現        |
| --- | ------------ |
| 已建造 | 顯示房間名稱、等級、效果 |
| 空地  | 顯示「空地」與「可建造」 |
| 鎖定  | 顯示鎖頭與解鎖成本    |

---

## 7.4 RoomDetailPanel

當玩家點擊房間格子時，顯示詳細資訊。

### 已建造房間

```text
罐罐礦坑
等級：Lv.2 / Lv.5
效果：+3 罐罐 / 秒
升級成本：162 罐罐

[升級]
```

### 空地

```text
空地
可以建造新房間

[建造倉庫]
[建造研究室]
```

### 鎖定格

```text
鎖定區域
解鎖成本：300 罐罐

[解鎖]
```

---

# 8. 數值設計

## 8.1 罐罐計算

### 每幀更新

```text
罐罐 += 每秒總產量 × deltaTime
```

### 每秒總產量

```text
每秒總產量 = (礦坑產量 + 礦工貓產量) × 全局產量倍率 × 事件倍率
```

### 礦工貓產量

```text
礦工貓產量 = 礦工貓數量 × 0.5
```

### 全局產量倍率

```text
全局產量倍率 = 1 + 指揮所加成
```

---

## 8.2 招募成本

```text
招募成本 = floor(10 × 1.15 ^ 已擁有礦工貓數量)
```

### 範例

| 礦工貓數量 | 下一隻成本 |
| ----: | ----: |
|     0 |    10 |
|     1 |    11 |
|     2 |    13 |
|     5 |    20 |
|    10 |    40 |
|    20 |   163 |

---

## 8.3 房間升級成本

```text
升級成本 = floor(基礎成本 × 目前等級 ^ 1.7)
```

---

# 9. 房間系統設計

## 9.1 房間列表

| 房間    | 功能       | MVP 狀態 |
| ----- | -------- | ------ |
| 罐罐礦坑  | 產生罐罐     | 初始房間   |
| 貓咪宿舍  | 增加貓咪上限   | 初始房間   |
| 貓貓指揮所 | 增加全局產量倍率 | 初始房間   |
| 罐罐倉庫  | 增加離線收益上限 | 可建造    |
| 紙箱研究室 | 增加點擊收益   | 可建造    |

---

## 9.2 罐罐礦坑

| 等級 | 產量 / 秒 | 升級成本 |
| -: | -----: | ---: |
|  1 |      1 |   50 |
|  2 |      3 |  162 |
|  3 |      7 |  324 |
|  4 |     15 |  527 |
|  5 |     30 |   滿級 |

---

## 9.3 貓咪宿舍

| 等級 | 貓咪上限 | 升級成本 |
| -: | ---: | ---: |
|  1 |    5 |   80 |
|  2 |   10 |  259 |
|  3 |   20 |  519 |
|  4 |   35 |  843 |
|  5 |   50 |   滿級 |

---

## 9.4 貓貓指揮所

| 等級 | 全產量加成 | 升級成本 |
| -: | ----: | ---: |
|  1 |    0% |  150 |
|  2 |   10% |  486 |
|  3 |   25% |  973 |
|  4 |   45% | 1580 |
|  5 |   70% |   滿級 |

---

## 9.5 罐罐倉庫

| 等級 | 離線收益上限 | 升級成本 |
| -: | -----: | ---: |
|  1 |   1 小時 |  500 |
|  2 |   2 小時 | 1624 |
|  3 |   4 小時 |   滿級 |

---

## 9.6 紙箱研究室

| 等級 | 點擊收益 | 升級成本 |
| -: | ---: | ---: |
|  1 |   +1 |  700 |
|  2 |   +3 | 2274 |
|  3 |   +7 | 4545 |
|  4 |  +15 |   滿級 |

---

# 10. 地下格子系統設計

## 10.1 格子狀態

```csharp
public enum GridCellStatus
{
    Locked,
    Empty,
    Built
}
```

## 10.2 解鎖成本

| 第幾個解鎖格 |   成本 |
| -----: | ---: |
|      1 |  300 |
|      2 |  800 |
|      3 | 2000 |

## 10.3 建造成本

| 房間    | 建造成本 |
| ----- | ---: |
| 罐罐倉庫  |  500 |
| 紙箱研究室 |  700 |

## 10.4 建造限制

MVP 建議限制：

* 每種房間只能建造一間。
* 空地才能建造。
* 鎖定格需要先解鎖。
* 建造後房間等級從 Lv.1 開始。
* 若資源不足，建造按鈕不可點擊。

---

# 11. 貓咪系統設計

## 11.1 MVP 貓咪類型

| 貓咪  | 效果             |
| --- | -------------- |
| 礦工貓 | 每隻 +0.5 罐罐 / 秒 |

## 11.2 招募條件

招募礦工貓需要同時符合：

```text
目前罐罐 >= 招募成本
目前礦工貓數量 < 貓咪上限
```

## 11.3 招募流程

```text
玩家點擊招募按鈕
        ↓
檢查罐罐是否足夠
        ↓
檢查是否達到貓咪上限
        ↓
扣除罐罐
        ↓
礦工貓數量 +1
        ↓
重新計算下一隻成本
        ↓
重新計算每秒產量
        ↓
更新 UI
        ↓
存檔
```

---

# 12. 事件系統設計

## 12.1 觸發規則

MVP 採用計時觸發。

| 規則       |            數值 |
| -------- | ------------: |
| 初次事件觸發條件 | 玩家擁有至少 100 罐罐 |
| 事件間隔     |          90 秒 |
| 同時事件數量   |             1 |
| 事件視窗期間   |     遊戲可暫停或半暫停 |

建議 MVP 採用半暫停：

* 玩家仍然獲得自動收益。
* 玩家不能點擊其他 UI。
* 必須先處理事件。

---

## 12.2 EventData

| 欄位              | 型別                | 說明     |
| --------------- | ----------------- | ------ |
| eventId         | string            | 事件 ID  |
| title           | string            | 事件標題   |
| description     | string            | 事件描述   |
| options         | List<EventOption> | 選項列表   |
| weight          | int               | 隨機權重   |
| minCansRequired | double            | 最低罐罐需求 |
| cooldown        | float             | 事件冷卻   |

## 12.3 EventOption

| 欄位          | 型別              | 說明        |
| ----------- | --------------- | --------- |
| optionText  | string          | 選項文字      |
| resultType  | EventResultType | 結果類型      |
| value       | double          | 主要數值      |
| duration    | float           | 持續時間      |
| successRate | float           | 成功率，0 到 1 |

## 12.4 EventResultType

```csharp
public enum EventResultType
{
    AddCans,
    RemoveCans,
    AddMinerCat,
    ProductionMultiplierTemporary,
    MineProductionMultiplierTemporary,
    RandomRewardOrPenalty
}
```

---

## 12.5 MVP 事件清單

### 事件 1：狗狗巡邏

```text
地面上的狗狗似乎發現了地下入口。
```

| 選項    | 結果                   |
| ----- | -------------------- |
| 用罐罐賄賂 | -50 罐罐               |
| 全體裝死  | 50% 成功無事；失敗損失 10% 罐罐 |

---

### 事件 2：神秘紙箱

```text
地下通道出現了一個沒見過的紙箱。
```

| 選項   | 結果                         |
| ---- | -------------------------- |
| 打開   | 50% 獲得 100 罐罐；50% 損失 50 罐罐 |
| 拿去研究 | 點擊收益 +20%，持續 60 秒          |

---

### 事件 3：貓咪罷工

```text
貓咪們表示罐罐口味太單調，暫時不想工作。
```

| 選項     | 結果               |
| ------ | ---------------- |
| 發放高級罐罐 | -100 罐罐          |
| 開會溝通   | 總產量 -30%，持續 60 秒 |

---

### 事件 4：流浪貓加入

```text
一隻流浪貓聽說這裡有穩定罐罐，想加入帝國。
```

| 選項   | 結果              |
| ---- | --------------- |
| 歡迎加入 | 若未達上限，免費 +1 礦工貓 |
| 拒絕   | +50 罐罐          |

---

### 事件 5：地下水管破裂

```text
地下水管破裂，礦坑暫時無法正常運作。
```

| 選項   | 結果                |
| ---- | ----------------- |
| 立刻修理 | -150 罐罐           |
| 暫時不管 | 礦坑產量 -50%，持續 90 秒 |

---

# 13. 存檔系統設計

## 13.1 SaveData

```csharp
[System.Serializable]
public class SaveData
{
    public double cans;
    public int minerCatCount;

    public List<GridCellSaveData> gridCells;

    public long lastSaveUnixTime;

    public int mineLevel;
    public int dormitoryLevel;
    public int commandCenterLevel;
    public int warehouseLevel;
    public int researchLabLevel;

    public bool hasWarehouse;
    public bool hasResearchLab;
}
```

## 13.2 GridCellSaveData

```csharp
[System.Serializable]
public class GridCellSaveData
{
    public int index;
    public bool isUnlocked;
    public RoomType roomType;
    public int roomLevel;
}
```

## 13.3 存檔方式

MVP 可用：

```text
PlayerPrefs + JSON
```

存檔 key：

```text
UndergroundCatEmpire_SaveData
```

## 13.4 存檔時機

| 時機      | 說明   |
| ------- | ---- |
| 每 10 秒  | 自動存檔 |
| 招募貓咪後   | 立即存檔 |
| 升級房間後   | 立即存檔 |
| 解鎖格子後   | 立即存檔 |
| 建造房間後   | 立即存檔 |
| 應用事件結果後 | 立即存檔 |
| 遊戲關閉時   | 最後存檔 |

---

## 13.5 離線收益

### 計算流程

```text
讀取上次存檔時間
        ↓
取得目前時間
        ↓
計算離線秒數
        ↓
套用離線收益上限
        ↓
離線收益 = 每秒產量 × 有效離線秒數
        ↓
加入罐罐
        ↓
顯示離線收益彈窗
```

### 預設離線收益上限

| 條件      |   上限 |
| ------- | ---: |
| 沒有倉庫    | 1 小時 |
| 倉庫 Lv.1 | 1 小時 |
| 倉庫 Lv.2 | 2 小時 |
| 倉庫 Lv.3 | 4 小時 |

### 防呆規則

* 離線秒數小於 60 秒時，不顯示彈窗。
* 離線秒數不可為負數。
* 若系統時間異常，直接忽略離線收益。
* 離線收益只計算基礎產量，不計算臨時事件 buff。

---

# 14. UI 狀態更新規則

## 14.1 UI 更新時機

| 事件     | 更新內容              |
| ------ | ----------------- |
| 罐罐變動   | TopBar、按鈕可用狀態     |
| 每秒產量變動 | TopBar            |
| 貓咪數量變動 | TopBar、招募按鈕       |
| 房間升級   | 格子 UI、房間詳情、TopBar |
| 格子解鎖   | 地圖格子              |
| 建造房間   | 地圖格子、房間詳情         |
| 事件觸發   | 事件彈窗              |
| 事件結束   | TopBar、房間詳情、按鈕狀態  |

---

## 14.2 按鈕狀態

### 升級按鈕

啟用條件：

```text
房間未滿級 && 罐罐 >= 升級成本
```

### 招募按鈕

啟用條件：

```text
罐罐 >= 招募成本 && 礦工貓數量 < 貓咪上限
```

### 解鎖按鈕

啟用條件：

```text
格子為 Locked && 罐罐 >= 解鎖成本
```

### 建造按鈕

啟用條件：

```text
格子為 Empty && 罐罐 >= 建造成本 && 該房間尚未建造
```

---

# 15. 數字格式化

## 15.1 格式規則

| 數字範圍                    | 顯示    |
| ----------------------- | ----- |
| 0 到 999                 | 123   |
| 1,000 到 999,999         | 1.23K |
| 1,000,000 到 999,999,999 | 1.23M |
| 1,000,000,000 以上        | 1.23B |

## 15.2 顯示範例

|     原始值 | 顯示    |
| ------: | ----- |
|     999 | 999   |
|    1234 | 1.23K |
|   45000 | 45.0K |
| 1200000 | 1.20M |

---

# 16. GameManager 流程

## 16.1 啟動流程

```text
GameManager.Start()
        ↓
SaveManager.Load()
        ↓
若有存檔：套用 SaveData
若無存檔：建立新遊戲資料
        ↓
RoomManager.Initialize()
        ↓
GridManager.Initialize()
        ↓
CatManager.Initialize()
        ↓
ResourceManager.RecalculateProduction()
        ↓
SaveManager.ApplyOfflineReward()
        ↓
UIManager.RefreshAll()
        ↓
EventManager.StartEventTimer()
```

---

## 16.2 Update 流程

```text
GameManager.Update()
        ↓
ResourceManager.Tick(deltaTime)
        ↓
EventManager.Tick(deltaTime)
        ↓
SaveManager.AutoSaveTick(deltaTime)
        ↓
UIManager.RefreshRuntimeTexts()
```

---

# 17. 主要系統 API 草案

## 17.1 ResourceManager

```csharp
public class ResourceManager : MonoBehaviour
{
    public double Cans { get; private set; }
    public double CansPerSecond { get; private set; }
    public double ClickPower { get; private set; }

    public void AddCans(double amount);
    public bool SpendCans(double amount);
    public bool CanAfford(double amount);
    public void OnClickGainCans();
    public void Tick(float deltaTime);
    public void RecalculateProduction();
}
```

---

## 17.2 CatManager

```csharp
public class CatManager : MonoBehaviour
{
    public int MinerCatCount { get; private set; }
    public int CatCapacity { get; private set; }

    public double GetNextRecruitCost();
    public bool CanRecruitMinerCat();
    public void RecruitMinerCat();
    public double GetMinerCatProduction();
    public void RecalculateCatCapacity();
}
```

---

## 17.3 RoomManager

```csharp
public class RoomManager : MonoBehaviour
{
    public RoomState GetRoom(RoomType roomType);
    public bool CanUpgrade(RoomType roomType);
    public void UpgradeRoom(RoomType roomType);
    public double GetRoomUpgradeCost(RoomType roomType);
    public double GetMineProduction();
    public double GetGlobalProductionMultiplier();
    public double GetClickPowerBonus();
    public int GetOfflineRewardCapSeconds();
}
```

---

## 17.4 GridManager

```csharp
public class GridManager : MonoBehaviour
{
    public GridCellState GetCell(int index);
    public bool CanUnlockCell(int index);
    public void UnlockCell(int index);
    public bool CanBuildRoom(int index, RoomType roomType);
    public void BuildRoom(int index, RoomType roomType);
    public int GetNextUnlockCost();
}
```

---

## 17.5 EventManager

```csharp
public class EventManager : MonoBehaviour
{
    public void Tick(float deltaTime);
    public void TriggerRandomEvent();
    public void ResolveEventOption(EventOption option);
    public bool HasActiveEvent();
}
```

---

## 17.6 SaveManager

```csharp
public class SaveManager : MonoBehaviour
{
    public void Save();
    public bool HasSave();
    public SaveData Load();
    public void DeleteSave();
    public void ApplyOfflineReward();
}
```

---

# 18. ScriptableObject 設計

MVP 可以先硬寫資料，但建議房間與事件使用 ScriptableObject，方便調整數值。

## 18.1 RoomData

```csharp
[CreateAssetMenu(menuName = "UndergroundCatEmpire/RoomData")]
public class RoomData : ScriptableObject
{
    public RoomType roomType;
    public string displayName;
    public string description;
    public int maxLevel;
    public double baseUpgradeCost;
    public double buildCost;
    public List<double> levelValues;
}
```

## 18.2 EventData

```csharp
[CreateAssetMenu(menuName = "UndergroundCatEmpire/EventData")]
public class EventData : ScriptableObject
{
    public string eventId;
    public string title;
    [TextArea] public string description;
    public int weight;
    public double minCansRequired;
    public List<EventOptionData> options;
}
```

---

# 19. MVP 測試清單

## 19.1 資源測試

* 點擊按鈕後，罐罐是否增加。
* 每秒產量是否正確增加罐罐。
* 小數產量是否能正常累積。
* 罐罐不足時是否不能消費。

## 19.2 貓咪測試

* 招募後礦工貓數量是否增加。
* 招募成本是否遞增。
* 達到貓咪上限後是否不能招募。
* 宿舍升級後上限是否提高。
* 礦工貓產量是否加入總產量。

## 19.3 房間測試

* 房間升級是否扣除正確罐罐。
* 房間滿級後是否不能升級。
* 礦坑升級後產量是否提升。
* 指揮所升級後倍率是否套用。
* 研究室升級後點擊收益是否提升。

## 19.4 格子測試

* 鎖定格是否能解鎖。
* 解鎖成本是否遞增。
* 空地是否能建造房間。
* 已建造格子是否不能重複建造。
* 每種房間是否只能建造一次。

## 19.5 事件測試

* 事件是否在 90 秒後觸發。
* 事件是否不會同時出現多個。
* 每個事件選項是否能產生正確結果。
* 暫時倍率是否會在時間結束後恢復。
* 事件彈窗關閉後 UI 是否正常。

## 19.6 存檔測試

* 關閉遊戲後罐罐是否保留。
* 房間等級是否保留。
* 格子解鎖狀態是否保留。
* 已建造房間是否保留。
* 礦工貓數量是否保留。
* 離線收益是否正確計算。
* 離線收益是否受到倉庫上限限制。

---

# 20. 開發階段規劃

## Phase 0：專案骨架

完成：

* MainScene
* Canvas 基礎 UI
* Manager 物件
* 資料夾結構
* 基礎按鈕測試

完成標準：

```text
專案可啟動，主畫面可顯示基本 UI。
```

---

## Phase 1：資源系統

完成：

* 罐罐數值
* 點擊收益
* 每秒收益
* TopBar 顯示

完成標準：

```text
玩家可以點擊取得罐罐，也可以看到自動收益增加。
```

---

## Phase 2：地下格子基地

完成：

* 3x3 格子生成
* 格子狀態顯示
* 點擊格子
* 房間詳情面板

完成標準：

```text
玩家可以看到基地，並點擊不同格子查看資訊。
```

---

## Phase 3：房間升級

完成：

* 礦坑升級
* 宿舍升級
* 指揮所升級
* 升級成本與滿級邏輯

完成標準：

```text
玩家可以花罐罐升級房間，升級後數值會改變。
```

---

## Phase 4：貓咪招募

完成：

* 礦工貓招募
* 招募成本遞增
* 貓咪上限
* 貓咪產量

完成標準：

```text
玩家可以招募礦工貓，礦工貓會提高每秒產量。
```

---

## Phase 5：解鎖與建造

完成：

* 解鎖鎖定格
* 空地建造房間
* 倉庫
* 研究室

完成標準：

```text
玩家可以擴張基地，並建造新的功能房間。
```

---

## Phase 6：存檔與離線收益

完成：

* SaveData
* PlayerPrefs JSON 存檔
* 自動存檔
* 讀檔
* 離線收益

完成標準：

```text
玩家離開遊戲後再回來，進度會保留，並可取得離線收益。
```

---

## Phase 7：隨機事件

完成：

* 事件計時器
* 事件彈窗
* 事件選項
* 事件結果
* 臨時倍率效果

完成標準：

```text
玩家會定期遇到事件，並透過選項影響遊戲狀態。
```

---

## Phase 8：MVP 打磨

完成：

* 數字格式化
* 按鈕灰階
* 點擊浮動文字
* 房間選取效果
* 基礎音效
* UI 排版修正

完成標準：

```text
遊戲具備基本完成度，可以交給其他人試玩。
```

---

# 21. MVP 驗收標準

MVP 完成時，遊戲必須符合以下條件：

```text
1. 玩家可以點擊取得罐罐。
2. 玩家可以自動獲得罐罐。
3. 玩家可以看到 3x3 地下基地格子。
4. 玩家可以升級礦坑、宿舍、指揮所。
5. 玩家可以招募礦工貓。
6. 玩家可以解鎖新格子。
7. 玩家可以建造倉庫與研究室。
8. 玩家會遇到至少 5 種隨機事件。
9. 玩家可以關閉遊戲後保留進度。
10. 玩家離線後可以取得收益。
11. 玩家在前 10 分鐘內能明確感受到成長。
```

---

# 22. 後續擴充方向

MVP 完成後，可以依序擴充：

## 22.1 多種貓咪職業

| 職業  | 功能            |
| --- | ------------- |
| 工程貓 | 降低房間升級成本      |
| 偵查貓 | 增加事件獎勵        |
| 廚師貓 | 提高全局效率        |
| 懶惰貓 | 低產量，但偶爾觸發幸運事件 |

## 22.2 多資源系統

| 資源 | 用途          |
| -- | ----------- |
| 罐罐 | 基礎貨幣        |
| 紙箱 | 建造與研究       |
| 貓毛 | 特殊升級        |
| 威望 | Prestige 重生 |

## 22.3 任務系統

任務範例：

* 招募 10 隻礦工貓。
* 礦坑升到 Lv.5。
* 第一次解鎖新格子。
* 累積 10K 罐罐。

## 22.4 Prestige 系統

中後期可加入「建立分基地」或「貓皇加冕」作為重生系統。

重生後：

* 重置罐罐、房間、貓咪。
* 獲得永久倍率。
* 解鎖新科技。

---

# 23. 開發優先級

## P0：一定要完成

* 資源系統
* 房間升級
* 貓咪招募
* 地下格子
* 存檔
* 離線收益

## P1：MVP 需要

* 解鎖格子
* 建造房間
* 隨機事件
* 數字格式化
* 按鈕狀態

## P2：有時間再做

* 音效
* 浮動文字
* 簡單動畫
* 更多事件
* 更多房間

---

# 24. 風險與對策

| 風險     | 說明              | 對策                    |
| ------ | --------------- | --------------------- |
| 數值膨脹太快 | 放置遊戲容易失控        | 先限制房間等級與內容量           |
| UI 變複雜 | 系統越加越多，畫面會亂     | MVP 只做單一詳情面板          |
| 存檔壞掉   | 版本更新可能導致資料不相容   | SaveData 加 version 欄位 |
| 事件太干擾  | 太常跳事件會煩         | 事件間隔先設 90 秒，可調整       |
| 遊戲前期太慢 | 玩家無感會離開         | 前 10 分鐘升級節奏要快         |
| 美術卡住   | 低美術專案仍可能被 UI 卡住 | 先用灰階方塊與文字完成           |

---

# 25. 建議第一版開發順序

```text
1. 建立 MainScene 與 UI 骨架
2. 實作 ResourceManager
3. 實作 3x3 GridManager
4. 實作 RoomManager
5. 實作房間升級
6. 實作 CatManager
7. 實作解鎖與建造
8. 實作 SaveManager
9. 實作離線收益
10. 實作 EventManager
11. 做 UI 打磨
12. 做第一次完整測試
```

---

# 26. MVP 完成定義

當玩家可以完成以下流程時，即視為 MVP 完成：

```text
開啟遊戲
→ 點擊取得罐罐
→ 升級罐罐礦坑
→ 招募礦工貓
→ 升級貓咪宿舍
→ 解鎖新格子
→ 建造紙箱研究室
→ 遇到隨機事件
→ 關閉遊戲
→ 重新開啟遊戲
→ 進度保留並取得離線收益
```

這就是《地下貓貓帝國》MVP 的完整系統設計基準。
