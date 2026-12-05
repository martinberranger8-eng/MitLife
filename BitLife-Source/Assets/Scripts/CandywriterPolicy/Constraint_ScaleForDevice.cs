namespace CandywriterPolicy
{
	public class Constraint_ScaleForDevice : MonoBehaviour // TypeDefIndex: 9232
	{
		// Fields
		public readonly float BASE_WIDTH; // 0x20
		public readonly float BASE_HEIGHT; // 0x24
		private const float TABLET_THRESHOLD = 1.47;
		[SerializeField]
		private RectTransform rect; // 0x28
		private float scale; // 0x30
		private float safeWidth; // 0x34
		private float safeHeight; // 0x38
		private bool isOnTablet; // 0x3C

		// Methods

		// RVA: 0x4AC6F68 Offset: 0x4AC6F68 VA: 0x4AC6F68
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x4AC70F4 Offset: 0x4AC70F4 VA: 0x4AC70F4
		public float GetWidth() { throw new System.NotImplementedException(); }


		// RVA: 0x4AC7180 Offset: 0x4AC7180 VA: 0x4AC7180
		public float GetScale() { throw new System.NotImplementedException(); }


		// RVA: 0x4AC7188 Offset: 0x4AC7188 VA: 0x4AC7188
		public float GetSafeHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x4AC7190 Offset: 0x4AC7190 VA: 0x4AC7190
		public float GetSafeHeightDifference() { throw new System.NotImplementedException(); }


		// RVA: 0x4AC71C0 Offset: 0x4AC71C0 VA: 0x4AC71C0
		public bool IsOnTablet() { throw new System.NotImplementedException(); }


		// RVA: 0x4AC6F6C Offset: 0x4AC6F6C VA: 0x4AC6F6C
		private void UpdateConstraint() { throw new System.NotImplementedException(); }


		// RVA: 0x4AC71C8 Offset: 0x4AC71C8 VA: 0x4AC71C8
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
