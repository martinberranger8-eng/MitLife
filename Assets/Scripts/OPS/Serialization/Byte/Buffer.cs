namespace OPS.Serialization.Byte
{
	internal class Buffer // TypeDefIndex: 9465
	{
		// Fields
		private byte[] m_Buffer; // 0x10
		private uint m_Pos; // 0x18
		private const int k_InitialSize = 64;
		private const float k_GrowthFactor = 1.5;
		private const int k_BufferSizeWarning = 134217728;

		// Properties
		public uint Position { get; }
		public int Length { get; }

		// Methods

		// RVA: 0x4B2F240 Offset: 0x4B2F240 VA: 0x4B2F240
		public uint get_Position() { throw new System.NotImplementedException(); }

		// RVA: 0x4B2F248 Offset: 0x4B2F248 VA: 0x4B2F248
		public int get_Length() { throw new System.NotImplementedException(); }

		// RVA: 0x4B2F264 Offset: 0x4B2F264 VA: 0x4B2F264
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4B2F2CC Offset: 0x4B2F2CC VA: 0x4B2F2CC
		public void .ctor(byte[] buffer) { throw new System.NotImplementedException(); }

		// RVA: 0x4B2F2F8 Offset: 0x4B2F2F8 VA: 0x4B2F2F8
		public byte ReadByte() { throw new System.NotImplementedException(); }

		// RVA: 0x4B2F3AC Offset: 0x4B2F3AC VA: 0x4B2F3AC
		public void ReadBytes(byte[] buffer, int count) { throw new System.NotImplementedException(); }

		// RVA: 0x4B2F52C Offset: 0x4B2F52C VA: 0x4B2F52C
		internal ArraySegment<byte> AsArraySegment() { throw new System.NotImplementedException(); }

		// RVA: 0x4B2F5A0 Offset: 0x4B2F5A0 VA: 0x4B2F5A0
		public void WriteByte(byte value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B2F808 Offset: 0x4B2F808 VA: 0x4B2F808
		public void WriteByte2(byte value0, byte value1) { throw new System.NotImplementedException(); }

		// RVA: 0x4B2F894 Offset: 0x4B2F894 VA: 0x4B2F894
		public void WriteByte4(byte value0, byte value1, byte value2, byte value3) { throw new System.NotImplementedException(); }

		// RVA: 0x4B2F978 Offset: 0x4B2F978 VA: 0x4B2F978
		public void WriteByte8(byte value0, byte value1, byte value2, byte value3, byte value4, byte value5, byte value6, byte value7) { throw new System.NotImplementedException(); }

		// RVA: 0x4B2FB04 Offset: 0x4B2FB04 VA: 0x4B2FB04
		public void WriteBytesAtOffset(byte[] buffer, int targetOffset, int count) { throw new System.NotImplementedException(); }

		// RVA: 0x4B2FBF0 Offset: 0x4B2FBF0 VA: 0x4B2FBF0
		public void WriteBytes(byte[] buffer, int count) { throw new System.NotImplementedException(); }

		// RVA: 0x4B2F5FC Offset: 0x4B2F5FC VA: 0x4B2F5FC
		private void WriteCheckForSpace(int count) { throw new System.NotImplementedException(); }

		// RVA: 0x4B2FCDC Offset: 0x4B2FCDC VA: 0x4B2FCDC
		public void SeekZero() { throw new System.NotImplementedException(); }

		// RVA: 0x4B2FCE4 Offset: 0x4B2FCE4 VA: 0x4B2FCE4
		public void Replace(byte[] buffer) { throw new System.NotImplementedException(); }

		// RVA: 0x4B2FCF0 Offset: 0x4B2FCF0 VA: 0x4B2FCF0 Slot: 3
		public override string ToString() { throw new System.NotImplementedException(); }
	}

}
