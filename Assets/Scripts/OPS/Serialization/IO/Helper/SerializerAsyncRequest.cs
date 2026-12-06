namespace OPS.Serialization.IO.Helper
{
	public class SerializerAsyncRequest : CustomYieldInstruction // TypeDefIndex: 9500
	{
		// Fields
		private bool serialize; // 0x10
		private bool isFinished; // 0x11
		public object Object; // 0x18
		public byte[] Bytes; // 0x20

		// Properties
		public bool IsSerialize { get; }
		public override bool keepWaiting { get; }

		// Methods

		// RVA: 0x4B41DD4 Offset: 0x4B41DD4 VA: 0x4B41DD4
		public bool get_IsSerialize() { throw new System.NotImplementedException(); }

		// RVA: 0x4B41DDC Offset: 0x4B41DDC VA: 0x4B41DDC Slot: 7
		public override bool get_keepWaiting() { throw new System.NotImplementedException(); }

		// RVA: 0x4B41DEC Offset: 0x4B41DEC VA: 0x4B41DEC
		public void .ctor(object _Object, bool _Compress = False, bool _Encrypt = False, string _EncryptionKey = "") { throw new System.NotImplementedException(); }

		// RVA: 0x4B41EB0 Offset: 0x4B41EB0 VA: 0x4B41EB0
		public void .ctor(Type _Type, byte[] _Bytes, bool _Uncompress = False, bool _Decrypt = False, string _DecryptionKey = "") { throw new System.NotImplementedException(); }

		// RVA: 0x4B41F80 Offset: 0x4B41F80 VA: 0x4B41F80
		private void OnSerialize(object _Object, byte[] _Bytes) { throw new System.NotImplementedException(); }

		// RVA: 0x4B41F90 Offset: 0x4B41F90 VA: 0x4B41F90
		private void OnDeserialize(object _Object) { throw new System.NotImplementedException(); }
	}

}
