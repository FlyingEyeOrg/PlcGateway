using System.Net;
using System.Text;
using PlcGateway.Abstractions;
using PlcGateway.Drivers.Inovance;
using PlcGateway.Drivers.Inovance.Data;

namespace ReadTagTest
{
    public partial class MainFrom : Form
    {
        private IPlcDriver? _driver;

        public MainFrom()
        {
            InitializeComponent();
            this.Load += MainFrom_Load;
        }

        private void MainFrom_Load(object sender, EventArgs e)
        {
            this.ReadTagDataTypeComboBox.DataSource = Enum.GetValues(typeof(PlcDataType));
            this.WriteTagDataTypeComboBox.DataSource = Enum.GetValues(typeof(PlcDataType));
        }

        private void ConnectPLCButton_Click(object sender, EventArgs e)
        {
            _driver = new InovanceEipDriver(IPAddress.Parse(this.HostIPTextBox.Text), IPAddress.Parse(this.PLCIPTextBox.Text));
            try
            {
                _driver.Connect();
                this.Log("连接成功");
            }
            catch (Exception ex)
            {
                this.Log("连接失败");
                this.Log(ex.ToString());
            }
        }

        private void DisconnectPLCButton_Click(object sender, EventArgs e)
        {
            if (_driver != null)
            {
                try
                {
                    _driver.Disconnect();
                    _driver = null;
                    this.Log("断开成功！");
                }
                catch (Exception ex)
                {
                    this.Log("断开失败");
                    this.Log(ex.ToString());
                }
            }
        }

        private void ReadTagButton_Click(object sender, EventArgs e)
        {
            if (_driver == null)
            {
                return;
            }

            try
            {
                var value = this.Read(this.ReadTagAddressTextBox.Text,
                    (PlcDataType)Enum.Parse(typeof(PlcDataType), ReadTagDataTypeComboBox.Text));
                this.Log($"读取标签：{this.ReadTagAddressTextBox.Text}");
                this.Log($"数据类型：{ReadTagDataTypeComboBox.Text}");
                this.Log($"标签数据：{value}");
            }
            catch (Exception ex)
            {
                this.Log("读取失败");
                this.Log(ex.ToString());
            }
        }

        private string Read(string address, PlcDataType dataType)
        {
            if (_driver is null)
            {
                throw new Exception("未连接");
            }

            return dataType switch
            {
                PlcDataType.Boolean => _driver.Read<bool>(address).ToString(),
                PlcDataType.SByte => _driver.Read<sbyte>(address).ToString(),
                PlcDataType.Byte => _driver.Read<byte>(address).ToString(),
                PlcDataType.Int16 => _driver.Read<short>(address).ToString(),
                PlcDataType.UInt16 => _driver.Read<ushort>(address).ToString(),
                PlcDataType.Int32 => _driver.Read<int>(address).ToString(),
                PlcDataType.UInt32 => _driver.Read<uint>(address).ToString(),
                PlcDataType.Int64 => _driver.Read<long>(address).ToString(),
                PlcDataType.UInt64 => _driver.Read<ulong>(address).ToString(),
                PlcDataType.Single => _driver.Read<float>(address).ToString(),
                PlcDataType.Double => _driver.Read<double>(address).ToString(),
                PlcDataType.String => _driver.Read<string>(address).ToString(),
                PlcDataType.Bits8 => BytesToHexString(_driver.Read<Bits8>(address).GetBytes()),
                PlcDataType.Bits16 => BytesToHexString(_driver.Read<Bits16>(address).GetBytes()),
                PlcDataType.Bits32 => BytesToHexString(_driver.Read<Bits32>(address).GetBytes()),
                PlcDataType.Bits64 => BytesToHexString(_driver.Read<Bits64>(address).GetBytes()),
                PlcDataType.Struct => throw new NotSupportedException("当前示例程序未开放 Structure 的直接展示，请使用字节数组或专用调试工具。"),
                _ => throw new Exception("不支持类型")
            };
        }

        private void Log(string line)
        {
            this.LogRichTextBox.Text += line + "\n";
        }

        public static string BytesToHexString(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
                return string.Empty;

            var hexBuilder = new StringBuilder(bytes.Length * 3); // 每个字节2字符+1空格

            for (int i = 0; i < bytes.Length; i++)
            {
                hexBuilder.Append(bytes[i].ToString("X2"));  // X2 表示大写十六进制，2位

                if (i < bytes.Length - 1)
                {
                    hexBuilder.Append(' ');  // 添加空格分隔
                }
            }

            return hexBuilder.ToString();
        }

        private void WriteTagButton_Click(object sender, EventArgs e)
        {
            if (_driver == null)
            {
                return;
            }

            try
            {
                Write(
                    this.WriteTagAddressTextBox.Text,
                    (PlcDataType)Enum.Parse(typeof(PlcDataType), WriteTagDataTypeComboBox.Text),
                    WriteDataTextBox.Text);
            }
            catch (Exception ex)
            {
                this.Log("写入失败");
                this.Log(ex.ToString());
            }
        }

        private void Write(string address, PlcDataType dataType, string value)
        {
            if (_driver is null)
            {
                throw new Exception("未连接");
            }

            switch (dataType)
            {
                case PlcDataType.Boolean: _driver.Write<bool>(address, bool.Parse(value)); break;
                case PlcDataType.SByte: _driver.Write<sbyte>(address, sbyte.Parse(value)); break;
                case PlcDataType.Byte: _driver.Write<byte>(address, byte.Parse(value)); break;
                case PlcDataType.Int16: _driver.Write<short>(address, short.Parse(value)); break;
                case PlcDataType.UInt16: _driver.Write<ushort>(address, ushort.Parse(value)); break;
                case PlcDataType.Int32: _driver.Write<int>(address, int.Parse(value)); break;
                case PlcDataType.UInt32: _driver.Write<uint>(address, uint.Parse(value)); break;
                case PlcDataType.Int64: _driver.Write<long>(address, long.Parse(value)); break;
                case PlcDataType.UInt64: _driver.Write<ulong>(address, ulong.Parse(value)); break;
                case PlcDataType.Single: _driver.Write<float>(address, float.Parse(value)); break;
                case PlcDataType.Double: _driver.Write<double>(address, double.Parse(value)); break;
                case PlcDataType.String: _driver.Write<string>(address, value); break;
                default: throw new Exception("不支持类型");
            }
            ;
        }

        private void CleanTagButton_Click(object sender, EventArgs e)
        {
            this.Log("当前示例程序未开放内部标签缓存重置接口。");
        }

        private void CleanLogsButton_Click(object sender, EventArgs e)
        {
            this.LogRichTextBox.Text = "";
        }
    }
}
