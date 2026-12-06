namespace Game.GameSystems
{
	public abstract class ConfigProvider : Provider // TypeDefIndex: 9002
	{
		// Fields
		private static readonly ConfidenceConfigSource ConfidenceSource; // 0x0
		private static readonly HashSet<Type> Fetched; // 0x8
		private List<ConfigData> _configs; // 0x20

		// Properties
		protected abstract ConfigData[][] ConfigGroups { get; }
		public List<ConfigData> Configs { get; }

		// Methods

		// RVA: 0x4A966F8 Offset: 0x4A966F8 VA: 0x4A966F8
		public static void ResetFetched() { throw new System.NotImplementedException(); }

		// RVA: -1 Offset: -1 Slot: 6
		protected abstract ConfigData[][] get_ConfigGroups();

		// RVA: 0x4A9678C Offset: 0x4A9678C VA: 0x4A9678C
		public List<ConfigData> get_Configs() { throw new System.NotImplementedException(); }

		// RVA: 0x4A968F4 Offset: 0x4A968F4 VA: 0x4A968F4 Slot: 4
		public override IEnumerator Load(Action<bool> onComplete) { throw new System.NotImplementedException(); }

		// RVA: 0x4A96994 Offset: 0x4A96994 VA: 0x4A96994
		private IEnumerator Fetch(ConfigData configData, Action<bool> onDone) { throw new System.NotImplementedException(); }

		// RVA: 0x4A96A30 Offset: 0x4A96A30 VA: 0x4A96A30
		private static bool Updated(ConfigData configData) { throw new System.NotImplementedException(); }

		// RVA: 0x4A96B9C Offset: 0x4A96B9C VA: 0x4A96B9C
		private static bool Apply(ConfigData configData, string json) { throw new System.NotImplementedException(); }

		// RVA: 0x4A96D10 Offset: 0x4A96D10 VA: 0x4A96D10
		protected void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A96D18 Offset: 0x4A96D18 VA: 0x4A96D18
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
