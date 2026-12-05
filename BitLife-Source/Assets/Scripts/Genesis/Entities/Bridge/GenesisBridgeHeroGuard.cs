namespace Genesis.Entities.Bridge
{
	public static class GenesisBridgeHeroGuard // TypeDefIndex: 6703
	{
		// Fields
		public const string RejectionReason = "the hero is never bridged (Genesis reads the hero natively through {hero.*}; effects target the hero with BP_APPLY_EFFECT=<effect>|hero).";

		// Methods

		// RVA: 0x4645078 Offset: 0x4645078 VA: 0x4645078
		public static bool IsHero(SimPerson person) { throw new System.NotImplementedException(); }


		// RVA: 0x46450EC Offset: 0x46450EC VA: 0x46450EC
		public static bool RejectsBridging(SimPerson person) { throw new System.NotImplementedException(); }

	}

}
