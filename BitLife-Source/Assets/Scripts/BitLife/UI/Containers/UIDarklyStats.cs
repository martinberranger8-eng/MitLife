namespace BitLife.UI.Containers
{
	public class UIDarklyStats : UIDarkly // TypeDefIndex: 7212
	{
		// Fields
		private const float TABLE_VERTICAL_INSET = 0;
		private const float TABLE_HORIZONTAL_INSET = 60;
		[SerializeField]
		private UIScenarioManager scenarioManager; // 0x60
		[SerializeField]
		private CandyImage shadeBackground; // 0x68
		[SerializeField]
		private CandyImage statsBackground; // 0x70
		[SerializeField]
		private CandyImage sash; // 0x78
		[SerializeField]
		private CandyButton shareButton; // 0x80
		[SerializeField]
		private CandyText statsName; // 0x88
		[SerializeField]
		private CandyText date; // 0x90
		[SerializeField]
		private CandyScroller scroller; // 0x98
		[SerializeField]
		private CandyTable table; // 0xA0
		[SerializeField]
		private GameObject tableToObitSpace; // 0xA8
		[SerializeField]
		private CandyText obituary; // 0xB0
		[SerializeField]
		private GameObject obitToBarSpace; // 0xB8
		[SerializeField]
		private UIScenarioBarGraphs barGraphs; // 0xC0
		[SerializeField]
		private CandyImage grass; // 0xC8
		[SerializeField]
		private RectTransform contentRect; // 0xD0
		[SerializeField]
		private CandyButton continueButton; // 0xD8
		[SerializeField]
		private CandyButton timeMachineButton; // 0xE0
		[SerializeField]
		private CandyButton timeMachineButtonTextBased; // 0xE8
		[SerializeField]
		private GameObject claimItem; // 0xF0
		[SerializeField]
		private CandyButton claimItemButton; // 0xF8
		public Grave data; // 0x100
		private bool dailyRewardLifeEligible; // 0x108
		private bool dailyRewardClaimInFlight; // 0x109
		private bool dailyRewardStateInFlight; // 0x10A
		private bool dailyRewardExitInProgress; // 0x10B
		private bool dailyRewardCurrentLife; // 0x10C
		private string dailyRewardLifeId; // 0x110
		private UIDailyLifeRewardButton dailyRewardButton; // 0x118
		private Color fontColor; // 0x120

		// Properties
		private bool DailyRewardNavigationBlocked { get; }
		public bool CanPresentDailyReward { get; }

		// Methods

		// RVA: 0x483BAE4 Offset: 0x483BAE4 VA: 0x483BAE4
		public void SetupGravestone(Vector2 size, Grave data, bool wasLaunchedFromMainMenu, bool doesIncludeJournal, bool doesIncludeBulldozer) { throw new System.NotImplementedException(); }


		// RVA: 0x483BF64 Offset: 0x483BF64 VA: 0x483BF64
		private void SetupButtons() { throw new System.NotImplementedException(); }


		// RVA: 0x483CA6C Offset: 0x483CA6C VA: 0x483CA6C
		private static void ShowTimeMachineEntry(GameObject iconButton, GameObject textButton, bool available, bool hasUsedTimeMachine) { throw new System.NotImplementedException(); }


		// RVA: 0x483CABC Offset: 0x483CABC VA: 0x483CABC
		private void ContinueButtonPress() { throw new System.NotImplementedException(); }


		// RVA: 0x483CD40 Offset: 0x483CD40 VA: 0x483CD40
		private bool get_DailyRewardNavigationBlocked() { throw new System.NotImplementedException(); }


		// RVA: 0x483D224 Offset: 0x483D224 VA: 0x483D224
		public bool get_CanPresentDailyReward() { throw new System.NotImplementedException(); }


		// RVA: 0x483D06C Offset: 0x483D06C VA: 0x483D06C
		private void ContinueAfterReward() { throw new System.NotImplementedException(); }


		// RVA: 0x483D32C Offset: 0x483D32C VA: 0x483D32C
		private void TimeMachineButtonPress() { throw new System.NotImplementedException(); }


		// RVA: 0x483D684 Offset: 0x483D684 VA: 0x483D684
		private void Update() { throw new System.NotImplementedException(); }


		// RVA: 0x483C910 Offset: 0x483C910 VA: 0x483C910
		private void SetupHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x483C8A4 Offset: 0x483C8A4 VA: 0x483C8A4
		public void SetupDeathLog(Grave data) { throw new System.NotImplementedException(); }


		// RVA: 0x483DB24 Offset: 0x483DB24 VA: 0x483DB24
		private void SetupBarGraphs(Grave data) { throw new System.NotImplementedException(); }


		// RVA: 0x483DB90 Offset: 0x483DB90 VA: 0x483DB90
		private void SetupBarGraphsFromScratch(Grave data) { throw new System.NotImplementedException(); }


		// RVA: 0x483DA94 Offset: 0x483DA94 VA: 0x483DA94
		private void SetupObituary(Grave data) { throw new System.NotImplementedException(); }


		// RVA: 0x483D688 Offset: 0x483D688 VA: 0x483D688
		private void SetupTable(Grave data) { throw new System.NotImplementedException(); }


		// RVA: 0x483E2C8 Offset: 0x483E2C8 VA: 0x483E2C8
		public void OpenJournal() { throw new System.NotImplementedException(); }


		// RVA: 0x483E2CC Offset: 0x483E2CC VA: 0x483E2CC
		public void ExitGrave() { throw new System.NotImplementedException(); }


		// RVA: 0x483E324 Offset: 0x483E324 VA: 0x483E324
		public void Share() { throw new System.NotImplementedException(); }


		// RVA: 0x483E328 Offset: 0x483E328 VA: 0x483E328
		public void Bulldoze() { throw new System.NotImplementedException(); }


		// RVA: 0x483CE58 Offset: 0x483CE58 VA: 0x483CE58
		private void ClaimReward() { throw new System.NotImplementedException(); }


		// RVA: 0x483E370 Offset: 0x483E370 VA: 0x483E370
		private void ShowLifeRewardFailure() { throw new System.NotImplementedException(); }


		// RVA: 0x483C2E8 Offset: 0x483C2E8 VA: 0x483C2E8
		private void RefreshDailyRewardClaim() { throw new System.NotImplementedException(); }


		// RVA: 0x483E4D8 Offset: 0x483E4D8 VA: 0x483E4D8
		private void OnDestroy() { throw new System.NotImplementedException(); }


		// RVA: 0x483E588 Offset: 0x483E588 VA: 0x483E588
		public void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x483E59C Offset: 0x483E59C VA: 0x483E59C
		private void <ContinueButtonPress>b__34_0(bool success) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x483E664 Offset: 0x483E664 VA: 0x483E664
		private void <ContinueAfterReward>b__39_0() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x483E70C Offset: 0x483E70C VA: 0x483E70C
		private void <ClaimReward>b__52_0(DailyApiResult result) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x483E9B0 Offset: 0x483E9B0 VA: 0x483E9B0
		private void <ClaimReward>g__Complete|52_1() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x483EA58 Offset: 0x483EA58 VA: 0x483EA58
		private void <ShowLifeRewardFailure>b__53_0(int index) { throw new System.NotImplementedException(); }

	}

}
