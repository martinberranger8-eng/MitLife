namespace BitLife.UI.Utils
{
	public class ConstraintScaleBgUI : MonoBehaviour // TypeDefIndex: 6890
	{
		// Fields
		public static ConstraintScaleBgUI Inst; // 0x0
		public readonly float BASE_WIDTH; // 0x20
		public readonly float BASE_HEIGHT; // 0x24
		private const float TABLET_THRESHOLD = 1.47;
		[SerializeField]
		private Canvas canvas; // 0x28
		[SerializeField]
		private RectTransform rect; // 0x30
		[SerializeField]
		private RectTransform safeRect; // 0x38
		[SerializeField]
		private List<RectTransform> scaleNodes; // 0x40
		private float scale; // 0x48
		private bool isOnTablet; // 0x4C
		private Rect safeArea; // 0x50
		private float timeElapsed; // 0x60
		private readonly float timeAllowed; // 0x64
		private Coroutine appling; // 0x68

		// Properties
		public float Scale { get; }

		// Methods

		// RVA: 0x46A0E2C Offset: 0x46A0E2C VA: 0x46A0E2C
		public float get_Scale() { throw new System.NotImplementedException(); }


		// RVA: 0x46A0E34 Offset: 0x46A0E34 VA: 0x46A0E34
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x46A0E8C Offset: 0x46A0E8C VA: 0x46A0E8C
		public void Init() { throw new System.NotImplementedException(); }


		// RVA: 0x46A134C Offset: 0x46A134C VA: 0x46A134C
		private IEnumerator CheckForSafeAreaChange() { throw new System.NotImplementedException(); }


		// RVA: 0x46A13E4 Offset: 0x46A13E4 VA: 0x46A13E4
		public float GetWidth() { throw new System.NotImplementedException(); }


		// RVA: 0x46A1470 Offset: 0x46A1470 VA: 0x46A1470
		public float GetScale() { throw new System.NotImplementedException(); }


		// RVA: 0x46A1478 Offset: 0x46A1478 VA: 0x46A1478
		public float GetHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x46A1504 Offset: 0x46A1504 VA: 0x46A1504
		public float GetCanvasHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x46A1590 Offset: 0x46A1590 VA: 0x46A1590
		public float GetSafeHeightDifference() { throw new System.NotImplementedException(); }


		// RVA: 0x46A1618 Offset: 0x46A1618 VA: 0x46A1618
		public Vector2 GetSafeSize() { throw new System.NotImplementedException(); }


		// RVA: 0x46A16A4 Offset: 0x46A16A4 VA: 0x46A16A4
		public float GetScaledSafeHeightDifference() { throw new System.NotImplementedException(); }


		// RVA: 0x46A1734 Offset: 0x46A1734 VA: 0x46A1734
		public float GetTopSafeAreaHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x46A17C8 Offset: 0x46A17C8 VA: 0x46A17C8
		public float GetScaledTopSafeAreaHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x46A1864 Offset: 0x46A1864 VA: 0x46A1864
		public float GetBottomSafeAreaHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x46A1904 Offset: 0x46A1904 VA: 0x46A1904
		public float GetScaledBottomSafeAreaHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x46A1998 Offset: 0x46A1998 VA: 0x46A1998
		public float GetScaledSafeAreaHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x46A1A00 Offset: 0x46A1A00 VA: 0x46A1A00
		public float GetScaledSafeHeightPlusBottomNotch() { throw new System.NotImplementedException(); }


		// RVA: 0x46A1B10 Offset: 0x46A1B10 VA: 0x46A1B10
		public bool IsOnTablet() { throw new System.NotImplementedException(); }


		// RVA: 0x46A0F28 Offset: 0x46A0F28 VA: 0x46A0F28
		private void ApplySafeArea() { throw new System.NotImplementedException(); }


		// RVA: 0x46A109C Offset: 0x46A109C VA: 0x46A109C
		private void UpdateConstraint() { throw new System.NotImplementedException(); }


		// RVA: 0x46A1B18 Offset: 0x46A1B18 VA: 0x46A1B18
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
