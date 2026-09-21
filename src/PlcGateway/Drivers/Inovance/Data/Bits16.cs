using System;

namespace PlcGateway.Drivers.Inovance.Data
{
    public struct Bits16
    {
        private readonly ushort _value;

        public Bits16(ushort value)
        {
            _value = value;
        }

        public byte[] GetBytes()
        {
            return BitConverter.GetBytes(_value);
        }

        public static implicit operator Bits16(ushort value)
        {
            return new Bits16(value);
        }

        public static implicit operator ushort(Bits16 bites)
        {
            return bites._value;
        }
    }
}
