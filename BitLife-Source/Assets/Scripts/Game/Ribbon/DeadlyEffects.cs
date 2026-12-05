namespace Game.Ribbon
{
	public static class DeadlyEffects // TypeDefIndex: 8716
	{
		// Fields
		private const int SerialKillerMurderCount = 5;
		private const int StreakMaxStacks = 3;
		private const float StopResistingRelationship = 90;
		private const float ForgiveRelationship = 70;

		// Methods

		// RVA: 0x4A2AC50 Offset: 0x4A2AC50 VA: 0x4A2AC50
		public static int NotGuiltyPleaSuccessChance(int odds, ArrayList crimeArray) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2AE14 Offset: 0x4A2AE14 VA: 0x4A2AE14
		public static RibbonEffectId NotGuiltyPleaRibbonEffect(ArrayList crimeArray) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2AEF4 Offset: 0x4A2AEF4 VA: 0x4A2AEF4
		public static float ApplyLawFirmCost(float cost, ArrayList crimeArray) { throw new System.NotImplementedException(); }


		// RVA: 0x4A29FAC Offset: 0x4A29FAC VA: 0x4A29FAC
		public static bool ShouldApplyLawFirmCost(ArrayList crimeArray) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2AFFC Offset: 0x4A2AFFC VA: 0x4A2AFFC
		public static bool IsMurderSuccessGuaranteed(SimMurderTarget murderTarget) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2B0E4 Offset: 0x4A2B0E4 VA: 0x4A2B0E4
		public static FAMILIAR_VICTIM_REACTION ApplyFamiliarVictimReaction(SimMurderTarget murderTarget, ref int outcome) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2B08C Offset: 0x4A2B08C VA: 0x4A2B08C
		private static bool IsFamiliarVictimEffectActive(SimMurderTarget murderTarget) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2B1E0 Offset: 0x4A2B1E0 VA: 0x4A2B1E0
		private static bool IsFamiliarVictim(SimMurderTarget murderTarget) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2B208 Offset: 0x4A2B208 VA: 0x4A2B208
		public static bool CheckGainHappinessAfterMurder() { throw new System.NotImplementedException(); }


		// RVA: 0x4A2B234 Offset: 0x4A2B234 VA: 0x4A2B234
		public static float GetHappinessAfterMurder() { throw new System.NotImplementedException(); }


		// RVA: 0x4A2B258 Offset: 0x4A2B258 VA: 0x4A2B258
		public static float MurderSuccessChance(float value, float total) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2B364 Offset: 0x4A2B364 VA: 0x4A2B364
		public static bool TryIncreaseMurderSuccessStreak() { throw new System.NotImplementedException(); }


		// RVA: 0x4A2B3F4 Offset: 0x4A2B3F4 VA: 0x4A2B3F4
		public static void ResetMurderSuccessStreak() { throw new System.NotImplementedException(); }


		// RVA: 0x4A2B45C Offset: 0x4A2B45C VA: 0x4A2B45C
		public static int EscapeArrestChance(int odds, ArrayList crimeArray) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2B728 Offset: 0x4A2B728 VA: 0x4A2B728
		public static RibbonEffectId EscapeArrestRibbonEffect(ArrayList crimeArray) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2B808 Offset: 0x4A2B808 VA: 0x4A2B808
		public static bool TryIncreaseMurderEscapeStreak(ArrayList crimeArray) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2B980 Offset: 0x4A2B980 VA: 0x4A2B980
		public static void ResetMurderEscapeStreak() { throw new System.NotImplementedException(); }


		// RVA: 0x4A2B9E8 Offset: 0x4A2B9E8 VA: 0x4A2B9E8
		public static void ResetMurderEscapeStreakOnFailedEscape(ArrayList crimeArray) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2AD38 Offset: 0x4A2AD38 VA: 0x4A2AD38
		private static bool IsTriggeredByMurder(ArrayList crimeArray) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2BB00 Offset: 0x4A2BB00 VA: 0x4A2BB00
		private static bool IsMurderCrime(SimCrime crime) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2BB18 Offset: 0x4A2BB18 VA: 0x4A2BB18
		public static float GetCaughtChance(float value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2BB2C Offset: 0x4A2BB2C VA: 0x4A2BB2C
		public static bool CheckSerialKiller(SimMurder lastMurder, out int murderCount) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2BBB8 Offset: 0x4A2BBB8 VA: 0x4A2BBB8
		private static int MurderMethodCount(SimMurder lastMurder) { throw new System.NotImplementedException(); }

	}

}
