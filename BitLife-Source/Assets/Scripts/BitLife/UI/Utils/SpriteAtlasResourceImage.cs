namespace BitLife.UI.Utils
{
	[RequireComponent(typeof(Image))]
	public class SpriteAtlasResourceImage : MonoBehaviour // TypeDefIndex: 6929
	{
		// Fields
		[SerializeField]
		private bool preserveAspect; // 0x20
		[Tooltip("Draw the sprite's own mesh instead of its rect. Required for tight-packed atlases, where the rect overlaps neighbouring sprites")]
		[SerializeField]
		private bool useSpriteMesh; // 0x21
		private Image _image; // 0x28
		private int _requestVersion; // 0x30
		[CompilerGenerated]
		private string <SpriteName>k__BackingField; // 0x38

		// Properties
		public Image Image { get; }
		public string SpriteName { get; set; }

		// Methods

		// RVA: 0x46A89BC Offset: 0x46A89BC VA: 0x46A89BC
		public Image get_Image() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x46A8A8C Offset: 0x46A8A8C VA: 0x46A8A8C
		public string get_SpriteName() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x46A8A94 Offset: 0x46A8A94 VA: 0x46A8A94
		private void set_SpriteName(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x46A8A9C Offset: 0x46A8A9C VA: 0x46A8A9C
		public void SetSprite(SpriteAtlasCache atlas, string spriteName, Action<Sprite> onLoaded) { throw new System.NotImplementedException(); }


		// RVA: 0x46A8DB8 Offset: 0x46A8DB8 VA: 0x46A8DB8
		public void Cancel() { throw new System.NotImplementedException(); }


		// RVA: 0x46A8DCC Offset: 0x46A8DCC VA: 0x46A8DCC
		public void Clear() { throw new System.NotImplementedException(); }


		// RVA: 0x46A8C0C Offset: 0x46A8C0C VA: 0x46A8C0C
		private void Apply(Sprite sprite) { throw new System.NotImplementedException(); }


		// RVA: 0x46A8DE4 Offset: 0x46A8DE4 VA: 0x46A8DE4
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
