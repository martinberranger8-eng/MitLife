namespace Genesis.Entities
{
	public static class GenesisPersonHeadwear // TypeDefIndex: 6689
	{
		// Fields
		public const string PersonTypeKey = "person_type";
		public const string HeadwearIndexKey = "headwear_index";
		public const string HeadwearHiddenWhenKey = "headwear_hidden_when";
		private const string JsonConditionKey = "\"(?:[^\"\\\\\\x00-\\x1F]|\\\\(?:[\"\\\\/bfnrt]|u[0-9A-Fa-f]{4}))*\"";
		private const string JsonConditionPair = "\"(?:[^\"\\\\\\x00-\\x1F]|\\\\(?:[\"\\\\/bfnrt]|u[0-9A-Fa-f]{4}))*\"[ \\t\\r\\n]*:[ \\t\\r\\n]*(?:true|false)";
		private static readonly Regex HeadwearConditionShape; // 0x0

		// Methods

		// RVA: 0x462D7B0 Offset: 0x462D7B0 VA: 0x462D7B0
		public static bool TryApplyOverride(SimPerson person, out int index) { throw new System.NotImplementedException(); }


		// RVA: 0x463B26C Offset: 0x463B26C VA: 0x463B26C
		private static bool IsHeadwearHiddenByDeclaration(GenesisFeatureContainer container) { throw new System.NotImplementedException(); }


		// RVA: 0x463B834 Offset: 0x463B834 VA: 0x463B834
		public static int ResolveForRendering(SimPerson person, out bool forced) { throw new System.NotImplementedException(); }


		// RVA: 0x463B958 Offset: 0x463B958 VA: 0x463B958
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
