namespace Game.GuidedExperiences
{
	public sealed class GuidedExperienceView : MonoBehaviour, IGuidedExperienceView // TypeDefIndex: 8934
	{
		// Fields
		private static readonly Color OverlayColor; // 0x0
		private static readonly Color LabelBorderColor; // 0x10
		private static readonly Color LabelFillColor; // 0x20
		private static readonly Color LabelTextColor; // 0x30
		private const float LabelBoxHeight = 0.055;
		private const float LabelFontSize = 0.38;
		private const float LabelBorder = 0.07;
		private const float LabelPaddingX = 0.6;
		private const float LabelMaxWidth = 0.9;
		private const float LabelGap = 0.015;
		private const float LabelBottomMargin = 0.08;
		private const int PillTextureSize = 128;
		private static Sprite _pillSprite; // 0x40
		private readonly List<HighlightHandle> _highlights; // 0x20
		private readonly List<RectTransform> _pointerTargets; // 0x28
		private readonly List<HighlightBox> _boxes; // 0x30
		private Canvas _rootCanvas; // 0x38
		private RectTransform _overlay; // 0x40
		private Image _dim; // 0x48
		private bool _dimScreen; // 0x50
		private PointerBase _pointer; // 0x58
		private RectTransform _labelBox; // 0x60
		private Image _labelBorder; // 0x68
		private Image _labelFill; // 0x70
		private TextMeshProUGUI _label; // 0x78
		private string _text; // 0x80
		private LabelPlacement _labelPlacement; // 0x88

		// Methods

		// RVA: 0x4A84BCC Offset: 0x4A84BCC VA: 0x4A84BCC Slot: 4
		public void ShowHighlight(IReadOnlyList<UIComponent> targets, HighlightStyle style) { throw new System.NotImplementedException(); }


		// RVA: 0x4A85618 Offset: 0x4A85618 VA: 0x4A85618 Slot: 5
		public void ClearHighlight() { throw new System.NotImplementedException(); }


		// RVA: 0x4A87BD4 Offset: 0x4A87BD4 VA: 0x4A87BD4 Slot: 6
		public void ShowText(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x4A87D5C Offset: 0x4A87D5C VA: 0x4A87D5C Slot: 7
		public void ClearText() { throw new System.NotImplementedException(); }


		// RVA: 0x4A87F14 Offset: 0x4A87F14 VA: 0x4A87F14 Slot: 8
		public void Clear() { throw new System.NotImplementedException(); }


		// RVA: 0x4A87F44 Offset: 0x4A87F44 VA: 0x4A87F44
		private void LateUpdate() { throw new System.NotImplementedException(); }


		// RVA: 0x4A88018 Offset: 0x4A88018 VA: 0x4A88018
		private void OnDestroy() { throw new System.NotImplementedException(); }


		// RVA: 0x4A86A00 Offset: 0x4A86A00 VA: 0x4A86A00
		private HighlightBox GetBox(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x4A870AC Offset: 0x4A870AC VA: 0x4A870AC
		private void RefreshLabel() { throw new System.NotImplementedException(); }


		// RVA: 0x4A88564 Offset: 0x4A88564 VA: 0x4A88564
		private float VisibleBottom(Rect area) { throw new System.NotImplementedException(); }


		// RVA: 0x4A887C4 Offset: 0x4A887C4 VA: 0x4A887C4
		private float LowestEdge(RectTransform rect) { throw new System.NotImplementedException(); }


		// RVA: 0x4A88428 Offset: 0x4A88428 VA: 0x4A88428
		private void FitPill(Image image, float height) { throw new System.NotImplementedException(); }


		// RVA: 0x4A888BC Offset: 0x4A888BC VA: 0x4A888BC
		private static Sprite PillSprite() { throw new System.NotImplementedException(); }


		// RVA: 0x4A88BCC Offset: 0x4A88BCC VA: 0x4A88BCC
		private static Image CreatePillImage(string name, Transform parent, Color color) { throw new System.NotImplementedException(); }


		// RVA: 0x4A865FC Offset: 0x4A865FC VA: 0x4A865FC
		private void SetDimScreen(bool dim) { throw new System.NotImplementedException(); }


		// RVA: 0x4A87ADC Offset: 0x4A87ADC VA: 0x4A87ADC
		private void RefreshOverlayVisibility() { throw new System.NotImplementedException(); }


		// RVA: 0x4A87D84 Offset: 0x4A87D84 VA: 0x4A87D84
		private static Canvas FindMainCanvas() { throw new System.NotImplementedException(); }


		// RVA: 0x4A85A20 Offset: 0x4A85A20 VA: 0x4A85A20
		private void EnsureOverlay(Canvas rootCanvas) { throw new System.NotImplementedException(); }


		// RVA: 0x4A88E5C Offset: 0x4A88E5C VA: 0x4A88E5C
		private static void Stretch(RectTransform rect) { throw new System.NotImplementedException(); }


		// RVA: 0x4A88F64 Offset: 0x4A88F64 VA: 0x4A88F64
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A8907C Offset: 0x4A8907C VA: 0x4A8907C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
