namespace Game.Util.Resource
{
	public sealed class SpriteAtlasCache // TypeDefIndex: 8416
	{
		// Fields
		private const string LogTag = "[SpriteAtlasCache]";
		private readonly Dictionary<string, Sprite> _sprites; // 0x10
		private SpriteAtlas _atlas; // 0x18
		private ResourceRequest _request; // 0x20
		private bool _missing; // 0x28
		private int _generation; // 0x2C
		[CompilerGenerated]
		private readonly string <AtlasPath>k__BackingField; // 0x30

		// Properties
		public string AtlasPath { get; }
		public bool IsLoaded { get; }

		// Methods

		// RVA: 0x4993FEC Offset: 0x4993FEC VA: 0x4993FEC
		public void .ctor(string atlasPath) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4994080 Offset: 0x4994080 VA: 0x4994080
		public string get_AtlasPath() { throw new System.NotImplementedException(); }


		// RVA: 0x4994088 Offset: 0x4994088 VA: 0x4994088
		public bool get_IsLoaded() { throw new System.NotImplementedException(); }


		// RVA: 0x49940F4 Offset: 0x49940F4 VA: 0x49940F4
		public IEnumerator Preload() { throw new System.NotImplementedException(); }


		// RVA: 0x499418C Offset: 0x499418C VA: 0x499418C
		public SpriteAtlas Load() { throw new System.NotImplementedException(); }


		// RVA: 0x499443C Offset: 0x499443C VA: 0x499443C
		public void LoadAsync(Action<SpriteAtlas> onLoaded) { throw new System.NotImplementedException(); }


		// RVA: 0x4994684 Offset: 0x4994684 VA: 0x4994684
		public Sprite GetSprite(string spriteName) { throw new System.NotImplementedException(); }


		// RVA: 0x49949CC Offset: 0x49949CC VA: 0x49949CC
		public void GetSpriteAsync(string spriteName, Action<Sprite> onLoaded) { throw new System.NotImplementedException(); }


		// RVA: 0x4994BA8 Offset: 0x4994BA8 VA: 0x4994BA8
		public void Unload() { throw new System.NotImplementedException(); }


		// RVA: 0x49942D4 Offset: 0x49942D4 VA: 0x49942D4
		private void Complete(SpriteAtlas atlas) { throw new System.NotImplementedException(); }


		// RVA: 0x4994798 Offset: 0x4994798 VA: 0x4994798
		private Sprite Resolve(SpriteAtlas atlas, string spriteName) { throw new System.NotImplementedException(); }

	}

}
