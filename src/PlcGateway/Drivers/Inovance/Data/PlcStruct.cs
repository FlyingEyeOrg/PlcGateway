namespace PlcGateway.Drivers.Inovance.Data
{
    internal struct PlcStruct
    {
        private readonly byte[] _value;

        public PlcStruct(byte[] value)
        {
            _value = value;
        }

        public byte[] GetBytes()
        {
            return _value;
        }

        public static implicit operator PlcStruct(byte[] value)
        {
            return new PlcStruct(value);
        }

        public static implicit operator byte[](PlcStruct structValue)
        {
            return structValue._value;
        }
    }
}
