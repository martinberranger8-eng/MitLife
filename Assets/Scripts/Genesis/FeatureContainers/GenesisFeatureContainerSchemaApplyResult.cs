namespace Genesis.FeatureContainers
{
	public sealed class GenesisFeatureContainerSchemaApplyResult // TypeDefIndex: 6580
	{
		// Fields
		[CompilerGenerated]
		private readonly GenesisFeatureContainerSchemaApplyStatus <Status>k__BackingField; // 0x10
		[CompilerGenerated]
		private readonly int <NormalizedValueCount>k__BackingField; // 0x14
		[CompilerGenerated]
		private readonly string <Diagnostic>k__BackingField; // 0x18

		// Properties
		public GenesisFeatureContainerSchemaApplyStatus Status { get; }
		public int NormalizedValueCount { get; }
		public string Diagnostic { get; }
		public bool Succeeded { get; }
		public bool Retryable { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x45ECD50 Offset: 0x45ECD50 VA: 0x45ECD50
		public GenesisFeatureContainerSchemaApplyStatus get_Status() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x45ECD58 Offset: 0x45ECD58 VA: 0x45ECD58
		public int get_NormalizedValueCount() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x45ECD60 Offset: 0x45ECD60 VA: 0x45ECD60
		public string get_Diagnostic() { throw new System.NotImplementedException(); }

		// RVA: 0x45ECD68 Offset: 0x45ECD68 VA: 0x45ECD68
		public bool get_Succeeded() { throw new System.NotImplementedException(); }

		// RVA: 0x45ECD78 Offset: 0x45ECD78 VA: 0x45ECD78
		public bool get_Retryable() { throw new System.NotImplementedException(); }

		// RVA: 0x45ECD88 Offset: 0x45ECD88 VA: 0x45ECD88
		private void .ctor(GenesisFeatureContainerSchemaApplyStatus status, int normalizedValueCount, string diagnostic) { throw new System.NotImplementedException(); }

		// RVA: 0x45ECDF4 Offset: 0x45ECDF4 VA: 0x45ECDF4
		public static GenesisFeatureContainerSchemaApplyResult Success(int normalizedValueCount) { throw new System.NotImplementedException(); }

		// RVA: 0x45ECE9C Offset: 0x45ECE9C VA: 0x45ECE9C
		public static GenesisFeatureContainerSchemaApplyResult Unavailable(string diagnostic, int normalizedValueCount = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x45ECF40 Offset: 0x45ECF40 VA: 0x45ECF40
		public static GenesisFeatureContainerSchemaApplyResult Invalid(string diagnostic, int normalizedValueCount = 0) { throw new System.NotImplementedException(); }
	}

}
