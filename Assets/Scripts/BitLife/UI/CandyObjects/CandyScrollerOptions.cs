namespace BitLife.UI.CandyObjects
{
	public class CandyScrollerOptions : IguiOptions // TypeDefIndex: 7092
	{
		// Fields
		private const bool HORIZONTAL_SCROLL_IS_ALLOWED = True;
		private const bool VERTICAL_SCROLL_IS_ALLOWED = True;
		private const bool IS_SHOWING_SCROLLBARS = True;
		public Vector2 size; // 0x10
		public GameObject content; // 0x18
		public Color backgroundColor; // 0x20
		public bool horizontalScrollIsAllowed; // 0x30
		public bool verticalScrollIsAllowed; // 0x31
		public bool isShowingScrollbars; // 0x32

		// Methods

		// RVA: 0x47E3514 Offset: 0x47E3514 VA: 0x47E3514
		public void .ctor(Vector2 size, GameObject content, Color backgroundColor, bool horizontalScrollIsAllowed = True, bool verticalScrollIsAllowed = True, bool isShowingScrollbars = True) { throw new System.NotImplementedException(); }

		// RVA: 0x47E35A4 Offset: 0x47E35A4 VA: 0x47E35A4 Slot: 4
		public Vector2 GetSize() { throw new System.NotImplementedException(); }

		// RVA: 0x47E35AC Offset: 0x47E35AC VA: 0x47E35AC Slot: 5
		public bool HasTexture() { throw new System.NotImplementedException(); }
	}

}
