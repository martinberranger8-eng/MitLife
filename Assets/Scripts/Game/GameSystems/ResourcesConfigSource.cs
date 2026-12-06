namespace Game.GameSystems
{
	public sealed class ResourcesConfigSource : IConfigSource // TypeDefIndex: 9011
	{
		// Fields
		private readonly string _folder; // 0x10
		private readonly float _minLatency; // 0x18
		private readonly float _maxLatency; // 0x1C

		// Methods

		// RVA: 0x4A9911C Offset: 0x4A9911C VA: 0x4A9911C
		public void .ctor(string folder, float minLatency = 0.3, float maxLatency = 2) { throw new System.NotImplementedException(); }

		// RVA: 0x4A99174 Offset: 0x4A99174 VA: 0x4A99174 Slot: 4
		public IEnumerator Fetch(string configId, Action<string> onLoaded) { throw new System.NotImplementedException(); }
	}

}
