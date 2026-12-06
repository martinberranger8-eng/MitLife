namespace BitLife.UI.CandyObjects
{
	public class CandyTextOptions : IguiOptions // TypeDefIndex: 7100
	{
		// Fields
		private const float FONT_SIZE = 20;
		private static readonly Color FONT_COLOR; // 0x0
		private const bool IS_UNDERLINED = False;
		private const bool IS_SINGLE_LINE = False;
		private const float WIDTH = 100;
		private const float EMOJI_SPACING = 100;
		private const FontsEnum FONT_NAME = 6;
		public string text; // 0x10
		public string originalText; // 0x18
		public float fontSize; // 0x20
		[CompilerGenerated]
		private Color <fontColor>k__BackingField; // 0x24
		[CompilerGenerated]
		private Color <fontColorBottom>k__BackingField; // 0x34
		public bool isUnderlined; // 0x44
		public bool isSingleLine; // 0x45
		public FontsEnum fontName; // 0x48
		public TextAlignmentEnum alignment; // 0x4C
		public float width; // 0x50
		public float emojiSpacing; // 0x54
		public CandyImageOptions emojiOptions; // 0x58
		public bool isUAP; // 0x60
		public string labelAddition; // 0x68
		public string customSoundFileName; // 0x70
		public bool useLayoutForSlider; // 0x78
		public Dictionary<Type, ScenarioComponentEvent> uiEvents; // 0x80

		// Properties
		public Color fontColor { get; set; }
		public Color fontColorBottom { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x47E9334 Offset: 0x47E9334 VA: 0x47E9334
		public Color get_fontColor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x47E9340 Offset: 0x47E9340 VA: 0x47E9340
		private void set_fontColor(Color value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x47E934C Offset: 0x47E934C VA: 0x47E934C
		public Color get_fontColorBottom() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x47E9358 Offset: 0x47E9358 VA: 0x47E9358
		private void set_fontColorBottom(Color value) { throw new System.NotImplementedException(); }

		// RVA: 0x47E6170 Offset: 0x47E6170 VA: 0x47E6170
		public void .ctor(string text, Color fontColor, float fontSize = 20, float width = 100, float emojiSpacing = 100, CandyImageOptions emojiOptions, bool isUnderlined = False, bool isSingleLine = False, FontsEnum fontName = 6, TextAlignmentEnum alignment = 514, bool isUAP = False, string labelAddition = "", string customSoundFileName, bool useLayoutForSlider = False, string originalText = "") { throw new System.NotImplementedException(); }

		// RVA: 0x47E9364 Offset: 0x47E9364 VA: 0x47E9364
		public void .ctor(string text, Color fontColor, Color fontColorBottom, float fontSize = 20, float width = 100, float emojiSpacing = 100, CandyImageOptions emojiOptions, bool isUnderlined = False, bool isSingleLine = False, FontsEnum fontName = 6, TextAlignmentEnum alignment = 514, bool isUAP = False, string labelAddition = "", string customSoundFileName, bool useLayoutForSlider = False) { throw new System.NotImplementedException(); }

		// RVA: 0x47E9464 Offset: 0x47E9464 VA: 0x47E9464
		public void SetFontColor(Color color) { throw new System.NotImplementedException(); }

		// RVA: 0x47E9478 Offset: 0x47E9478 VA: 0x47E9478
		public void SetFontColor(Color color, Color bottomColor) { throw new System.NotImplementedException(); }

		// RVA: 0x47E948C Offset: 0x47E948C VA: 0x47E948C Slot: 4
		public Vector2 GetSize() { throw new System.NotImplementedException(); }

		// RVA: 0x47E9498 Offset: 0x47E9498 VA: 0x47E9498 Slot: 5
		public bool HasTexture() { throw new System.NotImplementedException(); }

		// RVA: 0x47E94A0 Offset: 0x47E94A0 VA: 0x47E94A0
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
