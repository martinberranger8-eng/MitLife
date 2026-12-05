namespace Game.Genesis.BluePrints.Casting
{
	public static class CastDrinkDecision // TypeDefIndex: 8384
	{
		// Fields
		private const float PenaltyPerPreviousAttempt = 0.2;

		// Methods

		// RVA: 0x4985914 Offset: 0x4985914 VA: 0x4985914
		public static bool AppliesTo(CastSheetRow row, CastTargetKind targetKind) { throw new System.NotImplementedException(); }


		// RVA: 0x498592C Offset: 0x498592C VA: 0x498592C
		public static bool Accepts(CastSheetRow row, EffectTarget target, SimPerson targetPerson, out string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x4985F34 Offset: 0x4985F34 VA: 0x4985F34
		public static float ComputeAcceptanceChance(float invertedWillpower, float relationship, int previousAttempts) { throw new System.NotImplementedException(); }


		// RVA: 0x4986060 Offset: 0x4986060 VA: 0x4986060
		public static float ComputeBaseAcceptanceChance(float invertedWillpower, float relationship) { throw new System.NotImplementedException(); }


		// RVA: 0x4985DC0 Offset: 0x4985DC0 VA: 0x4985DC0
		private static SimPerson ResolveRealPerson(EffectTarget target, SimPerson targetPerson) { throw new System.NotImplementedException(); }


		// RVA: 0x4985E78 Offset: 0x4985E78 VA: 0x4985E78
		private static int ReadPreviousAttempts(EffectTarget target) { throw new System.NotImplementedException(); }


		// RVA: 0x4985FA4 Offset: 0x4985FA4 VA: 0x4985FA4
		private static void WritePreviousAttempts(EffectTarget target, int attempts) { throw new System.NotImplementedException(); }

	}

}
