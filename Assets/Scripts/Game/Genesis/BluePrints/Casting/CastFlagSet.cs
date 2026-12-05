namespace Game.Genesis.BluePrints.Casting
{
	public sealed class CastFlagSet // TypeDefIndex: 8399
	{
		// Fields
		private readonly HashSet<string> _flags; // 0x10
		private readonly Dictionary<string, string> _values; // 0x18

		// Methods

		// RVA: 0x498EFA8 Offset: 0x498EFA8 VA: 0x498EFA8
		private void .ctor(HashSet<string> flags, Dictionary<string, string> values) { throw new System.NotImplementedException(); }

		// RVA: 0x498E848 Offset: 0x498E848 VA: 0x498E848
		public static CastFlagSet Parse(string raw) { throw new System.NotImplementedException(); }

		// RVA: 0x498ED94 Offset: 0x498ED94 VA: 0x498ED94
		public bool HasFlag(string name) { throw new System.NotImplementedException(); }

		// RVA: 0x498EED4 Offset: 0x498EED4 VA: 0x498EED4
		public string GetString(string key, string fallback) { throw new System.NotImplementedException(); }

		// RVA: 0x498EDF8 Offset: 0x498EDF8 VA: 0x498EDF8
		public int GetInt(string key, int fallback) { throw new System.NotImplementedException(); }
	}

}
