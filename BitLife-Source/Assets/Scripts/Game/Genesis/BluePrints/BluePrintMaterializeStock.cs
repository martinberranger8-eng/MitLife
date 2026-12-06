namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintMaterializeStock : IBluePrint, ISuppressFollowUp, IAbortBlueprintChainOnFailure // TypeDefIndex: 8334
	{
		// Fields
		private const int MaximumMappingBytes = 262144;
		private const int MaximumMappingRows = 1024;
		private const int MaximumAllowedUnits = 10000;
		private const string ReceiptPrefix = "stock-v1:";
		private const string SourceMetadata = "materialized_from_property";
		private const string FingerprintMetadata = "materialized_stock_fingerprint";
		private string _containerId; // 0x10
		private string _collection; // 0x18
		private string _entityType; // 0x20
		private string _mappingResource; // 0x28
		private string _receiptKey; // 0x30
		private int _maximumUnits; // 0x38
		private bool _parsed; // 0x3C
		private string _mappingTextOverride; // 0x40
		private Func<string, Dictionary<string, string>, GenesisDataEntity> _factoryOverride; // 0x48
		private static Func<string, string> _mappingLoader; // 0x0
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x50

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4968024 Offset: 0x4968024 VA: 0x4968024 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x496802C Offset: 0x496802C VA: 0x496802C Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x4968034 Offset: 0x4968034 VA: 0x4968034 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x496833C Offset: 0x496833C VA: 0x496833C
		internal bool ValidateInputs() { throw new System.NotImplementedException(); }


		// RVA: 0x4968444 Offset: 0x4968444 VA: 0x4968444 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x49691B0 Offset: 0x49691B0 VA: 0x49691B0 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4968370 Offset: 0x4968370 VA: 0x4968370
		private bool TryPrepare(out GenesisFeatureContainer container, out List<BluePrintMaterializeStock.StockRow> rows, out string fingerprint, out bool replay) { throw new System.NotImplementedException(); }


		// RVA: 0x49691B8 Offset: 0x49691B8 VA: 0x49691B8
		private bool TryPrepareCore(out GenesisFeatureContainer container, out List<BluePrintMaterializeStock.StockRow> rows, out string fingerprint, out bool replay) { throw new System.NotImplementedException(); }


		// RVA: 0x4969998 Offset: 0x4969998 VA: 0x4969998
		private static bool TryReadMembers(string json, out int memberCount) { throw new System.NotImplementedException(); }


		// RVA: 0x4969738 Offset: 0x4969738 VA: 0x4969738
		private bool HasDeclaredCollection(string declarations) { throw new System.NotImplementedException(); }


		// RVA: 0x4969DAC Offset: 0x4969DAC VA: 0x4969DAC
		private static bool TryParseMapping(string text, out List<BluePrintMaterializeStock.StockRow> rows) { throw new System.NotImplementedException(); }


		// RVA: 0x496A8C8 Offset: 0x496A8C8 VA: 0x496A8C8
		private string BuildFingerprint(string mapping, IEnumerable<BluePrintMaterializeStock.StockRow> rows) { throw new System.NotImplementedException(); }


		// RVA: 0x496B07C Offset: 0x496B07C VA: 0x496B07C
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x496B084 Offset: 0x496B084 VA: 0x496B084
		private static void .cctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x496B14C Offset: 0x496B14C VA: 0x496B14C
		private bool <HasDeclaredCollection>b__28_1(string[] pair) { throw new System.NotImplementedException(); }

	}

}
