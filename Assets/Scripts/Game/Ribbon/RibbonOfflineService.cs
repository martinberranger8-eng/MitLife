namespace Game.Ribbon
{
	public sealed class RibbonOfflineService : Service<RibbonOfflineService> // TypeDefIndex: 8779
	{
		// Fields
		private const string LogTag = "[GameSystems] [RibbonOfflineService]";
		private const float TryAgainTimeoutSeconds = 30;
		private const float SendTimeoutSeconds = 40;
		private Life _newLifeOpenedFrom; // 0x18
		private bool _warnedOnStop; // 0x20
		private bool _tryingAgain; // 0x21
		private static bool _startupWarningPending; // 0x0

		// Properties
		public static string ConnectionReason { get; }

		// Methods

		[RuntimeInitializeOnLoadMethod(1)]
		// RVA: 0x4A42568 Offset: 0x4A42568 VA: 0x4A42568
		private static void SubscribeStartupWarning() { throw new System.NotImplementedException(); }

		// RVA: 0x4A42630 Offset: 0x4A42630 VA: 0x4A42630 Slot: 5
		public override IEnumerator Stop() { throw new System.NotImplementedException(); }

		// RVA: 0x4A426C8 Offset: 0x4A426C8 VA: 0x4A426C8
		private static void OnSystemStopped(GameSystem system) { throw new System.NotImplementedException(); }

		// RVA: 0x4A42AD8 Offset: 0x4A42AD8 VA: 0x4A42AD8
		private IEnumerator WarnWhenGameplayShows(RibbonSystem system) { throw new System.NotImplementedException(); }

		// RVA: 0x4A42988 Offset: 0x4A42988 VA: 0x4A42988
		public static bool IsStoppedByConnection(out bool offline, out string error) { throw new System.NotImplementedException(); }

		// RVA: 0x4A42B74 Offset: 0x4A42B74 VA: 0x4A42B74
		public static string get_ConnectionReason() { throw new System.NotImplementedException(); }

		// RVA: 0x4A42C18 Offset: 0x4A42C18 VA: 0x4A42C18
		private void ShowWarning() { throw new System.NotImplementedException(); }

		// RVA: 0x4A42F44 Offset: 0x4A42F44 VA: 0x4A42F44
		private void ShowOfflineAlert() { throw new System.NotImplementedException(); }

		// RVA: 0x4A43248 Offset: 0x4A43248 VA: 0x4A43248
		private void ShowUnavailableAlert() { throw new System.NotImplementedException(); }

		// RVA: 0x4A42DBC Offset: 0x4A42DBC VA: 0x4A42DBC
		private bool ShouldWarn(out bool offline) { throw new System.NotImplementedException(); }

		// RVA: 0x4A430C4 Offset: 0x4A430C4 VA: 0x4A430C4
		private void ShowErrorAlert() { throw new System.NotImplementedException(); }

		// RVA: 0x4A43650 Offset: 0x4A43650 VA: 0x4A43650
		private string WithDebugError(string body) { throw new System.NotImplementedException(); }

		// RVA: 0x4A43658 Offset: 0x4A43658 VA: 0x4A43658
		private void ConfirmContinueWithoutRibbons(string body, string confirmLabel, string cancelLabel, Action onCancel) { throw new System.NotImplementedException(); }

		// RVA: 0x4A43844 Offset: 0x4A43844 VA: 0x4A43844
		public static void TryAgain(Action<bool> onDone) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4398C Offset: 0x4A4398C VA: 0x4A4398C
		private static IEnumerator TryAgainRoutine(Action<bool> onDone) { throw new System.NotImplementedException(); }

		// RVA: 0x4A43A24 Offset: 0x4A43A24 VA: 0x4A43A24
		private bool CanGiveUpRibbon() { throw new System.NotImplementedException(); }

		// RVA: 0x4A4341C Offset: 0x4A4341C VA: 0x4A4341C
		private static bool HasEquippedRibbon(Life life) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4357C Offset: 0x4A4357C VA: 0x4A4357C
		private static bool HasRibbonAtStake(Life life) { throw new System.NotImplementedException(); }

		// RVA: 0x4A43B2C Offset: 0x4A43B2C VA: 0x4A43B2C
		public static void WaitForPendingThenAsk(RibbonLifeSnapshot snapshot, Action<string> onDone, string connectionReason) { throw new System.NotImplementedException(); }

		// RVA: 0x4A43C4C Offset: 0x4A43C4C VA: 0x4A43C4C
		private IEnumerator WaitForPendingRoutine(RibbonLifeSnapshot snapshot, Action<string> onDone, string connectionReason) { throw new System.NotImplementedException(); }

		// RVA: 0x4A43CF8 Offset: 0x4A43CF8 VA: 0x4A43CF8
		public static void AskAtDeath(bool offline, RibbonLifeSnapshot snapshot, string connectionReason, Action tryAgain, Action skip) { throw new System.NotImplementedException(); }

		// RVA: 0x4A43FB8 Offset: 0x4A43FB8 VA: 0x4A43FB8
		public static void TellOfflineModeAtDeath(bool hadRibbon, Action onDone) { throw new System.NotImplementedException(); }

		// RVA: 0x4A441F0 Offset: 0x4A441F0 VA: 0x4A441F0
		public static void ContinueWithoutRibbons() { throw new System.NotImplementedException(); }

		// RVA: 0x4A44614 Offset: 0x4A44614 VA: 0x4A44614
		public static void StartNewLife() { throw new System.NotImplementedException(); }

		// RVA: 0x4A447A0 Offset: 0x4A447A0 VA: 0x4A447A0
		public static void OnDarkliesClosed() { throw new System.NotImplementedException(); }

		// RVA: 0x4A3CAA0 Offset: 0x4A3CAA0 VA: 0x4A3CAA0
		public void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A449B8 Offset: 0x4A449B8 VA: 0x4A449B8
		private void <ShowOfflineAlert>b__15_0(int index) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A44A04 Offset: 0x4A44A04 VA: 0x4A44A04
		private void <ShowUnavailableAlert>b__16_0(int index) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A44AF8 Offset: 0x4A44AF8 VA: 0x4A44AF8
		private void <ShowErrorAlert>b__18_0(int index) { throw new System.NotImplementedException(); }
	}

}
