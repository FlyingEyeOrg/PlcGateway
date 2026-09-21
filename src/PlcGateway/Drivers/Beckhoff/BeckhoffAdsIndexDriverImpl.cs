using PlcGateway.Drivers.Beckhoff.Exceptions;
using PlcGateway.Converters;
using System;
using System.Text;
using TwinCAT.Ads;
using static PlcGateway.Drivers.Beckhoff.AdsErrorCode;
using BeckhoffData = PlcGateway.Drivers.Beckhoff.Data;

namespace PlcGateway.Drivers.Beckhoff
{
    internal class BeckhoffAdsIndexDriverImpl : BeckhoffDriverImplBase
    {
        public BeckhoffAdsIndexDriverImpl(AmsNetId amsNetId, AmsPort port, Encoding encoding) : base(amsNetId, port, encoding)
        {
        }

        public BeckhoffAdsIndexDriverImpl(AmsNetId amsNetId, AmsPort port) : base(amsNetId, port)
        {
        }

        public BeckhoffAdsIndexDriverImpl(string amsNetId, int port, Encoding encoding) : base(amsNetId, port, encoding)
        {
        }

        public BeckhoffAdsIndexDriverImpl(string amsNetId, int port) : base(amsNetId, port)
        {
        }

        public void Write(AdsIndexAddress address, sbyte value)
        {
            var code = this.AdsClient.TryWrite(address.IndexGroup, address.IndexOffset, new[] { unchecked((byte)value) });

            if (code != TwinCAT.Ads.AdsErrorCode.NoError)
            {
                throw new BeckhoffException(
                    code: ADS_WRITE_ERROR,
                    message: $"Failed to write sbyte value '{value}' to PLC at address {address}",
                    details: $"ADS Error Code: {code} (0x{(uint)code:X8}) - {GetAdsErrorMessage(code)}"
                );
            }
        }

        public void Write(AdsIndexAddress address, byte value)
        {
            var code = this.AdsClient.TryWrite(address.IndexGroup, address.IndexOffset, new[] { value });

            if (code != TwinCAT.Ads.AdsErrorCode.NoError)
            {
                throw new BeckhoffException(
                    code: ADS_WRITE_ERROR,
                    message: $"Failed to write byte value '{value}' to PLC at address {address}",
                    details: $"ADS Error Code: {code} (0x{(uint)code:X8}) - {GetAdsErrorMessage(code)}"
                );
            }
        }

        public void Write(AdsIndexAddress address, bool value)
        {
            var code = this.AdsClient.TryWrite(address.IndexGroup, address.IndexOffset, BitConverter.GetBytes(value));

            if (code != TwinCAT.Ads.AdsErrorCode.NoError)
            {
                throw new BeckhoffException(
                    code: ADS_WRITE_ERROR,
                    message: $"Failed to write bool value '{value}' to PLC at address {address}",
                    details: $"ADS Error Code: {code} (0x{(uint)code:X8}) - {GetAdsErrorMessage(code)}"
                );
            }
        }

        public void Write(AdsIndexAddress address, short value)
        {
            var code = this.AdsClient.TryWrite(address.IndexGroup, address.IndexOffset, BitConverter.GetBytes(value));

            if (code != TwinCAT.Ads.AdsErrorCode.NoError)
            {
                throw new BeckhoffException(
                    code: ADS_WRITE_ERROR,
                    message: $"Failed to write short value '{value}' to PLC at address {address}",
                    details: $"ADS Error Code: {code} (0x{(uint)code:X8}) - {GetAdsErrorMessage(code)}"
                );
            }
        }

        public void Write(AdsIndexAddress address, ushort value)
        {
            var code = this.AdsClient.TryWrite(address.IndexGroup, address.IndexOffset, BitConverter.GetBytes(value));

            if (code != TwinCAT.Ads.AdsErrorCode.NoError)
            {
                throw new BeckhoffException(
                    code: ADS_WRITE_ERROR,
                    message: $"Failed to write ushort value '{value}' to PLC at address {address}",
                    details: $"ADS Error Code: {code} (0x{(uint)code:X8}) - {GetAdsErrorMessage(code)}"
                );
            }
        }

