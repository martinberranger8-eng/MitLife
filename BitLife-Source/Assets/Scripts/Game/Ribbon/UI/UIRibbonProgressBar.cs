namespace Game.Ribbon.UI
{
	public class UIRibbonProgressBar : MonoBehaviour // TypeDefIndex: 8857
	{
		// Fields
		[SerializeField]
		private Image grantedFill; // 0x20
		[SerializeField]
		private Image pendingFill; // 0x28
		[SerializeField]
		private RectTransform levelBadge; // 0x30
		[SerializeField]
		private CandyText levelText; // 0x38
		[SerializeField]
		private GameObject maxLevelStar; // 0x40
		[SerializeField]
		private CandyText gainLabel; // 0x48
		[SerializeField]
		private RectTransform gainOnGrantedMask; // 0x50
		[SerializeField]
		private RectTransform gainOnPendingMask; // 0x58
		[SerializeField]
		private CandyText gainLabelOnPending; // 0x60
		[SerializeField]
		private RectTransform gainPastPendingMask; // 0x68
		[SerializeField]
		private CandyText gainLabelPastPending; // 0x70
		[SerializeField]
		private Color gainLabelOnGrantedColor; // 0x78
		[SerializeField]
		private Color gainLabelOnPendingColor; // 0x88
		[SerializeField]
		private Color gainLabelPastPendingColor; // 0x98
		[SerializeField]
		private bool showXpLabel; // 0xA8
		[SerializeField]
		private bool xpLabelAtFillEnd; // 0xA9
		[SerializeField]
		private Color xpLabelOnGrantedColor; // 0xAC
		private Nullable<Vector2> _gainLabelOffsetMin; // 0xBC
		private Vector2 _gainLabelOffsetMax; // 0xC8
		private float _gainLabelFontSize; // 0xD0
		private int _shownLevel; // 0xD4
		private bool _shownStar; // 0xD8
		private const float ANIMATE_DELAY_SECONDS = 0.3;
		private const float SEGMENT_SECONDS = 0.6;
		private const float XP_LABEL_PADDING = 8;
		private string _animatingId; // 0xE0
		private UIRibbonProgressBar.Snapshot _animTarget; // 0xE8
		private UIRibbonProgressBar.Snapshot _animFrom; // 0xF4
		private Coroutine _animation; // 0x100
		private bool _resumeOnEnable; // 0x108
		private int _level; // 0x10C
		private bool _isMax; // 0x110
		private bool _starEligible; // 0x111
		private float _pending; // 0x114
		private Nullable<Color> _pendingColor; // 0x118

		// Properties
		public RectTransform LevelBadge { get; }

		// Methods

		// RVA: 0x4A6182C Offset: 0x4A6182C VA: 0x4A6182C
		public RectTransform get_LevelBadge() { throw new System.NotImplementedException(); }


		// RVA: 0x4A61834 Offset: 0x4A61834 VA: 0x4A61834
		public void SetGainLabel(string text, bool forceTranslation = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4A61964 Offset: 0x4A61964 VA: 0x4A61964
		private void ShowGainLabelCopy(CandyText copy, string text, bool show, bool forceTranslation) { throw new System.NotImplementedException(); }


		// RVA: 0x4A61AA4 Offset: 0x4A61AA4 VA: 0x4A61AA4
		private static void MatchTextStyle(TMP_Text source, TMP_Text target) { throw new System.NotImplementedException(); }


		// RVA: 0x4A61BA0 Offset: 0x4A61BA0 VA: 0x4A61BA0
		public IEnumerator FadePendingToGranted(float seconds) { throw new System.NotImplementedException(); }


		// RVA: 0x4A61C48 Offset: 0x4A61C48 VA: 0x4A61C48
		public void ResetAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x4A61C84 Offset: 0x4A61C84 VA: 0x4A61C84
		private void RestorePendingColor() { throw new System.NotImplementedException(); }


		// RVA: 0x4A61D84 Offset: 0x4A61D84 VA: 0x4A61D84
		public void SetData(string id) { throw new System.NotImplementedException(); }


		// RVA: 0x4A62094 Offset: 0x4A62094 VA: 0x4A62094
		public void SetDataAnimated(string id) { throw new System.NotImplementedException(); }


		// RVA: 0x4A61E94 Offset: 0x4A61E94 VA: 0x4A61E94
		private static UIRibbonProgressBar.Snapshot Current(string id) { throw new System.NotImplementedException(); }


		// RVA: 0x4A61F94 Offset: 0x4A61F94 VA: 0x4A61F94
		private void Apply(string id, UIRibbonProgressBar.Snapshot s) { throw new System.NotImplementedException(); }


		// RVA: 0x4A62360 Offset: 0x4A62360 VA: 0x4A62360
		private IEnumerator PlayGain(string id, UIRibbonProgressBar.Snapshot from, UIRibbonProgressBar.Snapshot to) { throw new System.NotImplementedException(); }


		// RVA: 0x4A625D4 Offset: 0x4A625D4 VA: 0x4A625D4
		private IEnumerator Fill(string id, int level, float fromGranted, float fromPending, float toGranted, float toPending) { throw new System.NotImplementedException(); }


		// RVA: 0x4A626AC Offset: 0x4A626AC VA: 0x4A626AC
		private static void ForceRender() { throw new System.NotImplementedException(); }


		// RVA: 0x4A62400 Offset: 0x4A62400 VA: 0x4A62400
		private static bool IsStarEligible(string id, int level) { throw new System.NotImplementedException(); }


		// RVA: 0x4A6278C Offset: 0x4A6278C VA: 0x4A6278C
		private static float Fraction(string id, int level, int xp) { throw new System.NotImplementedException(); }


		// RVA: 0x4A62870 Offset: 0x4A62870 VA: 0x4A62870
		private void FinishAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x4A61E34 Offset: 0x4A61E34 VA: 0x4A61E34
		private void StopAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x4A628B0 Offset: 0x4A628B0 VA: 0x4A628B0
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x4A628FC Offset: 0x4A628FC VA: 0x4A628FC
		private void OnEnable() { throw new System.NotImplementedException(); }


		// RVA: 0x4A6246C Offset: 0x4A6246C VA: 0x4A6246C
		public void SetData(int level, bool isMaxLevel, int grantedXp, int pendingXp, int xpForNextLevel, bool starEligible = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4A629B8 Offset: 0x4A629B8 VA: 0x4A629B8
		private void SetLifeXpLabel(bool isMaxLevel, int xp, int xpForNextLevel) { throw new System.NotImplementedException(); }


		// RVA: 0x4A62BD4 Offset: 0x4A62BD4 VA: 0x4A62BD4
		public void SetXpLabel(bool isMaxLevel, int xp, int xpForNextLevel) { throw new System.NotImplementedException(); }


		// RVA: 0x4A62B0C Offset: 0x4A62B0C VA: 0x4A62B0C
		public void SetFractions(int level, bool isMaxLevel, float granted, float pending, bool starEligible = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4A62E14 Offset: 0x4A62E14 VA: 0x4A62E14
		private void PlaceGainLabel(float granted, float pending) { throw new System.NotImplementedException(); }


		// RVA: 0x4A639D8 Offset: 0x4A639D8 VA: 0x4A639D8
		private void PlaceGainLabelCopy(RectTransform mask, CandyText copy, float from, float to, float areaWidth, Color color) { throw new System.NotImplementedException(); }


		// RVA: 0x4A63800 Offset: 0x4A63800 VA: 0x4A63800
		private static void ClipToSpan(RectTransform mask, float from, float to, float areaWidth) { throw new System.NotImplementedException(); }


		// RVA: 0x4A6368C Offset: 0x4A6368C VA: 0x4A6368C
		private float WidthHiddenByBadge(RectTransform area) { throw new System.NotImplementedException(); }


		// RVA: 0x4A63494 Offset: 0x4A63494 VA: 0x4A63494
		private void ShowLevel(int level, bool showStar) { throw new System.NotImplementedException(); }


		// RVA: 0x4A62CCC Offset: 0x4A62CCC VA: 0x4A62CCC
		private static void SetFill(Image fill, float amount) { throw new System.NotImplementedException(); }


		// RVA: 0x4A63CB0 Offset: 0x4A63CB0 VA: 0x4A63CB0
		public void Clear() { throw new System.NotImplementedException(); }


		// RVA: 0x4A63EE0 Offset: 0x4A63EE0 VA: 0x4A63EE0
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
