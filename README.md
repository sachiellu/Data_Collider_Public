# Data Relay Layer (Public)

### Stabilizing heterogeneous data before it enters core systems

**在資料進入核心系統之前，穩定處理異構資料。**

A pre-import processing engine designed to handle unstable and heterogeneous Excel / CSV data formats **before** data enters core systems (e.g. ERP). This repository publishes the **public protocol layer**: contracts, shared models, and the technical specification—**not** the full private inference kernel.

[![Status](https://img.shields.io/badge/Status-MVP--protocol-orange)]()
[![License](https://img.shields.io/badge/License-Proprietary-red)](./LICENSE)

## Key features

- **Format fingerprinting**: SHA-256–based schema identification for recurring imports.
- **Arithmetic relation detection**: deterministic checks such as **|A×B−C| ≤ ε** (tunable tolerance).
- **Spatial association**: coordinate-based weighted mapping between columns (spatial gravity).
- **Human-in-the-loop**: validation workflow with adaptive rule accumulation (see design spec).

---

## 專案核心：跨領域數據邏輯自動配對轉譯器

本專案要處理的是：**在欄位名稱與版面不可靠時，仍能把「商業上該成立的數量關係」收斂回可用的語意結構。**

作法上強調 **可重現的規則與證據**（算術閉環、版面／座標線索、格式指紋與累積規則），而不是黑箱機率猜測。目標是降低 ERP／legacy 導入時對「人工對齊」與「硬編碼對欄位名」的依賴。

**完整工程設計與處理細節：** [DESIGN_SPEC.md](./DESIGN_SPEC.md)

---

## 倉庫範圍（Scope）

本倉庫為 **Data Relay / Data Collider** 的**公開協議與規格**層，目前包含：


| 內容                 | 說明                                                    |
| ------------------ | ----------------------------------------------------- |
| **Abstractions**   | 資料粒子模型（如 `RawDataUnit`）與關係解析契約（如 `IRelationResolver`） |
| **Specifications** | 異構資料轉譯與前處理流程之設計說明（見 `DESIGN_SPEC.md`）                 |


下列項目屬於**私有核心或其他產物**，**不在本倉庫提供**（避免與本倉庫實際內容不一致）：

- 高效能算術碰撞引擎實作（例如生產級 `LogicSolver`）
- 大規模、含權重與版次的規則／指紋資料庫（「DNA」庫）
- 與特定客戶或內部系統的整合程式碼

若後續調整公開邊界，請同步更新本段與目錄結構。

---

## 技術棧（參考）

- .NET 9 / C#
- Excel / CSV 解析（於完整產品或私有倉庫中實作）
- 規則式推斷與可觀測 pipeline（見設計文件）

---

## 產權與授權

> **Data Relay Layer Protocol** 由 **呂紹瑜 (Shao-Yu, Lu)** 於 2026 年 4 月原創開發。  
> 使用、商業實作或衍生利用條件以本倉庫 **[LICENSE](./LICENSE)** 為準；需其他授權請聯繫著作權人。

本 README 中的聲明不取代 `LICENSE` 全文。

---

Architecture · DataRelay · DotNet · SystemDesign · Pre-import