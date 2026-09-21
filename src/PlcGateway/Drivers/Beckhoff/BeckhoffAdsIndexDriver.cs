using PlcGateway.Abstractions;
using PlcGateway.Converters;
using PlcGateway.Drivers.Beckhoff.Exceptions;
using System;
using System.Text;
using TwinCAT.Ads;
using static PlcGateway.Drivers.Beckhoff.AdsErrorCode;
using BeckhoffData = PlcGateway.Drivers.Beckhoff.Data;

namespace PlcGateway.Drivers.Beckhoff
{
    #pragma warning disable CS0618 // 兼容旧接口名
    public class BeckhoffAdsIndexDriver : IPlcDriver, IPLCDriver
    #pragma warning restore CS0618
    {
        private readonly BeckhoffAdsIndexDriverImpl _driver;

        public bool IsConnected => _driver.IsConnected;

        public BeckhoffAdsIndexDriver(AmsNetId amsNetId, AmsPort port, Encoding defaultEncoding)
        {
            _driver = new BeckhoffAdsIndexDriverImpl(amsNetId, port, defaultEncoding);
        }

        public BeckhoffAdsIndexDriver(AmsNetId amsNetId, AmsPort port)
        {
            _driver = new BeckhoffAdsIndexDriverImpl(amsNetId, port);
        }

        public BeckhoffAdsIndexDriver(string amsNetId, int port, Encoding defaultEncoding)
        {
            _driver = new BeckhoffAdsIndexDriverImpl(amsNetId, port, defaultEncoding);
        }

        public BeckhoffAdsIndexDriver(string amsNetId, int port)
        {
            _driver = new BeckhoffAdsIndexDriverImpl(amsNetId, port);
        }

        public void Connect()
        {
            _driver.Connect();
        }

        public void Disconnect()
        {
            _driver.Disconnect();
        }

        public void Dispose()
        {
            _driver.Dispose();
        }

        public TValue Read<TValue>(string address)
        {
            if (typeof(TValue) == typeof(string))
            {
                var value = _driver.Read((AdsStringIndexAddress)address);
                return UnsafeCast.Reinterpret<string, TValue>(value);
            }

            return _driver.Read<TValue>(address);
        }

        /// <summary>
        /// 数据写入器，避免动态反射
        /// 使用泛型缓存优化性能
        /// </summary>
        private static class Writer<T>
        {
            public static readonly Action<string, T, BeckhoffAdsIndexDriverImpl> Write = CreateWriter();

            private static Action<string, T, BeckhoffAdsIndexDriverImpl> CreateWriter()
            {
                // 基元类型
                if (typeof(T) == typeof(bool))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, bool>(val));

                if (typeof(T) == typeof(byte))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, byte>(val));

                if (typeof(T) == typeof(sbyte))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, sbyte>(val));

                if (typeof(T) == typeof(short))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, short>(val));

                if (typeof(T) == typeof(ushort))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, ushort>(val));

                if (typeof(T) == typeof(int))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, int>(val));

                if (typeof(T) == typeof(uint))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, uint>(val));

                if (typeof(T) == typeof(long))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, long>(val));

                if (typeof(T) == typeof(ulong))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, ulong>(val));

                if (typeof(T) == typeof(float))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, float>(val));

                if (typeof(T) == typeof(double))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, double>(val));

                if (typeof(T) == typeof(string))
                    return (addr, val, drv) => drv.Write((AdsStringIndexAddress)addr, UnsafeCast.Reinterpret<T, string>(val));

                #region Beckhoff 专有数据类型
                if (typeof(T) == typeof(BeckhoffData.AdsDate))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, BeckhoffData.AdsDate>(val));

                if (typeof(T) == typeof(BeckhoffData.AdsDateTime))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, BeckhoffData.AdsDateTime>(val));

                if (typeof(T) == typeof(BeckhoffData.AdsDateTimeOfDay))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, BeckhoffData.AdsDateTimeOfDay>(val));

                if (typeof(T) == typeof(BeckhoffData.AdsLongDate))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, BeckhoffData.AdsLongDate>(val));

                if (typeof(T) == typeof(BeckhoffData.AdsLongDateTime))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, BeckhoffData.AdsLongDateTime>(val));

                if (typeof(T) == typeof(BeckhoffData.AdsLongDateTimeOfDay))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, BeckhoffData.AdsLongDateTimeOfDay>(val));

                if (typeof(T) == typeof(BeckhoffData.AdsLongTime))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, BeckhoffData.AdsLongTime>(val));

                if (typeof(T) == typeof(BeckhoffData.AdsTime))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, BeckhoffData.AdsTime>(val));
                #endregion

                // 不支持的类型
                return (addr, val, drv) =>
                {
                    var typeName = typeof(T).Name;
                    throw new BeckhoffException(
                        ADS_UNSUPPORTED_TYPE,
                        $"Type '{typeName}' is not supported.")
                        .WithData("Type", typeName)
                        .WithData("Address", addr)
                        .WithData("SupportedTypes",
                            "bool, byte, sbyte, short, ushort, int, uint, long, ulong, float, double, string, " +
                            "BeckhoffData.AdsDate, BeckhoffData.AdsDateTime, BeckhoffData.AdsDateTimeOfDay, BeckhoffData.AdsLongDate, " +
                            "BeckhoffData.AdsLongDateTime, BeckhoffData.AdsLongDateTimeOfDay, BeckhoffData.AdsLongTime, BeckhoffData.AdsTime");
                };
            }
        }

        public void Write<TValue>(string indices, TValue value)
        {
            if (value is null)
            {
                throw new BeckhoffException(ADS_INVALID_ARGUMENT, "Value cannot be null.")
                    .WithData("Parameter", nameof(value))
                    .WithData("Indices", indices);
            }

            Writer<TValue>.Write(indices, value, _driver);
        }
    }
}