        public void Write(AdsIndexAddress address, int value)
        {
            var code = this.AdsClient.TryWrite(address.IndexGroup, address.IndexOffset, BitConverter.GetBytes(value));

            if (code != TwinCAT.Ads.AdsErrorCode.NoError)
            {
                throw new BeckhoffException(
                    code: ADS_WRITE_ERROR,
                    message: $"Failed to write int value '{value}' to PLC at address {address}",
                    details: $"ADS Error Code: {code} (0x{(uint)code:X8}) - {GetAdsErrorMessage(code)}"
                );
            }
        }

        public void Write(AdsIndexAddress address, uint value)
        {
            var code = this.AdsClient.TryWrite(address.IndexGroup, address.IndexOffset, BitConverter.GetBytes(value));

            if (code != TwinCAT.Ads.AdsErrorCode.NoError)
            {
                throw new BeckhoffException(
                    code: ADS_WRITE_ERROR,
                    message: $"Failed to write uint value '{value}' to PLC at address {address}",
                    details: $"ADS Error Code: {code} (0x{(uint)code:X8}) - {GetAdsErrorMessage(code)}"
                );
            }
        }

        public void Write(AdsIndexAddress address, long value)
        {
            var code = this.AdsClient.TryWrite(address.IndexGroup, address.IndexOffset, BitConverter.GetBytes(value));

            if (code != TwinCAT.Ads.AdsErrorCode.NoError)
            {
                throw new BeckhoffException(
                    code: ADS_WRITE_ERROR,
                    message: $"Failed to write long value '{value}' to PLC at address {address}",
                    details: $"ADS Error Code: {code} (0x{(uint)code:X8}) - {GetAdsErrorMessage(code)}"
                );
            }
        }

        public void Write(AdsIndexAddress address, ulong value)
        {
            var code = this.AdsClient.TryWrite(address.IndexGroup, address.IndexOffset, BitConverter.GetBytes(value));

            if (code != TwinCAT.Ads.AdsErrorCode.NoError)
            {
                throw new BeckhoffException(
                    code: ADS_WRITE_ERROR,
                    message: $"Failed to write ulong value '{value}' to PLC at address {address}",
                    details: $"ADS Error Code: {code} (0x{(uint)code:X8}) - {GetAdsErrorMessage(code)}"
                );
            }
        }

        public void Write(AdsIndexAddress address, float value)
        {
            var code = this.AdsClient.TryWrite(address.IndexGroup, address.IndexOffset, BitConverter.GetBytes(value));

            if (code != TwinCAT.Ads.AdsErrorCode.NoError)
            {
                throw new BeckhoffException(
                    code: ADS_WRITE_ERROR,
                    message: $"Failed to write float value '{value}' to PLC at address {address}",
                    details: $"ADS Error Code: {code} (0x{(uint)code:X8}) - {GetAdsErrorMessage(code)}"
                );
            }
        }

        public void Write(AdsIndexAddress address, double value)
        {
            var code = this.AdsClient.TryWrite(address.IndexGroup, address.IndexOffset, BitConverter.GetBytes(value));

            if (code != TwinCAT.Ads.AdsErrorCode.NoError)
            {
                throw new BeckhoffException(
                    code: ADS_WRITE_ERROR,
                    message: $"Failed to write double value '{value}' to PLC at address {address}",
                    details: $"ADS Error Code: {code} (0x{(uint)code:X8}) - {GetAdsErrorMessage(code)}"
                );
            }
        }

        public void Write(AdsIndexAddress address, string value)
        {
            var bytes = this.Encoding.GetBytes(value ?? string.Empty);

            var code = this.AdsClient.TryWrite(address.IndexGroup, address.IndexOffset, bytes);

            if (code != TwinCAT.Ads.AdsErrorCode.NoError)
            {
                throw new BeckhoffException(
                    code: ADS_WRITE_ERROR,
                    message: $"Failed to write string value '{value}' to PLC at address {address}",
                    details: $"ADS Error Code: {code} (0x{(uint)code:X8}) - {GetAdsErrorMessage(code)}. String length: {value?.Length ?? 0} chars, {bytes.Length} bytes"
                );
            }
        }

        public void Write(AdsStringIndexAddress address, string value)
        {
            var bytes = EncodePlcString(value, address.DataLength);
            var code = this.AdsClient.TryWrite(address.IndexGroup, address.IndexOffset, bytes);

            if (code != TwinCAT.Ads.AdsErrorCode.NoError)
            {
                throw new BeckhoffException(
                    code: ADS_WRITE_ERROR,
                    message: $"Failed to write string value '{value}' to PLC at address {address}",
                    details: $"ADS Error Code: {code} (0x{(uint)code:X8}) - {GetAdsErrorMessage(code)}. Buffer length: {address.DataLength} bytes"
                );
            }
        }

