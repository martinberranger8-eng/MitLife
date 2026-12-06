namespace Game.Genesis.BluePrints
{
	public class BluePrintBankBalance : IBluePrint, IAbortBlueprintChainOnFailure // TypeDefIndex: 8281
	{
		// Fields
		private int _intValue; // 0x10
		private string _stringValue; // 0x18
		private readonly bool _resolvedAdjustmentMode; // 0x20
		private BluePrintData _data; // 0x28
		private bool _adjustmentApplied; // 0x30
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x34

		// Properties
		public BluePrintType BluePrintType { get; set; }
		public bool ResolvedAdjustmentMode { get; }
		public string RawAdjustment { get; }

		// Methods

		// RVA: 0x4952234 Offset: 0x4952234 VA: 0x4952234
		public void .ctor(bool resolvedAdjustmentMode = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4952260 Offset: 0x4952260 VA: 0x4952260 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4952298 Offset: 0x4952298 VA: 0x4952298 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x49522A0 Offset: 0x49522A0 VA: 0x49522A0 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }

		// RVA: 0x49522A8 Offset: 0x49522A8 VA: 0x49522A8 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }

		// RVA: 0x495268C Offset: 0x495268C VA: 0x495268C Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }

		// RVA: 0x49523D4 Offset: 0x49523D4 VA: 0x49523D4
		private bool TryResolveAdjustment(out double adjustment) { throw new System.NotImplementedException(); }

		// RVA: 0x495278C Offset: 0x495278C VA: 0x495278C
		public bool get_ResolvedAdjustmentMode() { throw new System.NotImplementedException(); }

		// RVA: 0x4952794 Offset: 0x4952794 VA: 0x4952794
		public string get_RawAdjustment() { throw new System.NotImplementedException(); }
	}

}
