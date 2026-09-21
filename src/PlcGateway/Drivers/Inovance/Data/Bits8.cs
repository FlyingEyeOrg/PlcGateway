using System;

namespace PlcGateway.Drivers.Inovance.Data
{
    public struct Bits8
    {
        private readonly byte _value;

        public Bits8(byte value)
        {
            _value = value;
        }

        public byte[] GetBytes()
        {
            return BitConverter.GetBytes(_value);
        }

        public static implicit operator Bits8(byte value)
        {
            return new Bits8(value);
        }

        public static implicit operator byte(Bits8 bits)
        {
            return bits._value;
        }
    }
}
