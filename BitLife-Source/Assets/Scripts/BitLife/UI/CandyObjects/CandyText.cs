namespace BitLife.UI.CandyObjects
{
	[RequireComponent(typeof(RectTransform))]
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class CandyText : MonoBehaviour, IguiObject // TypeDefIndex: 7099
	{
		// Fields
		private static string PATTERN; // 0x0
		[SerializeField]
		private RectTransform rect; // 0x20
		[SerializeField]
		private TextMeshProUGUI tmpro; // 0x28
		private float width; // 0x30
		[SerializeField]
		private CandyImage emoji; // 0x38
		public CandyTextOptions options; // 0x40
		[SerializeField]
		private TMProUGUIHyperlinks hyperlink; // 0x48
		private string _translatedText; // 0x50
		private string _originalText; // 0x58

		// Properties
		public RectTransform Rect { get; }

		// Methods

		// RVA: 0x47E72B4 Offset: 0x47E72B4 VA: 0x47E72B4
		private void OnEnable() { throw new System.NotImplementedException(); }


		// RVA: 0x47E7314 Offset: 0x47E7314 VA: 0x47E7314
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x47E7374 Offset: 0x47E7374 VA: 0x47E7374
		public bool IsOnScreenCompletely() { throw new System.NotImplementedException(); }


		// RVA: 0x47E768C Offset: 0x47E768C VA: 0x47E768C
		public bool IsOffScreenCompletely() { throw new System.NotImplementedException(); }


		// RVA: 0x47DEF80 Offset: 0x47DEF80 VA: 0x47DEF80 Slot: 5
		public void Constructor(IguiOptions boxedOptions) { throw new System.NotImplementedException(); }


		// RVA: 0x47E81CC Offset: 0x47E81CC VA: 0x47E81CC
		public void SetupUAP(bool isUAP, string labelAddition) { throw new System.NotImplementedException(); }


		// RVA: 0x47E8274 Offset: 0x47E8274 VA: 0x47E8274
		public void SetHorizontalPos(float posX) { throw new System.NotImplementedException(); }


		// RVA: 0x47E82BC Offset: 0x47E82BC VA: 0x47E82BC
		public void SetVerticalPos(float posY) { throw new System.NotImplementedException(); }


		// RVA: 0x47E8304 Offset: 0x47E8304 VA: 0x47E8304
		public void SetPos(float posX, float posY) { throw new System.NotImplementedException(); }


		// RVA: 0x47E8310 Offset: 0x47E8310 VA: 0x47E8310
		public float GetPosX() { throw new System.NotImplementedException(); }


		// RVA: 0x47E832C Offset: 0x47E832C VA: 0x47E832C
		public float GetPosY() { throw new System.NotImplementedException(); }


		// RVA: 0x47E8354 Offset: 0x47E8354 VA: 0x47E8354
		public RectTransform get_Rect() { throw new System.NotImplementedException(); }


		// RVA: 0x47E835C Offset: 0x47E835C VA: 0x47E835C
		public RectTransform GetRect() { throw new System.NotImplementedException(); }


		// RVA: 0x47E8364 Offset: 0x47E8364 VA: 0x47E8364
		public TextMeshProUGUI GetTMPro() { throw new System.NotImplementedException(); }


		// RVA: 0x47E836C Offset: 0x47E836C VA: 0x47E836C
		public float GetPosOfSingleCandyTextRightEdge() { throw new System.NotImplementedException(); }


		// RVA: 0x47E83F0 Offset: 0x47E83F0 VA: 0x47E83F0
		public float GetRectWidth() { throw new System.NotImplementedException(); }


		// RVA: 0x47E847C Offset: 0x47E847C VA: 0x47E847C
		public float GetRectHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x47E83CC Offset: 0x47E83CC VA: 0x47E83CC
		public float GetTMProPreferredWidth() { throw new System.NotImplementedException(); }


		// RVA: 0x47E8508 Offset: 0x47E8508 VA: 0x47E8508
		public float GetTMProPrefMinWidth() { throw new System.NotImplementedException(); }


		// RVA: 0x47E85B8 Offset: 0x47E85B8 VA: 0x47E85B8
		public float GetTMProPreferredHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x47E85DC Offset: 0x47E85DC VA: 0x47E85DC Slot: 4
		public Vector2 GetActualSize() { throw new System.NotImplementedException(); }


		// RVA: 0x47E85F8 Offset: 0x47E85F8 VA: 0x47E85F8
		public void SetNonHyperLinkText(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x47E2048 Offset: 0x47E2048 VA: 0x47E2048
		public void SetText(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x47E86AC Offset: 0x47E86AC VA: 0x47E86AC
		public string LinkTagReplacement(Match match) { throw new System.NotImplementedException(); }


		// RVA: 0x47E8960 Offset: 0x47E8960 VA: 0x47E8960
		public string LinkTagReplacementCatLife(Match match) { throw new System.NotImplementedException(); }


		// RVA: 0x47E8B10 Offset: 0x47E8B10 VA: 0x47E8B10
		public string LinkTagReplacementRankLife(Match match) { throw new System.NotImplementedException(); }


		// RVA: 0x47E885C Offset: 0x47E885C VA: 0x47E885C
		private bool IsThisElementNestedInADarkly(Transform parent) { throw new System.NotImplementedException(); }


		// RVA: 0x47DFE68 Offset: 0x47DFE68 VA: 0x47DFE68
		public string GetText() { throw new System.NotImplementedException(); }


		// RVA: 0x47DFEFC Offset: 0x47DFEFC VA: 0x47DFEFC
		public string GetOriginalText() { throw new System.NotImplementedException(); }


		// RVA: 0x47E8CC0 Offset: 0x47E8CC0 VA: 0x47E8CC0
		public string GetUntranslatedText() { throw new System.NotImplementedException(); }


		// RVA: 0x47E8D30 Offset: 0x47E8D30 VA: 0x47E8D30
		public void SetOriginalText(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x47E8D38 Offset: 0x47E8D38 VA: 0x47E8D38
		public void SetTranslatedLabel(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x47E8DA0 Offset: 0x47E8DA0 VA: 0x47E8DA0
		public Color GetFontColor() { throw new System.NotImplementedException(); }


		// RVA: 0x47E8DC4 Offset: 0x47E8DC4 VA: 0x47E8DC4
		public int GetFontNameIndex() { throw new System.NotImplementedException(); }


		// RVA: 0x47E8E40 Offset: 0x47E8E40 VA: 0x47E8E40
		public void AddToText(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x47E7990 Offset: 0x47E7990 VA: 0x47E7990
		public void SetFontName(FontsEnum fontName) { throw new System.NotImplementedException(); }


		// RVA: 0x47E7A70 Offset: 0x47E7A70 VA: 0x47E7A70
		public void SetFontSize(float fontSize) { throw new System.NotImplementedException(); }


		// RVA: 0x47E7ABC Offset: 0x47E7ABC VA: 0x47E7ABC
		public void SetFontColor(Color color) { throw new System.NotImplementedException(); }


		// RVA: 0x47E8EF0 Offset: 0x47E8EF0 VA: 0x47E8EF0
		public void SetFontColorAlpha(float alpha) { throw new System.NotImplementedException(); }


		// RVA: 0x47E8F80 Offset: 0x47E8F80 VA: 0x47E8F80
		public void SetFontColorDirect(Color color) { throw new System.NotImplementedException(); }


		// RVA: 0x47E7B34 Offset: 0x47E7B34 VA: 0x47E7B34
		public void SetFontColorVerticalGradient(Color topColor, Color bottomColor) { throw new System.NotImplementedException(); }


		// RVA: 0x47E8FA4 Offset: 0x47E8FA4 VA: 0x47E8FA4
		public void SetFontColorFourCornerGradient(Color topLeftColor, Color topRightColor, Color bottomLeftColor, Color bottomRightColor) { throw new System.NotImplementedException(); }


		// RVA: 0x47E7BE4 Offset: 0x47E7BE4 VA: 0x47E7BE4
		public void SetIsUnderlined(bool isUnderlined) { throw new System.NotImplementedException(); }


		// RVA: 0x47E7C0C Offset: 0x47E7C0C VA: 0x47E7C0C
		public void SetAlignment(TextAlignmentEnum alignment) { throw new System.NotImplementedException(); }


		// RVA: 0x47DF4B8 Offset: 0x47DF4B8 VA: 0x47DF4B8
		public void ForceUpdate() { throw new System.NotImplementedException(); }


		// RVA: 0x47E7DB4 Offset: 0x47E7DB4 VA: 0x47E7DB4
		public void SetIsSingleLine(bool isSingleLine) { throw new System.NotImplementedException(); }


		// RVA: 0x47E7C28 Offset: 0x47E7C28 VA: 0x47E7C28
		public void SetWidth(float width) { throw new System.NotImplementedException(); }


		// RVA: 0x47E3950 Offset: 0x47E3950 VA: 0x47E3950
		public void SetEmojiImage(CandyImageOptions candyImageOptions) { throw new System.NotImplementedException(); }


		// RVA: 0x47E9064 Offset: 0x47E9064 VA: 0x47E9064
		public float GetEmojiWidth() { throw new System.NotImplementedException(); }


		// RVA: 0x47E7E74 Offset: 0x47E7E74 VA: 0x47E7E74
		public void SetEmojiSpacer(float space, bool useTextWidthAsTotalSpaceAvailable = False, bool setEmojiSizeToMatchText = True, bool adjustToCenter = True, bool useLayoutForSlider = False) { throw new System.NotImplementedException(); }

		// RVA: 0x47E90F8 Offset: 0x47E90F8 VA: 0x47E90F8 Slot: 6
		public void SetHeightConstraint() { throw new System.NotImplementedException(); }


		// RVA: 0x47E92BC Offset: 0x47E92BC VA: 0x47E92BC Slot: 7
		public void SetSize(Vector2 size) { throw new System.NotImplementedException(); }


		// RVA: 0x47E92C0 Offset: 0x47E92C0 VA: 0x47E92C0
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x47E92C8 Offset: 0x47E92C8 VA: 0x47E92C8
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
