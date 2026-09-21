using System.Net;
using PlcGateway.Drivers.Inovance;

namespace NugetTest
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // 本项目引用的是已发布的 PlcGateway 1.0.1 包，因此仍使用 1.x 的旧类型名。
            var kk = new InovanceEIPDriver(IPAddress.Parse("169.254.52.63"), IPAddress.Parse("169.254.52.63"));

            kk.Connect();

            kk.Read<int>("asdf");

            Console.WriteLine("Hello, World!");

            Console.ReadKey();
        }
    }
}
