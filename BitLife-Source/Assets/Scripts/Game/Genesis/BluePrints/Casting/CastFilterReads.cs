namespace Game.Genesis.BluePrints.Casting
{
	public static class CastFilterReads // TypeDefIndex: 8385
	{
		// Fields
		private const string AffordableKey = "affordable";
		private const string NpcAllowedKey = "npc_allowed";
		private static readonly string[] NpcBlacklistTokens; // 0x0

		// Methods

		// RVA: 0x49860A0 Offset: 0x49860A0 VA: 0x49860A0
		public static string ResolveCastFilterValue(string functionName, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4986344 Offset: 0x4986344 VA: 0x4986344
		private static bool TrySplitKey(string path, out string itemId, out string key) { throw new System.NotImplementedException(); }


		// RVA: 0x49864B4 Offset: 0x49864B4 VA: 0x49864B4
		private static bool TryReadFocusedItemId(ScenarioController controller, out string itemId) { throw new System.NotImplementedException(); }


		// RVA: 0x4987540 Offset: 0x4987540 VA: 0x4987540
		private static string ReadItemIdProperty(IGenesisEntity focus) { throw new System.NotImplementedException(); }


		// RVA: 0x49870A4 Offset: 0x49870A4 VA: 0x49870A4
		private static bool IsAffordable(CastSheetRow row) { throw new System.NotImplementedException(); }


		// RVA: 0x49871A0 Offset: 0x49871A0 VA: 0x49871A0
		private static bool IsNpcAllowed(CastSheetRow row) { throw new System.NotImplementedException(); }


		// RVA: 0x498782C Offset: 0x498782C VA: 0x498782C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
