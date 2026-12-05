namespace Game.Genesis.BluePrints.Casting
{
	public static class CastSpellSuccess // TypeDefIndex: 8402
	{
		// Fields
		private const float PenaltyPerPreviousAttempt = 0.2;

		// Methods

		// RVA: 0x498B9F4 Offset: 0x498B9F4 VA: 0x498B9F4
		public static bool AppliesTo(CastSheetRow row, CastTargetKind targetKind) { throw new System.NotImplementedException(); }


		// RVA: 0x498BC3C Offset: 0x498BC3C VA: 0x498BC3C
		public static float ComputeSuccessChance(float witchcraft, float willpower, int previousAttempts) { throw new System.NotImplementedException(); }


		// RVA: 0x498F37C Offset: 0x498F37C VA: 0x498F37C
		public static float ComputeBaseChance(float witchcraft, float willpower) { throw new System.NotImplementedException(); }


		// RVA: 0x498BCB0 Offset: 0x498BCB0 VA: 0x498BCB0
		public static bool Roll(float chance) { throw new System.NotImplementedException(); }


		// RVA: 0x498BAEC Offset: 0x498BAEC VA: 0x498BAEC
		public static float ReadWillpower(EffectTarget target, SimPerson targetPerson) { throw new System.NotImplementedException(); }


		// RVA: 0x498BA0C Offset: 0x498BA0C VA: 0x498BA0C
		public static int ReadWitchcraft() { throw new System.NotImplementedException(); }


		// RVA: 0x498BB80 Offset: 0x498BB80 VA: 0x498BB80
		public static int ReadPreviousAttempts(EffectTarget target) { throw new System.NotImplementedException(); }


		// RVA: 0x498BE1C Offset: 0x498BE1C VA: 0x498BE1C
		public static void WritePreviousAttempts(EffectTarget target, int attempts) { throw new System.NotImplementedException(); }

	}

}
