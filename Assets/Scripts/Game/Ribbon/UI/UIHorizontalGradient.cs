namespace Game.Ribbon.UI
{
	[RequireComponent(typeof(Graphic))]
	public class UIHorizontalGradient : BaseMeshEffect // TypeDefIndex: 8841
	{
		// Fields
		[SerializeField]
		private Gradient gradient; // 0x28
		private static readonly List<UIVertex> Vertices; // 0x0
		private static readonly List<float> Stops; // 0x8

		// Methods

		// RVA: 0x4A5CE10 Offset: 0x4A5CE10 VA: 0x4A5CE10 Slot: 20
		public override void ModifyMesh(VertexHelper vh) { throw new System.NotImplementedException(); }

		// RVA: 0x4A5D7F0 Offset: 0x4A5D7F0 VA: 0x4A5D7F0
		private static UIVertex Vertex(UIVertex template, Vector2 position, Vector2 uv, Color color) { throw new System.NotImplementedException(); }

		// RVA: 0x4A5D85C Offset: 0x4A5D85C VA: 0x4A5D85C
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A5DA90 Offset: 0x4A5DA90 VA: 0x4A5DA90
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
