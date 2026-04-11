namespace NeutralData.Relay.Interfaces
{
    /// <summary>
    /// 邏輯解析器介面。
    /// 所有算術閉環（如 A * B = C）都必須遵循此契約。
    /// </summary>
    public interface IRelationResolver
    {
        string ResolverName { get; }

        /// <summary>
        /// 給入一組數據，判定其是否符合商業規律。
        /// </summary>
        /// <param name="values">待測試的數值集合</param>
        /// <returns>信心分數 (0.0 ~ 1.0)</returns>
        double Resolve(double[] values);
    }
}