namespace BitLife.UI.SupportObjects
{
	public class UIStatsBarOptions : IguiOptions // TypeDefIndex: 6949
	{
		// Fields
		public Vector2 size; // 0x10
		public float value; // 0x18
		public Color backgroundColor; // 0x1C
		public int colorScheme; // 0x2C
		public float lowValueMax; // 0x30
		public float mediumValueMax; // 0x34
		public int boostAttribute; // 0x38
		public string title; // 0x40
		public UIStatsBarPresentation presentation; // 0x48

		// Methods

		// RVA: 0x46B418C Offset: 0x46B418C VA: 0x46B418C
		public void .ctor(string title, Vector2 size, float value, Color backgroundColor, int colorScheme, float lowValueMax, float mediumValueMax, int boostAttribute) { throw new System.NotImplementedException(); }

		// RVA: 0x46B4234 Offset: 0x46B4234 VA: 0x46B4234 Slot: 4
		public Vector2 GetSize() { throw new System.NotImplementedException(); }

		// RVA: 0x46B423C Offset: 0x46B423C VA: 0x46B423C Slot: 5
		public bool HasTexture() { throw new System.NotImplementedException(); }
	}

}
