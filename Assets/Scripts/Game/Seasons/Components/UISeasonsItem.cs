namespace Game.Seasons.Components
{
	public class UISeasonsItem : UISeasonsBehaviour // TypeDefIndex: 8691
	{
		// Fields
		private const string NoSeasonProgressLabel = "Complete One Life to Unlock Seasonal Events!";
		[SerializeField]
		private SeasonsItemType itemType; // 0x3C
		[SerializeField]
		private UISeasonsBar seasonsBar; // 0x40
		[SerializeField]
		private CandyButton candybutton; // 0x48
		[SerializeField]
		private GameObject progressBar; // 0x50
		[SerializeField]
		private Image progressBarAmount; // 0x58
		[SerializeField]
		private TextMeshProUGUI progressLabel; // 0x60
		[SerializeField]
		private SeasonsAudioAssetTypes audioName; // 0x68
		private int complete; // 0x6C
		private int required; // 0x70
		[CompilerGenerated]
		private bool <AnimationBlocked>k__BackingField; // 0x74

		// Properties
		public SeasonsItemType ItemType { get; }
		public bool AnimationBlocked { get; set; }

		// Methods

		// RVA: 0x4A20D94 Offset: 0x4A20D94 VA: 0x4A20D94
		public SeasonsItemType get_ItemType() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A20D9C Offset: 0x4A20D9C VA: 0x4A20D9C
		public bool get_AnimationBlocked() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A20DA4 Offset: 0x4A20DA4 VA: 0x4A20DA4
		public void set_AnimationBlocked(bool value) { throw new System.NotImplementedException(); }

		// RVA: 0x4A1E308 Offset: 0x4A1E308 VA: 0x4A1E308
		public void Enable(bool enabled) { throw new System.NotImplementedException(); }

		// RVA: 0x4A20DAC Offset: 0x4A20DAC VA: 0x4A20DAC Slot: 7
		protected override void ApplyTheme() { throw new System.NotImplementedException(); }

		// RVA: 0x4A20DE4 Offset: 0x4A20DE4 VA: 0x4A20DE4 Slot: 4
		protected override void Awake() { throw new System.NotImplementedException(); }

		// RVA: 0x4A20F1C Offset: 0x4A20F1C VA: 0x4A20F1C
		private void OnEnable() { throw new System.NotImplementedException(); }

		// RVA: 0x4A20FDC Offset: 0x4A20FDC VA: 0x4A20FDC
		private void OnDisable() { throw new System.NotImplementedException(); }

		// RVA: 0x4A1E1DC Offset: 0x4A1E1DC VA: 0x4A1E1DC
		public void RefreshData() { throw new System.NotImplementedException(); }

		// RVA: 0x4A21254 Offset: 0x4A21254 VA: 0x4A21254
		public void SetAnimationProgress(float f) { throw new System.NotImplementedException(); }

		// RVA: 0x4A2108C Offset: 0x4A2108C VA: 0x4A2108C
		private void SetData(SeasonTimeInfo data) { throw new System.NotImplementedException(); }

		// RVA: 0x4A21384 Offset: 0x4A21384 VA: 0x4A21384
		private void SetProgress(SeasonProgressModel result) { throw new System.NotImplementedException(); }

		// RVA: 0x4A21C1C Offset: 0x4A21C1C VA: 0x4A21C1C
		private void SetProgressLabelWithoutTranslation(string text) { throw new System.NotImplementedException(); }

		// RVA: 0x4A21A54 Offset: 0x4A21A54 VA: 0x4A21A54
		private void SetProgressLabel(string text) { throw new System.NotImplementedException(); }

		// RVA: 0x4A21B50 Offset: 0x4A21B50 VA: 0x4A21B50
		private void SetProgressAmount(float value) { throw new System.NotImplementedException(); }

		// RVA: 0x4A21CE4 Offset: 0x4A21CE4 VA: 0x4A21CE4
		private bool HasClaimItems() { throw new System.NotImplementedException(); }

		// RVA: 0x4A21D54 Offset: 0x4A21D54 VA: 0x4A21D54
		public void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A21D60 Offset: 0x4A21D60 VA: 0x4A21D60
		private void <Awake>b__18_0() { throw new System.NotImplementedException(); }
	}

}
