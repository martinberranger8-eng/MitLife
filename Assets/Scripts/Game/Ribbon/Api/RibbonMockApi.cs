namespace Game.Ribbon.Api
{
	public sealed class RibbonMockApi : MockApiClient // TypeDefIndex: 8912
	{
		// Fields
		private const string ClaimsTable = "claims";
		public const string MockConfiguration = "CURRENT";
		public const string MockConfigVersion = "ribbons-mock";
		private readonly Func<long> _walletBalance; // 0x30

		// Methods

		// RVA: 0x4A76824 Offset: 0x4A76824 VA: 0x4A76824
		public void .ctor(string folder, Func<long> walletBalance) { throw new System.NotImplementedException(); }

		// RVA: 0x4A768D0 Offset: 0x4A768D0 VA: 0x4A768D0 Slot: 5
		protected override string Handle(ApiRequest request, string state) { throw new System.NotImplementedException(); }

		// RVA: 0x4A77F74 Offset: 0x4A77F74 VA: 0x4A77F74 Slot: 6
		protected override string Reply(ApiRequest request, string state) { throw new System.NotImplementedException(); }

		// RVA: 0x4A78628 Offset: 0x4A78628 VA: 0x4A78628
		private static JObject ServerConfig() { throw new System.NotImplementedException(); }

		// RVA: 0x4A78884 Offset: 0x4A78884 VA: 0x4A78884 Slot: 7
		protected override bool ClearsAppliedRequests(ApiRequest request) { throw new System.NotImplementedException(); }

		// RVA: 0x4A7796C Offset: 0x4A7796C VA: 0x4A7796C
		private RibbonMockApi.MockState RunDebugCommand(ApiRequest request) { throw new System.NotImplementedException(); }

		// RVA: 0x4A76CF8 Offset: 0x4A76CF8 VA: 0x4A76CF8
		private void ClaimReward(RibbonMockApi.MockState response, ApiRequest request) { throw new System.NotImplementedException(); }

		// RVA: 0x4A78484 Offset: 0x4A78484 VA: 0x4A78484
		private List<RibbonMockApi.ClaimRecord> ReadClaims() { throw new System.NotImplementedException(); }

		// RVA: 0x4A77BDC Offset: 0x4A77BDC VA: 0x4A77BDC
		private static void Apply(RibbonMockApi.MockState state, ApiRequest request) { throw new System.NotImplementedException(); }

		// RVA: 0x4A78A40 Offset: 0x4A78A40 VA: 0x4A78A40
		private static void Unlock(List<Ribbon> ribbons, string[] ribbonIds, bool allowLegacy, List<string> newlyUnlocked) { throw new System.NotImplementedException(); }

		// RVA: 0x4A78E20 Offset: 0x4A78E20 VA: 0x4A78E20
		private static void AddExperience(Ribbon ribbon, int experience) { throw new System.NotImplementedException(); }

		// RVA: 0x4A78D14 Offset: 0x4A78D14 VA: 0x4A78D14
		private static bool TryFind(List<Ribbon> ribbons, string ribbonId, out Ribbon ribbon) { throw new System.NotImplementedException(); }
	}

}
