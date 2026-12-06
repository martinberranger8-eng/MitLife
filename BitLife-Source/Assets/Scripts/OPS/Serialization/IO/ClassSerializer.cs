namespace OPS.Serialization.IO
{
	internal class ClassSerializer : ISerializerComponent // TypeDefIndex: 9486
	{
		// Methods

		// RVA: 0x4B392A8 Offset: 0x4B392A8 VA: 0x4B392A8
		private static bool HasSerializeClass(Type _Type) { throw new System.NotImplementedException(); }


		// RVA: 0x4B3939C Offset: 0x4B3939C VA: 0x4B3939C
		private static int GetInheritanceIndex(Type _Type, Type _InheritanceType) { throw new System.NotImplementedException(); }


		// RVA: 0x4B39504 Offset: 0x4B39504 VA: 0x4B39504
		private static Type GetInheritanceType(Type _Type, int _InheritanceIndex) { throw new System.NotImplementedException(); }


		// RVA: 0x4B395F8 Offset: 0x4B395F8 VA: 0x4B395F8 Slot: 4
		public bool Serialize(Type _Type, object _Object, out byte[] _Bytes) { throw new System.NotImplementedException(); }


		// RVA: 0x4B39C1C Offset: 0x4B39C1C VA: 0x4B39C1C
		private void InternSerialize(object _Object, ByteWriter _Writer, List<Type> _SerializeAbleBaseList, int _CurrentIndex) { throw new System.NotImplementedException(); }


		// RVA: 0x4B39F40 Offset: 0x4B39F40 VA: 0x4B39F40 Slot: 5
		public bool DeSerialize(Type _Type, byte[] _Bytes, out object _Object) { throw new System.NotImplementedException(); }


		// RVA: 0x4B3A4CC Offset: 0x4B3A4CC VA: 0x4B3A4CC
		private void InternDeSerialize(object _Object, ByteReader _Reader, List<Type> _SerializeAbleBaseList, int _CurrentIndex) { throw new System.NotImplementedException(); }


		// RVA: 0x4B37634 Offset: 0x4B37634 VA: 0x4B37634
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
