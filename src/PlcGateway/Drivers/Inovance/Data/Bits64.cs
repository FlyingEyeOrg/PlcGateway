using System;

namespace PlcGateway.Drivers.Inovance.Data
{
    public class Bits64
    {
        private readonly ulong _value;

        public Bits64(ulong value)
        {
            _value = value;
        }

        public byte[] GetBytes()
        {
            return BitConverter.GetBytes(_value);
        }

        public static implicit operator Bits64(ulong value)
        {
            return new Bits64(value);
        }

        public static implicit operator ulong(Bits64 bites)
        {
            return bites._value;
        }
    }
}
