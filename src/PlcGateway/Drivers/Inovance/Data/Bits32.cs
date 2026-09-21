using System;

namespace PlcGateway.Drivers.Inovance.Data
{
    public struct Bits32
    {
        private readonly uint _value;

        public Bits32(uint value)
        {
            _value = value;
        }

        public byte[] GetBytes()
        {
            return BitConverter.GetBytes(_value);
        }

        public static implicit operator Bits32(uint value)
        {
            return new Bits32(value);
        }

        public static implicit operator uint(Bits32 bites)
        {
            return bites._value;
        }
    }
}
