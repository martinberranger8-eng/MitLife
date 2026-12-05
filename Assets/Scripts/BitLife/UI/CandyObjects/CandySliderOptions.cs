namespace BitLife.UI.CandyObjects
{
	public class CandySliderOptions : IguiOptions // TypeDefIndex: 7095
	{
		// Fields
		public float width; // 0x10
		public CandyImageOptions thumbHandleOptions; // 0x18
		public CandyTextOptions titleCandyTextOptions; // 0x20
		public CandyTextOptions valueCandyTextOptions; // 0x28
		public float value; // 0x30
		public float minValue; // 0x34
		public float maxValue; // 0x38
		public float lineThickness; // 0x3C
		public Color lineColor; // 0x40
		public bool hideValue; // 0x50
		public CandySliderOptions.ReturnStringFromFloat delegateMethod_StringFromValue; // 0x58

		// Methods

		// RVA: 0x47E3ED4 Offset: 0x47E3ED4 VA: 0x47E3ED4
		public void .ctor(float width, CandyImageOptions thumbHandleOptions, CandyTextOptions titleCandyTextOptions, CandyTextOptions valueCandyTextOptions, float value, float minValue, float maxValue, float lineThickness, Color lineColor, CandySliderOptions.ReturnStringFromFloat delegateMethod_StringFromValue, bool hideValue = False) { throw new System.NotImplementedException(); }

		// RVA: 0x47E3F7C Offset: 0x47E3F7C VA: 0x47E3F7C Slot: 4
		public Vector2 GetSize() { throw new System.NotImplementedException(); }

		// RVA: 0x47E3F88 Offset: 0x47E3F88 VA: 0x47E3F88 Slot: 5
		public bool HasTexture() { throw new System.NotImplementedException(); }
	}

}
