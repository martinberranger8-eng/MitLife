namespace Game.Ribbon.UI
{
	[RequireComponent(typeof(Graphic))]
	public class UIVerticalGradient : BaseMeshEffect // TypeDefIndex: 8876
	{
		// Fields
		[SerializeField]
		private Color top; // 0x28
		[SerializeField]
		private Color bottom; // 0x38
		[SerializeField]
		private RectTransform reference; // 0x48
		[SerializeField]
		private float holdFromTop; // 0x50
		private static readonly List<UIVertex> Vertices; // 0x0
		private static readonly List<UIVertex> Output; // 0x8
		private static readonly List<UIVertex> Polygon; // 0x10

		// Methods

		// RVA: 0x4A5E760 Offset: 0x4A5E760 VA: 0x4A5E760
		public void SetColors(Color topColor, Color bottomColor) { throw new System.NotImplementedException(); }

		// RVA: 0x4A6CBD4 Offset: 0x4A6CBD4 VA: 0x4A6CBD4 Slot: 20
		public override void ModifyMesh(VertexHelper vh) { throw new System.NotImplementedException(); }

		// RVA: 0x4A6DBF4 Offset: 0x4A6DBF4 VA: 0x4A6DBF4
		private static float HeightFraction(UIVertex vertex, RectTransform self, RectTransform space, Rect rect) { throw new System.NotImplementedException(); }

		// RVA: 0x4A6D224 Offset: 0x4A6D224 VA: 0x4A6D224
		private static void SplitTriangle(UIVertex a, UIVertex b, UIVertex c, RectTransform self, RectTransform space, Rect rect, float cut) { throw new System.NotImplementedException(); }

		// RVA: 0x4A6DD3C Offset: 0x4A6DD3C VA: 0x4A6DD3C
		private static UIVertex Cross(UIVertex from, UIVertex to, float t) { throw new System.NotImplementedException(); }

		// RVA: 0x4A6DE8C Offset: 0x4A6DE8C VA: 0x4A6DE8C
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A6DEA8 Offset: 0x4A6DEA8 VA: 0x4A6DEA8
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
