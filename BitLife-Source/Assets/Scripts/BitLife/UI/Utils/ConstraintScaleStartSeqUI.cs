namespace BitLife.UI.Utils
{
	public class ConstraintScaleStartSeqUI : MonoBehaviour // TypeDefIndex: 6893
	{
		// Fields
		public static ConstraintScaleStartSeqUI Inst; // 0x0
		public readonly float BASE_WIDTH; // 0x20
		public readonly float BASE_HEIGHT; // 0x24
		private const float TABLET_THRESHOLD = 1.47;
		[SerializeField]
		private RectTransform rect; // 0x28
		[SerializeField]
		private RectTransform safeZone; // 0x30
		private float scale; // 0x38
		private float safeWidth; // 0x3C
		private float safeHeight; // 0x40
		private bool isOnTablet; // 0x44

		// Methods

		// RVA: 0x46A20DC Offset: 0x46A20DC VA: 0x46A20DC
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x46A2364 Offset: 0x46A2364 VA: 0x46A2364
		public float GetWidth() { throw new System.NotImplementedException(); }


		// RVA: 0x46A23F0 Offset: 0x46A23F0 VA: 0x46A23F0
		public float GetScale() { throw new System.NotImplementedException(); }


		// RVA: 0x46A23F8 Offset: 0x46A23F8 VA: 0x46A23F8
		public float GetHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x46A2484 Offset: 0x46A2484 VA: 0x46A2484
		public float GetSafeHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x46A248C Offset: 0x46A248C VA: 0x46A248C
		public float GetSafeHeightDifference() { throw new System.NotImplementedException(); }


		// RVA: 0x46A24BC Offset: 0x46A24BC VA: 0x46A24BC
		public bool IsOnTablet() { throw new System.NotImplementedException(); }


		// RVA: 0x46A213C Offset: 0x46A213C VA: 0x46A213C
		private void UpdateConstraint() { throw new System.NotImplementedException(); }


		// RVA: 0x46A254C Offset: 0x46A254C VA: 0x46A254C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
