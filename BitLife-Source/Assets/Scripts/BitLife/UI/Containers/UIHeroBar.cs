namespace BitLife.UI.Containers
{
	public class UIHeroBar : MonoBehaviour // TypeDefIndex: 7223
	{
		// Fields
		[SerializeField]
		private RectTransform rect; // 0x20
		[SerializeField]
		private CandyImage background; // 0x28
		[SerializeField]
		private CandyImage topBorder; // 0x30
		[SerializeField]
		private CandyImage bottomBorder; // 0x38
		[SerializeField]
		private CandyImage heroImage; // 0x40
		[SerializeField]
		private CandyImage prisonBars; // 0x48
		[SerializeField]
		private CandyImage occupationImage; // 0x50
		[SerializeField]
		private CandyText occupationText; // 0x58
		[SerializeField]
		private CandyImage flagBackerImage; // 0x60
		[SerializeField]
		private CandyImage flagImage; // 0x68
		[SerializeField]
		private CandyText bankBalanceValue; // 0x70
		[SerializeField]
		private ConstraintLayoutElementByTMPro bankValueConstraint; // 0x78
		[SerializeField]
		private CandyText bankBalanceLabel; // 0x80
		[SerializeField]
		private CandyText heroName; // 0x88
		[SerializeField]
		private RectTransform heroNameRect; // 0x90
		[SerializeField]
		private CandyImage infoImage; // 0x98
		[SerializeField]
		private ConstraintToRectEdge infoConstraint; // 0xA0
		[SerializeField]
		private RectTransform nameInfoBankGroup; // 0xA8
		[SerializeField]
		private CandyButton heroBarButton; // 0xB0
		[SerializeField]
		private GameObject lifeEventOverlayParent; // 0xB8
		[SerializeField]
		private CandyImage prison; // 0xC0
		[SerializeField]
		private CandyImage politics; // 0xC8
		[SerializeField]
		private CandyImage sports; // 0xD0
		[SerializeField]
		private CandyImage streetHustler; // 0xD8
		[SerializeField]
		private CandyImage royalty; // 0xE0
		[SerializeField]
		private CandyImage fame; // 0xE8
		[SerializeField]
		private CandyImage music; // 0xF0
		[SerializeField]
		private CandyImage mafia; // 0xF8
		[SerializeField]
		private CandyImage actor; // 0x100
		[SerializeField]
		private CandyImage business; // 0x108
		[SerializeField]
		private CandyImage astronaut; // 0x110
		[SerializeField]
		private CandyImage dealer; // 0x118
		[SerializeField]
		private CandyImage vampire; // 0x120
		private LIFE_EVENT_THEME_NAME currentLifeEvent; // 0x128
		private Coroutine bankRoll; // 0x130
		private double currentBankBalanceForCalculations; // 0x138
		private const string RibbonBadgePrefabPath = "prefabs/Components/UIHeroBarRibbonBadge";
		private const float RibbonBadgeGap = 16;
		private UIHeroBarRibbonBadge ribbonBadge; // 0x140
		private bool ribbonBadgeLoadAttempted; // 0x148
		private float occupationTextWidth; // 0x14C
		private readonly Vector3[] occupationCorners; // 0x150
		private bool _ribbonBadgeDirty; // 0x158

		// Methods

		// RVA: 0x48458B0 Offset: 0x48458B0 VA: 0x48458B0
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x4845A5C Offset: 0x4845A5C VA: 0x4845A5C
		private void OnGameSystemChanged(GameSystem system) { throw new System.NotImplementedException(); }


		// RVA: 0x4845AD8 Offset: 0x4845AD8 VA: 0x4845AD8
		private void MarkRibbonBadgeDirty() { throw new System.NotImplementedException(); }


		// RVA: 0x4845AE4 Offset: 0x4845AE4 VA: 0x4845AE4
		private void OnLifeLoaded(Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x4845AF0 Offset: 0x4845AF0 VA: 0x4845AF0
		private void LateUpdate() { throw new System.NotImplementedException(); }


		// RVA: 0x4845BE8 Offset: 0x4845BE8 VA: 0x4845BE8
		private void OnDestroy() { throw new System.NotImplementedException(); }


		// RVA: 0x4845E54 Offset: 0x4845E54 VA: 0x4845E54
		public void Init() { throw new System.NotImplementedException(); }


		// RVA: 0x484604C Offset: 0x484604C VA: 0x484604C
		public void SetLifeEventTheme(LIFE_EVENT_THEME_NAME lifeEventTheme) { throw new System.NotImplementedException(); }


		// RVA: 0x4846500 Offset: 0x4846500 VA: 0x4846500
		public void LoadLifeEventThemes() { throw new System.NotImplementedException(); }


		// RVA: 0x484678C Offset: 0x484678C VA: 0x484678C
		public static LIFE_EVENT_THEME_NAME GetLifeEventTheme() { throw new System.NotImplementedException(); }


		// RVA: 0x4846810 Offset: 0x4846810 VA: 0x4846810
		private void UpdateTheme() { throw new System.NotImplementedException(); }


		// RVA: 0x4845FAC Offset: 0x4845FAC VA: 0x4845FAC
		public void UpdateHeroBarTheme() { throw new System.NotImplementedException(); }


		// RVA: 0x4846A30 Offset: 0x4846A30 VA: 0x4846A30
		public void UpdateOccupationString(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x4846A70 Offset: 0x4846A70 VA: 0x4846A70
		public void UpdateContent(string heroName, string occupation, string bankValue, Color bankColor, string heroCountryCode, Sprite occupationImage) { throw new System.NotImplementedException(); }


		// RVA: 0x4845B08 Offset: 0x4845B08 VA: 0x4845B08
		public void RefreshRibbonBadge() { throw new System.NotImplementedException(); }


		// RVA: 0x4847128 Offset: 0x4847128 VA: 0x4847128
		private UIHeroBarRibbonBadge GetRibbonBadge() { throw new System.NotImplementedException(); }


		// RVA: 0x484735C Offset: 0x484735C VA: 0x484735C
		private void ApplyRibbonBadgeLayout(bool badgeShown) { throw new System.NotImplementedException(); }


		// RVA: 0x484705C Offset: 0x484705C VA: 0x484705C
		public void TranslateHeroBar() { throw new System.NotImplementedException(); }


		// RVA: 0x48474FC Offset: 0x48474FC VA: 0x48474FC
		public Vector2 GetActualSize() { throw new System.NotImplementedException(); }


		// RVA: 0x4847518 Offset: 0x4847518 VA: 0x4847518
		public void SetHeroBarButtonOnClickMethod(Action delegateMethod) { throw new System.NotImplementedException(); }


		// RVA: 0x4846EA4 Offset: 0x4846EA4 VA: 0x4846EA4
		private void SetOccupationImage(Texture2D tex) { throw new System.NotImplementedException(); }


		// RVA: 0x4846EE0 Offset: 0x4846EE0 VA: 0x4846EE0
		private void SetFlagImage(Texture2D tex) { throw new System.NotImplementedException(); }


		// RVA: 0x4846F1C Offset: 0x4846F1C VA: 0x4846F1C
		private void SetHeroImage(Texture2D tex) { throw new System.NotImplementedException(); }


		// RVA: 0x4847534 Offset: 0x4847534 VA: 0x4847534
		public void ResetBankBalanceValue() { throw new System.NotImplementedException(); }


		// RVA: 0x4846F58 Offset: 0x4846F58 VA: 0x4846F58
		private void SetBankBalanceValue(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x48475C8 Offset: 0x48475C8 VA: 0x48475C8
		private void SetBankBalanceValueInternal(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4847604 Offset: 0x4847604 VA: 0x4847604
		private IEnumerator SetBankBalanceValueOverTime() { throw new System.NotImplementedException(); }


		// RVA: 0x4846F94 Offset: 0x4846F94 VA: 0x4846F94
		private void SetHeroName(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x484769C Offset: 0x484769C VA: 0x484769C
		public void HeroBarSwap() { throw new System.NotImplementedException(); }


		// RVA: 0x4847780 Offset: 0x4847780 VA: 0x4847780
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
