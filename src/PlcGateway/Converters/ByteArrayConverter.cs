using PlcGateway.Converters;
using PlcGateway.Core.Exceptions;
using PlcGateway.Drivers.Inovance.Data;
using System;
using System.Text;
using static PlcGateway.Converters.ConverterErrorCode;
using BeckhoffData = PlcGateway.Drivers.Beckhoff.Data;
using InovanceData = PlcGateway.Drivers.Inovance.Data;

namespace PlcGateway.Converters
{
    /// <summary>
    /// 字节转换器
    /// </summary>
    /// <typeparam name="TTarget">需要转换到指定的目标类型</typeparam>
    public static class ByteArrayConverter<TTarget>
    {
        public static readonly Func<byte[], Encoding?, TTarget> Convert = CreateConverter();

        private static Func<byte[], Encoding?, TTarget> CreateConverter()
        {
            if (typeof(TTarget) == typeof(bool))
                return (bytes, _) => UnsafeCast.Reinterpret<bool, TTarget>(BitConverter.ToBoolean(bytes, 0));

            if (typeof(TTarget) == typeof(sbyte))
                return (bytes, _) => UnsafeCast.Reinterpret<sbyte, TTarget>((sbyte)bytes[0]);

            if (typeof(TTarget) == typeof(byte))
                return (bytes, _) => UnsafeCast.Reinterpret<byte, TTarget>(bytes[0]);

            if (typeof(TTarget) == typeof(short))
                return (bytes, _) => UnsafeCast.Reinterpret<short, TTarget>(BitConverter.ToInt16(bytes, 0));

            if (typeof(TTarget) == typeof(ushort))
                return (bytes, _) => UnsafeCast.Reinterpret<ushort, TTarget>(BitConverter.ToUInt16(bytes, 0));

            if (typeof(TTarget) == typeof(int))
                return (bytes, _) => UnsafeCast.Reinterpret<int, TTarget>(BitConverter.ToInt32(bytes, 0));

            if (typeof(TTarget) == typeof(uint))
                return (bytes, _) => UnsafeCast.Reinterpret<uint, TTarget>(BitConverter.ToUInt32(bytes, 0));

            if (typeof(TTarget) == typeof(long))
                return (bytes, _) => UnsafeCast.Reinterpret<long, TTarget>(BitConverter.ToInt64(bytes, 0));

            if (typeof(TTarget) == typeof(ulong))
                return (bytes, _) => UnsafeCast.Reinterpret<ulong, TTarget>(BitConverter.ToUInt64(bytes, 0));

            if (typeof(TTarget) == typeof(float))
                return (bytes, _) => UnsafeCast.Reinterpret<float, TTarget>(BitConverter.ToSingle(bytes, 0));

            if (typeof(TTarget) == typeof(double))
                return (bytes, _) => UnsafeCast.Reinterpret<double, TTarget>(BitConverter.ToDouble(bytes, 0));

            if (typeof(TTarget) == typeof(string))
                return (bytes, encoding) => UnsafeCast.Reinterpret<string, TTarget>((encoding ?? Encoding.UTF8).GetString(bytes).TrimEnd('\0'));

            #region 倍福专有数据类型
            if (typeof(TTarget) == typeof(BeckhoffData.AdsDate))
                return (bytes, _) => UnsafeCast.Reinterpret<BeckhoffData.AdsDate, TTarget>((BeckhoffData.AdsDate)BitConverter.ToUInt32(bytes, 0));

            if (typeof(TTarget) == typeof(BeckhoffData.AdsDateTime))
                return (bytes, _) => UnsafeCast.Reinterpret<BeckhoffData.AdsDateTime, TTarget>((BeckhoffData.AdsDateTime)BitConverter.ToUInt32(bytes, 0));

            if (typeof(TTarget) == typeof(BeckhoffData.AdsDateTimeOfDay))
                return (bytes, _) => UnsafeCast.Reinterpret<BeckhoffData.AdsDateTimeOfDay, TTarget>((BeckhoffData.AdsDateTimeOfDay)BitConverter.ToUInt32(bytes, 0));

            if (typeof(TTarget) == typeof(BeckhoffData.AdsLongDate))
                return (bytes, _) => UnsafeCast.Reinterpret<BeckhoffData.AdsLongDate, TTarget>((BeckhoffData.AdsLongDate)BitConverter.ToUInt64(bytes, 0));

            if (typeof(TTarget) == typeof(BeckhoffData.AdsLongDateTime))
                return (bytes, _) => UnsafeCast.Reinterpret<BeckhoffData.AdsLongDateTime, TTarget>((BeckhoffData.AdsLongDateTime)BitConverter.ToUInt64(bytes, 0));

            if (typeof(TTarget) == typeof(BeckhoffData.AdsLongDateTimeOfDay))
                return (bytes, _) => UnsafeCast.Reinterpret<BeckhoffData.AdsLongDateTimeOfDay, TTarget>((BeckhoffData.AdsLongDateTimeOfDay)BitConverter.ToUInt64(bytes, 0));

            if (typeof(TTarget) == typeof(BeckhoffData.AdsLongTime))
                return (bytes, _) => UnsafeCast.Reinterpret<BeckhoffData.AdsLongTime, TTarget>((BeckhoffData.AdsLongTime)BitConverter.ToUInt64(bytes, 0));

            if (typeof(TTarget) == typeof(BeckhoffData.AdsTime))
                return (bytes, _) => UnsafeCast.Reinterpret<BeckhoffData.AdsTime, TTarget>((BeckhoffData.AdsTime)BitConverter.ToUInt32(bytes, 0));
            #endregion

            #region 汇川专有数据类型
            if (typeof(TTarget) == typeof(InovanceData.Bits8))
                return (bytes, _) => UnsafeCast.Reinterpret<InovanceData.Bits8, TTarget>((Bits8)bytes[0]);

            if (typeof(TTarget) == typeof(InovanceData.Bits16))
                return (bytes, _) => UnsafeCast.Reinterpret<InovanceData.Bits16, TTarget>((Bits16)BitConverter.ToUInt16(bytes, 0));

            if (typeof(TTarget) == typeof(InovanceData.Bits32))
                return (bytes, _) => UnsafeCast.Reinterpret<InovanceData.Bits32, TTarget>((Bits32)BitConverter.ToUInt32(bytes, 0));

            if (typeof(TTarget) == typeof(InovanceData.Bits64))
                return (bytes, _) => UnsafeCast.Reinterpret<InovanceData.Bits64, TTarget>((Bits64)BitConverter.ToUInt64(bytes, 0));

            if (typeof(TTarget) == typeof(InovanceData.PlcStruct))
                return (bytes, _) => UnsafeCast.Reinterpret<InovanceData.PlcStruct, TTarget>((PlcStruct)bytes);
            #endregion

            return (bytes, _) => throw new BusinessException(
                code: BYTE_ARRAY_CONVERTER_UNSUPPORTED_TYPE,
                message: $"Unsupported data type: {typeof(TTarget).FullName}",
                details: "Cannot convert bytes to the specified type"
            );
        }
    }
}
