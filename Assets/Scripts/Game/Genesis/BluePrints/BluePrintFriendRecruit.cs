namespace Game.Genesis.BluePrints
{
	public class BluePrintFriendRecruit : IBluePrint // TypeDefIndex: 8280
	{
		// Fields
		private const string SeniorDramaMarker = "started_drama";
		private const string FriendshipBraceletMode = "friendship_bracelet";
		private int _intValue; // 0x10
		private bool _fromSeniorDrama; // 0x14
		private bool _configuredModeRequested; // 0x15
		private bool _configuredPayloadIsValid; // 0x16
		private bool _configuredRouteWasResolved; // 0x17
		private bool _usesFriendshipBracelet; // 0x18
		private float _relationshipThreshold; // 0x1C
		private string _successScenarioId; // 0x20
		private string _failureScenarioId; // 0x28
		private Scenario _configuredScenario; // 0x30
		private readonly ScenarioController _controller; // 0x38
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x40

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		// RVA: 0x4950A44 Offset: 0x4950A44 VA: 0x4950A44
		public void .ctor(ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x4950A70 Offset: 0x4950A70 VA: 0x4950A70 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4950D70 Offset: 0x4950D70 VA: 0x4950D70 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4950D78 Offset: 0x4950D78 VA: 0x4950D78 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }

		// RVA: 0x4950D80 Offset: 0x4950D80 VA: 0x4950D80 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }

		// RVA: 0x4951254 Offset: 0x4951254 VA: 0x4951254 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }

		// RVA: 0x4950DB0 Offset: 0x4950DB0 VA: 0x4950DB0
		private Scenario EnsureConfiguredRoute() { throw new System.NotImplementedException(); }

		// RVA: 0x4950CC0 Offset: 0x4950CC0 VA: 0x4950CC0
		private static string NormalizeScenarioId(string value) { throw new System.NotImplementedException(); }

		// RVA: 0x4950D08 Offset: 0x4950D08 VA: 0x4950D08
		private static bool IsFullScenarioId(string value) { throw new System.NotImplementedException(); }
	}

}
