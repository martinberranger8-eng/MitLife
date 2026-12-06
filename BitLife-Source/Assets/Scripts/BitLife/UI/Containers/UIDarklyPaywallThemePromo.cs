namespace BitLife.UI.Containers
{
	public class UIDarklyPaywallThemePromo : UIDarkly // TypeDefIndex: 7191
	{
		// Fields
		private const float FIRST_SHINE_START_POS_X = -685;
		private const float FIRST_SHINE_END_POS_X = 1055;
		private const float FIRST_SHINE_POS_Y = -78;
		private const float FIRST_SHINE_START_SCALE_X = 2;
		private const float FIRST_SHINE_END_SCALE_X = 0.3;
		private const float FIRST_SHINE_ANIM_DURATION = 1;
		private const float GOLD_MASK_START_POS_X = 385;
		private const float GOLD_MASK_END_POS_X = 1705;
		private const float GOLD_MASK_POS_Y = -711;
		private const float GOLD_LAYER_END_POS_X = -617;
		private const float GOLD_LAYER_END_POS_Y = 12.9;
		private Scenario followUpScenario; // 0x60
		private Scenario followUpChainedScenario; // 0x68
		[SerializeField]
		private CandyText details; // 0x70
		[SerializeField]
		private CandyButton orBuyItNowButton; // 0x78
		[SerializeField]
		private RectTransform firstShine; // 0x80
		[SerializeField]
		private RectTransform secondShine; // 0x88
		[SerializeField]
		private RectTransform goldMask; // 0x90
		[SerializeField]
		private RectTransform goldLayer; // 0x98
		private bool isInitialDarkly; // 0xA0
		private int IAP_Origin; // 0xA4

		// Methods

		// RVA: 0x4830760 Offset: 0x4830760 VA: 0x4830760
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x4830768 Offset: 0x4830768 VA: 0x4830768
		public void Setup(bool isInitialDarkly, int IAP_Origin, Scenario scenario) { throw new System.NotImplementedException(); }


		// RVA: 0x48309F0 Offset: 0x48309F0 VA: 0x48309F0
		private IEnumerator ShineRevealAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x4830A88 Offset: 0x4830A88 VA: 0x4830A88
		private void OrBuyItNowButtonPress() { throw new System.NotImplementedException(); }


		// RVA: 0x4830B54 Offset: 0x4830B54 VA: 0x4830B54
		private void ExitPaywall() { throw new System.NotImplementedException(); }


		// RVA: 0x4830BB0 Offset: 0x4830BB0 VA: 0x4830BB0
		public void LaunchFollowUpScenario() { throw new System.NotImplementedException(); }


		// RVA: 0x4830C88 Offset: 0x4830C88 VA: 0x4830C88
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
