using PlcGateway.Abstractions;
using PlcGateway.Converters;
using PlcGateway.Core.Exceptions;
using PlcGateway.Drivers.Inovance.Data;
using PlcGateway.Drivers.Inovance.Exceptions;
using System;
using System.Net;
using System.Text;
using static PlcGateway.Drivers.Inovance.InovanceErrorCode;

namespace PlcGateway.Drivers.Inovance
{
    #pragma warning disable CS0618 // 兼容旧接口名
    public class InovanceEipExtendedDriver : IPlcDriver, IPLCDriver
    #pragma warning restore CS0618
    {
        private readonly InovanceEipExtendedDriverImpl _driver;

        public bool IsConnected => _driver.IsConnected;

        public InovanceEipExtendedDriver(IPAddress hostIPAddress, IPAddress plcIPAddress, Encoding encoding)
        {
            _driver = new InovanceEipExtendedDriverImpl(hostIPAddress, plcIPAddress, encoding);
        }

        public InovanceEipExtendedDriver(IPAddress hostIPAddress, IPAddress plcIPAddress)
        {
            _driver = new InovanceEipExtendedDriverImpl(hostIPAddress, plcIPAddress);
        }

        public void Connect()
        {
            _driver.Connect();
        }

        public TValue Read<TValue>(string address)
        {
            return _driver.Read<TValue>(address);
        }

        public void Write<TValue>(string address, TValue value)
        {
            if (value is null)
            {
                throw new InovanceException(
                    code: INOVANCE_NULL_VALUE, "Value cannot be null.")
                    .WithData("Parameter", nameof(value))
                    .WithData("Address", address);
            }

            Writer<TValue>.Write(address, value, _driver);
        }

        /// <summary>
        /// 数据写入器，避免动态反射
        /// </summary>
        private static class Writer<T>
        {
            public static readonly Action<string, T, InovanceEipExtendedDriverImpl> Write = CreateWriter();

            private static Action<string, T, InovanceEipExtendedDriverImpl> CreateWriter()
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
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, string>(val));

                // Bits 类型
                if (typeof(T) == typeof(Bits8))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, Bits8>(val));

                if (typeof(T) == typeof(Bits16))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, Bits16>(val));

                if (typeof(T) == typeof(Bits32))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, Bits32>(val));

                if (typeof(T) == typeof(Bits64))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, Bits64>(val));

                // PlcStruct 类型
                if (typeof(T) == typeof(PlcStruct))
                    return (addr, val, drv) => drv.Write(addr, UnsafeCast.Reinterpret<T, PlcStruct>(val));

                // 不支持的类型
                return (addr, val, drv) =>
                {
                    var typeName = typeof(T).Name;
                    throw new InovanceException(
                        INOVANCE_UNSUPPORTED_TYPE, $"Type '{typeName}' is not supported.")
                        .WithData("Type", typeName)
                        .WithData("Address", addr)
                        .WithData("SupportedTypes", "bool, byte, sbyte, short, ushort, int, uint, long, ulong, float, double, string, Bits8, Bits16, Bits32, Bits64");
                };
            }
        }

        public void Disconnect()
        {
            _driver.Disconnect();
        }

        public void Dispose()
        {
            _driver.Dispose();
        }
    }
}
