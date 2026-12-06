namespace Game.Util.Debugging
{
	internal sealed class LogBufferWriter : IDisposable // TypeDefIndex: 8417
	{
		// Fields
		private readonly object _gate; // 0x10
		private readonly StringBuilder _pending; // 0x18
		private StreamWriter _writer; // 0x20
		private bool _disposed; // 0x28

		// Properties
		public bool IsOpen { get; }

		// Methods

		// RVA: 0x4994F74 Offset: 0x4994F74 VA: 0x4994F74
		public bool get_IsOpen() { throw new System.NotImplementedException(); }


		// RVA: 0x4995050 Offset: 0x4995050 VA: 0x4995050
		public bool Open(string currentPath, string prevPath, string header) { throw new System.NotImplementedException(); }


		// RVA: 0x4995324 Offset: 0x4995324 VA: 0x4995324
		public void Enqueue(string line) { throw new System.NotImplementedException(); }


		// RVA: 0x499543C Offset: 0x499543C VA: 0x499543C
		public void Flush() { throw new System.NotImplementedException(); }


		// RVA: 0x499563C Offset: 0x499563C VA: 0x499563C Slot: 4
		public void Dispose() { throw new System.NotImplementedException(); }


		// RVA: 0x49958C8 Offset: 0x49958C8 VA: 0x49958C8
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
