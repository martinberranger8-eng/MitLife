namespace OPS.Serialization.IO
{
	public static class Serializer // TypeDefIndex: 9481
	{
		// Fields
		private static List<ISerializerComponent> serializerComponentList; // 0x0

		// Methods

		// RVA: 0x4B37210 Offset: 0x4B37210 VA: 0x4B37210
		private static void .cctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4B3752C Offset: 0x4B3752C VA: 0x4B3752C
		public static void RegisterSerializerComponent(ISerializerComponent _SerializerComponent) { throw new System.NotImplementedException(); }

		// RVA: 0x4B35ECC Offset: 0x4B35ECC VA: 0x4B35ECC
		public static byte[] Serialize(object _Object, bool _Compress = False, bool _Encrypt = False, string _EncryptionKey = "") { throw new System.NotImplementedException(); }

		// RVA: 0x4B379E0 Offset: 0x4B379E0 VA: 0x4B379E0
		public static void SerializeToStream(Stream _WriteToStream, object _Object, bool _Compress = False, bool _Encrypt = False, string _EncryptionKey = "") { throw new System.NotImplementedException(); }

		[Obsolete("Use Serialize(Object)!", False)]
		// RVA: 0x4B37684 Offset: 0x4B37684 VA: 0x4B37684
		internal static byte[] Internal_Serialize(Type _Type, object _Object) { throw new System.NotImplementedException(); }

		// RVA: -1 Offset: -1
		public static T DeSerialize<T>(byte[] _Bytes, bool _DeCompress = False, bool _Decrypt = False, string _DecryptionKey = "") { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x5836698 Offset: 0x5836698 VA: 0x5836698
		|-Serializer.DeSerialize<Bounds>
		|
		|-RVA: 0x5836808 Offset: 0x5836808 VA: 0x5836808
		|-Serializer.DeSerialize<object>
		|
		|-RVA: 0x583696C Offset: 0x583696C VA: 0x583696C
		|-Serializer.DeSerialize<__Il2CppFullySharedGenericType>
		*/

		// RVA: -1 Offset: -1
		public static T DeSerializeFromStream<T>(Stream _ReadFromStream, bool _DeCompress = False, bool _Decrypt = False, string _DecryptionKey = "") { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x5836B18 Offset: 0x5836B18 VA: 0x5836B18
		|-Serializer.DeSerializeFromStream<object>
		|
		|-RVA: 0x5836CF4 Offset: 0x5836CF4 VA: 0x5836CF4
		|-Serializer.DeSerializeFromStream<__Il2CppFullySharedGenericType>
		*/

		// RVA: 0x4B361EC Offset: 0x4B361EC VA: 0x4B361EC
		public static object DeSerialize(Type _Type, byte[] _Bytes, bool _DeCompress = False, bool _Decrypt = False, string _DecryptionKey = "") { throw new System.NotImplementedException(); }
	}

}