        public void Write(AdsIndexAddress address, BeckhoffData.AdsDate value)
        {
            this.Write(address, value.Value);
        }

        public void Write(AdsIndexAddress address, BeckhoffData.AdsDateTime value)
        {
            this.Write(address, value.Value);
        }

        public void Write(AdsIndexAddress address, BeckhoffData.AdsDateTimeOfDay value)
        {
            this.Write(address, value.Value);
        }

        public void Write(AdsIndexAddress address, BeckhoffData.AdsLongDate value)
        {
            this.Write(address, value.Value);
        }

        public void Write(AdsIndexAddress address, BeckhoffData.AdsLongDateTime value)
        {
            this.Write(address, value.Value);
        }

        public void Write(AdsIndexAddress address, BeckhoffData.AdsLongDateTimeOfDay value)
        {
            this.Write(address, value.Value);
        }

        public void Write(AdsIndexAddress address, BeckhoffData.AdsLongTime value)
        {
            this.Write(address, value.Value);
        }

        public void Write(AdsIndexAddress address, BeckhoffData.AdsTime value)
        {
            this.Write(address, value.Value);
        }

        public TValue Read<TValue>(AdsIndexAddress address)
        {
            var size = SizeOf<TValue>.Value;
            var result = this.ReadBytes(address.IndexGroup, address.IndexOffset, size);

            if (result.ErrorCode != TwinCAT.Ads.AdsErrorCode.NoError)
            {
                throw new BeckhoffException(
                    code: ADS_READ_ERROR,
                    message: $"Failed to read {typeof(TValue).Name} from PLC at address {address}",
                    details: $"ADS Error Code: {result.ErrorCode} (0x{(uint)result.ErrorCode:X8}) - {GetAdsErrorMessage(result.ErrorCode)}. IndexGroup: 0x{address.IndexGroup:X8}, IndexOffset: 0x{address.IndexOffset:X8}, Requested size: {size} bytes"
                );
            }

            try
            {
                return ByteArrayConverter<TValue>.Convert(result.Data, this.Encoding);
            }
            catch (Exception ex) when (ex is InvalidCastException || ex is ArgumentException || ex is FormatException)
            {
                throw new BeckhoffException(
                    code: ADS_DATA_CONVERSION_ERROR,
                    message: $"Failed to convert byte array to {typeof(TValue).Name} for address {address}",
                    details: $"Byte array length: {result.Data.Length}, expected size: {size}, exception: {ex.Message}"
                );
            }
        }

        public string Read(AdsStringIndexAddress address)
        {
            var result = this.ReadBytes(address.IndexGroup, address.IndexOffset, address.DataLength);

            if (result.ErrorCode != TwinCAT.Ads.AdsErrorCode.NoError)
            {
                throw new BeckhoffException(
                    code: ADS_READ_ERROR,
                    message: $"Failed to read string from PLC at address {address}",
                    details: $"ADS Error Code: {result.ErrorCode} (0x{(uint)result.ErrorCode:X8}) - {GetAdsErrorMessage(result.ErrorCode)}. IndexGroup: 0x{address.IndexGroup:X8}, IndexOffset: 0x{address.IndexOffset:X8}, Requested length: {address.DataLength} bytes"
                );
            }

            try
            {
                var bytes = result.Data;
                string resultString = this.Encoding.GetString(bytes);

                // Trim null terminators
                int nullIndex = resultString.IndexOf('\0');
                if (nullIndex >= 0)
                {
                    resultString = resultString.Substring(0, nullIndex);
                }

                return resultString;
            }
            catch (Exception ex) when (ex is DecoderFallbackException || ex is ArgumentException)
            {
                throw new BeckhoffException(
                    code: ADS_STRING_DECODING_ERROR,
                    message: $"Failed to decode string from byte array using {this.Encoding.EncodingName} encoding",
                    details: $"Address: {address}, requested length: {address.DataLength}, actual bytes read: {result.Data.Length}, inner exception: {ex.Message}"
                );
            }
        }
    }
}
