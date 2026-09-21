using System;
using System.ComponentModel;
using System.Net;
using System.Text;

namespace PlcGateway.Drivers.Inovance
{
    /// <summary>
    /// 汇川 EIP 扩展驱动（旧名称，已过时）
    /// </summary>
    /// <remarks>
    /// 使用原生 EipReadTagExt2 / EipWriteTagExt3 接口：结构体封装、无字节数上限、带标签扫描。
    /// </remarks>
    [Obsolete("请改用 PlcGateway.Drivers.Inovance.InovanceEipExtendedDriver。此类型将在 3.0 版本移除。")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public class ExInovanceEIPDriver : InovanceEipExtendedDriver
    {
        public ExInovanceEIPDriver(IPAddress hostIPAddress, IPAddress plcIPAddress, Encoding encoding)
            : base(hostIPAddress, plcIPAddress, encoding)
        {
        }

        public ExInovanceEIPDriver(IPAddress hostIPAddress, IPAddress plcIPAddress)
            : base(hostIPAddress, plcIPAddress)
        {
        }
    }
}
