namespace Game.GameSystems
{
	public sealed class ConfidenceConfigSource : IConfigSource // TypeDefIndex: 9008
	{
		// Fields
		private const float TIMEOUT_TIME_SECONDS = 7.5;
		private const float SNAPSHOT_TIMEOUT_SECONDS = 5;
		private static readonly Dictionary<string, ValueTuple<JsonConfigVariant, string>> VariantsByKey; // 0x0
		private readonly float _timeoutSeconds; // 0x10
		private const float LIVE_TIMEOUT_SECONDS = 35;

		// Methods

		// RVA: 0x4A965B4 Offset: 0x4A965B4 VA: 0x4A965B4
		public static string Key(string flag, string property) { throw new System.NotImplementedException(); }

		// RVA: 0x4A97AD0 Offset: 0x4A97AD0 VA: 0x4A97AD0
		public static bool IsDeclared(string flag, string property) { throw new System.NotImplementedException(); }

		// RVA: 0x4A96DEC Offset: 0x4A96DEC VA: 0x4A96DEC
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A97BA8 Offset: 0x4A97BA8 VA: 0x4A97BA8 Slot: 4
		public IEnumerator Fetch(string configId, Action<string> onLoaded) { throw new System.NotImplementedException(); }

		// RVA: 0x4A975C0 Offset: 0x4A975C0 VA: 0x4A975C0
		public IEnumerator Fetch(string configId, Action<string> onLoaded, bool requireLive) { throw new System.NotImplementedException(); }

		// RVA: 0x4A97C58 Offset: 0x4A97C58 VA: 0x4A97C58
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
