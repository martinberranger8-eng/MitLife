namespace Game.Ribbon.UI
{
	public class UIRibbonProgressPopup : UIRibbonPopup // TypeDefIndex: 8889
	{
		// Fields
		public const string RESOURCE_PATH = "prefabs/Darklies/Darkly_RibbonProgressPopup";
		private const float CONTINUE_DELAY = 0.22;
		private const float INTRO_DELAY = 0.35;
		private const float FILL_SECONDS = 0.6;
		private const float LEVEL_UP_PAUSE = 0.25;
		private const float GREEN_FADE_SECONDS = 0.35;
		private const float MIN_SPEED_SCALE = 0.4;
		private const float PUNCH_SCALE = 1.15;
		private const float PUNCH_GROW_SECONDS = 0.08;
		private const float PUNCH_SETTLE_SECONDS = 0.18;
		private const float NOTICE_REVEAL_SECONDS = 0.4;
		private const float NOTICE_FADE_START = 0.35;
		private const float NOTICE_START_SCALE = 0.9;
		private const float NOTICE_STAGGER_SECONDS = 0.35;
		private const float NOTICE_LEAD_SECONDS = 0.25;
		private const float MAX_FRAME_STEP = 0.033333335;
		[SerializeField]
		private CandyText titleText; // 0x80
		[SerializeField]
		private CandyText bannerText; // 0x88
		[SerializeField]
		private UIRibbonProgressSummary summary; // 0x90
		[SerializeField]
		private CandyButton effectButton; // 0x98
		[SerializeField]
		private CandyButton rewardButton; // 0xA0
		[SerializeField]
		private CandyButton continueButton; // 0xA8
		private RibbonExperienceResult _result; // 0xB0
		private Action _onOpenRibbon; // 0xB8
		private Action _onOpenRewards; // 0xC0
		private Action _next; // 0xC8
		private float _speedScale; // 0xD0
		private bool _playOnReveal; // 0xD4
		private Coroutine _punch; // 0xD8
		private VerticalLayoutGroup _cardLayout; // 0xE0
		private int _cardPaddingBottom; // 0xE8
		private readonly Dictionary<CandyButton, float> _noticeReveals; // 0xF0
		private readonly HashSet<CandyButton> _noticesRevealing; // 0xF8
		[CompilerGenerated]
		private bool <IsAnimating>k__BackingField; // 0x100

		// Properties
		private bool IsAnimating { get; set; }
		private UIRibbonProgressBar ProgressBar { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4A70480 Offset: 0x4A70480 VA: 0x4A70480
		private bool get_IsAnimating() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A70488 Offset: 0x4A70488 VA: 0x4A70488
		private void set_IsAnimating(bool value) { throw new System.NotImplementedException(); }

		// RVA: 0x4A70490 Offset: 0x4A70490 VA: 0x4A70490
		private UIRibbonProgressBar get_ProgressBar() { throw new System.NotImplementedException(); }

		// RVA: 0x4A6E9AC Offset: 0x4A6E9AC VA: 0x4A6E9AC
		public static bool TryShow(RibbonExperienceResult result, Action onContinue, Action onOpenRibbon, Action onOpenRewards, bool animate = True) { throw new System.NotImplementedException(); }

		// RVA: 0x4A704AC Offset: 0x4A704AC VA: 0x4A704AC
		private void Setup(RibbonExperienceResult result, Action onContinue, Action onOpenRibbon, Action onOpenRewards, bool animate) { throw new System.NotImplementedException(); }

		// RVA: 0x4A71424 Offset: 0x4A71424 VA: 0x4A71424 Slot: 22
		protected override void OnRevealed() { throw new System.NotImplementedException(); }

		// RVA: 0x4A713CC Offset: 0x4A713CC VA: 0x4A713CC
		private void ShowEndState() { throw new System.NotImplementedException(); }

		// RVA: 0x4A7130C Offset: 0x4A7130C VA: 0x4A7130C
		private void ShowNotices() { throw new System.NotImplementedException(); }

		// RVA: 0x4A71518 Offset: 0x4A71518 VA: 0x4A71518
		private void RevealNoticesReachedAt(int level, float startDelay = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x4A71600 Offset: 0x4A71600 VA: 0x4A71600
		private void RevealNotice(CandyButton button, float startDelay) { throw new System.NotImplementedException(); }

		// RVA: 0x4A718A4 Offset: 0x4A718A4 VA: 0x4A718A4
		private IEnumerator RevealNoticeRoutine(CandyButton button, LayoutElement holder, float delay) { throw new System.NotImplementedException(); }

		// RVA: 0x4A7193C Offset: 0x4A7193C VA: 0x4A7193C
		private void SetNoticeReveal(CandyButton button, LayoutElement holder, CanvasGroup group, RectTransform buttonRect, float fullHeight, float p) { throw new System.NotImplementedException(); }

		// RVA: 0x4A71AF4 Offset: 0x4A71AF4 VA: 0x4A71AF4
		private void ApplyCardLayout() { throw new System.NotImplementedException(); }

		// RVA: 0x4A70BC8 Offset: 0x4A70BC8 VA: 0x4A70BC8
		private void SetupNotice(CandyButton button, string label, Action onClick) { throw new System.NotImplementedException(); }

		// RVA: 0x4A71E58 Offset: 0x4A71E58 VA: 0x4A71E58
		private void Leave(Action next) { throw new System.NotImplementedException(); }

		// RVA: 0x4A714AC Offset: 0x4A714AC VA: 0x4A714AC
		private IEnumerator PlayProgress() { throw new System.NotImplementedException(); }

		// RVA: 0x4A71F1C Offset: 0x4A71F1C VA: 0x4A71F1C
		private float FillDuration(float from, float to) { throw new System.NotImplementedException(); }

		// RVA: 0x4A71F6C Offset: 0x4A71F6C VA: 0x4A71F6C
		private IEnumerator Fill(int level, float granted, float from, float to) { throw new System.NotImplementedException(); }

		// RVA: 0x4A72030 Offset: 0x4A72030 VA: 0x4A72030
		private void PunchLevelBadge() { throw new System.NotImplementedException(); }

		// RVA: 0x4A72148 Offset: 0x4A72148 VA: 0x4A72148
		private IEnumerator Punch(RectTransform badge) { throw new System.NotImplementedException(); }

		// RVA: 0x4A721E4 Offset: 0x4A721E4 VA: 0x4A721E4
		private static void SetBadgeScale(RectTransform badge, float scale) { throw new System.NotImplementedException(); }

		// RVA: 0x4A722E0 Offset: 0x4A722E0 VA: 0x4A722E0
		private void OnDisable() { throw new System.NotImplementedException(); }

		// RVA: 0x4A70CAC Offset: 0x4A70CAC VA: 0x4A70CAC
		private void SetInteractable(bool interactable) { throw new System.NotImplementedException(); }

		// RVA: 0x4A70B34 Offset: 0x4A70B34 VA: 0x4A70B34
		private void SetLevelLabel(int level) { throw new System.NotImplementedException(); }

		// RVA: 0x4A724AC Offset: 0x4A724AC VA: 0x4A724AC
		private bool IsMax(int level) { throw new System.NotImplementedException(); }

		// RVA: 0x4A70FAC Offset: 0x4A70FAC VA: 0x4A70FAC
		private void ShowFractions(int level, float granted, float pending) { throw new System.NotImplementedException(); }

		// RVA: 0x4A70E2C Offset: 0x4A70E2C VA: 0x4A70E2C
		private float Fraction(int exp, int level) { throw new System.NotImplementedException(); }

		// RVA: 0x4A72528 Offset: 0x4A72528 VA: 0x4A72528
		public void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A725F8 Offset: 0x4A725F8 VA: 0x4A725F8
		private void <Setup>b__40_0() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A72694 Offset: 0x4A72694 VA: 0x4A72694
		private void <Setup>b__40_1() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A72730 Offset: 0x4A72730 VA: 0x4A72730
		private void <Setup>b__40_2() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A727C4 Offset: 0x4A727C4 VA: 0x4A727C4
		private void <Setup>b__40_3() { throw new System.NotImplementedException(); }
	}

}
