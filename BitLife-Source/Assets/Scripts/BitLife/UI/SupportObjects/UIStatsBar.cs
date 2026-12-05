namespace BitLife.UI.SupportObjects
{
	[RequireComponent(typeof(RectTransform))]
	[RequireComponent(typeof(Image))]
	public class UIStatsBar : MonoBehaviour, IguiObject // TypeDefIndex: 6944
	{
		// Fields
		private const float DURATION_A = 0.2625;
		private const float DURATION_B = 0.075;
		private const float DURATION_C = 0.075;
		private const float DURATION_REMOVE = 0;
		[SerializeField]
		private RectTransform rect; // 0x20
		[SerializeField]
		private Image image; // 0x28
		[SerializeField]
		private Image valueImage; // 0x30
		[SerializeField]
		private CandyText percentage; // 0x38
		[SerializeField]
		private Image percentageImageParent; // 0x40
		[SerializeField]
		private RectTransform boostOverlayContainer; // 0x48
		[SerializeField]
		private RectTransform animationGroup; // 0x50
		[SerializeField]
		private CandyImage boostOverlayTail; // 0x58
		[SerializeField]
		private CandyButton boostButton; // 0x60
		[SerializeField]
		private CandyImage emoji; // 0x68
		[SerializeField]
		private CandyText title; // 0x70
		[SerializeField]
		private CandyImage themeOverlay; // 0x78
		[SerializeField]
		private RectTransform titleRect; // 0x80
		[SerializeField]
		private RectTransform warningRect; // 0x88
		[SerializeField]
		private AccessibleCandyButton UAPComponent; // 0x90
		[SerializeField]
		private AccessibleLabel UAPLabel; // 0x98
		public int boostAttribute; // 0xA0
		[CompilerGenerated]
		private int <Index>k__BackingField; // 0xA4
		private float startPosX; // 0xA8
		private float endPosX; // 0xAC
		private bool boostIsOn; // 0xB0
		private Color red_170_35_24; // 0xB4
		private int colorScheme; // 0xC4
		private UIStatsBarPresentation presentation; // 0xC8
		private float value; // 0xD0

		// Properties
		public int Index { get; set; }
		public StatType NativeType { get; }
		public bool IsFeatureStat { get; }
		public string EmojiName { get; }
		public float Value { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x46B0A4C Offset: 0x46B0A4C VA: 0x46B0A4C
		public int get_Index() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x46B0A54 Offset: 0x46B0A54 VA: 0x46B0A54
		private void set_Index(int value) { throw new System.NotImplementedException(); }


		// RVA: 0x46B0A5C Offset: 0x46B0A5C VA: 0x46B0A5C
		public StatType get_NativeType() { throw new System.NotImplementedException(); }


		// RVA: 0x46B0A74 Offset: 0x46B0A74 VA: 0x46B0A74
		public bool get_IsFeatureStat() { throw new System.NotImplementedException(); }


		// RVA: 0x46B0A88 Offset: 0x46B0A88 VA: 0x46B0A88
		public string get_EmojiName() { throw new System.NotImplementedException(); }


		// RVA: 0x46B0AA0 Offset: 0x46B0AA0 VA: 0x46B0AA0
		public UIStatsBar SetPresentation(UIStatsBarPresentation value) { throw new System.NotImplementedException(); }


		// RVA: 0x46B0AA8 Offset: 0x46B0AA8 VA: 0x46B0AA8
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x46B0AB0 Offset: 0x46B0AB0 VA: 0x46B0AB0 Slot: 5
		public void Constructor(IguiOptions boxedOptions) { throw new System.NotImplementedException(); }


		// RVA: 0x46B1298 Offset: 0x46B1298 VA: 0x46B1298
		public UIStatsBar Initialize(int index, float titlePosX, float barHeight, Transform barGraphColumnParent, RectTransform barGraphColumnRect, float boostOverlayHeight, float warningPosX, Sprite emojiSprite, Vector2 emojiSize, float emojiPosX) { throw new System.NotImplementedException(); }


		// RVA: 0x46B17F4 Offset: 0x46B17F4 VA: 0x46B17F4
		public UIStatsBar Refresh(ScenarioBarGraph barGraph, float warningPosX) { throw new System.NotImplementedException(); }


		// RVA: 0x46B1178 Offset: 0x46B1178 VA: 0x46B1178
		private void DebugSetNameByAttribute(BOOST_ATTRIBUTE attribute) { throw new System.NotImplementedException(); }


		// RVA: 0x46B1C30 Offset: 0x46B1C30 VA: 0x46B1C30 Slot: 4
		public Vector2 GetActualSize() { throw new System.NotImplementedException(); }


		// RVA: 0x46B1C4C Offset: 0x46B1C4C VA: 0x46B1C4C
		public string GetTitle() { throw new System.NotImplementedException(); }


		// RVA: 0x46B1C68 Offset: 0x46B1C68 VA: 0x46B1C68
		public float GetFillWidth() { throw new System.NotImplementedException(); }


		// RVA: 0x46B1D00 Offset: 0x46B1D00 VA: 0x46B1D00
		public float get_Value() { throw new System.NotImplementedException(); }


		// RVA: 0x46B0D78 Offset: 0x46B0D78 VA: 0x46B0D78
		public void set_Value(float value) { throw new System.NotImplementedException(); }


		// RVA: 0x46B1038 Offset: 0x46B1038 VA: 0x46B1038
		public void SetThemeOverlay() { throw new System.NotImplementedException(); }


		// RVA: 0x46B1D08 Offset: 0x46B1D08 VA: 0x46B1D08
		public void SetToGrayScale() { throw new System.NotImplementedException(); }


		// RVA: 0x46B1E18 Offset: 0x46B1E18 VA: 0x46B1E18
		public void ShowBoost(ScenarioBoost boostScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x46B2060 Offset: 0x46B2060 VA: 0x46B2060
		public void RemoveBoostOverlay(bool forceImmediate = False) { throw new System.NotImplementedException(); }

		// RVA: 0x46B1FEC Offset: 0x46B1FEC VA: 0x46B1FEC
		private IEnumerator RevealBoostOverlayAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x46B21A8 Offset: 0x46B21A8 VA: 0x46B21A8
		private IEnumerator RemoveBoostOverlayAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x46B20E8 Offset: 0x46B20E8 VA: 0x46B20E8
		private void RemoveBoostOverlay() { throw new System.NotImplementedException(); }


		// RVA: 0x46B1718 Offset: 0x46B1718 VA: 0x46B1718
		public void SetBoostOverlayTailImage(Texture2D texture) { throw new System.NotImplementedException(); }


		// RVA: 0x46B1644 Offset: 0x46B1644 VA: 0x46B1644
		public void SetBoostOverlayContainerHeight(int value) { throw new System.NotImplementedException(); }


		// RVA: 0x46B179C Offset: 0x46B179C VA: 0x46B179C
		public void SetWarningAttributes(float posX) { throw new System.NotImplementedException(); }


		// RVA: 0x46B1AF0 Offset: 0x46B1AF0 VA: 0x46B1AF0
		public void SetWarningVisibility(bool forceOff = False) { throw new System.NotImplementedException(); }

		// RVA: 0x46B2240 Offset: 0x46B2240 VA: 0x46B2240
		public void SetWarningPos(float posX) { throw new System.NotImplementedException(); }


		// RVA: 0x46B2260 Offset: 0x46B2260 VA: 0x46B2260
		public bool IsWarningVisible() { throw new System.NotImplementedException(); }


		// RVA: 0x46B1754 Offset: 0x46B1754 VA: 0x46B1754
		public void SetTitleAttributes(float posX) { throw new System.NotImplementedException(); }


		// RVA: 0x46B19A4 Offset: 0x46B19A4 VA: 0x46B19A4
		public void SetTitleColor(bool forceNormal = False) { throw new System.NotImplementedException(); }

		// RVA: 0x46B228C Offset: 0x46B228C VA: 0x46B228C
		public void SetTitleTranslated() { throw new System.NotImplementedException(); }


		// RVA: 0x46B17D8 Offset: 0x46B17D8 VA: 0x46B17D8
		public void SetEmojiSprite(Sprite sprite) { throw new System.NotImplementedException(); }


		// RVA: 0x46B2318 Offset: 0x46B2318 VA: 0x46B2318
		public void SetColorScheme(int theColorScheme) { throw new System.NotImplementedException(); }


		// RVA: 0x46B2320 Offset: 0x46B2320 VA: 0x46B2320
		public void SetPercentageFontSize(int value) { throw new System.NotImplementedException(); }


		// RVA: 0x46B0CDC Offset: 0x46B0CDC VA: 0x46B0CDC Slot: 7
		public void SetSize(Vector2 size) { throw new System.NotImplementedException(); }


		// RVA: 0x46B15FC Offset: 0x46B15FC VA: 0x46B15FC
		public void SetHeight(float height) { throw new System.NotImplementedException(); }


		// RVA: 0x46B0CF8 Offset: 0x46B0CF8 VA: 0x46B0CF8
		public void SetBackgroundColor(Color color) { throw new System.NotImplementedException(); }


		// RVA: 0x46B0F5C Offset: 0x46B0F5C VA: 0x46B0F5C
		public void UpdateValueBarColor() { throw new System.NotImplementedException(); }


		// RVA: 0x46B2340 Offset: 0x46B2340 VA: 0x46B2340 Slot: 6
		public void SetHeightConstraint() { throw new System.NotImplementedException(); }


		// RVA: 0x46B2344 Offset: 0x46B2344 VA: 0x46B2344
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
