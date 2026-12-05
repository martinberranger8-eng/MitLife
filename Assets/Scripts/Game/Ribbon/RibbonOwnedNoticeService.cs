namespace Game.Ribbon
{
	public sealed class RibbonOwnedNoticeService : Service<RibbonOwnedNoticeService> // TypeDefIndex: 8785
	{
		// Fields
		private const string LogTag = "[RibbonOwnedNotice]";
		private const string PrefShownPrefix = "ribbon_owned_notice_shown_";

		// Properties
		private static string PrefKey { get; }
		private static bool IsShown { get; }

		// Methods

		// RVA: 0x4A467A0 Offset: 0x4A467A0 VA: 0x4A467A0
		private static string get_PrefKey() { throw new System.NotImplementedException(); }

		// RVA: 0x4A467F4 Offset: 0x4A467F4 VA: 0x4A467F4
		private static bool get_IsShown() { throw new System.NotImplementedException(); }

		// RVA: 0x4A46860 Offset: 0x4A46860 VA: 0x4A46860 Slot: 4
		public override IEnumerator Start(Action<bool> onComplete) { throw new System.NotImplementedException(); }

		// RVA: 0x4A468F8 Offset: 0x4A468F8 VA: 0x4A468F8 Slot: 5
		public override IEnumerator Stop() { throw new System.NotImplementedException(); }

		// RVA: 0x4A46980 Offset: 0x4A46980 VA: 0x4A46980
		private static void OnNewRibbonUnlocked(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A46A3C Offset: 0x4A46A3C VA: 0x4A46A3C
		private static void Present(List<string> ribbonIds, int index, Action done) { throw new System.NotImplementedException(); }

		// RVA: 0x4A46984 Offset: 0x4A46984 VA: 0x4A46984
		private static void MarkShown() { throw new System.NotImplementedException(); }

		// RVA: 0x4A3CCD8 Offset: 0x4A3CCD8 VA: 0x4A3CCD8
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
