namespace Game.Genesis.BluePrints.Effects
{
	public static class EffectFocusApplier // TypeDefIndex: 8343
	{
		// Fields
		private const string FocusedEntityMemoryKey = "entity";

		// Methods

		// RVA: 0x497065C Offset: 0x497065C VA: 0x497065C
		public static IGenesisEntity ResolveFocusEntity(ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x49707EC Offset: 0x49707EC VA: 0x49707EC
		public static bool ApplyToEntity(IGenesisEntity entity, IReadOnlyList<EffectToken> tokens) { throw new System.NotImplementedException(); }


		// RVA: 0x4970DDC Offset: 0x4970DDC VA: 0x4970DDC
		public static bool ApplyImpactToken(IGenesisEntity entity, EffectToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x4970B00 Offset: 0x4970B00 VA: 0x4970B00
		private static bool ApplyImpact(IGenesisEntity entity, EffectToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x4971028 Offset: 0x4971028 VA: 0x4971028
		public static bool TryValidateImpact(IGenesisEntity focus, EffectToken token, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x4971260 Offset: 0x4971260 VA: 0x4971260
		public static bool TryReadStatValue(IGenesisEntity focus, string statToken, out double value) { throw new System.NotImplementedException(); }


		// RVA: 0x4970FA8 Offset: 0x4970FA8 VA: 0x4970FA8
		private static string EntityStatToken(string token) { throw new System.NotImplementedException(); }


		// RVA: 0x4970E70 Offset: 0x4970E70 VA: 0x4970E70
		private static bool ApplyImpactToBridge(GenesisPersonBridge bridge, string statToken, int delta) { throw new System.NotImplementedException(); }


		// RVA: 0x4971650 Offset: 0x4971650 VA: 0x4971650
		public static bool ApplyStatSet(IGenesisEntity entity, string statToken, int value) { throw new System.NotImplementedException(); }


		// RVA: 0x49719F0 Offset: 0x49719F0 VA: 0x49719F0
		public static bool TryValidateStatSet(IGenesisEntity focus, string statToken, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x496EC4C Offset: 0x496EC4C VA: 0x496EC4C
		public static bool TryValidateImpact(EffectTarget target, EffectToken token, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x496FA28 Offset: 0x496FA28 VA: 0x496FA28
		public static bool ApplyImpactToken(EffectTarget target, EffectToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x496FB74 Offset: 0x496FB74 VA: 0x496FB74
		public static bool TryValidateStatSet(EffectTarget target, string statToken, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x496FCC4 Offset: 0x496FCC4 VA: 0x496FCC4
		public static bool ApplyStatSet(EffectTarget target, string statToken, int value) { throw new System.NotImplementedException(); }


		// RVA: 0x496EF48 Offset: 0x496EF48 VA: 0x496EF48
		public static bool TryReadStatValue(EffectTarget target, string statToken, out double value) { throw new System.NotImplementedException(); }

	}

}
