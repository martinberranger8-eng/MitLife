namespace Genesis.Entities.Bridge
{
	public static class GenesisBridgeSelector // TypeDefIndex: 6712
	{
		// Fields
		private const string EntityIdPrefix = "entity:id=";
		private const string CurrentSelector = "current";

		// Methods

		// RVA: 0x464E5C8 Offset: 0x464E5C8 VA: 0x464E5C8
		public static bool TryParseEntityIdSelector(string selector, out string handle) { throw new System.NotImplementedException(); }


		// RVA: 0x464E6A4 Offset: 0x464E6A4 VA: 0x464E6A4
		public static GenesisPersonBridge ResolveExistingBridge(Life life, string handle) { throw new System.NotImplementedException(); }


		// RVA: 0x464E7B0 Offset: 0x464E7B0 VA: 0x464E7B0
		public static bool TryResolveCreatingPerson(string selector, ScenarioController controller, Life life, out SimPerson person, out string npcType) { throw new System.NotImplementedException(); }


		// RVA: 0x464E9AC Offset: 0x464E9AC VA: 0x464E9AC
		private static string DeriveCurrentNpcType(SimPerson person) { throw new System.NotImplementedException(); }

	}

}
