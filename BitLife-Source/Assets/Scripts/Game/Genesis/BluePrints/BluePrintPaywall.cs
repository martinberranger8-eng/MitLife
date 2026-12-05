namespace Game.Genesis.BluePrints
{
	public class BluePrintPaywall : IBluePrint // TypeDefIndex: 8272
	{
		// Fields
		private int _intValue; // 0x10
		private string _stringValue; // 0x18
		private int _paywallCategory; // 0x20
		private int _darklyType; // 0x24
		private string _shownProperty; // 0x28
		private string _onShownTelemetry; // 0x30
		private ScenarioController _telemetryController; // 0x38
		private List<BluePrintDataKeyValue> _objectData; // 0x40
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x48

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		// RVA: 0x494DC20 Offset: 0x494DC20 VA: 0x494DC20 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x494DEE4 Offset: 0x494DEE4 VA: 0x494DEE4 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x494DEEC Offset: 0x494DEEC VA: 0x494DEEC Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x494DEF4 Offset: 0x494DEF4 VA: 0x494DEF4 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x494DEFC Offset: 0x494DEFC VA: 0x494DEFC Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x494E7F0 Offset: 0x494E7F0 VA: 0x494E7F0
		private Action PrepareShownTelemetry() { throw new System.NotImplementedException(); }


		// RVA: 0x494E4F4 Offset: 0x494E4F4 VA: 0x494E4F4
		private bool TryPrepareExposureMarker(out Action onShown) { throw new System.NotImplementedException(); }


		// RVA: 0x494E914 Offset: 0x494E914 VA: 0x494E914
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
