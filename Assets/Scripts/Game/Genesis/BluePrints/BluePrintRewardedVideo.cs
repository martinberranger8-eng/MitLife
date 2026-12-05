namespace Game.Genesis.BluePrints
{
	public class BluePrintRewardedVideo : IBluePrint, IDeferredRouting // TypeDefIndex: 8289
	{
		// Fields
		private string _origin; // 0x10
		private readonly ScenarioController _controller; // 0x18
		private string _targetScenarioID; // 0x20
		private bool _isConfigured; // 0x28
		private bool _requiresReward; // 0x29
		private GenesisRequiredRewardRoute.Spec _requiredSpec; // 0x30
		private static Nullable<bool> s_choiceOffersVideo; // 0x0
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x38
		[CompilerGenerated]
		private bool <DidDeferRouting>k__BackingField; // 0x3C

		// Properties
		public bool RequiresReward { get; }
		public BluePrintType BluePrintType { get; set; }
		public bool DidDeferRouting { get; set; }

		// Methods

		// RVA: 0x49531A0 Offset: 0x49531A0 VA: 0x49531A0
		public bool get_RequiresReward() { throw new System.NotImplementedException(); }

		// RVA: 0x49531A8 Offset: 0x49531A8 VA: 0x49531A8
		public void .ctor(ScenarioController controller, string targetScenarioID) { throw new System.NotImplementedException(); }

		// RVA: 0x4953258 Offset: 0x4953258 VA: 0x4953258 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }

		// RVA: 0x49536A0 Offset: 0x49536A0 VA: 0x49536A0
		public static IDisposable BeginChoiceScope(bool choiceOffersVideo) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x495379C Offset: 0x495379C VA: 0x495379C Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x49537A4 Offset: 0x49537A4 VA: 0x49537A4 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x49537AC Offset: 0x49537AC VA: 0x49537AC Slot: 9
		public bool get_DidDeferRouting() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x49537B4 Offset: 0x49537B4 VA: 0x49537B4
		private void set_DidDeferRouting(bool value) { throw new System.NotImplementedException(); }

		// RVA: 0x49537BC Offset: 0x49537BC VA: 0x49537BC Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }

		// RVA: 0x49537D8 Offset: 0x49537D8 VA: 0x49537D8 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }

		// RVA: 0x49539B4 Offset: 0x49539B4 VA: 0x49539B4
		public bool TryStartRequired(ScenarioBase source, Func<bool> sourceIsCurrent, Action<bool> onFinished, bool offerVideo = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4953210 Offset: 0x4953210 VA: 0x4953210
		private static string Normalize(string value) { throw new System.NotImplementedException(); }

		// RVA: 0x49535D0 Offset: 0x49535D0 VA: 0x49535D0
		private static bool IsExecutableBlueprintId(string value) { throw new System.NotImplementedException(); }

		// RVA: 0x4953638 Offset: 0x4953638 VA: 0x4953638
		private static bool IsFullScenarioId(string value) { throw new System.NotImplementedException(); }
	}

}
