namespace OPS.Serialization.Byte
{
	internal class ByteWriter // TypeDefIndex: 9467
	{
		// Fields
		private const int maxStringLength = 65535;
		private const int maxByteLength = 2147483647;
		private Buffer m_Buffer; // 0x10
		private static Encoding s_Encoding; // 0x0
		private static byte[] s_StringWriteBuffer; // 0x8
		private static UIntFloat s_FloatConverter; // 0x10
		private static LongDouble s_DoubleConverter; // 0x18

		// Properties
		public uint Position { get; }

		// Methods

		// RVA: 0x4B3228C Offset: 0x4B3228C VA: 0x4B3228C
		public uint get_Position() { throw new System.NotImplementedException(); }

		// RVA: 0x4B322A8 Offset: 0x4B322A8 VA: 0x4B322A8
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4B323EC Offset: 0x4B323EC VA: 0x4B323EC
		public void .ctor(byte[] buffer) { throw new System.NotImplementedException(); }

		// RVA: 0x4B32504 Offset: 0x4B32504 VA: 0x4B32504
		public byte[] ToArray() { throw new System.NotImplementedException(); }

		// RVA: 0x4B3269C Offset: 0x4B3269C VA: 0x4B3269C
		public byte[] AsArray() { throw new System.NotImplementedException(); }

		// RVA: 0x4B3277C Offset: 0x4B3277C VA: 0x4B3277C
		internal ArraySegment<byte> AsArraySegment() { throw new System.NotImplementedException(); }

		// RVA: 0x4B327F8 Offset: 0x4B327F8 VA: 0x4B327F8
		public void WritePackedUInt32(uint value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B32C40 Offset: 0x4B32C40 VA: 0x4B32C40
		public void WritePackedUInt64(ulong value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B331F0 Offset: 0x4B331F0 VA: 0x4B331F0
		public void Write(Type _Type, object _Value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B34304 Offset: 0x4B34304 VA: 0x4B34304
		public void Write(char value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B32BDC Offset: 0x4B32BDC VA: 0x4B32BDC
		public void Write(byte value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B354EC Offset: 0x4B354EC VA: 0x4B354EC
		public void Write(sbyte value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B33E74 Offset: 0x4B33E74 VA: 0x4B33E74
		public void Write(short value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B33F78 Offset: 0x4B33F78 VA: 0x4B33F78
		public void Write(ushort value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B33F00 Offset: 0x4B33F00 VA: 0x4B33F00
		public void Write(int value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B34004 Offset: 0x4B34004 VA: 0x4B34004
		public void Write(uint value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B33F28 Offset: 0x4B33F28 VA: 0x4B33F28
		public void Write(long value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B3402C Offset: 0x4B3402C VA: 0x4B3402C
		public void Write(ulong value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B3407C Offset: 0x4B3407C VA: 0x4B3407C
		public void Write(float value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B34104 Offset: 0x4B34104 VA: 0x4B34104
		public void Write(double value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B341AC Offset: 0x4B341AC VA: 0x4B341AC
		public void Write(Decimal value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B34368 Offset: 0x4B34368 VA: 0x4B34368
		public void Write(string value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B33DDC Offset: 0x4B33DDC VA: 0x4B33DDC
		public void Write(bool value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B35550 Offset: 0x4B35550 VA: 0x4B35550
		public void Write(byte[] buffer, int count) { throw new System.NotImplementedException(); }

		// RVA: 0x4B355C8 Offset: 0x4B355C8 VA: 0x4B355C8
		public void Write(byte[] buffer, int offset, int count) { throw new System.NotImplementedException(); }

		// RVA: 0x4B35650 Offset: 0x4B35650 VA: 0x4B35650
		public void WriteBytesAndSize(byte[] buffer, int count) { throw new System.NotImplementedException(); }

		// RVA: 0x4B35710 Offset: 0x4B35710 VA: 0x4B35710
		public void WriteBytesFull(byte[] buffer) { throw new System.NotImplementedException(); }

		// RVA: 0x4B347F4 Offset: 0x4B347F4 VA: 0x4B347F4
		public void Write(Vector2 value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B348CC Offset: 0x4B348CC VA: 0x4B348CC
		public void Write(Vector3 value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B349FC Offset: 0x4B349FC VA: 0x4B349FC
		public void Write(Vector4 value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B34538 Offset: 0x4B34538 VA: 0x4B34538
		public void Write(Color value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B346B8 Offset: 0x4B346B8 VA: 0x4B346B8
		public void Write(Color32 value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B34B7C Offset: 0x4B34B7C VA: 0x4B34B7C
		public void Write(Quaternion value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B352FC Offset: 0x4B352FC VA: 0x4B352FC
		public void Write(Rect value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B35238 Offset: 0x4B35238 VA: 0x4B35238
		public void Write(Plane value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B352C4 Offset: 0x4B352C4 VA: 0x4B352C4
		public void Write(Ray value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B34CFC Offset: 0x4B34CFC VA: 0x4B34CFC
		public void Write(Matrix4x4 value) { throw new System.NotImplementedException(); }
	}

}
