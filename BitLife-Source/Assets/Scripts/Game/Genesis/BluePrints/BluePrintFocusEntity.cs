namespace Game.Genesis.BluePrints
{
	public class BluePrintFocusEntity : IBluePrint, IAdvancedLogicFocusSetup // TypeDefIndex: 8241
	{
		// Fields
		private BluePrintFocusEntity.SourceMode _sourceMode; // 0x10
		private string _entityType; // 0x18
		private string _gfcContainerId; // 0x20
		private string _gfcCollectionKey; // 0x28
		private BluePrintFocusEntity.Selector _selector; // 0x30
		private int _selectorIndex; // 0x34
		private string _selectorId; // 0x38
		private string _memoryPrefix; // 0x40
		private bool _hasPredicate; // 0x48
		private string _predicateProperty; // 0x50
		private string _predicateOp; // 0x58
		private string _predicateValue; // 0x60
		private List<GenesisCollectionPredicate.MemberPredicate> _allPredicates; // 0x68
		private BluePrintData _data; // 0x70
		private bool _parsed; // 0x78
		private bool _requiresSuccessfulLookup; // 0x79
		private string _expectedType; // 0x80
		private bool _hasExpectedType; // 0x88
		private List<string> _requiredObjectReferences; // 0x90
		private List<string> _requiredObjectCollections; // 0x98
		private static readonly Regex LiteralToken; // 0x0
		private static readonly Regex StoredIdTag; // 0x8
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0xA0

		// Properties
		public bool SupportsExactReadOnlyPresentationSetup { get; }
		public bool RequiresSuccessfulLookup { get; }
		public BluePrintType BluePrintType { get; set; }

		// Methods

		// RVA: 0x493AE04 Offset: 0x493AE04 VA: 0x493AE04
		public bool get_SupportsExactReadOnlyPresentationSetup() { throw new System.NotImplementedException(); }


		// RVA: 0x493AE30 Offset: 0x493AE30 VA: 0x493AE30
		public bool get_RequiresSuccessfulLookup() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x493AE38 Offset: 0x493AE38 VA: 0x493AE38 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x493AE40 Offset: 0x493AE40 VA: 0x493AE40 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x493AE48 Offset: 0x493AE48 VA: 0x493AE48 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x493C060 Offset: 0x493C060 VA: 0x493C060
		private static List<string> SplitRequiredSegments(string raw) { throw new System.NotImplementedException(); }


		// RVA: 0x493C354 Offset: 0x493C354 VA: 0x493C354
		private bool ParseGfcSource(string source) { throw new System.NotImplementedException(); }


		// RVA: 0x493C594 Offset: 0x493C594 VA: 0x493C594 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x493D1B8 Offset: 0x493D1B8 VA: 0x493D1B8 Slot: 9
		public bool TryApplyAdvancedLogicFocus() { throw new System.NotImplementedException(); }


		// RVA: 0x493C5FC Offset: 0x493C5FC VA: 0x493C5FC
		private bool ApplyFocus(bool performOrdinaryFocusWork, bool tolerateLookupFailure, string callerName) { throw new System.NotImplementedException(); }


		// RVA: 0x493F460 Offset: 0x493F460 VA: 0x493F460 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x493EFB4 Offset: 0x493EFB4 VA: 0x493EFB4
		private static void BakeEntityDrawTags(GenesisDataEntity entity, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x493C4C4 Offset: 0x493C4C4 VA: 0x493C4C4
		private static bool IsReadOnlyIdOperand(string operand) { throw new System.NotImplementedException(); }


		// RVA: 0x493D270 Offset: 0x493D270 VA: 0x493D270
		private static bool TryResolveReadOnlyId(Life life, string operand, out string id) { throw new System.NotImplementedException(); }


		// RVA: 0x493D468 Offset: 0x493D468 VA: 0x493D468
		private List<IGenesisEntity> GetExactExistingObjectCandidates(Life life, GenesisEntityContainer store, string id) { throw new System.NotImplementedException(); }


		// RVA: 0x493E2CC Offset: 0x493E2CC VA: 0x493E2CC
		private List<IGenesisEntity> GetEntityTypeCandidates(GenesisEntityContainer container) { throw new System.NotImplementedException(); }


		// RVA: 0x493DB24 Offset: 0x493DB24 VA: 0x493DB24
		private static List<IGenesisEntity> GetCurrentCandidate(GenesisEntityContainer container) { throw new System.NotImplementedException(); }


		// RVA: 0x493DDB4 Offset: 0x493DDB4 VA: 0x493DDB4
		private List<IGenesisEntity> GetGfcCollectionCandidates(GenesisEntityContainer entityContainer) { throw new System.NotImplementedException(); }


		// RVA: 0x493E6EC Offset: 0x493E6EC VA: 0x493E6EC
		private List<IGenesisEntity> NarrowByPredicate(List<IGenesisEntity> candidates) { throw new System.NotImplementedException(); }


		// RVA: 0x493EB48 Offset: 0x493EB48 VA: 0x493EB48
		private IGenesisEntity SelectEntity(List<IGenesisEntity> candidates, string selectorId) { throw new System.NotImplementedException(); }


		// RVA: 0x493F470 Offset: 0x493F470 VA: 0x493F470
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x493F4D0 Offset: 0x493F4D0 VA: 0x493F4D0
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
