namespace Game.Ribbon
{
	public sealed class RibbonIconService : Service<RibbonIconService> // TypeDefIndex: 8756
	{
		// Fields
		private const string SpritePrefix = "a16_ribbon-emojis_";
		private static readonly SpriteAtlasCache Atlas; // 0x0

		// Methods

		// RVA: 0x4A3DE48 Offset: 0x4A3DE48 VA: 0x4A3DE48 Slot: 4
		public override IEnumerator Start(Action<bool> onComplete) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3DEE0 Offset: 0x4A3DEE0 VA: 0x4A3DEE0 Slot: 5
		public override IEnumerator Stop() { throw new System.NotImplementedException(); }

		// RVA: 0x4A3DF68 Offset: 0x4A3DF68 VA: 0x4A3DF68
		public static string GetIconKey(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3DFA0 Offset: 0x4A3DFA0 VA: 0x4A3DFA0
		private static string GetSpriteName(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3E068 Offset: 0x4A3E068 VA: 0x4A3E068
		public static Sprite GetSprite(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3E10C Offset: 0x4A3E10C VA: 0x4A3E10C
		public static void GetSpriteAsync(string ribbonId, Action<Sprite> onLoaded) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3E1B8 Offset: 0x4A3E1B8 VA: 0x4A3E1B8
		public static void SetIcon(SpriteAtlasResourceImage image, string ribbonId, Action<Sprite> onLoaded) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3E2C0 Offset: 0x4A3E2C0 VA: 0x4A3E2C0
		public static CandyImageOptions CreateImageOptions(string ribbonId, Vector2 size) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3C844 Offset: 0x4A3C844 VA: 0x4A3C844
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A3E380 Offset: 0x4A3E380 VA: 0x4A3E380
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
