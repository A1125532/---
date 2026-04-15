# 期末專題 - 水果記憶配對遊戲

這是一個使用 **C# Windows Forms（.NET Framework 4.7.2）** 製作的桌面小遊戲。  
玩家需要在 20 張卡牌中找出 10 組相同的水果圖片，並在最少翻牌次數或最短時間內完成配對。

## 專案簡介

本專案實作了一款經典「記憶翻牌」玩法，具備以下特色：

- **隨機洗牌**：每次開局重新分配 10 組水果位置。
- **即時狀態顯示**：顯示用時/倒數、完成組數、翻牌次數。
- **雙模式遊玩**：
  - 一般模式：正向計時，直到完成全部配對。
  - 限時挑戰：60 秒倒數，時間到即結束。
- **結束後快速重開**：可按下「再來一次」或「限時挑戰」重新開始。

---

## 技術與環境

- 語言：`C#`
- UI 框架：`Windows Forms`
- 目標框架：`.NET Framework 4.7.2`
- 開發工具：`Visual Studio 2022`（`.sln` 格式版本 12，VS17）

---

## 專案結構

```text
期末專題/
├─ 期末專題.sln                  # Visual Studio 方案檔
├─ README.md                     # 專案說明文件（本檔）
└─ 期末專題/
   ├─ 期末專題.csproj            # C# WinForms 專案設定
   ├─ Program.cs                 # 應用程式進入點
   ├─ Form1.cs                   # 主要遊戲邏輯
   ├─ Form1.Designer.cs          # 表單與控制項配置
   ├─ Form1.resx                 # 表單資源（含 ImageList 內容）
   ├─ App.config                 # 執行環境設定
   └─ Properties/
      ├─ AssemblyInfo.cs
      ├─ Resources.resx
      ├─ Resources.Designer.cs
      ├─ Settings.settings
      └─ Settings.Designer.cs
```

> `bin/`、`obj/`、`.vs/` 為編譯或 IDE 產生內容，不屬於主要遊戲邏輯。

---

## 遊戲規則

1. 版面共有 20 張卡牌（5 欄 x 4 列），對應 10 組水果圖。
2. 每次可翻兩張卡牌：
   - 若圖案相同，保留翻開狀態，完成組數 +1。
   - 若圖案不同，短暫顯示後自動蓋回。
3. 全部 10 組配對成功即通關。
4. 限時模式下，倒數 60 秒歸零時遊戲結束。

---

## 主要功能說明

### 1) 卡牌指派與洗牌

在 `Form1.cs` 中，透過 `AssignImages()` 建立 `[1..10]` 各兩份的清單後進行隨機排序，再把結果指派到每個 `PictureBox`：

- `assignments`：`Dictionary<PictureBox, int>`，記錄每張卡片對應的水果索引。
- 所有卡片初始顯示背面圖（`imageList1.Images[0]`）。
- 使用 `Tag = "covered"` 標記未翻開狀態。

### 2) 翻牌與比對流程

`PictureBox_Click()` 是核心互動事件：

- 防重入：`isChecking == true` 時忽略額外點擊，避免狀態錯亂。
- 首張翻牌：記錄至 `firstClicked`。
- 次張翻牌：記錄至 `secondClicked`，開始比對。
- 比對成功：
  - `matchCount++`，更新完成組數顯示。
  - 若 `matchCount == 10`，停止計時並顯示通關訊息。
- 比對失敗：
  - 使用 `Task.Delay(300)` 延遲 0.3 秒後將兩張牌蓋回。

### 3) 計時與模式切換

`GameTimer_Tick()` 依模式做不同處理：

- **一般模式**（`isTimeAttack == false`）  
  以 `DateTime.Now - startTime` 顯示經過時間（`MM:SS`）。
- **限時模式**（`isTimeAttack == true`）  
  每秒遞減 `remainSeconds`，顯示倒數；倒數到 0 後結束遊戲。

### 4) 重開與限時挑戰按鈕

- `button1_Click`（再來一次）：
  - 重置統計資料（配對數、翻牌次數、時間）
  - 重新洗牌並開始新局
- `button2_Click`（限時挑戰）：
  - 切換為限時模式（60 秒）
  - 重置狀態後重新開局

---

## UI 介面設計

表單由 `Form1.Designer.cs` 定義，主要元件如下：

- `pictureBox1 ~ pictureBox20`：20 張遊戲卡牌
- `imageList1`：包含背面圖與 10 種水果圖
- `label1/label2`：用時或倒數顯示
- `label3/label4`：完成配對組數
- `label5/label6`：翻牌次數
- `button1`：再來一次
- `button2`：限時挑戰

---

## 如何執行

### 使用 Visual Studio

1. 以 Visual Studio 開啟 `期末專題.sln`
2. 確認啟動專案為 `期末專題`
3. 選擇 `Debug | Any CPU`
4. 按 `F5` 執行

### 執行檔位置（Debug）

編譯後可在下列位置找到輸出：

`期末專題\bin\Debug\期末專題.exe`

---

## 程式流程概觀

1. `Program.Main()` 啟動 `Form1`
2. `Form1` 建構子初始化狀態並呼叫 `AssignImages()`
3. 玩家點擊卡牌觸發 `PictureBox_Click()`
4. `GameTimer_Tick()` 每秒更新計時/倒數
5. 遊戲結束後顯示操作按鈕，使用者可重新開始

---

## 可延伸方向（建議）

- 新增多種難度（格子數、倒數秒數）
- 增加音效與配對動畫
- 加入最佳紀錄（最少翻牌、最短時間）
- 支援多主題圖片（水果、動物、交通工具）
- 把遊戲邏輯拆分成獨立類別，提高可測試性

---

## 授權與用途

本專案目前偏向課程練習與展示用途。  
若要對外發布，建議再補上正式授權條款（例如 MIT License）。
