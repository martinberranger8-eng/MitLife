namespace OPS.Serialization.IO
{
	public interface ISerializerComponent // TypeDefIndex: 9490
	{
		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract bool Serialize(Type _Type, object _Object, out byte[] _Bytes);

		// RVA: -1 Offset: -1 Slot: 1
		public abstract bool DeSerialize(Type _Type, byte[] _Bytes, out object _Object);
	}

}
