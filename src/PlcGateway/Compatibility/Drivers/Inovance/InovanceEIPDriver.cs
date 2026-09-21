using System;
using System.ComponentModel;
using System.Net;
using System.Text;

namespace PlcGateway.Drivers.Inovance
{
    /// <summary>
    /// 汇川 EIP 驱动（旧名称，已过时）
    /// </summary>
    /// <remarks>
    /// 使用原生 EipReadTagExt / EipWriteTagExt 接口，单次传输上限 1994 字节。
    /// </remarks>
    [Obsolete("请改用 PlcGateway.Drivers.Inovance.InovanceEipDriver。此类型将在 3.0 版本移除。")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public class InovanceEIPDriver : InovanceEipDriver
    {
        public InovanceEIPDriver(IPAddress hostIPAddress, IPAddress plcIPAddress, Encoding encoding)
            : base(hostIPAddress, plcIPAddress, encoding)
        {
        }

        public InovanceEIPDriver(IPAddress hostIPAddress, IPAddress plcIPAddress)
            : base(hostIPAddress, plcIPAddress)
        {
        }
    }
}
