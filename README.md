# Data Relay Layer (Public)

### Stabilizing Heterogeneous Data Before Core System Entry
**透過結構語意對齊，重建異構資料的可用性。**

Data Relay Layer 是一個資料導入前處理引擎，設計用於處理格式不穩定、語意隨機變動的外部異構資料（如 Excel 或 CSV）。本專案定位於資料進入 ERP 或核心系統之前的緩衝轉譯層，將混亂的原始數據收斂為「中立的中間粒子表示」。

本倉庫發布的是公開協議層（Public Protocol Layer），包含核心開發契約、共享模型與技術規格書，不包含私有的推斷核心馬達。

[![Status](https://img.shields.io/badge/Status-MVP--protocol-orange)]()
[![License](https://img.shields.io/badge/License-Proprietary-red)](./LICENSE)

---

## 這是在解決什麼？（問題定義）

在實際企業環境中，收到的報表格式經常隨機變動，導致自動化流程失效。常見狀況包括：

- **資料起始位置不固定**：受說明文字或空列干擾，資料區塊隨機偏移。
- **欄位順序隨機變動**：同一意義的欄位在不同批次檔案中位置不一。
- **表頭結構不規範**：存在多列冗餘、夾雜空白或合併儲存格。
- **讀取與視覺不一致**：受 Excel 凍結窗格或隱藏欄位影響，造成自動化讀取座標錯位。
- **標籤語意衝突**：長相一致的數據（如 8 碼數字）可能同時代表日期、統編或編號。

---

## 傳統做法 vs 本專案方向

| 傳統做法 | 本專案方向 |
|----------|------------|
| 每次格式變動即需重寫代碼或 Mapping，依賴人工複製貼上 | 建立與標籤字面低耦合的轉譯協議，透過物理規律與指紋識別尋求數據的確定性 |
| 難以解釋推論邏輯，出錯後除錯成本高 | 提供可追溯的推論證據（Confidence Score），並透過人工補位（HITL）持續優化 |

---

## 核心能力 (Key Features)

詳細技術定義與流程見 [DESIGN_SPEC.md](./DESIGN_SPEC.md)。

- **Format fingerprinting (格式指紋)**
  建立結構識別碼，讓相同格式的重複匯入可被自動識別，無需重複設定。

- **Arithmetic relation detection (算術關係驗證)**
  利用 |A×B−C| ≤ ε 等物理約束，在不只依賴標籤名稱的前提下判定語意角色。

- **Spatial association (空間位置推斷)**
  以數值關係形成的錨點為中心，利用座標距離與鄰域權重，自動識別鄰近的文字欄位。

- **Human-in-the-loop (人工校準)**
  信心分值低於閾值時引導人工確認，並將結果回寫為可重用的規則與指紋關聯。

---

## 倉庫範圍 (Scope)

本倉庫為 Data Relay Protocol 的公開協議層：

| 內容 | 說明 |
| :--- | :--- |
| **Abstractions** | 資料粒子模型 (`RawDataUnit`) 與關係解析契約 (`IRelationResolver`) |
| **Specifications** | 異構資料轉譯與前處理流程詳細設計說明 (見 [DESIGN_SPEC.md](./DESIGN_SPEC.md)) |

**下列項目屬於私有核心，不在本倉庫提供：**
- 高效能算術碰撞窮舉引擎實作 (Production-grade LogicSolver)
- 規模化、具備加權分值的大廠技術標籤資料庫 (DNA Registry)
- 特定客戶端系統之整合代碼

---

## 技術棧 (Technical Stack)

- **Language**: .NET 9 / C#
- **Logic**: Rule-based & Constraint-driven Inference Pipeline
- **Data Ingestion**: Excel / CSV Ingestion (Implementation in Private Repo)

---

## 產權與授權 (Proprietary Notice)

> **Data Relay Layer Protocol 由 呂紹瑜 (Shao-Yu, Lu) 於 2026 年 4 月原創開發。**  
> 使用、商業實作或衍生利用條件以本倉庫 [LICENSE](./LICENSE) 為準；詳細授權請聯繫著作權人。

---
Architecture · DataRelay · DotNet9 · SystemDesign · Pre-import