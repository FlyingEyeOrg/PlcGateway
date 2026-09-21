using PlcGateway.Core.Exceptions;
using System.Runtime.CompilerServices;
using static PlcGateway.Converters.ConverterErrorCode;

namespace PlcGateway.Converters
{
    public static class UnsafeCast
    {
        public static TTarget Reinterpret<TSource, TTarget>(TSource value)
        {
            if (typeof(TSource) != typeof(TTarget))
            {
                throw new BusinessException(
                    message: $"Cannot convert from '{typeof(TSource).Name}' to '{typeof(TTarget).Name}'. Types must be identical.",
                    code: SELF_CONVERTER_TYPE_MISMATCH,
                    details: $"Source: {typeof(TSource).FullName} | Target: {typeof(TTarget).FullName} | Assembly: {typeof(TSource).Assembly.GetName().Name}");
            }

            return Unsafe.As<TSource, TTarget>(ref Unsafe.AsRef(in value));
        }
    }
}