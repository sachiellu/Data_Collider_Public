# Data Relay Layer (Public)

### Stabilizing Heterogeneous Data Before Core System Entry
**透過結構語意對齊，重建異構資料的可用性。**

Data Relay Layer 是一個資料導入前處理引擎，設計用於處理格式不穩定、語意隨機變動的外部異構資料（如 Excel 或 CSV）。本專案定位於資料進入 ERP 或核心系統之前的緩衝轉譯層，將混亂的原始數據收斂為「中立的中間粒子表示」。

> 本專案以 工程優先(engineering-first approach) 為設計原則，所有規格皆以可實作性（implementability）為約束，而非純概念模型。部分模組仍處於 prototype / research-validation 階段，核心資料結構與處理流程優先完成定義。

> 本倉庫發布的是公開協議層（Public Protocol Layer），包含核心開發契約、共享模型與技術規格書，不包含私有的推斷核心馬達。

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
| 每次格式變動即需重寫代碼或 Mapping，依賴人工複製貼上 | 建立與標籤字面低耦合的轉譯協議，透過物理規律與指紋識別用於提升資料對齊的一致性與可解釋性 |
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

## 核心優勢：在地化與物理確定性 (Privacy & Determinism)

與主流的機率型 AI (LLM) 解決方案不同，本系統採用 **「物理算術推斷」**：

*   **Zero-Cloud Dependency**: 核心轉譯馬達完全在地端執行，100% 確保企業原始資料（如報價、供應商機密）不離開內網。
*   **Zero-LLM Overhead**: 不依賴大型語言模型，無 API 訂閱成本，從根本消除模型幻覺 (Hallucination) 導致的數據錯誤。
*   **Extreme Performance**: 透過 C# 進行二進制流與算術碰撞運算，識別速度較雲端 AI 方案具備數量級的領先。

*   **註:此約束為設計假設（design assumption），並非絕對保證，實際效能取決於資料規模與執行環境。
*   **Tip:These constraints are design assumptions rather than absolute guarantees, and are subject to workload and environment limitations.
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