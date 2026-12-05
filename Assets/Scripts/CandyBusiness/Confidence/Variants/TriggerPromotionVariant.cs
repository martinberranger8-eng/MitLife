namespace CandyBusiness.Confidence.Variants
{
	public class TriggerPromotionVariant : ConfidenceVariant // TypeDefIndex: 9394
	{
		// Fields
		private const string CONFIDENCE_VIEW_PREFIX = "CONFIDENCE_PROMOTION_";
		[CompilerGenerated]
		private ConfidenceProperty<string> <PromoID>k__BackingField; // 0x20
		[CompilerGenerated]
		private ConfidenceProperty<int> <MaxViews>k__BackingField; // 0x28
		[CompilerGenerated]
		private ConfidenceProperty<string> <Trigger>k__BackingField; // 0x30
		[CompilerGenerated]
		private ConfidenceProperty<string> <TemplateId>k__BackingField; // 0x38
		[CompilerGenerated]
		private readonly ConfidenceProperty<string> <ArtId>k__BackingField; // 0x40
		[CompilerGenerated]
		private readonly ConfidenceProperty<string> <PrimaryButtonLink>k__BackingField; // 0x48
		[CompilerGenerated]
		private readonly ConfidenceProperty<string> <SecondaryButtonLink>k__BackingField; // 0x50
		[CompilerGenerated]
		private Texture2D <Art>k__BackingField; // 0x58
		[CompilerGenerated]
		private ConfidenceAction <PrimaryButtonAction>k__BackingField; // 0x60
		[CompilerGenerated]
		private ConfidenceAction <SecondaryButtonAction>k__BackingField; // 0x68
		private readonly List<string> _triggersQueued; // 0x70
		private bool _gameOnboardFinished; // 0x78
		private bool _presentationCheckScheduled; // 0x79
		private bool _artIsBase64Payload; // 0x7A

		// Properties
		public override ConfidenceFlag Flag { get; }
		public ConfidenceProperty<string> PromoID { get; set; }
		public ConfidenceProperty<int> MaxViews { get; set; }
		public ConfidenceProperty<string> Trigger { get; set; }
		public ConfidenceProperty<string> TemplateId { get; set; }
		public ConfidenceProperty<string> ArtId { get; }
		public ConfidenceProperty<string> PrimaryButtonLink { get; }
		public ConfidenceProperty<string> SecondaryButtonLink { get; }
		[JsonIgnore]
		public Texture2D Art { get; set; }
		public ConfidenceAction PrimaryButtonAction { get; set; }
		public ConfidenceAction SecondaryButtonAction { get; set; }

		// Methods

		// RVA: 0x4B20770 Offset: 0x4B20770 VA: 0x4B20770 Slot: 5
		public override ConfidenceFlag get_Flag() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B207EC Offset: 0x4B207EC VA: 0x4B207EC
		public ConfidenceProperty<string> get_PromoID() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B207F4 Offset: 0x4B207F4 VA: 0x4B207F4
		private void set_PromoID(ConfidenceProperty<string> value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B207FC Offset: 0x4B207FC VA: 0x4B207FC
		public ConfidenceProperty<int> get_MaxViews() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B20804 Offset: 0x4B20804 VA: 0x4B20804
		private void set_MaxViews(ConfidenceProperty<int> value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B2080C Offset: 0x4B2080C VA: 0x4B2080C
		public ConfidenceProperty<string> get_Trigger() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B20814 Offset: 0x4B20814 VA: 0x4B20814
		private void set_Trigger(ConfidenceProperty<string> value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B2081C Offset: 0x4B2081C VA: 0x4B2081C
		public ConfidenceProperty<string> get_TemplateId() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B20824 Offset: 0x4B20824 VA: 0x4B20824
		private void set_TemplateId(ConfidenceProperty<string> value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B2082C Offset: 0x4B2082C VA: 0x4B2082C
		public ConfidenceProperty<string> get_ArtId() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B20834 Offset: 0x4B20834 VA: 0x4B20834
		public ConfidenceProperty<string> get_PrimaryButtonLink() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B2083C Offset: 0x4B2083C VA: 0x4B2083C
		public ConfidenceProperty<string> get_SecondaryButtonLink() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B20844 Offset: 0x4B20844 VA: 0x4B20844
		public Texture2D get_Art() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B2084C Offset: 0x4B2084C VA: 0x4B2084C
		private void set_Art(Texture2D value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B20854 Offset: 0x4B20854 VA: 0x4B20854
		public ConfidenceAction get_PrimaryButtonAction() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B2085C Offset: 0x4B2085C VA: 0x4B2085C
		private void set_PrimaryButtonAction(ConfidenceAction value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B20864 Offset: 0x4B20864 VA: 0x4B20864
		public ConfidenceAction get_SecondaryButtonAction() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B2086C Offset: 0x4B2086C VA: 0x4B2086C
		private void set_SecondaryButtonAction(ConfidenceAction value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B1DEB8 Offset: 0x4B1DEB8 VA: 0x4B1DEB8
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4B20874 Offset: 0x4B20874 VA: 0x4B20874
		private void OnOnboardingFinished() { throw new System.NotImplementedException(); }

		// RVA: 0x4B20E3C Offset: 0x4B20E3C VA: 0x4B20E3C Slot: 6
		public override void Update() { throw new System.NotImplementedException(); }

		// RVA: 0x4B212CC Offset: 0x4B212CC VA: 0x4B212CC
		public void Show(string triggerId) { throw new System.NotImplementedException(); }

		// RVA: 0x4B20970 Offset: 0x4B20970 VA: 0x4B20970
		internal void ShowQueuedTriggers() { throw new System.NotImplementedException(); }

		// RVA: 0x4B21A90 Offset: 0x4B21A90 VA: 0x4B21A90
		private void RetryQueuedTriggers() { throw new System.NotImplementedException(); }

		// RVA: 0x4B21540 Offset: 0x4B21540 VA: 0x4B21540
		private void ClearViewPromotionViews() { throw new System.NotImplementedException(); }

		// RVA: 0x4B21394 Offset: 0x4B21394 VA: 0x4B21394
		private int GetPromotionViewCount() { throw new System.NotImplementedException(); }

		// RVA: 0x4B21AA0 Offset: 0x4B21AA0 VA: 0x4B21AA0
		private void LogPromotionViewed(string key) { throw new System.NotImplementedException(); }

		// RVA: 0x4B219D0 Offset: 0x4B219D0 VA: 0x4B219D0
		private string GeneratePromotionKey() { throw new System.NotImplementedException(); }

		// RVA: 0x4B21828 Offset: 0x4B21828 VA: 0x4B21828
		private bool TryCreateTelemetryContext(string triggerId, out ConfidenceVisualPromoTelemetryContext telemetryContext) { throw new System.NotImplementedException(); }
	}

}
