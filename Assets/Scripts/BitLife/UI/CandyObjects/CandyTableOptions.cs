namespace BitLife.UI.CandyObjects
{
	public class CandyTableOptions : IguiOptions // TypeDefIndex: 7098
	{
		// Fields
		public float desiredWidth; // 0x10
		public Dictionary<string, string> tableEntryPairs; // 0x18
		public int verticalInset; // 0x20
		public int horizontalInset; // 0x24
		public FontsEnum fontName; // 0x28
		public float fontSize; // 0x2C
		public Color fontColor; // 0x30
		public Color primaryBgColor; // 0x40
		public Color secondaryBgColor; // 0x50
		public bool recognizeNegativeCurrency; // 0x60
		public bool useValueColorForKeyColor; // 0x61
		public Action<int> delegateCallbackMethodForInt; // 0x68
		public Action delegateCallbackMethod; // 0x70
		public Action<List<CandyText>> delegateCallbackMethodForCustomEntries; // 0x78

		// Methods

		// RVA: 0x47E71C4 Offset: 0x47E71C4 VA: 0x47E71C4
		public void .ctor(float desiredWidth, Dictionary<string, string> tableEntryPairs, int verticalInset, int horizontalInset, FontsEnum fontName, float fontSize, Color fontColor, Color primaryBgColor, Color secondaryBgColor, bool recognizeNegativeCurrency, bool useValueColorForKeyColor, Action<int> delegateCallbackMethodForInt, Action delegateCallbackMethod) { throw new System.NotImplementedException(); }

		// RVA: 0x47E72A0 Offset: 0x47E72A0 VA: 0x47E72A0 Slot: 4
		public Vector2 GetSize() { throw new System.NotImplementedException(); }

		// RVA: 0x47E72AC Offset: 0x47E72AC VA: 0x47E72AC Slot: 5
		public bool HasTexture() { throw new System.NotImplementedException(); }
	}

}
