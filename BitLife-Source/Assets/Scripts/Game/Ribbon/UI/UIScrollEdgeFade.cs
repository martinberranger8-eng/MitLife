namespace Game.Ribbon.UI
{
	[RequireComponent(typeof(ScrollRect))]
	public class UIScrollEdgeFade : MonoBehaviour // TypeDefIndex: 8875
	{
		// Fields
		[Tooltip("Fade length (px) on the top and bottom edges")]
		[SerializeField]
		private int fadeSize; // 0x20
		private ScrollRect _scrollRect; // 0x28
		private RectMask2D _mask; // 0x30
		private readonly Vector3[] _corners; // 0x38

		// Methods

		// RVA: 0x4A6C698 Offset: 0x4A6C698 VA: 0x4A6C698
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x4A6C788 Offset: 0x4A6C788 VA: 0x4A6C788
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x4A6C868 Offset: 0x4A6C868 VA: 0x4A6C868
		private void LateUpdate() { throw new System.NotImplementedException(); }


		// RVA: 0x4A6CB34 Offset: 0x4A6CB34 VA: 0x4A6CB34
		private float HiddenEdgePadding(float hiddenPastEdge) { throw new System.NotImplementedException(); }


		// RVA: 0x4A6C78C Offset: 0x4A6C78C VA: 0x4A6C78C
		private void ClearFade() { throw new System.NotImplementedException(); }


		// RVA: 0x4A6CB68 Offset: 0x4A6CB68 VA: 0x4A6CB68
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
