namespace BitLife.UI.CandyObjects
{
	public class CandyDropDownOptions : IguiOptions // TypeDefIndex: 7086
	{
		// Fields
		public float width; // 0x10
		public CandyTextOptions titleOptions; // 0x18
		public IguiOptions[] menuEntries; // 0x20
		public GameObject[] menuEntryDisplayObjects; // 0x28
		public Color primaryColor; // 0x30
		public Color secondaryColor; // 0x40
		public Color frameColor; // 0x50
		public Color highlightColor; // 0x60
		public CandyImageOptions dropDownArrowOptions; // 0x70
		public bool displayShadow; // 0x78
		public int revealedItemCount; // 0x7C
		public bool displayDropDownMenu; // 0x80
		public UnityAction<int> delegateMethod; // 0x88
		public int defaultSelectedIndexZI; // 0x90

		// Methods

		// RVA: 0x47E01B4 Offset: 0x47E01B4 VA: 0x47E01B4
		public void .ctor(float width, CandyTextOptions titleOptions, IguiOptions[] menuEntries, GameObject[] menuEntryDisplayObjects, Color primaryColor, Color secondaryColor, Color frameColor, Color highlightColor, CandyImageOptions dropDownArrowOptions, bool displayShadow, int revealedItemCount, bool displayDropDownMenu, UnityAction<int> delegateMethod, int defaultSelectedIndexZI) { throw new System.NotImplementedException(); }

		// RVA: 0x47E02A4 Offset: 0x47E02A4 VA: 0x47E02A4 Slot: 4
		public Vector2 GetSize() { throw new System.NotImplementedException(); }

		// RVA: 0x47E02B0 Offset: 0x47E02B0 VA: 0x47E02B0 Slot: 5
		public bool HasTexture() { throw new System.NotImplementedException(); }
	}

}
