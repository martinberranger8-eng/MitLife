namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintMagicChaosFatalAck : IBluePrint, ISuppressFollowUp, IAbortBlueprintChainOnFailure // TypeDefIndex: 8258
	{
		// Fields
		private static readonly Regex FatalCardId; // 0x0
		private static readonly Regex ObliterationCardId; // 0x8
		private ScenarioController _controller; // 0x10
		private EffectToken _kill; // 0x18
		private DEATH_TYPE _deathType; // 0x20
		private bool _committed; // 0x24
		[CompilerGenerated]
		private string <LastRejectReason>k__BackingField; // 0x28
		[CompilerGenerated]
		private string <LastPreflightDiagnostics>k__BackingField; // 0x30
		private string _preflightCardId; // 0x38
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x40

		// Properties
		public string LastRejectReason { get; set; }
		public string LastPreflightDiagnostics { get; set; }
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x49466F0 Offset: 0x49466F0 VA: 0x49466F0
		public string get_LastRejectReason() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49466F8 Offset: 0x49466F8 VA: 0x49466F8
		private void set_LastRejectReason(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4946700 Offset: 0x4946700 VA: 0x4946700
		public string get_LastPreflightDiagnostics() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4946708 Offset: 0x4946708 VA: 0x4946708
		private void set_LastPreflightDiagnostics(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4946710 Offset: 0x4946710 VA: 0x4946710
		private bool Reject(string reason) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x494671C Offset: 0x494671C VA: 0x494671C Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4946724 Offset: 0x4946724 VA: 0x4946724 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x494672C Offset: 0x494672C VA: 0x494672C Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x49469CC Offset: 0x49469CC VA: 0x49469CC Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x49469D4 Offset: 0x49469D4 VA: 0x49469D4 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x49477C4 Offset: 0x49477C4 VA: 0x49477C4
		private void LogRejection() { throw new System.NotImplementedException(); }


		// RVA: 0x4947928 Offset: 0x4947928 VA: 0x4947928
		private void CapturePreflightDiagnostics(GameManager manager, UIManager ui, UIScenarioManager scenarioManager, Scenario currentScenario, ScenarioBase source) { throw new System.NotImplementedException(); }


		// RVA: 0x49481A0 Offset: 0x49481A0 VA: 0x49481A0
		private static string DiagnosticIdentity(object value) { throw new System.NotImplementedException(); }


		// RVA: 0x4946C60 Offset: 0x4946C60 VA: 0x4946C60
		private bool TryPreflight(out UIManager ui, out GenesisPersonBridge bridge) { throw new System.NotImplementedException(); }


		// RVA: 0x4948404 Offset: 0x4948404 VA: 0x4948404
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x494840C Offset: 0x494840C VA: 0x494840C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
