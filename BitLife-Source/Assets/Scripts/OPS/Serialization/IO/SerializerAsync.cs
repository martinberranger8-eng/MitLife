namespace OPS.Serialization.IO
{
	public static class SerializerAsync // TypeDefIndex: 9479
	{
		// Methods

		// RVA: 0x4B35CF8 Offset: 0x4B35CF8 VA: 0x4B35CF8
		public static void Serialize(Action<object, byte[]> _CalledWhenFinished, object _Object, bool _Compress = False, bool _Encrypt = False, string _EncryptionKey = "") { throw new System.NotImplementedException(); }

		// RVA: 0x4B35DE4 Offset: 0x4B35DE4 VA: 0x4B35DE4
		private static void SerializeAndCall(Action<object, byte[]> _CalledWhenFinished, object _Object, bool _Compress, bool _Encrypt, string _EncryptionKey) { throw new System.NotImplementedException(); }


		// RVA: 0x4B36004 Offset: 0x4B36004 VA: 0x4B36004
		public static void Deserialize(Action<object> _CalledWhenFinished, Type _Type, byte[] _Bytes, bool _Uncompress = False, bool _Decrypt = False, string _DecryptionKey = "") { throw new System.NotImplementedException(); }

		// RVA: 0x4B360F8 Offset: 0x4B360F8 VA: 0x4B360F8
		private static void DeserializeAndCall(Action<object> _CalledWhenFinished, Type _Type, byte[] _Bytes, bool _Uncompress, bool _Decrypt, string _DecryptionKey) { throw new System.NotImplementedException(); }


		// RVA: -1 Offset: -1
		public static void Deserialize<T>(Action<T> _CalledWhenFinished, byte[] _Bytes, bool _Uncompress = False, bool _Decrypt = False, string _DecryptionKey = "") { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x5836F28 Offset: 0x5836F28 VA: 0x5836F28
		|-SerializerAsync.Deserialize<__Il2CppFullySharedGenericType>
		*/

		// RVA: -1 Offset: -1
		private static void DeserializeAndCall<T>(Action<T> _CalledWhenFinished, byte[] _Bytes, bool _Uncompress, bool _Decrypt, string _DecryptionKey) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x5837020 Offset: 0x5837020 VA: 0x5837020
		|-SerializerAsync.DeserializeAndCall<__Il2CppFullySharedGenericType>
		*/
	}

}
