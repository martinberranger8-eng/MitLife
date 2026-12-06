namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintSpellcaster : IBluePrint, IAbortBlueprintChainOnFailure // TypeDefIndex: 8297
	{
		// Fields
		private BluePrintData _data; // 0x10
		private CastArguments.Result _args; // 0x18
		private string _sheetId; // 0x48
		private bool _ran; // 0x50
		private CastResult _result; // 0x58
		private bool _returnedFallbackCard; // 0x60
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x64
		[CompilerGenerated]
		private bool <DeferOutcomeEventUntilCommit>k__BackingField; // 0x68

		// Properties
		public BluePrintType BluePrintType { get; set; }
		public bool ReturnedFallbackCard { get; }
		internal bool DeferOutcomeEventUntilCommit { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x49574F0 Offset: 0x49574F0 VA: 0x49574F0 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49574F8 Offset: 0x49574F8 VA: 0x49574F8 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x4957500 Offset: 0x4957500 VA: 0x4957500
		public bool get_ReturnedFallbackCard() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4957508 Offset: 0x4957508 VA: 0x4957508
		internal bool get_DeferOutcomeEventUntilCommit() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4957510 Offset: 0x4957510 VA: 0x4957510
		internal void set_DeferOutcomeEventUntilCommit(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x4957518 Offset: 0x4957518 VA: 0x4957518
		internal BluePrintEmitEvent TakeOutcomeEvent() { throw new System.NotImplementedException(); }


		// RVA: 0x495752C Offset: 0x495752C VA: 0x495752C Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x49575A4 Offset: 0x49575A4 VA: 0x49575A4 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x4957874 Offset: 0x4957874 VA: 0x4957874 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4957668 Offset: 0x4957668 VA: 0x4957668
		private void EnsureRan() { throw new System.NotImplementedException(); }


		// RVA: 0x4957988 Offset: 0x4957988 VA: 0x4957988
		private string ResolvePayload(string raw) { throw new System.NotImplementedException(); }


		// RVA: 0x4957A60 Offset: 0x4957A60 VA: 0x4957A60
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
