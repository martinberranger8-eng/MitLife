namespace BitLife.UI.Containers
{
	public class UIDarklyCustomLife : UIDarkly // TypeDefIndex: 7151
	{
		// Fields
		[SerializeField]
		private CandyImage titleEmoji; // 0x60
		[SerializeField]
		private CandyText details; // 0x68
		[SerializeField]
		private CandyButton specialLivesButton; // 0x70
		[SerializeField]
		private CandyButton useTokensButton; // 0x78
		[SerializeField]
		private UIDarklyButton startTokenLifeButton; // 0x80
		[SerializeField]
		private GameObject specialLivesButtonSeparator; // 0x88
		[SerializeField]
		private GameObject useTokensButtonSeparator; // 0x90
		[SerializeField]
		private CandyButton startLifeButton; // 0x98
		[SerializeField]
		private CandyButton customLifeButton; // 0xA0
		[SerializeField]
		private CandyButton equipRibbonButton; // 0xA8
		[SerializeField]
		private CandyImage separator; // 0xB0
		[SerializeField]
		private CandyScroller scroller; // 0xB8
		[SerializeField]
		private CandyButton nameButton; // 0xC0
		[SerializeField]
		private CandyButton genderButton; // 0xC8
		[SerializeField]
		private CandyButton countryButton; // 0xD0
		[SerializeField]
		private CandyButton cityButton; // 0xD8
		[SerializeField]
		private CandyButton royalStatusButton; // 0xE0
		[SerializeField]
		private CandyButton magicStatusButton; // 0xE8
		[SerializeField]
		private CandyButton specialTalentButton; // 0xF0
		[SerializeField]
		private CandyButton appearanceButton; // 0xF8
		[SerializeField]
		private CandyButton attributesButton; // 0x100
		[SerializeField]
		private CandyButton piggyBankButton; // 0x108
		[SerializeField]
		private Transform space; // 0x110
		private bool lifeModified; // 0x118
		private int chosenSubGroup; // 0x11C
		private bool nameEdited; // 0x120
		private GodModePersonConfig personConfig; // 0x128
		private string city; // 0x130
		private int gender; // 0x138
		private string firstName; // 0x140
		private string lastName; // 0x148
		private DataCountry country; // 0x150
		private bool isInitialDarkly; // 0x158
		private StuffItem tokenLifeItem; // 0x160
		private string nameButtonEmojiString; // 0x168
		private bool hasBeenInitiatied; // 0x170
		private bool goToPaywall; // 0x171
		private const float RibbonButtonPpuMultiplier = 0.65;
		private const float RibbonButtonWidth = 900;
		private static readonly Vector2 RibbonDotInset; // 0x0

		// Properties
		public override bool ShouldTranslateUI { get; }

		// Methods

		// RVA: 0x4804284 Offset: 0x4804284 VA: 0x4804284 Slot: 4
		public override bool get_ShouldTranslateUI() { throw new System.NotImplementedException(); }

		// RVA: 0x480428C Offset: 0x480428C VA: 0x480428C Slot: 7
		public override void UpdateDarklyButtons() { throw new System.NotImplementedException(); }

		// RVA: 0x48042A4 Offset: 0x48042A4 VA: 0x48042A4
		private void SetupSpecialButtons() { throw new System.NotImplementedException(); }

		// RVA: 0x4804298 Offset: 0x4804298 VA: 0x4804298
		private void RefreshSetup() { throw new System.NotImplementedException(); }

		// RVA: 0x48047A4 Offset: 0x48047A4 VA: 0x48047A4
		public void Setup(bool isInitialDarkly, StuffItem tokenLifeItem) { throw new System.NotImplementedException(); }

		// RVA: 0x4806148 Offset: 0x4806148 VA: 0x4806148
		public static bool ShouldShowMagicStatus(MonetizationVars moneyVars) { throw new System.NotImplementedException(); }

		// RVA: 0x4805C9C Offset: 0x4805C9C VA: 0x4805C9C
		private void UpdateMagicStatusButton() { throw new System.NotImplementedException(); }

		// RVA: 0x4805978 Offset: 0x4805978 VA: 0x4805978
		public int UpdateSpecialTalentButton() { throw new System.NotImplementedException(); }

		// RVA: 0x480626C Offset: 0x480626C VA: 0x480626C
		private string EmojiStringForRoyalStatus() { throw new System.NotImplementedException(); }

		// RVA: 0x48056A8 Offset: 0x48056A8 VA: 0x48056A8
		public int UpdateRoyalStatusButton() { throw new System.NotImplementedException(); }

		// RVA: 0x48063CC Offset: 0x48063CC VA: 0x48063CC
		public string GetNameButtonEmojiString() { throw new System.NotImplementedException(); }

		// RVA: 0x480524C Offset: 0x480524C VA: 0x480524C
		public void RandomizeCustomLifeWithSkew(bool skew) { throw new System.NotImplementedException(); }

		// RVA: 0x48063D4 Offset: 0x48063D4 VA: 0x48063D4
		public void CreateRandomCity() { throw new System.NotImplementedException(); }

		// RVA: 0x4806458 Offset: 0x4806458 VA: 0x4806458
		public void CreateRandomName() { throw new System.NotImplementedException(); }

		// RVA: 0x48064D4 Offset: 0x48064D4 VA: 0x48064D4
		public void StartCustomLife() { throw new System.NotImplementedException(); }

		// RVA: 0x4806554 Offset: 0x4806554 VA: 0x4806554
		private void ConfirmGodModeForNewLife(Action start) { throw new System.NotImplementedException(); }

		// RVA: 0x4806700 Offset: 0x4806700 VA: 0x4806700
		private void StartConfirmedCustomLife() { throw new System.NotImplementedException(); }

		// RVA: 0x4806998 Offset: 0x4806998 VA: 0x4806998
		public void StartCustomLifeWithPiggyBank() { throw new System.NotImplementedException(); }

		// RVA: 0x480536C Offset: 0x480536C VA: 0x480536C
		public void RefreshRibbonButton() { throw new System.NotImplementedException(); }

		// RVA: 0x4806AA8 Offset: 0x4806AA8 VA: 0x4806AA8
		private void RefreshRibbonDot() { throw new System.NotImplementedException(); }

		// RVA: 0x4806C1C Offset: 0x4806C1C VA: 0x4806C1C
		private void OnEnable() { throw new System.NotImplementedException(); }

		// RVA: 0x4806CC8 Offset: 0x4806CC8 VA: 0x4806CC8
		private void OnDisable() { throw new System.NotImplementedException(); }

		// RVA: 0x4806D74 Offset: 0x4806D74 VA: 0x4806D74
		public void ChooseRibbon() { throw new System.NotImplementedException(); }

		// RVA: 0x4806E14 Offset: 0x4806E14 VA: 0x4806E14
		public void Randomize() { throw new System.NotImplementedException(); }

		// RVA: 0x4806E58 Offset: 0x4806E58 VA: 0x4806E58
		public void ChooseName() { throw new System.NotImplementedException(); }

		// RVA: 0x4806E84 Offset: 0x4806E84 VA: 0x4806E84
		public void ChooseGender() { throw new System.NotImplementedException(); }

		// RVA: 0x4806EB4 Offset: 0x4806EB4 VA: 0x4806EB4
		public void ChooseCountry() { throw new System.NotImplementedException(); }

		// RVA: 0x4806EE8 Offset: 0x4806EE8 VA: 0x4806EE8
		public void ChooseCity() { throw new System.NotImplementedException(); }

		// RVA: 0x4806F1C Offset: 0x4806F1C VA: 0x4806F1C
		public void ChooseSpecialTalent() { throw new System.NotImplementedException(); }

		// RVA: 0x4806FB8 Offset: 0x4806FB8 VA: 0x4806FB8
		public void ChooseRoyalStatus() { throw new System.NotImplementedException(); }

		// RVA: 0x4807078 Offset: 0x4807078 VA: 0x4807078
		private void ChooseMagicStatus() { throw new System.NotImplementedException(); }

		// RVA: 0x48071C8 Offset: 0x48071C8 VA: 0x48071C8
		public void ChooseAppearance() { throw new System.NotImplementedException(); }

		// RVA: 0x4807350 Offset: 0x4807350 VA: 0x4807350
		public void ChooseAttributes() { throw new System.NotImplementedException(); }

		// RVA: 0x4807408 Offset: 0x4807408 VA: 0x4807408
		private void ChooseSpecialLife() { throw new System.NotImplementedException(); }

		// RVA: 0x480742C Offset: 0x480742C VA: 0x480742C
		private void ChooseUseTokens() { throw new System.NotImplementedException(); }

		// RVA: 0x4807450 Offset: 0x4807450 VA: 0x4807450 Slot: 19
		public override int GetSubGroupType() { throw new System.NotImplementedException(); }

		// RVA: 0x4807458 Offset: 0x4807458 VA: 0x4807458 Slot: 17
		public override DataCountry GetCountry() { throw new System.NotImplementedException(); }

		// RVA: 0x4807460 Offset: 0x4807460 VA: 0x4807460 Slot: 20
		public override string GetCity() { throw new System.NotImplementedException(); }

		// RVA: 0x4807468 Offset: 0x4807468 VA: 0x4807468 Slot: 16
		public override int GetGender() { throw new System.NotImplementedException(); }

		// RVA: 0x4807470 Offset: 0x4807470 VA: 0x4807470 Slot: 14
		public override string GetFirstName() { throw new System.NotImplementedException(); }

		// RVA: 0x4807478 Offset: 0x4807478 VA: 0x4807478 Slot: 15
		public override string GetLastName() { throw new System.NotImplementedException(); }

		// RVA: 0x4807480 Offset: 0x4807480 VA: 0x4807480 Slot: 18
		public override GodModePersonConfig GetPersonConfig() { throw new System.NotImplementedException(); }

		// RVA: 0x4807488 Offset: 0x4807488 VA: 0x4807488
		public void UpdateWithRandomize() { throw new System.NotImplementedException(); }

		// RVA: 0x48074CC Offset: 0x48074CC VA: 0x48074CC
		public void UpdateWithNames(string firstName, string lastName) { throw new System.NotImplementedException(); }

		// RVA: 0x48075FC Offset: 0x48075FC VA: 0x48075FC
		public void UpdateWithGender(int gender) { throw new System.NotImplementedException(); }

		// RVA: 0x4807660 Offset: 0x4807660 VA: 0x4807660
		public void UpdateWithCountryName(string countryName) { throw new System.NotImplementedException(); }

		// RVA: 0x480776C Offset: 0x480776C VA: 0x480776C
		public void UpdateWithCity(string city) { throw new System.NotImplementedException(); }

		// RVA: 0x48077B8 Offset: 0x48077B8 VA: 0x48077B8
		public void UpdateWithRoyalRank(int royalRank) { throw new System.NotImplementedException(); }

		// RVA: 0x48077EC Offset: 0x48077EC VA: 0x48077EC
		public void UpdateWithSpecialTalent(int specialTalent) { throw new System.NotImplementedException(); }

		// RVA: 0x4807820 Offset: 0x4807820 VA: 0x4807820
		public void UpdateWithPersonalConfig(GodModePersonConfig personConfig) { throw new System.NotImplementedException(); }

		// RVA: 0x4807870 Offset: 0x4807870 VA: 0x4807870
		public void UpdateWithSelectedMagicStatus(GodModePersonConfig personConfig) { throw new System.NotImplementedException(); }

		// RVA: 0x48078C4 Offset: 0x48078C4 VA: 0x48078C4
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x48078D4 Offset: 0x48078D4 VA: 0x48078D4
		private static void .cctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4807924 Offset: 0x4807924 VA: 0x4807924
		private void <SetupSpecialButtons>b__40_0(List<StuffItem> items) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4807D10 Offset: 0x4807D10 VA: 0x4807D10
		private void <Setup>b__42_0(List<string> result) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4807D90 Offset: 0x4807D90 VA: 0x4807D90
		private void <StartCustomLifeWithPiggyBank>b__55_0() { throw new System.NotImplementedException(); }
	}

}
