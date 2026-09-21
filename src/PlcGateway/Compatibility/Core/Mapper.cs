using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace PlcGateway.Core
{
    /// <summary>
    /// 一对多双向映射器（旧名称，已过时）
    /// </summary>
    [Obsolete("请改用 PlcGateway.Core.OneToManyMapper<TKey, TValue>。此类型将在 3.0 版本移除。")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public class Mapper<TKey, TValue> : OneToManyMapper<TKey, TValue>
        where TKey : notnull
        where TValue : notnull
    {
    }
}
