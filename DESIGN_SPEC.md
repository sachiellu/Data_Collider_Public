# Data Relay Layer — Design Specification

> 本文件為異構資料導入前處理層的工程設計說明（可隨實作迭代增補章節編號）。

---

## 產權與開發聲明

本邏輯（Data Relay Layer Protocol）由呂紹瑜於 2026 年 4 月 6 日原創開發。未經授權，禁止任何形式的商業實作、AI 訓練或衍生開發。詳見本倉庫根目錄 `[LICENSE](./LICENSE)`。

---

## 0. 文件目的

本文件描述「資料導入前處理層（Pre-Import Processing Layer）」的設計思路與實作方向。

**目標：**

- 降低外部資料（特別是 Excel / CSV）在格式不穩定情況下的導入成本
- 減少對固定欄位名稱與位置的依賴
- 在不修改既有系統的前提下，提高導入穩定性
- 針對實務中常見的資料混亂情境，提供可維護、可擴充的工程解法

---

## 1. 問題定義（Problem Statement）

### 1.1 結構不固定問題

常見情境：

- 資料區塊起始列不固定
- 欄位順序可能變動
- 表頭可能存在多列或空白列
- 凍結視窗導致 header 偏移
- 同一份文件不同批次格式略有差異

### 1.2 語義不一致問題

同一概念可能有多種命名方式，例如：

- MATNR / ima01 / 品號 / ItemCode
- Qty / 數量 / 數目
- Price / 單價 / UnitPrice

在某些情況下：

- 欄位名稱為亂碼
- 使用內部代碼
- 完全沒有標題列

**語義衝突（格式歧義）**：外觀相同的資料型態（例如固定長度的數字字串）可能對應多種業務語意（日期、統一編號、流水號等），需依欄位脈絡與佐證規則排解。

### 1.3 跨檔案分散問題

相關資料可能分散於多個檔案，例如：

- 檔案 A：料號與品名
- 檔案 B：單價
- 檔案 C：金額

此時可能出現：

- 無明確 Join Key
- 欄位名稱不一致
- 行數不一致

---

## 2. 設計目標（Design Goals）

### 2.1 非侵入式（Non-Invasive）

不修改既有 ERP / 系統資料結構；在資料進入核心系統之前，增加一層前處理邏輯。

### 2.2 降低人工 Mapping 成本

希望減少：每次格式變動都重新調整 mapping、手動指定欄位位置、依賴固定表頭名稱、重複設定相同格式。

### 2.3 可逐步累積規則

系統需能記錄已處理過的格式特徵；再次遇到相同格式時，直接載入既有 mapping，不重新分析整份檔案。

### 2.4 可觀察與可調整

當自動判斷結果不確定時：允許人工介入修正、記錄修正結果、下次自動套用。

---

## 3. 核心識別機制（Core Mechanisms）

### 3.1 文件指紋辨識（Format Fingerprinting）

從檔案中提取特徵：欄位數量、欄位型別分布（文字 / 數值）、表頭列內容、欄位相對位置；序列化後計算 Hash（例如 SHA-256）。

**流程概念：** Header Pattern → Serialize → Hash → Lookup Rule

**目的：** 格式識別、避免重複設定 mapping、加快重複導入流程。

### 3.2 算術關係驗證（Arithmetic Relation Detection）

針對數值型欄位，檢查是否存在穩定數學關係，例如：Quantity × UnitPrice ≈ Amount。

**判斷條件：** | A × B − C | ≤ ε（ε 為誤差容忍值，用於四捨五入或小數差異。）

### 3.3 座標關聯推斷（Spatial Association）

資料欄位在表格中的相對位置通常具有慣性（例如品名在數量左側、單位緊鄰數量）。作法：先以數值關係鎖定核心欄位，再以該欄為中心，對周邊欄位依距離與方向計算權重。

---

## 4. 資料處理流程（Processing Pipeline）

1. 讀取檔案
2. 展開合併儲存格（merge normalization）
3. 偵測 header 起始列
4. 嘗試匹配既有格式指紋
5. 若未命中，執行推斷流程
6. 建立欄位語義候選
7. 計算信心值（confidence score）
8. 若低於門檻，交由人工確認
9. 儲存 mapping 與新指紋

---

## 5. 技術處理細節（Implementation Notes）

### 5.1 Header 偵測（Offset Detection）

對前 N 列計算 `density[row] = non_empty_cells / total_cells`；取第一個 `density[row] > threshold` 的列作為 header 候選。

### 5.2 合併儲存格處理（Merge Normalization）

對每個 merged range：取左上角儲存格值，填入範圍內所有儲存格。

### 5.3 數值型別推斷（Numeric Classification）

對每個欄位計算：平均值、標準差、唯一值比例、字串長度分布等。例：若 uniqueness_ratio 高且長度穩定，可候選為 identifier。

### 5.4 算術搜尋控制（Search Guard）

若數值欄過多，先縮小候選集合再進行關係搜尋，避免暴力窮舉造成效能問題。

### 5.5 執行時間控制（Timeout）

若處理逾時，停止推斷並 fallback 至人工模式。

### 5.6 記錄與除錯（Logging）

每次處理記錄：file id、偵測到的 header row、candidate relations、selected mapping、processing time，以確保問題可重現。

---

## 6. 總結（Summary）

**假設問題：** 外部資料格式不穩定、欄位名稱不可靠、文件可能持續變動。

**處理方向：** 穩定的資料轉換層、可重複使用的 mapping 規則、人工介入與修正能力。

---

© 2026 呂紹瑜 (Shao-Yu, Lu). All rights reserved.