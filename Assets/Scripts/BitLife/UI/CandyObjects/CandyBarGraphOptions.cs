namespace BitLife.UI.CandyObjects
{
	public class CandyBarGraphOptions : IguiOptions // TypeDefIndex: 7068
	{
		// Fields
		public Vector2 size; // 0x10
		public float value; // 0x18
		public Color backgroundColor; // 0x1C
		public Color lowValueBarColor; // 0x2C
		public Color mediumValueBarColor; // 0x3C
		public Color highValueBarColor; // 0x4C
		public float lowValueMax; // 0x5C
		public float mediumValueMax; // 0x60
		public int bubbleCount; // 0x64
		public BarGraphSourceType sourceType; // 0x68

		// Methods

		// RVA: 0x47D8B8C Offset: 0x47D8B8C VA: 0x47D8B8C
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x47CC6D4 Offset: 0x47CC6D4 VA: 0x47CC6D4
		public void .ctor(Vector2 size, float value, Color backgroundColor, Color lowValueBarColor, Color mediumValueBarColor, Color highValueBarColor, float lowValueMax, float mediumValueMax, int bubbleCount = 1) { throw new System.NotImplementedException(); }

		// RVA: 0x47D8B94 Offset: 0x47D8B94 VA: 0x47D8B94 Slot: 4
		public Vector2 GetSize() { throw new System.NotImplementedException(); }

		// RVA: 0x47D8B9C Offset: 0x47D8B9C VA: 0x47D8B9C Slot: 5
		public bool HasTexture() { throw new System.NotImplementedException(); }
	}

}
