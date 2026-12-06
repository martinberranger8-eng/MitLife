namespace BitLife.UI.Utils
{
	public class ConstraintContentSizeFitter : MonoBehaviour // TypeDefIndex: 6883
	{
		// Fields
		[SerializeField]
		private bool controlHeight; // 0x20
		[SerializeField]
		private bool controlWidth; // 0x21
		[SerializeField]
		private bool stackedVertically; // 0x22
		[SerializeField]
		private RectTransform[] drivers; // 0x28
		[SerializeField]
		private RectTransform[] maxHeightPerDriver; // 0x30
		[SerializeField]
		private RectTransform rect; // 0x38
		[SerializeField]
		private float sideMargin; // 0x40
		[SerializeField]
		private float topAndBottomMargin; // 0x44
		private float adBannerSpace; // 0x48
		[SerializeField]
		private bool accountForAdBanner; // 0x4C
		[SerializeField]
		private VerticalLayoutGroup verticalLayoutGroup; // 0x50
		[SerializeField]
		private float minWidth; // 0x58
		[SerializeField]
		private float minHeight; // 0x5C
		[SerializeField]
		private RectTransform minHeightDriver; // 0x60
		[SerializeField]
		private RectTransform maxHeightDriver; // 0x68
		[SerializeField]
		private List<RectTransform> maxHeightRecantedDrivers; // 0x70
		private readonly List<RectTransform> runtimeMaxHeightRecantedDrivers; // 0x78
		[SerializeField]
		private VerticalLayoutGroup maxHeightRecantVerticalLayoutGroup; // 0x80
		[SerializeField]
		private float maxHeightRecantBottomOffset; // 0x88

		// Methods

		// RVA: 0x469F688 Offset: 0x469F688 VA: 0x469F688
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x46A00A4 Offset: 0x46A00A4 VA: 0x46A00A4
		private void Start() { throw new System.NotImplementedException(); }


		// RVA: 0x46A00CC Offset: 0x46A00CC VA: 0x46A00CC
		private void Update() { throw new System.NotImplementedException(); }


		// RVA: 0x469F70C Offset: 0x469F70C VA: 0x469F70C
		public void UpdateConstraint(bool debug = False) { throw new System.NotImplementedException(); }

		// RVA: 0x46A00D4 Offset: 0x46A00D4 VA: 0x46A00D4
		public void SetMinHeightDriver(RectTransform driver) { throw new System.NotImplementedException(); }


		// RVA: 0x46A00DC Offset: 0x46A00DC VA: 0x46A00DC
		public void AddMaxHeightRecantedDriver(RectTransform driver) { throw new System.NotImplementedException(); }


		// RVA: 0x46A0224 Offset: 0x46A0224 VA: 0x46A0224
		public RectTransform[] GetDrivers() { throw new System.NotImplementedException(); }


		// RVA: 0x46A022C Offset: 0x46A022C VA: 0x46A022C
		public void SetDriver(RectTransform[] drivers) { throw new System.NotImplementedException(); }


		// RVA: 0x46A0234 Offset: 0x46A0234 VA: 0x46A0234
		public void AddDriver(RectTransform driver) { throw new System.NotImplementedException(); }


		// RVA: 0x46A0380 Offset: 0x46A0380 VA: 0x46A0380
		public void SetControlHeight(bool isControlingHeight) { throw new System.NotImplementedException(); }


		// RVA: 0x46A0388 Offset: 0x46A0388 VA: 0x46A0388
		public void SetControlWidth(bool isControlingWidth) { throw new System.NotImplementedException(); }


		// RVA: 0x46A0390 Offset: 0x46A0390 VA: 0x46A0390
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
