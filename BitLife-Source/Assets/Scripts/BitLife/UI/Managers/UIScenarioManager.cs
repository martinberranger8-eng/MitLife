namespace BitLife.UI.Managers
{
	public class UIScenarioManager : MonoBehaviour // TypeDefIndex: 7063
	{
		// Fields
		private const float SPACER_TOP_HEIGHT = 124;
		private const float SPACER_TOP_HEIGHT_FEEDBACK = 150;
		private const float FOCUSBAR_HEIGHT = 122;
		private const float SPACER_UNDER_FOCUSBAR_HEIGHT = 116;
		private const float SPACER_30 = 30;
		private const float SPACER_55 = 55;
		private const float SPACER_60 = 60;
		private const float SPACER_85 = 85;
		private const float SPACER_BOTTOM_HEIGHT = 120;
		private static readonly Color RIBBON_EFFECT_TITLE_COLOR; // 0x0
		private const float SPACER_SIDES = 34;
		private const float SLIDER_EMOJI_SIZE = 50;
		private const string SURPRISE_ME = "Surprise me!";
		private const float SURPRISE_ME_EMOJI_SPACE = 35;
		private const float SCENARIO_BUTTON_HEIGHT = 161;
		private const float DARKLY_BUTTON_PPU_MULTIPLIER = 0.75;
		private const float SCENARIO_BUTTON_WIDTH = 942;
		private const float DAMAGE_ALPHA_MIN = 0;
		private const float DAMAGE_ALPHA_MAX = 0.65;
		private const float DAMAGE_FADE_DURATION = 0.1;
		private UIScenarioCardStyle style; // 0x20
		private Dictionary<string, UIScenarioCardStyle> styles; // 0x28
		private UIScenarioColorScheme colorScheme; // 0x30
		private Color color_0_90_152_darkBlue; // 0x38
		private Color color_0_104_185_thirdDarkBlue; // 0x48
		private Color color_98_103_107_darkBlueGray; // 0x58
		private Color color_255_241_0_yellow; // 0x68
		private CandyImageOptions spacer55; // 0x78
		private CandyImageOptions spacer85; // 0x80
		private CandyImageOptions spacer30; // 0x88
		private CandyImageOptions spacerOverTitle; // 0x90
		[SerializeField]
		private Color yellow; // 0x98
		[SerializeField]
		private Color orange; // 0xA8
		[SerializeField]
		private Color red; // 0xB8
		[SerializeField]
		private Color purple; // 0xC8
		[SerializeField]
		private Color blue; // 0xD8
		[SerializeField]
		private Color green; // 0xE8
		[SerializeField]
		private Color lime; // 0xF8
		private Scenario scenario; // 0x108
		public List<RectTransform> buttonRects; // 0x110
		[SerializeField]
		private Image canvasBG; // 0x118
		[SerializeField]
		private GameObject inputBlocker; // 0x120
		[SerializeField]
		private GameObject surpriseMeButtonHand; // 0x128
		[SerializeField]
		private CandyImage scenarioDamageLayer; // 0x130
		[SerializeField]
		private GameObject scenarioShadeLayer; // 0x138
		[SerializeField]
		private UIEmoticonEmitterManager emoticonManager; // 0x140
		[SerializeField]
		private GameObject logoBanner; // 0x148
		[SerializeField]
		private CandyText logoBannerVersion; // 0x150
		[SerializeField]
		private string alertChoiceVideoIconName; // 0x158
		[SerializeField]
		private string alertChoiceCoinIconName; // 0x160
		[SerializeField]
		private string sliderHandleName; // 0x168
		[SerializeField]
		private string diceGraphicName; // 0x170
		[SerializeField]
		private RectTransform bloodCurtain; // 0x178
		[SerializeField]
		private GameObject scenarioCardPrefab; // 0x180
		[SerializeField]
		private Transform scenarioCardParent; // 0x188
		[SerializeField]
		private RectTransform canvasRect; // 0x190
		[SerializeField]
		private RectTransform safeZoneRect; // 0x198
		[SerializeField]
		private GameObject[] candyObjectPrefabs; // 0x1A0
		private Hashtable candyObjectTable; // 0x1A8
		private List<Color> dropDownColors; // 0x1B0
		private UIScenarioCardOptions[] cards; // 0x1B8
		private int currentCardIndex; // 0x1C0
		[SerializeField]
		private GameObject currentCard; // 0x1C8
		private UIScenarioCard scenarioCard; // 0x1D0
		private readonly HashSet<Scenario> ageUpPresentedScenarios; // 0x1D8
		private List<string> inputFieldStrings; // 0x1E0
		public string customScenarioSoundFileName; // 0x1E8
		public static Action OnScenarioUpdate; // 0x10
		[CompilerGenerated]
		private Action<Scenario> OnAnyClosed; // 0x1F0
		private bool _isSurpriseMeRunning; // 0x1F8
		private int translationGeneration; // 0x1FC
		private static readonly Color RIBBON_BUTTON_TEXT_COLOR; // 0x18
		private const string RIBBON_CHOICE_BUTTON_IMAGE = "a16_alertChoiceButtonPurple";
		public const float RIBBON_ICON_CANVAS_SCALE = 1.4545455;
		public static Action<Scenario> OnRevealScenario; // 0x28
		private readonly List<GenesisSliderPool> _genesisSliderPools; // 0x200

		// Properties
		public Scenario CurrentScenario { get; set; }
		public ConstraintScaleScenario ScenarioCardScale { get; }
		public bool IsCurrentCardAvailable { get; }

		// Methods

		// RVA: 0x47C58E8 Offset: 0x47C58E8 VA: 0x47C58E8
		public Scenario get_CurrentScenario() { throw new System.NotImplementedException(); }


		// RVA: 0x47C58F0 Offset: 0x47C58F0 VA: 0x47C58F0
		public void set_CurrentScenario(Scenario value) { throw new System.NotImplementedException(); }


		// RVA: 0x47C58F8 Offset: 0x47C58F8 VA: 0x47C58F8
		public ConstraintScaleScenario get_ScenarioCardScale() { throw new System.NotImplementedException(); }


		// RVA: 0x47C59D4 Offset: 0x47C59D4 VA: 0x47C59D4
		public bool get_IsCurrentCardAvailable() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x47C5A40 Offset: 0x47C5A40 VA: 0x47C5A40
		public void add_OnAnyClosed(Action<Scenario> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x47C5AF4 Offset: 0x47C5AF4 VA: 0x47C5AF4
		public void remove_OnAnyClosed(Action<Scenario> value) { throw new System.NotImplementedException(); }


		// RVA: 0x47C5BA8 Offset: 0x47C5BA8 VA: 0x47C5BA8
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x47C5BBC Offset: 0x47C5BBC VA: 0x47C5BBC
		private void Start() { throw new System.NotImplementedException(); }


		// RVA: 0x47C662C Offset: 0x47C662C VA: 0x47C662C
		public UIScenarioCard GetScenarioCard() { throw new System.NotImplementedException(); }


		// RVA: 0x47C65B0 Offset: 0x47C65B0 VA: 0x47C65B0
		public void UpdateScenarioTheme() { throw new System.NotImplementedException(); }


		// RVA: 0x47C6D0C Offset: 0x47C6D0C VA: 0x47C6D0C
		public void DoDamage(int damage, bool includeSound = True) { throw new System.NotImplementedException(); }

		// RVA: 0x47C6D98 Offset: 0x47C6D98 VA: 0x47C6D98
		private IEnumerator RedAlert(int damage, bool includeSound = True) { throw new System.NotImplementedException(); }

		// RVA: 0x47C6E48 Offset: 0x47C6E48 VA: 0x47C6E48
		private IEnumerator FadeAnimation(int damage) { throw new System.NotImplementedException(); }


		// RVA: 0x47C6EE8 Offset: 0x47C6EE8 VA: 0x47C6EE8
		private UIScenarioColorScheme GetColorScheme(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x47C7414 Offset: 0x47C7414 VA: 0x47C7414
		public UIScenarioCardOptions SetupScenario(Scenario data) { throw new System.NotImplementedException(); }


		// RVA: 0x47CDC90 Offset: 0x47CDC90 VA: 0x47CDC90
		private string CallbackForSetInputFieldString(string inputString, int listIndex, ScenarioInputField field) { throw new System.NotImplementedException(); }


		// RVA: 0x47C6634 Offset: 0x47C6634 VA: 0x47C6634
		private void SetupScenarioCardStyles() { throw new System.NotImplementedException(); }


		// RVA: 0x47CDE08 Offset: 0x47CDE08 VA: 0x47CDE08
		private void SurpriseMeOnClick() { throw new System.NotImplementedException(); }


		// RVA: 0x47CDE7C Offset: 0x47CDE7C VA: 0x47CDE7C
		private IEnumerator SurpriseMeAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x47CDF14 Offset: 0x47CDF14 VA: 0x47CDF14
		private Vector3 DeriveGoToPosition(int target) { throw new System.NotImplementedException(); }


		// RVA: 0x47CE130 Offset: 0x47CE130 VA: 0x47CE130
		private void CleanupSurpriseMe() { throw new System.NotImplementedException(); }


		// RVA: 0x47CE258 Offset: 0x47CE258 VA: 0x47CE258
		private IEnumerator PressButton(int goalIndex, RectTransform handRect, Scenario originalScenario, GameObject originalCard, RectTransform targetRect) { throw new System.NotImplementedException(); }


		// RVA: 0x47CE320 Offset: 0x47CE320 VA: 0x47CE320
		private IEnumerator SetOverlayWithDelay(CandyButton button, bool state, float delay) { throw new System.NotImplementedException(); }


		// RVA: 0x47CE3D0 Offset: 0x47CE3D0 VA: 0x47CE3D0
		private IEnumerator Morph(RectTransform rect, float startSize, float endSize, float duration) { throw new System.NotImplementedException(); }


		// RVA: 0x47CE48C Offset: 0x47CE48C VA: 0x47CE48C
		public void LaunchFakeScenarioCard() { throw new System.NotImplementedException(); }


		// RVA: 0x47CF2F8 Offset: 0x47CF2F8 VA: 0x47CF2F8
		public void LaunchScenarioCard(UIScenarioCardOptions scenarioCardOptions) { throw new System.NotImplementedException(); }


		// RVA: 0x47CF31C Offset: 0x47CF31C VA: 0x47CF31C
		public void LaunchScenarioOrDarkly(Scenario dataObject) { throw new System.NotImplementedException(); }


		// RVA: 0x47CF700 Offset: 0x47CF700 VA: 0x47CF700
		private void HandleInvalidScenarioLaunch(Scenario invalidScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x47D0218 Offset: 0x47D0218 VA: 0x47D0218
		private void CompleteScenarioChain(Scenario endScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x47D116C Offset: 0x47D116C VA: 0x47D116C
		private void ContinueScenario(Scenario dataObject) { throw new System.NotImplementedException(); }


		// RVA: 0x47D1C94 Offset: 0x47D1C94 VA: 0x47D1C94
		public void ShowVampireTransformation(Scenario nextScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x47D1DBC Offset: 0x47D1DBC VA: 0x47D1DBC
		public void OnVampireTransformationEnded() { throw new System.NotImplementedException(); }


		// RVA: 0x47D19D4 Offset: 0x47D19D4 VA: 0x47D19D4
		private IEnumerator Die(ScenarioDeathHero deathHero) { throw new System.NotImplementedException(); }


		// RVA: 0x47D1EB8 Offset: 0x47D1EB8 VA: 0x47D1EB8
		private bool RejectOwnedCardCallback(Scenario owner, Nullable<int> visibleChoiceIndex) { throw new System.NotImplementedException(); }


		// RVA: 0x47CD6FC Offset: 0x47CD6FC VA: 0x47CD6FC
		private UnityAction<int> CaptureOwnedChoiceCallback(Scenario owner) { throw new System.NotImplementedException(); }


		// RVA: 0x47CDA98 Offset: 0x47CDA98 VA: 0x47CDA98
		private Action CaptureOwnedDismissCallback(Scenario owner) { throw new System.NotImplementedException(); }


		// RVA: 0x47D218C Offset: 0x47D218C VA: 0x47D218C
		public void XChoiceButtonPress(int choiceIndex) { throw new System.NotImplementedException(); }


		// RVA: 0x47D3430 Offset: 0x47D3430 VA: 0x47D3430
		private void LateUpdate() { throw new System.NotImplementedException(); }


		// RVA: 0x47D2734 Offset: 0x47D2734 VA: 0x47D2734
		private void AcceptChoice(ScenarioChoice choice, int choiceIndex) { throw new System.NotImplementedException(); }


		// RVA: 0x47D34D4 Offset: 0x47D34D4 VA: 0x47D34D4
		public void TurnOnShadeAndStartEmoticonEmittingManager(Scenario dataObject) { throw new System.NotImplementedException(); }


		// RVA: 0x47D35B0 Offset: 0x47D35B0 VA: 0x47D35B0
		private IEnumerator StartEmittingAfterFrame(SCENARIO_BACKGROUND_EFFECT bgEffect) { throw new System.NotImplementedException(); }


		// RVA: 0x47D3650 Offset: 0x47D3650 VA: 0x47D3650
		public void TurnOffShade() { throw new System.NotImplementedException(); }


		// RVA: 0x47D36A0 Offset: 0x47D36A0 VA: 0x47D36A0
		public void FadeOutShade(float delay = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x47D1A44 Offset: 0x47D1A44 VA: 0x47D1A44
		public void RemoveAlert() { throw new System.NotImplementedException(); }


		// RVA: 0x47CF99C Offset: 0x47CF99C VA: 0x47CF99C
		private void AdvanceScenarioChain(Scenario currentScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x47D3730 Offset: 0x47D3730 VA: 0x47D3730
		public void XDismissButtonPress() { throw new System.NotImplementedException(); }


		// RVA: 0x47CC524 Offset: 0x47CC524 VA: 0x47CC524
		public GameObject CreateCandyObject(IguiOptions boxedOptions) { throw new System.NotImplementedException(); }


		// RVA: 0x47D381C Offset: 0x47D381C VA: 0x47D381C
		public GameObject CreateDisplayObject(CandyImageOptions imageOptions, CandyTextOptions textOptions) { throw new System.NotImplementedException(); }


		// RVA: 0x47CDB50 Offset: 0x47CDB50 VA: 0x47CDB50
		public GameObject CreateScenarioTextLabel(float width, string title) { throw new System.NotImplementedException(); }


		// RVA: 0x47D3938 Offset: 0x47D3938 VA: 0x47D3938
		private void LayoutRibbonButtonContent(Transform parent, GameObject titleObject, string leadingEmoji, string labelRibbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x47CC78C Offset: 0x47CC78C VA: 0x47CC78C
		public GameObject CreateScenarioButtonDisplayObject(float width, string title, bool isDefaultStyle, int iconStyle, string IAP, bool forceGreen, int iconType = 0, int darklyButtonColor = -1, string darklyLeadingEmoji, string darklyLabelRibbonId, bool notificationDot = False) { throw new System.NotImplementedException(); }

		// RVA: 0x47CD7B4 Offset: 0x47CD7B4 VA: 0x47CD7B4
		public GameObject CreateSurpriseMeDisplayObject(CandyImageOptions imageOptions, CandyTextOptions textOptions) { throw new System.NotImplementedException(); }


		// RVA: 0x47CE578 Offset: 0x47CE578 VA: 0x47CE578
		public UIScenarioCard CreateCard(UIScenarioCardOptions tempScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x47D4D70 Offset: 0x47D4D70 VA: 0x47D4D70
		private IEnumerator RevealCard(UIScenarioCard card) { throw new System.NotImplementedException(); }


		// RVA: 0x47D481C Offset: 0x47D481C VA: 0x47D481C
		private void SetSliderThumbHandleScale() { throw new System.NotImplementedException(); }


		// RVA: 0x47D48C4 Offset: 0x47D48C4 VA: 0x47D48C4
		private void WireGenesisSliderPools(UIScenarioCard card) { throw new System.NotImplementedException(); }


		// RVA: 0x47D41C4 Offset: 0x47D41C4 VA: 0x47D41C4
		private GameObject InstantiateMiniGame(int miniGame, GameObject layoutNode) { throw new System.NotImplementedException(); }


		// RVA: 0x47CC4C8 Offset: 0x47CC4C8 VA: 0x47CC4C8
		private float GetMiniGameWidth(int miniGame) { throw new System.NotImplementedException(); }


		// RVA: 0x47CC488 Offset: 0x47CC488 VA: 0x47CC488
		private bool IsMiniGameAvailableForType(int type) { throw new System.NotImplementedException(); }


		// RVA: 0x47D10FC Offset: 0x47D10FC VA: 0x47D10FC
		private IEnumerator LightningAnimationWithOptionalDelay(Scenario cachedScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x47D4E38 Offset: 0x47D4E38 VA: 0x47D4E38
		public void InjectScenario(Scenario newScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x47D4E64 Offset: 0x47D4E64 VA: 0x47D4E64
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x47D5008 Offset: 0x47D5008 VA: 0x47D5008
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
