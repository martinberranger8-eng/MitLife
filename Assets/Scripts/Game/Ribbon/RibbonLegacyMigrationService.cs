namespace Game.Ribbon
{
	public sealed class RibbonLegacyMigrationService : Service<RibbonLegacyMigrationService> // TypeDefIndex: 8762
	{
		// Fields
		private const string DonePrefsKeyPrefix = "ribbon_legacy_migration_done_";
		private bool _sending; // 0x11
		private AccountScope _sendingScope; // 0x18
		private RibbonPendingExperience _pending; // 0x28

		// Methods

		// RVA: 0x4A3E630 Offset: 0x4A3E630 VA: 0x4A3E630 Slot: 4
		public override IEnumerator Start(Action<bool> onComplete) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3E6CC Offset: 0x4A3E6CC VA: 0x4A3E6CC Slot: 5
		public override IEnumerator Stop() { throw new System.NotImplementedException(); }

		// RVA: 0x4A3E764 Offset: 0x4A3E764 VA: 0x4A3E764
		private void TryMigrate() { throw new System.NotImplementedException(); }

		// RVA: 0x4A3ED84 Offset: 0x4A3ED84 VA: 0x4A3ED84
		private Action<Action> Present(RibbonExperienceResult result, RibbonPendingExperience pending, AccountScope scope) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3EF58 Offset: 0x4A3EF58 VA: 0x4A3EF58
		private static bool HasEarnedBadge(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3CD30 Offset: 0x4A3CD30 VA: 0x4A3CD30
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
