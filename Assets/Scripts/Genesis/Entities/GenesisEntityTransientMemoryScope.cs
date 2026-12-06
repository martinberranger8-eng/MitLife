namespace Genesis.Entities
{
	public sealed class GenesisEntityTransientMemoryScope // TypeDefIndex: 6673
	{
		// Fields
		private readonly GenesisMemory _memory; // 0x10
		private readonly Dictionary<string, GenesisEntityTransientMemoryScope.PriorValue> _priorValues; // 0x18
		private bool _restored; // 0x20

		// Properties
		public IReadOnlyCollection<string> Keys { get; }

		// Methods

		// RVA: 0x4632EA0 Offset: 0x4632EA0 VA: 0x4632EA0
		internal void .ctor(GenesisMemory memory) { throw new System.NotImplementedException(); }

		// RVA: 0x4632FB4 Offset: 0x4632FB4 VA: 0x4632FB4
		internal void SetValue(string key, object value) { throw new System.NotImplementedException(); }

		// RVA: 0x46330D0 Offset: 0x46330D0 VA: 0x46330D0
		public IReadOnlyCollection<string> get_Keys() { throw new System.NotImplementedException(); }

		// RVA: 0x4633124 Offset: 0x4633124 VA: 0x4633124
		public void Restore() { throw new System.NotImplementedException(); }
	}

}
