using System;
using System.ComponentModel;

namespace PlcGateway.Abstractions
{
    /// <summary>
    /// 设备驱动（旧名称，已过时）
    /// </summary>
    [Obsolete("请改用 PlcGateway.Abstractions.IPlcDriver。此接口将在 3.0 版本移除。")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public interface IPLCDriver : IDisposable
    {
        /// <summary>
        /// 是否连接 PLC
        /// </summary>
        bool IsConnected { get; }

        /// <summary>
        /// 连接到设备
        /// </summary>
        void Connect();

        /// <summary>
        /// 断开设备连接
        /// </summary>
        void Disconnect();

        /// <summary>
        /// 写入 PLC 数据
        /// </summary>
        void Write<TValue>(string address, TValue value);

        /// <summary>
        /// 读取 PLC 数据
        /// </summary>
        TValue Read<TValue>(string address);
    }
}
