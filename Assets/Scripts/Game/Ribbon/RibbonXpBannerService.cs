namespace Game.Ribbon
{
	public sealed class RibbonXpBannerService : Service<RibbonXpBannerService> // TypeDefIndex: 8820
	{
		// Fields
		private const float HomeScreenSettleSeconds = 0.35;
		private readonly List<RibbonXpBannerService.PendingBanner> _pending; // 0x18
		private Coroutine _routine; // 0x20
		private bool _capNoticeQueued; // 0x28
		private int _capLostXp; // 0x2C

		// Methods

		// RVA: 0x4A52E8C Offset: 0x4A52E8C VA: 0x4A52E8C Slot: 4
		public override IEnumerator Start(Action<bool> onComplete) { throw new System.NotImplementedException(); }

		// RVA: 0x4A52F28 Offset: 0x4A52F28 VA: 0x4A52F28 Slot: 5
		public override IEnumerator Stop() { throw new System.NotImplementedException(); }

		// RVA: 0x4A52FC0 Offset: 0x4A52FC0 VA: 0x4A52FC0
		private void OnExperienceAdded(string ribbonId, int experience, string source) { throw new System.NotImplementedException(); }

		// RVA: 0x4A5334C Offset: 0x4A5334C VA: 0x4A5334C
		private void OnExperienceCapped(string ribbonId, RibbonXpCategory category, int lostExperience) { throw new System.NotImplementedException(); }

		// RVA: 0x4A53818 Offset: 0x4A53818 VA: 0x4A53818
		private void OnLifeLoaded(Life life) { throw new System.NotImplementedException(); }

		// RVA: 0x4A532E0 Offset: 0x4A532E0 VA: 0x4A532E0
		private IEnumerator ShowWhenOnHomeScreen() { throw new System.NotImplementedException(); }

		// RVA: 0x4A53524 Offset: 0x4A53524 VA: 0x4A53524
		private static bool IsCapNoticeDue() { throw new System.NotImplementedException(); }

		// RVA: 0x4A539AC Offset: 0x4A539AC VA: 0x4A539AC
		private void ShowCapNotice() { throw new System.NotImplementedException(); }

		// RVA: 0x4A53CF4 Offset: 0x4A53CF4 VA: 0x4A53CF4
		private static bool CanShowBanner() { throw new System.NotImplementedException(); }

		// RVA: 0x4A53E68 Offset: 0x4A53E68 VA: 0x4A53E68
		private static void Show(RibbonXpBannerService.PendingBanner banner) { throw new System.NotImplementedException(); }

		// RVA: 0x4A53F68 Offset: 0x4A53F68 VA: 0x4A53F68
		internal static void ShowBanner(string ribbonId, int level, int gained, int lifeExperience) { throw new System.NotImplementedException(); }

		// RVA: 0x4A5381C Offset: 0x4A5381C VA: 0x4A5381C
		private void Clear() { throw new System.NotImplementedException(); }

		// RVA: 0x4A3CB50 Offset: 0x4A3CB50 VA: 0x4A3CB50
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
