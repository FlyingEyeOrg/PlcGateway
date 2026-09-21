using System;
using System.ComponentModel;

namespace PlcGateway.Drivers
{
    /// <summary>
    /// 转换器错误码（旧命名空间，已过时）
    /// </summary>
    [Obsolete("请改用 PlcGateway.Converters.ConverterErrorCode。此类型将在 3.0 版本移除。")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static class ErrorCode
    {
        public const string SELF_CONVERTER_TYPE_MISMATCH =
            PlcGateway.Converters.ConverterErrorCode.SELF_CONVERTER_TYPE_MISMATCH;

        public const string BYTE_ARRAY_CONVERTER_UNSUPPORTED_TYPE =
            PlcGateway.Converters.ConverterErrorCode.BYTE_ARRAY_CONVERTER_UNSUPPORTED_TYPE;

        public const string SIZE_OF_UNSUPPORTED_TYPE =
            PlcGateway.Converters.ConverterErrorCode.SIZE_OF_UNSUPPORTED_TYPE;
    }
}
