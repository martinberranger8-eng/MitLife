namespace Game.Ribbon.UI
{
	[RequireComponent(typeof(RectTransform))]
	public class UIRibbonPill : MonoBehaviour // TypeDefIndex: 8852
	{
		// Fields
		[SerializeField]
		private SpriteAtlasResourceImage icon; // 0x20
		[SerializeField]
		private CandyText label; // 0x28
		[SerializeField]
		private Shader grayscaleShader; // 0x30
		private static Material grayscaleImageMaterial; // 0x0
		private static Material grayscaleLabelMaterial; // 0x8
		private Graphic[] images; // 0x38
		private Material[] imageMaterials; // 0x40
		private TMP_Text labelText; // 0x48
		private Color labelColor; // 0x50
		private Material labelMaterial; // 0x60
		[CompilerGenerated]
		private string <RibbonId>k__BackingField; // 0x68

		// Properties
		public RectTransform Rect { get; }
		public string RibbonId { get; set; }

		// Methods

		// RVA: 0x4A60C1C Offset: 0x4A60C1C VA: 0x4A60C1C
		public RectTransform get_Rect() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A60C88 Offset: 0x4A60C88 VA: 0x4A60C88
		public string get_RibbonId() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A60C90 Offset: 0x4A60C90 VA: 0x4A60C90
		private void set_RibbonId(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A60C98 Offset: 0x4A60C98 VA: 0x4A60C98
		public void Show(string ribbonId, string text) { throw new System.NotImplementedException(); }


		// RVA: 0x4A60E28 Offset: 0x4A60E28 VA: 0x4A60E28
		public void SetDimmed(bool dimmed) { throw new System.NotImplementedException(); }


		// RVA: 0x4A60FFC Offset: 0x4A60FFC VA: 0x4A60FFC
		private void CacheOriginals() { throw new System.NotImplementedException(); }


		// RVA: 0x4A61344 Offset: 0x4A61344 VA: 0x4A61344
		private Material GetGrayscaleImageMaterial() { throw new System.NotImplementedException(); }


		// RVA: 0x4A614B8 Offset: 0x4A614B8 VA: 0x4A614B8
		private static Material GetGrayscaleLabelMaterial(Material source) { throw new System.NotImplementedException(); }


		// RVA: 0x4A61640 Offset: 0x4A61640 VA: 0x4A61640
		public void Hide() { throw new System.NotImplementedException(); }


		// RVA: 0x4A61710 Offset: 0x4A61710 VA: 0x4A61710
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
