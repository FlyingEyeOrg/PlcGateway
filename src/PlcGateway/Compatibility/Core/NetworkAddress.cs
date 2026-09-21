using System;
using System.ComponentModel;
using System.Net;

namespace PlcGateway.Core
{
    /// <summary>
    /// 网络地址计算（旧名称，已过时）
    /// </summary>
    [Obsolete("请改用 PlcGateway.Core.SubnetCalculator。此类型将在 3.0 版本移除。")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static class NetworkAddress
    {
        /// <summary>
        /// 计算给定 IP 与子网掩码对应的网络地址
        /// </summary>
        public static string GetNetworkAddress(IPAddress ip, IPAddress mask)
        {
            return SubnetCalculator.GetNetworkAddress(ip, mask);
        }
    }
}
