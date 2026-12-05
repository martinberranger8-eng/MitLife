namespace BitLife.UI.Utils
{
	public class ConstraintScaleScenario : MonoBehaviour // TypeDefIndex: 6892
	{
		// Fields
		private const float VERTICAL_SPACE = 200;
		[SerializeField]
		private RectTransform safeZone; // 0x20
		[SerializeField]
		private RectTransform rect; // 0x28
		[SerializeField]
		private RectTransform logoBannerRect; // 0x30
		[SerializeField]
		private float MaxScale; // 0x38
		[SerializeField]
		private bool accountForAdBanner; // 0x3C
		private float adBannerSpace; // 0x40
		private float scale; // 0x44
		private float safeWidth; // 0x48
		private float safeHeight; // 0x4C
		[SerializeField]
		private ConstraintScaleBgUI constraintScaleBgUI; // 0x50

		// Methods

		// RVA: 0x46A1D8C Offset: 0x46A1D8C VA: 0x46A1D8C
		public void ResetScaleToOne() { throw new System.NotImplementedException(); }


		// RVA: 0x46A1E08 Offset: 0x46A1E08 VA: 0x46A1E08
		public float GetScale() { throw new System.NotImplementedException(); }


		// RVA: 0x46A1E10 Offset: 0x46A1E10 VA: 0x46A1E10
		public void UpdateConstraint(float scenarioWidth = 0, float scenarioHeight = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x46A20B0 Offset: 0x46A20B0 VA: 0x46A20B0
		public Vector2 GetPosMindingAdBannerBacker() { throw new System.NotImplementedException(); }


		// RVA: 0x46A20C4 Offset: 0x46A20C4 VA: 0x46A20C4
		public bool IsAccountingForAdBannerBacker() { throw new System.NotImplementedException(); }


		// RVA: 0x46A20CC Offset: 0x46A20CC VA: 0x46A20CC
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
