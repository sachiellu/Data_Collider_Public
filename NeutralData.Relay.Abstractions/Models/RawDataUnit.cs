namespace NeutralData.Relay.Models
{
    /// <summary>
    /// 代表 Excel/CSV 中的一個原始粒子。
    /// 我們不看它叫什麼欄位，我們只看它的座標與內容特徵。
    /// </summary>
    public class RawDataUnit
    {
        public int X { get; set; }           // 橫向座標 (Column)
        public int Y { get; set; }           // 縱向座標 (Row)
        public string? RawValue { get; set; } // 原始字串內容

        // 物理特徵：嘗試解析後的數值。如果不是數字則為 null
        public double? NumericValue { get; set; }

        // 語義特徵：初步判定它是哪種型別 (例如: Digit, String, Date, VAT_ID)
        public string? DetectedType { get; set; }
    }
}