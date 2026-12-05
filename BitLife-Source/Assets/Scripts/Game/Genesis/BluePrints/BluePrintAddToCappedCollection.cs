namespace Game.Genesis.BluePrints
{
	public class BluePrintAddToCappedCollection : IBluePrint, ISuppressFollowUp // TypeDefIndex: 8313
	{
		// Fields
		private const string EvictLowest = "lowest";
		private const string EvictHighest = "highest";
		private string _containerId; // 0x10
		private string _collectionName; // 0x18
		private string _entityId; // 0x20
		private int _cap; // 0x28
		private string _metric; // 0x30
		private string _evict; // 0x38
		private BluePrintData _data; // 0x40
		private bool _parsed; // 0x48
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x4C

		// Properties
		public BluePrintType BluePrintType { get; set; }
		public string ContainerId { get; }
		public string CollectionName { get; }
		public string EntityId { get; }
		public int Cap { get; }
		public string Metric { get; }
		public string Evict { get; }
		public bool Parsed { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x495BCB0 Offset: 0x495BCB0 VA: 0x495BCB0 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x495BCB8 Offset: 0x495BCB8 VA: 0x495BCB8 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x495BCC0 Offset: 0x495BCC0 VA: 0x495BCC0 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x495C2D0 Offset: 0x495C2D0 VA: 0x495C2D0 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x495CBE4 Offset: 0x495CBE4 VA: 0x495CBE4 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x495C89C Offset: 0x495C89C VA: 0x495C89C
		private void EnforceCap(GenesisFeatureContainer container, GenesisEntityContainer entityContainer) { throw new System.NotImplementedException(); }


		// RVA: 0x495CBEC Offset: 0x495CBEC VA: 0x495CBEC
		private string SelectEvictionTarget(List<string> ids, GenesisEntityContainer entityContainer) { throw new System.NotImplementedException(); }


		// RVA: 0x495CE90 Offset: 0x495CE90 VA: 0x495CE90
		private double ReadMetricOrderValue(GenesisEntityContainer entityContainer, string entityId) { throw new System.NotImplementedException(); }


		// RVA: 0x495C234 Offset: 0x495C234 VA: 0x495C234
		private static bool IsEvictKeyword(string token) { throw new System.NotImplementedException(); }


		// RVA: 0x495D078 Offset: 0x495D078 VA: 0x495D078
		private static string ExtractMetricPropertyName(string raw) { throw new System.NotImplementedException(); }


		// RVA: 0x495C7C4 Offset: 0x495C7C4 VA: 0x495C7C4
		private string ResolveEntityId(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x495D178 Offset: 0x495D178 VA: 0x495D178
		public string get_ContainerId() { throw new System.NotImplementedException(); }


		// RVA: 0x495D180 Offset: 0x495D180 VA: 0x495D180
		public string get_CollectionName() { throw new System.NotImplementedException(); }


		// RVA: 0x495D188 Offset: 0x495D188 VA: 0x495D188
		public string get_EntityId() { throw new System.NotImplementedException(); }


		// RVA: 0x495D190 Offset: 0x495D190 VA: 0x495D190
		public int get_Cap() { throw new System.NotImplementedException(); }


		// RVA: 0x495D198 Offset: 0x495D198 VA: 0x495D198
		public string get_Metric() { throw new System.NotImplementedException(); }


		// RVA: 0x495D1A0 Offset: 0x495D1A0 VA: 0x495D1A0
		public string get_Evict() { throw new System.NotImplementedException(); }


		// RVA: 0x495D1A8 Offset: 0x495D1A8 VA: 0x495D1A8
		public bool get_Parsed() { throw new System.NotImplementedException(); }


		// RVA: 0x495D1B0 Offset: 0x495D1B0 VA: 0x495D1B0
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
