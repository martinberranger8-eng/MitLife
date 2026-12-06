namespace BitLife.UI.Containers
{
	public class UIListItem : MonoBehaviour // TypeDefIndex: 7268
	{
		// Fields
		private const float ALPHA_MIN_THRESHOLD = 0.01;
		private const float HEIGHT_NORMAL = 224;
		private const float HEIGHT_NORMAL_TABLET = 168;
		private const float HEIGHT_SEPARATOR = 69;
		private const float HEIGHT_SEPARATOR_TABLET = 52;
		private const float HEIGHT_ADDITION_FOR_COPYRIGHT = 30;
		private const float HEIGHT_ADDITION_FOR_COPYRIGHT_TABLET = 22.5;
		private const float RIGHT_SIDE_GAP = 60;
		private const float SECONDARY_IMAGE_SPACE = 150;
		private const float SECONDARY_IMAGE_SPACE_WIDE = 260;
		private const float RIGHT_SIDE_SPACE = 104;
		private const float LIVE_IMAGE_SPACE = 120;
		private const float PRIMARY_IMAGE_SPACE = 80;
		private const float BUBBLE_TYPE_BANNER_POS_X = 27;
		private const float BUBBLE_TYPE_BANNER_POS_Y = -18;
		private const float ANGLED_TYPE_BANNER_POS_X = 0;
		private const float ANGLED_TYPE_BANNER_POS_Y = 0;
		private const float STOCK_TICKER_ANIM_DURATION_PER_100_PIXELS = 1;
		private const string STOCK_COLOR_POSITIVE = "4c9845";
		private const string STOCK_COLOR_NEGATIVE = "e53000";
		private const char STOCK_UP = '\x25b2';
		private const char STOCK_DOWN = '\x25bc';
		private const string BLACKMARKET_BG = "FDE6FF";
		private const string BLACKMARKET_PRIMARY_TEXT = "525C7B";
		private const string BLACKMARKET_SECONDARY_TEXT = "49526D";
		private const string BLACKMARKET_EMOJI_FADE_COLOR = "2B233E";
		private const float BLACKMARKET_EMOJI_FADE_STRENGTH = 0.7;
		private const float SALE_MODULE_WIDTH = 416;
		public Transform CustomHolder; // 0x20
		public UIList parentList; // 0x28
		[SerializeField]
		private LayoutElement layoutElement; // 0x30
		[SerializeField]
		private RectTransform rect; // 0x38
		[SerializeField]
		private UIFontManager fontManager; // 0x40
		[SerializeField]
		private ConstraintScaleBgUI scale; // 0x48
		[SerializeField]
		private CandyImage background; // 0x50
		[SerializeField]
		private CandyImage bgUnderlayGradient; // 0x58
		[SerializeField]
		private CandyImage bgOverlayPattern; // 0x60
		[SerializeField]
		private CandyButton itemButton; // 0x68
		[SerializeField]
		private AudioClip buttonSound; // 0x70
		[SerializeField]
		private CandyImage pressedStateDisplayObject; // 0x78
		[SerializeField]
		private UIRibbonPill ribbonPill; // 0x80
		[SerializeField]
		private UIRibbonPill ribbonBoostPill; // 0x88
		public RectTransform primaryTextContainer; // 0x90
		[SerializeField]
		private CandyText primaryText; // 0x98
		public List<CandyText> primaryTextPoolObjects; // 0xA0
		public List<int> availablePoolObjectIndices; // 0xA8
		public List<int> inUsePoolObjectIndices; // 0xB0
		private List<SimStock> stocks; // 0xB8
		private int stockListLeaderIndex; // 0xC0
		private int stockListTailIndex; // 0xC4
		[SerializeField]
		private CandyImage primaryEmoji; // 0xC8
		[SerializeField]
		private CandyImage statusEmoji; // 0xD0
		[SerializeField]
		private Texture2D tableLive; // 0xD8
		[SerializeField]
		private Texture2D tableEasy; // 0xE0
		[SerializeField]
		private Texture2D tableMedium; // 0xE8
		[SerializeField]
		private Texture2D tableHard; // 0xF0
		[SerializeField]
		private CandyImage secondaryImage; // 0xF8
		[SerializeField]
		private CandyText rightHandText; // 0x100
		[SerializeField]
		private CandyImage rightHandBanner; // 0x108
		[SerializeField]
		private CandyText rightHandBannerText; // 0x110
		[SerializeField]
		private CandyImage rightHandImage; // 0x118
		[SerializeField]
		private CandyImage prisonBarsImage; // 0x120
		[SerializeField]
		private Texture2D prisonBarsTexture; // 0x128
		[SerializeField]
		private CandyText secondLine; // 0x130
		[SerializeField]
		private CandyImage barGraphShadowImage; // 0x138
		[SerializeField]
		private CandyBarGraph barGraph; // 0x140
		[SerializeField]
		private CandyImage bottomBorder; // 0x148
		[SerializeField]
		private CandyButton privacyPolicyButton; // 0x150
		[SerializeField]
		private CandyText[] privacyPolicyTexts; // 0x158
		[SerializeField]
		private RectTransform clockAnimator; // 0x160
		[SerializeField]
		private Transform salesModuleParent; // 0x168
		[SerializeField]
		private UIListItemSalesModule salesModuleTemplate; // 0x170
		[SerializeField]
		private UIListItemSalesModule salesModuleTabletTemplate; // 0x178
		private UIListItemSalesModule salesModule; // 0x180
		[SerializeField]
		private CandyImage leftSperm; // 0x188
		[SerializeField]
		private CandyImage rightSperm; // 0x190
		public GameObject sortGroup; // 0x198
		[SerializeField]
		private CandyText sort; // 0x1A0
		[SerializeField]
		private CandyButton datePlayed; // 0x1A8
		[SerializeField]
		private CandyButton legacy; // 0x1B0
		[SerializeField]
		private CandyButton netWorth; // 0x1B8
		[SerializeField]
		private CandyButton ribbon; // 0x1C0
		[SerializeField]
		private CandyButton age; // 0x1C8
		[SerializeField]
		private CandyButton children; // 0x1D0
		[SerializeField]
		private CandyButton lovers; // 0x1D8
		private bool disabled; // 0x1E0
		private float runningWidth; // 0x1E4
		private float rightHandBannerWidth; // 0x1E8
		private float rightHandTextWidth; // 0x1EC
		private string marketPlacePriceForVoice; // 0x1F0
		private Color standardBgColor; // 0x1F8
		private float emojiWidth; // 0x208
		private float parentWidth; // 0x20C
		public ListItem data; // 0x210
		[CompilerGenerated]
		private bool <Checked>k__BackingField; // 0x218
		public string title; // 0x220
		public string emojiString; // 0x228
		public int indexInList; // 0x230
		public int childListSortCategory; // 0x234
		private bool isInEarnableList; // 0x238
		private int themeOverride; // 0x23C
		private bool gameVarsThemeIsDark; // 0x240
		private bool isAnOwnedItem; // 0x241
		private bool showsTimedMarketplaceAccess; // 0x242
		private int customType; // 0x244
		private Coroutine animateSaleTimerCoroutine; // 0x248
		private const float PILL_TEXT_GAP = 24;
		private const float PILL_MIN_TEXT_SCALE = 0.75;
		private const float PILL_TABLET_SCALE = 0.75;

		// Properties
		public CandyText PrimaryText { get; }
		public bool IsDisabled { get; }
		private bool Checked { get; set; }

		// Methods

		// RVA: 0x4850308 Offset: 0x4850308 VA: 0x4850308
		public CandyText get_PrimaryText() { throw new System.NotImplementedException(); }


		// RVA: 0x4850310 Offset: 0x4850310 VA: 0x4850310
		public bool get_IsDisabled() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4850318 Offset: 0x4850318 VA: 0x4850318
		private bool get_Checked() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4850320 Offset: 0x4850320 VA: 0x4850320
		private void set_Checked(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x4850328 Offset: 0x4850328 VA: 0x4850328
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x48503E4 Offset: 0x48503E4 VA: 0x48503E4
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x48504E8 Offset: 0x48504E8 VA: 0x48504E8
		private void OnTimeUpdate() { throw new System.NotImplementedException(); }


		// RVA: 0x48518D0 Offset: 0x48518D0 VA: 0x48518D0
		internal void RebindGenesisStateVariant(ListItem replacement) { throw new System.NotImplementedException(); }


		// RVA: 0x485192C Offset: 0x485192C VA: 0x485192C
		private void ResetGenesisStateVariantVisuals() { throw new System.NotImplementedException(); }


		// RVA: 0x4851F70 Offset: 0x4851F70 VA: 0x4851F70
		private AccessibleCandyButton GetReusableAccessibleButton() { throw new System.NotImplementedException(); }


		// RVA: 0x4851CF0 Offset: 0x4851CF0 VA: 0x4851CF0
		public void SetupListItem(ListItem data, bool isInEarnableList, AccessibleUIGroupRoot uapGroup, Color overrideColor, int indexInList, int childListSortCategory = 0, int customType = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x4853114 Offset: 0x4853114 VA: 0x4853114
		private void SetupStandardItem() { throw new System.NotImplementedException(); }


		// RVA: 0x48580CC Offset: 0x48580CC VA: 0x48580CC
		private IEnumerator AnimateSaleTimer(string timeString) { throw new System.NotImplementedException(); }


		// RVA: 0x48554C0 Offset: 0x48554C0 VA: 0x48554C0
		private void SaleModuleLogic() { throw new System.NotImplementedException(); }


		// RVA: 0x4853958 Offset: 0x4853958 VA: 0x4853958
		private void ThemeBackgroundLogic() { throw new System.NotImplementedException(); }


		// RVA: 0x4858E18 Offset: 0x4858E18 VA: 0x4858E18
		private void OnShopTypeChanged(UIShopType shopType) { throw new System.NotImplementedException(); }


		// RVA: 0x4853F94 Offset: 0x4853F94 VA: 0x4853F94
		private bool SetupRightHandPrice() { throw new System.NotImplementedException(); }


		// RVA: 0x485A144 Offset: 0x485A144 VA: 0x485A144
		private void SetupRightHandPriceBanner() { throw new System.NotImplementedException(); }


		// RVA: 0x485174C Offset: 0x485174C VA: 0x485174C
		private void UpdateClock() { throw new System.NotImplementedException(); }


		// RVA: 0x4855ABC Offset: 0x4855ABC VA: 0x4855ABC
		private bool SeasonsRightHandTextLogic() { throw new System.NotImplementedException(); }


		// RVA: 0x485A6F8 Offset: 0x485A6F8 VA: 0x485A6F8
		private void SetRightHandImage(Texture2D texture, bool force = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4857444 Offset: 0x4857444 VA: 0x4857444
		private void SeasonsStatusLogic() { throw new System.NotImplementedException(); }


		// RVA: 0x485A638 Offset: 0x485A638 VA: 0x485A638
		private void SetSize(CandyImage image, Vector2 size) { throw new System.NotImplementedException(); }


		// RVA: 0x485A7C0 Offset: 0x485A7C0 VA: 0x485A7C0
		private void SetAnchors(RectTransform rect, Vector2 both) { throw new System.NotImplementedException(); }


		// RVA: 0x485A5BC Offset: 0x485A5BC VA: 0x485A5BC
		private void SetPivot(RectTransform rect, Vector2 pivot, bool matchAnchors = True) { throw new System.NotImplementedException(); }

		// RVA: 0x4858144 Offset: 0x4858144 VA: 0x4858144
		private bool IsOwned(int action) { throw new System.NotImplementedException(); }


		// RVA: 0x4858E30 Offset: 0x4858E30 VA: 0x4858E30
		private string SetIsOwnedAndGetPrice(int action) { throw new System.NotImplementedException(); }


		// RVA: 0x485A9F4 Offset: 0x485A9F4 VA: 0x485A9F4
		private string AddCurrency(string p1, string p2) { throw new System.NotImplementedException(); }


		// RVA: 0x485800C Offset: 0x485800C VA: 0x485800C
		private void UAPLogic() { throw new System.NotImplementedException(); }


		// RVA: 0x4850AE4 Offset: 0x4850AE4 VA: 0x4850AE4
		private void SetUAPText() { throw new System.NotImplementedException(); }


		// RVA: 0x485721C Offset: 0x485721C VA: 0x485721C
		private void StatusEmojiLogic(bool setSize = True) { throw new System.NotImplementedException(); }

		// RVA: 0x4856D50 Offset: 0x4856D50 VA: 0x4856D50
		private void BarGraphLogic() { throw new System.NotImplementedException(); }


		// RVA: 0x485ABD8 Offset: 0x485ABD8 VA: 0x485ABD8
		public int GetBubbleCount() { throw new System.NotImplementedException(); }


		// RVA: 0x4850634 Offset: 0x4850634 VA: 0x4850634
		private void SecondLineTextLogic() { throw new System.NotImplementedException(); }


		// RVA: 0x485AC8C Offset: 0x485AC8C VA: 0x485AC8C
		public void StockMarketColoring() { throw new System.NotImplementedException(); }


		// RVA: 0x485B10C Offset: 0x485B10C VA: 0x485B10C
		public void PortfolioColoring(SimInvestment theInvestment) { throw new System.NotImplementedException(); }


		// RVA: 0x485B204 Offset: 0x485B204 VA: 0x485B204
		private void BondColoringAtStart() { throw new System.NotImplementedException(); }


		// RVA: 0x4856B00 Offset: 0x4856B00 VA: 0x4856B00
		private void PrimaryEmojiLogic() { throw new System.NotImplementedException(); }


		// RVA: 0x485670C Offset: 0x485670C VA: 0x485670C
		private void PrimaryTextLogic() { throw new System.NotImplementedException(); }


		// RVA: 0x485B370 Offset: 0x485B370 VA: 0x485B370
		public IEnumerator PrimaryTextObjectPoolLogic() { throw new System.NotImplementedException(); }


		// RVA: 0x485B3E4 Offset: 0x485B3E4 VA: 0x485B3E4
		private float GetPercent(SimStock stock, ref SimStockEvent previousSimStockEvent) { throw new System.NotImplementedException(); }


		// RVA: 0x485511C Offset: 0x485511C VA: 0x485511C
		private void RightHandImageLogic() { throw new System.NotImplementedException(); }


		// RVA: 0x485B54C Offset: 0x485B54C VA: 0x485B54C
		public void BecomeBitizen() { throw new System.NotImplementedException(); }


		// RVA: 0x485B4F4 Offset: 0x485B4F4 VA: 0x485B4F4
		private bool IsDarkMode(string title) { throw new System.NotImplementedException(); }


		// RVA: 0x4854324 Offset: 0x4854324 VA: 0x4854324
		private void SecondaryImageLogic() { throw new System.NotImplementedException(); }


		// RVA: 0x485B5BC Offset: 0x485B5BC VA: 0x485B5BC
		private void ShowEllipsis() { throw new System.NotImplementedException(); }


		// RVA: 0x4852D0C Offset: 0x4852D0C VA: 0x4852D0C
		private void SetupButtonStyleItem() { throw new System.NotImplementedException(); }


		// RVA: 0x485B75C Offset: 0x485B75C VA: 0x485B75C
		public void SetupHeight(float height) { throw new System.NotImplementedException(); }


		// RVA: 0x4852388 Offset: 0x4852388 VA: 0x4852388
		private void SetupCopyrightItem() { throw new System.NotImplementedException(); }


		// RVA: 0x485B8C8 Offset: 0x485B8C8 VA: 0x485B8C8
		private void PrivacyPolicyLinkClick() { throw new System.NotImplementedException(); }


		// RVA: 0x485BAF8 Offset: 0x485BAF8 VA: 0x485BAF8
		public void SetBackGroundColor(Color color) { throw new System.NotImplementedException(); }


		// RVA: 0x485BB14 Offset: 0x485BB14 VA: 0x485BB14
		public void SetBottomBorderColor(Color color) { throw new System.NotImplementedException(); }


		// RVA: 0x485BB30 Offset: 0x485BB30 VA: 0x485BB30
		public void SetEmojiWithSprite(Sprite emojiSprite) { throw new System.NotImplementedException(); }


		// RVA: 0x485BE44 Offset: 0x485BE44 VA: 0x485BE44
		private Texture2D BlendTextureWithGradient(Texture2D t1, UIListItem.GradientDirection dir, float strength) { throw new System.NotImplementedException(); }


		// RVA: 0x4852948 Offset: 0x4852948 VA: 0x4852948
		private void SetupSeparatorItem(AccessibleUIGroupRoot uapGroup) { throw new System.NotImplementedException(); }


		// RVA: 0x485C188 Offset: 0x485C188 VA: 0x485C188
		private void SetupSeparatorBackground() { throw new System.NotImplementedException(); }


		// RVA: 0x4852C38 Offset: 0x4852C38 VA: 0x4852C38
		private void SetupItemGlobalSpecs() { throw new System.NotImplementedException(); }


		// RVA: 0x485C944 Offset: 0x485C944 VA: 0x485C944
		private void StatusLogic() { throw new System.NotImplementedException(); }


		// RVA: 0x485D008 Offset: 0x485D008 VA: 0x485D008
		private bool SetLiveForChallenge(int challengeId) { throw new System.NotImplementedException(); }


		// RVA: 0x485D0BC Offset: 0x485D0BC VA: 0x485D0BC
		private bool SetDifficultyForChallenge(ChallengeMetadata metaData) { throw new System.NotImplementedException(); }


		// RVA: 0x485A8E4 Offset: 0x485A8E4 VA: 0x485A8E4
		private bool SetStatusEmoji(Texture2D texture, float width = 120) { throw new System.NotImplementedException(); }

		// RVA: 0x485A810 Offset: 0x485A810 VA: 0x485A810
		private bool SetStatusEmoji(Sprite sprite, float width = 120) { throw new System.NotImplementedException(); }

		// RVA: 0x485D114 Offset: 0x485D114 VA: 0x485D114
		private Texture2D TextureForChallengeDifficulty(int difficulty) { throw new System.NotImplementedException(); }


		// RVA: 0x485C610 Offset: 0x485C610 VA: 0x485C610
		private void EmojiLogic() { throw new System.NotImplementedException(); }


		// RVA: 0x485C2B4 Offset: 0x485C2B4 VA: 0x485C2B4
		private void DisableLogic() { throw new System.NotImplementedException(); }


		// RVA: 0x48532A8 Offset: 0x48532A8 VA: 0x48532A8
		private void SetupSpecialBackgroud() { throw new System.NotImplementedException(); }


		// RVA: 0x48536B8 Offset: 0x48536B8 VA: 0x48536B8
		private void SetupSpecialSound() { throw new System.NotImplementedException(); }


		// RVA: 0x485D4A0 Offset: 0x485D4A0 VA: 0x485D4A0
		public void SetupSortTitles() { throw new System.NotImplementedException(); }


		// RVA: 0x485E0A0 Offset: 0x485E0A0 VA: 0x485E0A0
		public void TurnOffTitle() { throw new System.NotImplementedException(); }


		// RVA: 0x485E0D0 Offset: 0x485E0D0 VA: 0x485E0D0
		public void TurnOnSortGroup() { throw new System.NotImplementedException(); }


		// RVA: 0x485E18C Offset: 0x485E18C VA: 0x485E18C
		public void SetSecondLineText(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x485E1A8 Offset: 0x485E1A8 VA: 0x485E1A8
		public void SetSecondLineFontColor(Color color) { throw new System.NotImplementedException(); }


		// RVA: 0x485E1C4 Offset: 0x485E1C4 VA: 0x485E1C4
		public void SetPrimaryText(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x485E1E0 Offset: 0x485E1E0 VA: 0x485E1E0
		public void SetPrimaryTextFont(FontsEnum font) { throw new System.NotImplementedException(); }


		// RVA: 0x485E1FC Offset: 0x485E1FC VA: 0x485E1FC
		public void SetPrimaryTextColor(Color color) { throw new System.NotImplementedException(); }


		// RVA: 0x485E218 Offset: 0x485E218 VA: 0x485E218
		public void SetPrimaryTextSize(int fontSize) { throw new System.NotImplementedException(); }


		// RVA: 0x485E238 Offset: 0x485E238 VA: 0x485E238
		public void TurnOnBottomBorder() { throw new System.NotImplementedException(); }


		// RVA: 0x485E268 Offset: 0x485E268 VA: 0x485E268
		public void SetupSperm() { throw new System.NotImplementedException(); }


		// RVA: 0x4852108 Offset: 0x4852108 VA: 0x4852108
		private void SetupGeneralAttributes(Color overrideColor) { throw new System.NotImplementedException(); }


		// RVA: 0x48522E4 Offset: 0x48522E4 VA: 0x48522E4
		private void SetupBlankItem() { throw new System.NotImplementedException(); }


		// RVA: 0x4852878 Offset: 0x4852878 VA: 0x4852878
		private void SetupBottomBorder() { throw new System.NotImplementedException(); }


		// RVA: 0x485E400 Offset: 0x485E400 VA: 0x485E400
		private void OnClick() { throw new System.NotImplementedException(); }


		// RVA: 0x4861468 Offset: 0x4861468 VA: 0x4861468
		private IEnumerator LoadTakeoverList() { throw new System.NotImplementedException(); }


		// RVA: 0x4865E14 Offset: 0x4865E14 VA: 0x4865E14
		private void AccessibilityCallBackToQuit(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x48614DC Offset: 0x48614DC VA: 0x48614DC
		private void PerformListItemAction(int action, string title, bool isFeatured, string secondaryIDText, Scenario scenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4865EF4 Offset: 0x4865EF4 VA: 0x4865EF4
		public List<int> MarketplaceValues() { throw new System.NotImplementedException(); }


		// RVA: 0x48660EC Offset: 0x48660EC VA: 0x48660EC
		private void SortDatePlayedButton() { throw new System.NotImplementedException(); }


		// RVA: 0x486615C Offset: 0x486615C VA: 0x486615C
		private void SortLegacyButton() { throw new System.NotImplementedException(); }


		// RVA: 0x48661D0 Offset: 0x48661D0 VA: 0x48661D0
		private void SortNetWorthButton() { throw new System.NotImplementedException(); }


		// RVA: 0x4866324 Offset: 0x4866324 VA: 0x4866324
		private void SortRibbonButton() { throw new System.NotImplementedException(); }


		// RVA: 0x4866398 Offset: 0x4866398 VA: 0x4866398
		private void SortAgeButton() { throw new System.NotImplementedException(); }


		// RVA: 0x48664EC Offset: 0x48664EC VA: 0x48664EC
		private void SortChildrenButton() { throw new System.NotImplementedException(); }


		// RVA: 0x4866640 Offset: 0x4866640 VA: 0x4866640
		private void SortLoversButton() { throw new System.NotImplementedException(); }


		// RVA: 0x4866794 Offset: 0x4866794 VA: 0x4866794
		private void OnDestroy() { throw new System.NotImplementedException(); }


		// RVA: 0x485D138 Offset: 0x485D138 VA: 0x485D138
		internal static bool ValidItemExistsInList(List list) { throw new System.NotImplementedException(); }


		// RVA: 0x4865E84 Offset: 0x4865E84 VA: 0x4865E84
		private void LoadSaveLife() { throw new System.NotImplementedException(); }


		// RVA: 0x48668B4 Offset: 0x48668B4 VA: 0x48668B4
		private IEnumerator LoadingSaveLife() { throw new System.NotImplementedException(); }


		// RVA: 0x4866910 Offset: 0x4866910 VA: 0x4866910
		private IEnumerator LaunchRiotScenario() { throw new System.NotImplementedException(); }


		// RVA: 0x4866984 Offset: 0x4866984 VA: 0x4866984
		private IEnumerator LaunchRiotScenarioPart2() { throw new System.NotImplementedException(); }


		// RVA: 0x48669F8 Offset: 0x48669F8 VA: 0x48669F8
		public void SetupCustomItem(ListItem dataCustom) { throw new System.NotImplementedException(); }


		// RVA: 0x4853844 Offset: 0x4853844 VA: 0x4853844
		private void HidePill() { throw new System.NotImplementedException(); }


		// RVA: 0x4853748 Offset: 0x4853748 VA: 0x4853748
		private void InitializePill(UIRibbonPill pill, string ribbonId, string text) { throw new System.NotImplementedException(); }


		// RVA: 0x4866ACC Offset: 0x4866ACC VA: 0x4866ACC
		private void PositionPillInBottomRightCorner(UIRibbonPill pill) { throw new System.NotImplementedException(); }


		// RVA: 0x4866CA0 Offset: 0x4866CA0 VA: 0x4866CA0
		private static bool ReachesBelow(CandyText text, float worldY) { throw new System.NotImplementedException(); }


		// RVA: 0x4866DCC Offset: 0x4866DCC VA: 0x4866DCC
		private static void FitTextLeftOf(CandyText text, float limitWorldX) { throw new System.NotImplementedException(); }


		// RVA: 0x486710C Offset: 0x486710C VA: 0x486710C
		public void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x486711C Offset: 0x486711C VA: 0x486711C
		private bool <BondColoringAtStart>b__145_0(SimInvestment x) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4867144 Offset: 0x4867144 VA: 0x4867144
		private void <OnClick>b__191_0(int index) { throw new System.NotImplementedException(); }

	}

}
