namespace BitLife.UI.CandyObjects
{
	public class CandyImageOptions : IguiOptions // TypeDefIndex: 7088
	{
		// Fields
		private const float BORDER_INSET = 0;
		private const bool IS_SEEN_AS_GRAYSCALE = False;
		private static readonly Color COLOR; // 0x0
		public Texture2D texture; // 0x10
		public Color color; // 0x18
		public Vector2 size; // 0x28
		public Vector4 border; // 0x30
		public bool isSeenAsGrayscale; // 0x40
		public SpriteAtlasCache atlas; // 0x48
		public string atlasSpriteName; // 0x50

		// Properties
		public bool UsesAtlasSprite { get; }

		// Methods

		// RVA: 0x47E0500 Offset: 0x47E0500 VA: 0x47E0500
		public bool get_UsesAtlasSprite() { throw new System.NotImplementedException(); }

		// RVA: 0x47E13C8 Offset: 0x47E13C8 VA: 0x47E13C8
		public void .ctor(Texture2D texture) { throw new System.NotImplementedException(); }

		// RVA: 0x47E1488 Offset: 0x47E1488 VA: 0x47E1488
		public void .ctor(Texture2D texture, Vector2 size) { throw new System.NotImplementedException(); }

		// RVA: 0x47E1524 Offset: 0x47E1524 VA: 0x47E1524
		public void .ctor(Texture2D texture, Vector2 size, Color color, Vector4 border, bool isSeenAsGrayscale = False) { throw new System.NotImplementedException(); }

		// RVA: 0x47E15B4 Offset: 0x47E15B4 VA: 0x47E15B4
		public void .ctor(SpriteAtlasCache atlas, string atlasSpriteName, Vector2 size) { throw new System.NotImplementedException(); }

		// RVA: 0x47E165C Offset: 0x47E165C VA: 0x47E165C Slot: 4
		public Vector2 GetSize() { throw new System.NotImplementedException(); }

		// RVA: 0x47E1664 Offset: 0x47E1664 VA: 0x47E1664 Slot: 5
		public bool HasTexture() { throw new System.NotImplementedException(); }

		// RVA: 0x47E173C Offset: 0x47E173C VA: 0x47E173C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
