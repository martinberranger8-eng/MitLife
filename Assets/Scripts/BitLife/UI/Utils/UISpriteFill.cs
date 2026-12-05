namespace BitLife.UI.Utils
{
	[RequireComponent(typeof(CanvasRenderer))]
	public class UISpriteFill : MaskableGraphic // TypeDefIndex: 6933
	{
		// Fields
		[SerializeField]
		private Sprite sprite; // 0xD8
		[Tooltip("Drawn size of each sprite")]
		[SerializeField]
		private Vector2 spriteSize; // 0xE0
		[Tooltip("Smallest gap between sprites; the actual gap grows so the first and last sprite touch the rect's edges")]
		[SerializeField]
		private float minSpacing; // 0xE8
		[SerializeField]
		private float fill; // 0xEC
		[Tooltip("Total fill including the primary fill; the part above Fill uses the secondary gradient")]
		[SerializeField]
		private float secondaryFill; // 0xF0
		[Tooltip("Show the first sprite as soon as a fill is above zero and floor the rest over the remaining sprites. Errs toward showing more early on, e.g. when the first sprite is tucked under something")]
		[SerializeField]
		private bool leadWithFirstSlot; // 0xF4
		[SerializeField]
		private Color fillTop; // 0xF8
		[SerializeField]
		private Color fillBottom; // 0x108
		[SerializeField]
		private Color secondaryTop; // 0x118
		[SerializeField]
		private Color secondaryBottom; // 0x128
		private static readonly Vector2[] QuadPositions; // 0x0
		private static readonly ushort[] QuadTriangles; // 0x8

		// Properties
		public float Fill { get; }
		public float SecondaryFill { get; }
		public override Texture mainTexture { get; }
		public int SlotCount { get; }
		public int FilledCount { get; }
		public int SecondaryFilledCount { get; }

		// Methods

		// RVA: 0x46A8EE0 Offset: 0x46A8EE0 VA: 0x46A8EE0
		public float get_Fill() { throw new System.NotImplementedException(); }

		// RVA: 0x46A8EE8 Offset: 0x46A8EE8 VA: 0x46A8EE8
		public float get_SecondaryFill() { throw new System.NotImplementedException(); }

		// RVA: 0x46A8EF8 Offset: 0x46A8EF8 VA: 0x46A8EF8 Slot: 35
		public override Texture get_mainTexture() { throw new System.NotImplementedException(); }

		// RVA: 0x46A8FF8 Offset: 0x46A8FF8 VA: 0x46A8FF8
		public int get_SlotCount() { throw new System.NotImplementedException(); }

		// RVA: 0x46A910C Offset: 0x46A910C VA: 0x46A910C
		public int get_FilledCount() { throw new System.NotImplementedException(); }

		// RVA: 0x46A9334 Offset: 0x46A9334 VA: 0x46A9334
		public int get_SecondaryFilledCount() { throw new System.NotImplementedException(); }

		// RVA: 0x46A9430 Offset: 0x46A9430 VA: 0x46A9430
		public void SetFill(float fillAmount, float secondaryFillAmount) { throw new System.NotImplementedException(); }

		// RVA: 0x46A91F4 Offset: 0x46A91F4 VA: 0x46A91F4
		private int WholeSlots(float amount, bool roundUp) { throw new System.NotImplementedException(); }

		// RVA: 0x46A95D8 Offset: 0x46A95D8 VA: 0x46A95D8 Slot: 43
		protected override void OnPopulateMesh(VertexHelper vh) { throw new System.NotImplementedException(); }

		// RVA: 0x46A9BC8 Offset: 0x46A9BC8 VA: 0x46A9BC8
		private void GetSpriteMesh(out Vector2[] positions, out Vector2[] uvs, out ushort[] triangles) { throw new System.NotImplementedException(); }

		// RVA: 0x46A9E98 Offset: 0x46A9E98 VA: 0x46A9E98
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x46A9EC8 Offset: 0x46A9EC8 VA: 0x46A9EC8
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
