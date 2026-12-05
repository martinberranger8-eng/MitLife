namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintTelemetry : IBluePrint, ISuppressFollowUp // TypeDefIndex: 8303
	{
		// Fields
		private const int MaxKeyLength = 40;
		private const int MaxValueLength = 100;
		private BluePrintData _data; // 0x10
		private string _eventName; // 0x18
		private string _signalName; // 0x20
		private readonly List<KeyValuePair<string, string>> _rawParams; // 0x28
		private bool _valid; // 0x30
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x34

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4959388 Offset: 0x4959388 VA: 0x4959388 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4959390 Offset: 0x4959390 VA: 0x4959390 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }

		// RVA: 0x4959398 Offset: 0x4959398 VA: 0x4959398 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }

		// RVA: 0x495A330 Offset: 0x495A330 VA: 0x495A330 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }

		// RVA: 0x495A60C Offset: 0x495A60C VA: 0x495A60C
		public Dictionary<string, string> BuildResolvedPayload() { throw new System.NotImplementedException(); }

		// RVA: 0x495AB54 Offset: 0x495AB54 VA: 0x495AB54 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }

		// RVA: 0x4959D10 Offset: 0x4959D10 VA: 0x4959D10
		private void Warn(string reason) { throw new System.NotImplementedException(); }

		// RVA: 0x4959DD8 Offset: 0x4959DD8 VA: 0x4959DD8
		private static bool IsTagged(string value) { throw new System.NotImplementedException(); }

		// RVA: 0x4959E54 Offset: 0x4959E54 VA: 0x4959E54
		internal static bool MatchesDeclaredType(string value, string type) { throw new System.NotImplementedException(); }

		// RVA: 0x495AB5C Offset: 0x495AB5C VA: 0x495AB5C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
