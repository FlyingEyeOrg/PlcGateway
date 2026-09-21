using System;
using System.ComponentModel;
using PlcGateway.Converters;

namespace PlcGateway.Core.Converter
{
    /// <summary>
    /// 类型转换器（旧名称，已过时）
    /// </summary>
    [Obsolete("请改用 PlcGateway.Converters.UnsafeCast。此类型将在 3.0 版本移除。")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static class SelfConverter
    {
        /// <summary>
        /// 将值按位重新解释为目标类型（要求类型完全一致）
        /// </summary>
        public static TTarget ToSelf<TSource, TTarget>(TSource value)
        {
            return UnsafeCast.Reinterpret<TSource, TTarget>(value);
        }
    }
}
