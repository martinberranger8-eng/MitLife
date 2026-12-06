namespace OPS.Serialization.Byte
{
	internal class ByteReader // TypeDefIndex: 9466
	{
		// Fields
		private Buffer m_buf; // 0x10
		private const int maxStringLength = 65535;
		private const int maxByteLength = 2147483647;
		private const int k_InitialStringBufferSize = 1024;
		private static byte[] s_StringReaderBuffer; // 0x0
		private static Encoding s_Encoding; // 0x8
		private static UIntFloat s_FloatConverter; // 0x10
		private static LongDouble s_DoubleConverter; // 0x18

		// Properties
		public uint Position { get; }
		public int Length { get; }

		// Methods

		// RVA: 0x4B2FD98 Offset: 0x4B2FD98 VA: 0x4B2FD98
		public uint get_Position() { throw new System.NotImplementedException(); }

		// RVA: 0x4B2FDB4 Offset: 0x4B2FDB4 VA: 0x4B2FDB4
		public int get_Length() { throw new System.NotImplementedException(); }

		// RVA: 0x4B2FDDC Offset: 0x4B2FDDC VA: 0x4B2FDDC
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4B2FF54 Offset: 0x4B2FF54 VA: 0x4B2FF54
		public void .ctor(byte[] buffer) { throw new System.NotImplementedException(); }

		// RVA: 0x4B2FE88 Offset: 0x4B2FE88 VA: 0x4B2FE88
		private static void Initialize() { throw new System.NotImplementedException(); }

		// RVA: 0x4B2FFCC Offset: 0x4B2FFCC VA: 0x4B2FFCC
		public void SeekZero() { throw new System.NotImplementedException(); }

		// RVA: 0x4B2FFE8 Offset: 0x4B2FFE8 VA: 0x4B2FFE8
		internal void Replace(byte[] buffer) { throw new System.NotImplementedException(); }

		// RVA: 0x4B30008 Offset: 0x4B30008 VA: 0x4B30008
		public uint ReadPackedUInt32() { throw new System.NotImplementedException(); }

		// RVA: 0x4B30134 Offset: 0x4B30134 VA: 0x4B30134
		public ulong ReadPackedUInt64() { throw new System.NotImplementedException(); }

		// RVA: 0x4B30348 Offset: 0x4B30348 VA: 0x4B30348
		public object Read(Type _Type) { throw new System.NotImplementedException(); }

		// RVA: 0x4B3011C Offset: 0x4B3011C VA: 0x4B3011C
		public byte ReadByte() { throw new System.NotImplementedException(); }

		// RVA: 0x4B320A4 Offset: 0x4B320A4 VA: 0x4B320A4
		public sbyte ReadSByte() { throw new System.NotImplementedException(); }

		// RVA: 0x4B30CA4 Offset: 0x4B30CA4 VA: 0x4B30CA4
		public short ReadInt16() { throw new System.NotImplementedException(); }

		// RVA: 0x4B30E38 Offset: 0x4B30E38 VA: 0x4B30E38
		public ushort ReadUInt16() { throw new System.NotImplementedException(); }

		// RVA: 0x4B30CE8 Offset: 0x4B30CE8 VA: 0x4B30CE8
		public int ReadInt32() { throw new System.NotImplementedException(); }

		// RVA: 0x4B30E78 Offset: 0x4B30E78 VA: 0x4B30E78
		public uint ReadUInt32() { throw new System.NotImplementedException(); }

		// RVA: 0x4B30D58 Offset: 0x4B30D58 VA: 0x4B30D58
		public long ReadInt64() { throw new System.NotImplementedException(); }

		// RVA: 0x4B30EE8 Offset: 0x4B30EE8 VA: 0x4B30EE8
		public ulong ReadUInt64() { throw new System.NotImplementedException(); }

		// RVA: 0x4B310A0 Offset: 0x4B310A0 VA: 0x4B310A0
		public Decimal ReadDecimal() { throw new System.NotImplementedException(); }

		// RVA: 0x4B30FC8 Offset: 0x4B30FC8 VA: 0x4B30FC8
		public float ReadSingle() { throw new System.NotImplementedException(); }

		// RVA: 0x4B31034 Offset: 0x4B31034 VA: 0x4B31034
		public double ReadDouble() { throw new System.NotImplementedException(); }

		// RVA: 0x4B311D0 Offset: 0x4B311D0 VA: 0x4B311D0
		public string ReadString() { throw new System.NotImplementedException(); }

		// RVA: 0x4B311B0 Offset: 0x4B311B0 VA: 0x4B311B0
		public char ReadChar() { throw new System.NotImplementedException(); }

		// RVA: 0x4B30C7C Offset: 0x4B30C7C VA: 0x4B30C7C
		public bool ReadBoolean() { throw new System.NotImplementedException(); }

		// RVA: 0x4B320C8 Offset: 0x4B320C8 VA: 0x4B320C8
		public byte[] ReadBytes(int count) { throw new System.NotImplementedException(); }

		// RVA: 0x4B321B8 Offset: 0x4B321B8 VA: 0x4B321B8
		public byte[] ReadBytesAndSize() { throw new System.NotImplementedException(); }

		// RVA: 0x4B31564 Offset: 0x4B31564 VA: 0x4B31564
		public Vector2 ReadVector2() { throw new System.NotImplementedException(); }

		// RVA: 0x4B31610 Offset: 0x4B31610 VA: 0x4B31610
		public Vector3 ReadVector3() { throw new System.NotImplementedException(); }

		// RVA: 0x4B316F8 Offset: 0x4B316F8 VA: 0x4B316F8
		public Vector4 ReadVector4() { throw new System.NotImplementedException(); }

		// RVA: 0x4B313C4 Offset: 0x4B313C4 VA: 0x4B313C4
		public Color ReadColor() { throw new System.NotImplementedException(); }

		// RVA: 0x4B314F0 Offset: 0x4B314F0 VA: 0x4B314F0
		public Color32 ReadColor32() { throw new System.NotImplementedException(); }

		// RVA: 0x4B31824 Offset: 0x4B31824 VA: 0x4B31824
		public Quaternion ReadQuaternion() { throw new System.NotImplementedException(); }

		// RVA: 0x4B31F78 Offset: 0x4B31F78 VA: 0x4B31F78
		public Rect ReadRect() { throw new System.NotImplementedException(); }

		// RVA: 0x4B31D80 Offset: 0x4B31D80 VA: 0x4B31D80
		public Plane ReadPlane() { throw new System.NotImplementedException(); }

		// RVA: 0x4B31E88 Offset: 0x4B31E88 VA: 0x4B31E88
		public Ray ReadRay() { throw new System.NotImplementedException(); }

		// RVA: 0x4B31950 Offset: 0x4B31950 VA: 0x4B31950
		public Matrix4x4 ReadMatrix4x4() { throw new System.NotImplementedException(); }

		// RVA: 0x4B32220 Offset: 0x4B32220 VA: 0x4B32220 Slot: 3
		public override string ToString() { throw new System.NotImplementedException(); }

		// RVA: 0x4B32240 Offset: 0x4B32240 VA: 0x4B32240
		private object GetDefaultValue(Type _Type) { throw new System.NotImplementedException(); }
	}

}
