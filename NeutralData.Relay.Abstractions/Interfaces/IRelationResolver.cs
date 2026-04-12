namespace NeutralData.Relay.Interfaces
{
    public interface IRelationResolver
    {
        string ResolverName { get; }

        /// <summary>
        /// 指明此解析器需要多少個參數進行運算（例如：A*B=C 為 3；A*B*(1+K)=C 為 4）。
        /// </summary>
        int RequiredArgumentCount { get; }

        double Resolve(double[] values);
    }
}