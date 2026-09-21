using System;
using System.ComponentModel;
using System.Text;

namespace PlcGateway.Drivers.Converter
{
    /// <summary>
    /// 字节转换器（旧命名空间，已过时）
    /// </summary>
    [Obsolete("请改用 PlcGateway.Converters.ByteArrayConverter<TTarget>。此类型将在 3.0 版本移除。")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static class ByteArrayConverter<TTarget>
    {
        /// <summary>
        /// 字节数组到目标类型的转换委托
        /// </summary>
        public static readonly Func<byte[], Encoding?, TTarget> Convert =
            PlcGateway.Converters.ByteArrayConverter<TTarget>.Convert;
    }
}
