namespace Game.Ribbon.UI
{
	[RequireComponent(typeof(CandyButton))]
	public class UIRibbonRewardEntry : MonoBehaviour // TypeDefIndex: 8860
	{
		// Fields
		[SerializeField]
		private CandyButton button; // 0x20
		[SerializeField]
		private CandyText levelText; // 0x28
		[SerializeField]
		private CandyText quantityText; // 0x30
		[SerializeField]
		private GameObject claimableGlow; // 0x38
		[SerializeField]
		private GameObject claimedCheck; // 0x40
		[Tooltip("Faded once claimed; the card border/fill stay opaque")]
		[SerializeField]
		private CanvasGroup[] claimedDimmed; // 0x48
		private const float CLAIMED_ALPHA = 0.5;
		[CompilerGenerated]
		private RibbonReward <Reward>k__BackingField; // 0x50
		[CompilerGenerated]
		private bool <IsClaimable>k__BackingField; // 0x58
		private bool _initialized; // 0x59

		// Properties
		public RibbonReward Reward { get; set; }
		public bool IsClaimable { get; set; }
		public CandyButton Button { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4A6540C Offset: 0x4A6540C VA: 0x4A6540C
		public RibbonReward get_Reward() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A65414 Offset: 0x4A65414 VA: 0x4A65414
		private void set_Reward(RibbonReward value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A6541C Offset: 0x4A6541C VA: 0x4A6541C
		public bool get_IsClaimable() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A65424 Offset: 0x4A65424 VA: 0x4A65424
		private void set_IsClaimable(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A6542C Offset: 0x4A6542C VA: 0x4A6542C
		public CandyButton get_Button() { throw new System.NotImplementedException(); }


		// RVA: 0x4A65434 Offset: 0x4A65434 VA: 0x4A65434
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x4A65438 Offset: 0x4A65438 VA: 0x4A65438
		private void EnsureInit() { throw new System.NotImplementedException(); }


		// RVA: 0x4A6553C Offset: 0x4A6553C VA: 0x4A6553C
		private void OnClick() { throw new System.NotImplementedException(); }


		// RVA: 0x4A656AC Offset: 0x4A656AC VA: 0x4A656AC
		public void SetData(RibbonReward reward) { throw new System.NotImplementedException(); }


		// RVA: 0x4A65B80 Offset: 0x4A65B80 VA: 0x4A65B80
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
