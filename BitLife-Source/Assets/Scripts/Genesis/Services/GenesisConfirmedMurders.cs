namespace Genesis.Services
{
	public static class GenesisConfirmedMurders // TypeDefIndex: 6435
	{
		// Fields
		public const string EventName = "person_murdered";
		internal const string CommittedReceiptMemoryKey = "lc_committed_murder_receipt";
		private static readonly ConditionalWeakTable<SimPerson, GenesisConfirmedMurderReceipt> Pending; // 0x0
		[ThreadStatic]
		private static GenesisConfirmedMurders.MutationScope _currentScope; // 0x80000000

		// Properties
		internal static GenesisConfirmedMurderReceipt CurrentCommittedReceipt { get; }

		// Methods

		// RVA: 0x458BDD8 Offset: 0x458BDD8 VA: 0x458BDD8
		internal static GenesisConfirmedMurderReceipt get_CurrentCommittedReceipt() { throw new System.NotImplementedException(); }


		// RVA: 0x458BE64 Offset: 0x458BE64 VA: 0x458BE64
		internal static void DiscardPending(SimPerson victim) { throw new System.NotImplementedException(); }


		// RVA: 0x458BEF8 Offset: 0x458BEF8 VA: 0x458BEF8
		internal static void Stage(GenesisConfirmedMurderReceipt receipt) { throw new System.NotImplementedException(); }


		// RVA: 0x458BFC0 Offset: 0x458BFC0 VA: 0x458BFC0
		public static bool ConfirmLatest(SimPerson victim, Scenario nativeHost) { throw new System.NotImplementedException(); }


		// RVA: 0x458C2C0 Offset: 0x458C2C0 VA: 0x458C2C0
		private static Scenario Deliver(GenesisConfirmedMurderReceipt receipt, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x458C5E0 Offset: 0x458C5E0 VA: 0x458C5E0
		internal static GenesisConfirmedMurders.MutationScope BeginMutationScope(ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x458C784 Offset: 0x458C784 VA: 0x458C784
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
