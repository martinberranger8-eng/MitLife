namespace BitLife.UI.CandyObjects
{
	[RequireComponent(typeof(RectTransform))]
	[RequireComponent(typeof(Image))]
	public class CandyImage : MonoBehaviour, IguiObject // TypeDefIndex: 7087
	{
		// Fields
		[SerializeField]
		private RectTransform rect; // 0x20
		[SerializeField]
		private Image image; // 0x28
		private Vector4 border; // 0x30
		private Vector2 size; // 0x40
		private Color color; // 0x48
		private Texture2D texture; // 0x58
		private bool isSeenAsGrayscale; // 0x60
		public CandyImageOptions options; // 0x68
		private bool colorIsSet; // 0x70
		private bool sizeHasBeenSet; // 0x71
		private bool usesAtlasSprite; // 0x72
		private SpriteAtlasResourceImage atlasImage; // 0x78

		// Properties
		public RectTransform Rect { get; }

		// Methods

		// RVA: 0x47E02B8 Offset: 0x47E02B8 VA: 0x47E02B8
		public RectTransform get_Rect() { throw new System.NotImplementedException(); }


		// RVA: 0x47E02C0 Offset: 0x47E02C0 VA: 0x47E02C0
		private void OnDestroy() { throw new System.NotImplementedException(); }


		// RVA: 0x47E0440 Offset: 0x47E0440 VA: 0x47E0440
		private void OnEnable() { throw new System.NotImplementedException(); }


		// RVA: 0x47E04A0 Offset: 0x47E04A0 VA: 0x47E04A0
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x47DF96C Offset: 0x47DF96C VA: 0x47DF96C Slot: 5
		public void Constructor(IguiOptions boxedOptions) { throw new System.NotImplementedException(); }


		// RVA: 0x47E0530 Offset: 0x47E0530 VA: 0x47E0530
		private void ConstructFromAtlas(CandyImageOptions atlasOptions) { throw new System.NotImplementedException(); }


		// RVA: 0x47E078C Offset: 0x47E078C VA: 0x47E078C
		private void ReleaseAtlasSprite() { throw new System.NotImplementedException(); }


		// RVA: 0x47E09E0 Offset: 0x47E09E0 VA: 0x47E09E0
		public bool IsMouseOnImage() { throw new System.NotImplementedException(); }


		// RVA: 0x47E0A84 Offset: 0x47E0A84 VA: 0x47E0A84
		public void TurnOffImage() { throw new System.NotImplementedException(); }


		// RVA: 0x47E0B00 Offset: 0x47E0B00 VA: 0x47E0B00
		public void TurnOnImage() { throw new System.NotImplementedException(); }


		// RVA: 0x47E0B7C Offset: 0x47E0B7C VA: 0x47E0B7C
		public void SetAlphaThreshold(float value) { throw new System.NotImplementedException(); }


		// RVA: 0x47E0B98 Offset: 0x47E0B98 VA: 0x47E0B98
		public void AddOffset(float heightOffset, float anchoredPositionOffset) { throw new System.NotImplementedException(); }


		// RVA: 0x47E0C0C Offset: 0x47E0C0C VA: 0x47E0C0C
		public float GetPosX() { throw new System.NotImplementedException(); }


		// RVA: 0x47E0C28 Offset: 0x47E0C28 VA: 0x47E0C28
		public Color GetColor() { throw new System.NotImplementedException(); }


		// RVA: 0x47E0C34 Offset: 0x47E0C34 VA: 0x47E0C34
		public Color GetImageColor() { throw new System.NotImplementedException(); }


		// RVA: 0x47E0C58 Offset: 0x47E0C58 VA: 0x47E0C58
		public Texture2D GetTexture() { throw new System.NotImplementedException(); }


		// RVA: 0x47E0C60 Offset: 0x47E0C60 VA: 0x47E0C60
		public Sprite GetSprite() { throw new System.NotImplementedException(); }


		// RVA: 0x47E0C7C Offset: 0x47E0C7C VA: 0x47E0C7C Slot: 4
		public Vector2 GetActualSize() { throw new System.NotImplementedException(); }


		// RVA: 0x47E0CB4 Offset: 0x47E0CB4 VA: 0x47E0CB4
		public bool HasTexture() { throw new System.NotImplementedException(); }


		// RVA: 0x47E0D6C Offset: 0x47E0D6C VA: 0x47E0D6C
		public void SetHorizontalPos(float posX) { throw new System.NotImplementedException(); }


		// RVA: 0x47E0DB4 Offset: 0x47E0DB4 VA: 0x47E0DB4
		public void SetVerticalPos(float posY) { throw new System.NotImplementedException(); }


		// RVA: 0x47E0DFC Offset: 0x47E0DFC VA: 0x47E0DFC
		public void SetPos(float posX, float posY) { throw new System.NotImplementedException(); }


		// RVA: 0x47E0860 Offset: 0x47E0860 VA: 0x47E0860 Slot: 7
		public void SetSize(Vector2 size) { throw new System.NotImplementedException(); }


		// RVA: 0x47DEE70 Offset: 0x47DEE70 VA: 0x47DEE70
		public void SetColor(Color color) { throw new System.NotImplementedException(); }


		// RVA: 0x47E0E08 Offset: 0x47E0E08 VA: 0x47E0E08
		public void SetSprite(Sprite sprite) { throw new System.NotImplementedException(); }


		// RVA: 0x47E0EF0 Offset: 0x47E0EF0 VA: 0x47E0EF0
		public void SetAlpha(float alpha) { throw new System.NotImplementedException(); }


		// RVA: 0x47E0F4C Offset: 0x47E0F4C VA: 0x47E0F4C
		public void SetImageType(Image.Type imageType) { throw new System.NotImplementedException(); }


		// RVA: 0x47DF508 Offset: 0x47DF508 VA: 0x47DF508
		public void SetTexture(Texture2D texture) { throw new System.NotImplementedException(); }


		// RVA: 0x47E0F68 Offset: 0x47E0F68 VA: 0x47E0F68
		public void SetBorder(Vector4 border) { throw new System.NotImplementedException(); }


		// RVA: 0x47E08DC Offset: 0x47E08DC VA: 0x47E08DC
		public void SetIsSeenAsGrayscale(bool isSeenAsGrayscale) { throw new System.NotImplementedException(); }


		// RVA: 0x47DF530 Offset: 0x47DF530 VA: 0x47DF530
		public void ApplyChanges() { throw new System.NotImplementedException(); }


		// RVA: 0x47E0F74 Offset: 0x47E0F74 VA: 0x47E0F74
		public static Color ConvertToGrayscale(Color color) { throw new System.NotImplementedException(); }


		// RVA: 0x47E1238 Offset: 0x47E1238 VA: 0x47E1238 Slot: 6
		public void SetHeightConstraint() { throw new System.NotImplementedException(); }


		// RVA: 0x47E13C0 Offset: 0x47E13C0 VA: 0x47E13C0
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
