namespace Genesis.Controllers
{
	public static class GenesisMasterTags // TypeDefIndex: 6803
	{
		// Fields
		private static readonly Dictionary<string, GenesisMasterTags.TagDefinition> _definitions; // 0x0
		private static readonly Dictionary<string, List<GenesisMasterTags.TagValue>> _values; // 0x8
		private static readonly Dictionary<string, string> _gameTags; // 0x10
		private const string CachePrefix = "__mastertag_cache__";
		private static readonly Regex PickTagRegex; // 0x18
		[ThreadStatic]
		private static List<string> _activeLocalPickCapture; // 0x80000000
		[ThreadStatic]
		private static bool _suppressFlowPickCapture; // 0x80000008
		private static readonly Dictionary<string, string> _pickReferenceStore; // 0x20
		private static string _pickCaptureScenarioId; // 0x28
		private static int _pickCaptureOrdinal; // 0x30
		private const string PickReferenceProbe = "<pickref:";
		private static readonly Regex PickReferenceTagRegex; // 0x38
		private static readonly Regex GrammarTagRegex; // 0x40
		private static readonly Regex ReferenceTagRegex; // 0x48
		private static readonly Regex BareTagRegex; // 0x50
		private static readonly Regex CacheReferenceRegex; // 0x58
		private static readonly Regex CacheShortFormRegex; // 0x60
		private static readonly Regex CacheNumberRegex; // 0x68
		private static readonly Regex HeroTagRegex; // 0x70
		private static readonly Regex LoverTagRegex; // 0x78
		private static readonly Regex ComponentsTagRegex; // 0x80
		private static readonly Regex NumberTagRegex; // 0x88
		private static readonly Regex NumberTagValueRegex; // 0x90
		private static readonly Regex FunctionTagRegex; // 0x98
		private const int MaxFunctionDepth = 10;
		private const int MaxMetaTagDepth = 5;
		private static readonly Regex SpecialTagRegex; // 0xA0
		private static readonly Regex HereRandomPickContentRegex; // 0xA8
		private static readonly Regex HereRandomPickTagRegex; // 0xB0
		private static readonly Regex InputValueTagRegex; // 0xB8
		private static readonly Regex GfcTagRegex; // 0xC0
		private static string _focusedEntityId; // 0xC8
		private static string _focusedContainerId; // 0xD0
		private static string _focusedCollectionName; // 0xD8
		private static readonly Regex CurrentEntityTagRegex; // 0xE0
		private static readonly Regex NpcTagRegex; // 0xE8
		private static readonly Regex ObjectDerefTagRegex; // 0xF0
		private const string FocusedObjectMemoryKey = "entity";
		private const string ObjectDrawCachePrefix = "__object_draw__";
		private static readonly Regex ContainerReadGrammarRegex; // 0xF8
		private const string CandidateRoot = "candidate";
		private const string FeatureRoot = "feature";
		private const string FocusDataRoot = "focus_data";
		private static readonly Regex ObjectDataFocusSelectorRegex; // 0x100
		private const string CandidateTerminalId = "id";
		private static readonly Dictionary<ScenarioController, string> _owningContainerByController; // 0x108
		private static readonly Regex RelationalAliasRegex; // 0x110
		private static readonly Regex TargetLoverRegex; // 0x118
		private const string TargetLoverRoot = "npclover";
		private static readonly object CacheClearedSentinel; // 0x120

		// Properties
		public static bool HasLoadedReferenceValues { get; }
		public static string FeatureRootName { get; }

		// Methods

		// RVA: 0x46661A4 Offset: 0x46661A4 VA: 0x46661A4
		public static bool get_HasLoadedReferenceValues() { throw new System.NotImplementedException(); }


		// RVA: 0x4664398 Offset: 0x4664398 VA: 0x4664398
		public static void LoadReference1(string csvContent) { throw new System.NotImplementedException(); }


		// RVA: 0x46647EC Offset: 0x46647EC VA: 0x46647EC
		public static void LoadReference2(string csvContent) { throw new System.NotImplementedException(); }


		// RVA: 0x46663DC Offset: 0x46663DC VA: 0x46663DC
		public static void LoadGameTags(string csvContent, bool clearData) { throw new System.NotImplementedException(); }


		// RVA: 0x4666448 Offset: 0x4666448 VA: 0x4666448
		private static void LoadGameTags(string csvContent, bool clearData, bool preserveExisting) { throw new System.NotImplementedException(); }


		// RVA: 0x4666698 Offset: 0x4666698 VA: 0x4666698
		private static void LoadMissingBuiltInGameTags() { throw new System.NotImplementedException(); }


		// RVA: 0x4666838 Offset: 0x4666838 VA: 0x4666838
		public static void Clear() { throw new System.NotImplementedException(); }


		// RVA: 0x46668FC Offset: 0x46668FC VA: 0x46668FC
		public static string ResolveAllTags(string text, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x46669C0 Offset: 0x46669C0 VA: 0x46669C0
		public static string ResolveAllTags(string text, ScenarioController controller, bool readOnlyContainers) { throw new System.NotImplementedException(); }


		// RVA: 0x4666A38 Offset: 0x4666A38 VA: 0x4666A38
		private static string ResolveAllTagsCore(string text, ScenarioController controller, bool readOnlyContainers) { throw new System.NotImplementedException(); }


		// RVA: 0x4667D90 Offset: 0x4667D90 VA: 0x4667D90
		private static string ResolvePickTags(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x4668BAC Offset: 0x4668BAC VA: 0x4668BAC
		internal static string ResolveAllTagsAndCaptureLocalPicks(string text, ScenarioController controller, out IReadOnlyList<string> selectedPicks) { throw new System.NotImplementedException(); }


		// RVA: 0x4668DA8 Offset: 0x4668DA8 VA: 0x4668DA8
		public static void BeginScenarioPickCapture(string scenarioId) { throw new System.NotImplementedException(); }


		// RVA: 0x4668E14 Offset: 0x4668E14 VA: 0x4668E14
		public static void ClearPickReferences() { throw new System.NotImplementedException(); }


		// RVA: 0x4668EBC Offset: 0x4668EBC VA: 0x4668EBC
		public static bool TryGetPickReference(string scenarioId, int pickNumber, out string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4669050 Offset: 0x4669050 VA: 0x4669050
		private static void RecordPickReference(string chosenValue) { throw new System.NotImplementedException(); }


		// RVA: 0x4667F0C Offset: 0x4667F0C VA: 0x4667F0C
		private static string ResolvePickReferenceTags(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x4668F90 Offset: 0x4668F90 VA: 0x4668F90
		private static string MakePickKey(string scenarioId, int pickNumber) { throw new System.NotImplementedException(); }


		// RVA: 0x4668098 Offset: 0x4668098 VA: 0x4668098
		private static string ResolveGrammarTags(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x4666DF0 Offset: 0x4666DF0 VA: 0x4666DF0
		private static string ResolveReferenceTags(string text, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x466918C Offset: 0x466918C VA: 0x466918C
		private static void ClearCachedTagAndDependencies(string tagId, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x46672C4 Offset: 0x46672C4 VA: 0x46672C4
		private static string ResolveBareReferenceTags(string text, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4666C54 Offset: 0x4666C54 VA: 0x4666C54
		private static string ResolveCacheTags(string text, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x466741C Offset: 0x466741C VA: 0x466741C
		private static string ResolveCacheNumberTags(string text, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4667554 Offset: 0x4667554 VA: 0x4667554
		private static string ResolveHeroTags(string text, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x466768C Offset: 0x466768C VA: 0x466768C
		private static string ResolveLoverTags(string text, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4669404 Offset: 0x4669404 VA: 0x4669404
		private static string ResolveComponentsTags(string text, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4669544 Offset: 0x4669544 VA: 0x4669544
		private static string ResolveGameTagMatch(string family, string content, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4669CDC Offset: 0x4669CDC VA: 0x4669CDC
		private static string ResolveGameTag(string family, string key) { throw new System.NotImplementedException(); }


		// RVA: 0x46677C4 Offset: 0x46677C4 VA: 0x46677C4
		private static string ResolveNumberTags(string text, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x46678FC Offset: 0x46678FC VA: 0x46678FC
		private static string ResolveNumberValueTags(string text, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x466A174 Offset: 0x466A174 VA: 0x466A174
		private static int ApplyRounding(int value, string roundingStr) { throw new System.NotImplementedException(); }


		// RVA: 0x466A31C Offset: 0x466A31C VA: 0x466A31C
		private static int RoundUpTo(int value, int multiple) { throw new System.NotImplementedException(); }


		// RVA: 0x4667A34 Offset: 0x4667A34 VA: 0x4667A34
		private static string ResolveFunctionTags(string text, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x466A344 Offset: 0x466A344 VA: 0x466A344
		private static string ResolveContainerReadGrammarFunctionArguments(string text, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x466A5C8 Offset: 0x466A5C8 VA: 0x466A5C8
		private static int FindBalancedTagEnd(string text, int startIndex) { throw new System.NotImplementedException(); }


		// RVA: 0x466A674 Offset: 0x466A674 VA: 0x466A674
		private static string ResolveSingleFunction(Match match, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x466DEA0 Offset: 0x466DEA0 VA: 0x466DEA0
		private static string ResolveCountAliveSlotsFunction(string[] parts, ScenarioController controller, string original) { throw new System.NotImplementedException(); }


		// RVA: 0x466AEF0 Offset: 0x466AEF0 VA: 0x466AEF0
		private static string ResolveScaleFunction(string[] parts, ScenarioController controller, string original) { throw new System.NotImplementedException(); }


		// RVA: 0x466B2E0 Offset: 0x466B2E0 VA: 0x466B2E0
		private static string ResolveClampFunction(string[] parts, ScenarioController controller, string original) { throw new System.NotImplementedException(); }


		// RVA: 0x466B678 Offset: 0x466B678 VA: 0x466B678
		private static string ResolveAttributeImpactFunction(string[] parts, ScenarioController controller, string original) { throw new System.NotImplementedException(); }


		// RVA: 0x466B8C4 Offset: 0x466B8C4 VA: 0x466B8C4
		private static string ResolveWeightedPickFunction(string[] parts, ScenarioController controller, string original) { throw new System.NotImplementedException(); }


		// RVA: 0x466BCDC Offset: 0x466BCDC VA: 0x466BCDC
		private static string ResolveChanceFunction(string[] parts, ScenarioController controller, string original) { throw new System.NotImplementedException(); }


		// RVA: 0x466BE3C Offset: 0x466BE3C VA: 0x466BE3C
		private static string ResolveAddFunction(string[] parts, ScenarioController controller, string original) { throw new System.NotImplementedException(); }


		// RVA: 0x466C2E4 Offset: 0x466C2E4 VA: 0x466C2E4
		private static string ResolveSubFunction(string[] parts, ScenarioController controller, string original) { throw new System.NotImplementedException(); }


		// RVA: 0x466C59C Offset: 0x466C59C VA: 0x466C59C
		private static string ResolveMulFunction(string[] parts, ScenarioController controller, string original) { throw new System.NotImplementedException(); }


		// RVA: 0x466CA54 Offset: 0x466CA54 VA: 0x466CA54
		private static string ResolveDivFunction(string[] parts, ScenarioController controller, string original) { throw new System.NotImplementedException(); }


		// RVA: 0x466CF28 Offset: 0x466CF28 VA: 0x466CF28
		private static string ResolveAbsFunction(string[] parts, ScenarioController controller, string original) { throw new System.NotImplementedException(); }


		// RVA: 0x466D174 Offset: 0x466D174 VA: 0x466D174
		private static string ResolveAvgFunction(string[] parts, ScenarioController controller, string original) { throw new System.NotImplementedException(); }


		// RVA: 0x466D3DC Offset: 0x466D3DC VA: 0x466D3DC
		private static string ResolveCollectionAvgFunction(string[] parts, ScenarioController controller, string original) { throw new System.NotImplementedException(); }


		// RVA: 0x466D9E0 Offset: 0x466D9E0 VA: 0x466D9E0
		private static string ResolveMaxFunction(string[] parts, ScenarioController controller, string original) { throw new System.NotImplementedException(); }


		// RVA: 0x466DC40 Offset: 0x466DC40 VA: 0x466DC40
		private static string ResolveMinFunction(string[] parts, ScenarioController controller, string original) { throw new System.NotImplementedException(); }


		// RVA: 0x466E2CC Offset: 0x466E2CC VA: 0x466E2CC
		private static bool TryResolveNumericArg(string arg, ScenarioController controller, out double value) { throw new System.NotImplementedException(); }


		// RVA: 0x466E354 Offset: 0x466E354 VA: 0x466E354
		private static bool TryResolveNumericArg(string arg, ScenarioController controller, out double value, out string resolvedArgument) { throw new System.NotImplementedException(); }


		// RVA: 0x466E688 Offset: 0x466E688 VA: 0x466E688
		public static GenesisMasterTags.TagSelection ResolveTag(string tagId, ScenarioController controller, string categorizationAFilter) { throw new System.NotImplementedException(); }


		// RVA: 0x466ED8C Offset: 0x466ED8C VA: 0x466ED8C
		public static string DrawFreshReferenceValue(string tagId, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x466E704 Offset: 0x466E704 VA: 0x466E704
		private static GenesisMasterTags.TagSelection ResolveTagInternal(string tagId, ScenarioController controller, string categorizationAFilter, int depth) { throw new System.NotImplementedException(); }


		// RVA: 0x466F2E4 Offset: 0x466F2E4 VA: 0x466F2E4
		internal static string BindDataSheetHereRandomPicks(string text, IReadOnlyList<string> selectedPicks) { throw new System.NotImplementedException(); }


		// RVA: 0x466F438 Offset: 0x466F438 VA: 0x466F438
		internal static string ResolveDataSheetCompanionTags(string text, IReadOnlyList<string> selectedPicks, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x46681D4 Offset: 0x46681D4 VA: 0x46681D4
		private static string ResolveSpecialTags(string text, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x466F600 Offset: 0x466F600 VA: 0x466F600
		private static string ResolveInputValueTag(Match inputValueMatch, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x466F960 Offset: 0x466F960 VA: 0x466F960
		private static string ResolveSpecialTag(string tagId, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x466EFB4 Offset: 0x466EFB4 VA: 0x466EFB4
		private static string ResolveRandomFullName(ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4668638 Offset: 0x4668638 VA: 0x4668638
		private static string ResolveGfcTags(string text, bool readOnlyContainers = False) { throw new System.NotImplementedException(); }

		// RVA: 0x466FF38 Offset: 0x466FF38 VA: 0x466FF38
		public static void SetFocusedEntity(string entityId, string containerId, string collectionName) { throw new System.NotImplementedException(); }


		// RVA: 0x466FFB4 Offset: 0x466FFB4 VA: 0x466FFB4
		public static void ClearFocusedEntity() { throw new System.NotImplementedException(); }


		// RVA: 0x46700D8 Offset: 0x46700D8 VA: 0x46700D8
		public static string GetFocusedEntityId() { throw new System.NotImplementedException(); }


		// RVA: 0x4670154 Offset: 0x4670154 VA: 0x4670154
		public static string GetFocusedContainerId() { throw new System.NotImplementedException(); }


		// RVA: 0x46701D0 Offset: 0x46701D0 VA: 0x46701D0
		public static string GetFocusedCollectionName() { throw new System.NotImplementedException(); }


		// RVA: 0x4667C24 Offset: 0x4667C24 VA: 0x4667C24
		private static string ResolveNpcTags(string text, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4670254 Offset: 0x4670254 VA: 0x4670254
		private static string ResolveNpcMaritalStatus(SimPerson person) { throw new System.NotImplementedException(); }


		// RVA: 0x46704DC Offset: 0x46704DC VA: 0x46704DC
		private static string ResolveNpcBirthplace(SimPerson person) { throw new System.NotImplementedException(); }


		// RVA: 0x4668770 Offset: 0x4668770 VA: 0x4668770
		private static string ResolveCurrentEntityTags(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x4670618 Offset: 0x4670618 VA: 0x4670618
		private static string ResolveEntityProperty(SimEntity entity, string propertyKey) { throw new System.NotImplementedException(); }


		// RVA: 0x4670E98 Offset: 0x4670E98 VA: 0x4670E98
		private static string EntityNumber(float value) { throw new System.NotImplementedException(); }


		// RVA: 0x46688E8 Offset: 0x46688E8 VA: 0x46688E8
		private static string ResolveObjectDerefTags(string text, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4670F14 Offset: 0x4670F14 VA: 0x4670F14
		private static string ResolveObjectDrawVerb(string drawType, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x467131C Offset: 0x467131C VA: 0x467131C
		private static IGenesisEntity ResolveObjectRef(string objectRef, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x466E470 Offset: 0x466E470 VA: 0x466E470
		internal static string ReadEntityProperty(IGenesisEntity entity, string propertyKey) { throw new System.NotImplementedException(); }


		// RVA: 0x467158C Offset: 0x467158C VA: 0x467158C
		public static void SetOwningContainer(ScenarioController controller, string containerId) { throw new System.NotImplementedException(); }


		// RVA: 0x4671644 Offset: 0x4671644 VA: 0x4671644
		public static void ClearOwningContainer(ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x46716D8 Offset: 0x46716D8 VA: 0x46716D8
		public static void ClearAllOwningContainers() { throw new System.NotImplementedException(); }


		// RVA: 0x4663C44 Offset: 0x4663C44 VA: 0x4663C44
		public static string GetOwningContainerId(ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4668A34 Offset: 0x4668A34 VA: 0x4668A34
		private static string ResolveContainerReadGrammarTags(string text, ScenarioController controller, bool readOnlyContainers = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4671774 Offset: 0x4671774 VA: 0x4671774
		private static string ResolveRelationalAliasTags(string text, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x46719FC Offset: 0x46719FC VA: 0x46719FC
		private static string BuildAliasToken(Match match) { throw new System.NotImplementedException(); }


		// RVA: 0x46718A8 Offset: 0x46718A8 VA: 0x46718A8
		private static string ResolveTargetLoverTags(string text, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4671AFC Offset: 0x4671AFC VA: 0x4671AFC
		private static string ReadLoverLeaf(SimPerson lover, string leaf) { throw new System.NotImplementedException(); }


		// RVA: 0x4671D98 Offset: 0x4671D98 VA: 0x4671D98
		private static string ReResolveEarlyPassTags(string resolved, string raw, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4671E4C Offset: 0x4671E4C VA: 0x4671E4C
		private static string RunEarlyPassReResolution(string value, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4671F3C Offset: 0x4671F3C VA: 0x4671F3C
		private static bool ContainsLatePassTag(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x46721F8 Offset: 0x46721F8 VA: 0x46721F8
		private static bool ContainsContainerReadGrammarTag(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x46720C0 Offset: 0x46720C0 VA: 0x46720C0
		private static string ResolveReferenceTagsRespectingCache(string text, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x46726E0 Offset: 0x46726E0 VA: 0x46726E0
		private static string ResolveFeatureRead(string path, ScenarioController controller, string raw, bool readOnlyContainers = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4672930 Offset: 0x4672930 VA: 0x4672930
		private static string ResolveFeatureSlotRead(string path, ScenarioController controller, string raw) { throw new System.NotImplementedException(); }


		// RVA: 0x4672EF8 Offset: 0x4672EF8 VA: 0x4672EF8
		private static string ResolveDeclaredSlotRead(string storedId, string rest, bool hasPronoun, string maleForm, string femaleForm, string raw) { throw new System.NotImplementedException(); }


		// RVA: 0x46734E4 Offset: 0x46734E4 VA: 0x46734E4
		private static string ResolveCandidateRead(string path, ScenarioController controller, string raw) { throw new System.NotImplementedException(); }


		// RVA: 0x4673838 Offset: 0x4673838 VA: 0x4673838
		private static IGenesisEntity ResolveDefinitionRootEntity(GenesisFeatureContainerDefinition def, ScenarioController controller, bool allowSoleRootFallback = True) { throw new System.NotImplementedException(); }

		// RVA: 0x4673B80 Offset: 0x4673B80 VA: 0x4673B80
		private static string ResolveAliasRead(GenesisFeatureContainerDefinition def, string path, ScenarioController controller, string raw) { throw new System.NotImplementedException(); }


		// RVA: 0x4673D70 Offset: 0x4673D70 VA: 0x4673D70
		public static bool TrySetObjectDataFocus(string selector, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4673DDC Offset: 0x4673DDC VA: 0x4673DDC
		public static bool TrySetObjectDataFocus(string selector, ScenarioController controller, GenesisDataEntity explicitRootEntity) { throw new System.NotImplementedException(); }


		// RVA: 0x4674BB0 Offset: 0x4674BB0 VA: 0x4674BB0
		public static string ResolveObjectDataFocusValue(string relativePath, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x46752BC Offset: 0x46752BC VA: 0x46752BC
		private static string ResolveObjectDataFocusRead(string path, ScenarioController controller, string raw) { throw new System.NotImplementedException(); }


		// RVA: 0x467503C Offset: 0x467503C VA: 0x467503C
		private static string ResolveObjectDataFocusRelativeValue(GenesisDataEntity rootEntity, GenesisObjectDataFocus focus, string relativePath) { throw new System.NotImplementedException(); }


		// RVA: 0x4674C8C Offset: 0x4674C8C VA: 0x4674C8C
		private static GenesisDataEntity ResolveObjectDataFocusRoot(ScenarioController controller, out GenesisObjectDataFocus focus) { throw new System.NotImplementedException(); }


		// RVA: 0x4674540 Offset: 0x4674540 VA: 0x4674540
		private static GenesisDataEntity ResolveObjectDataFocusEntityById(string entityId) { throw new System.NotImplementedException(); }


		// RVA: 0x4674700 Offset: 0x4674700 VA: 0x4674700
		private static bool IsObjectDataFocusNamespace(GenesisDataEntity rootEntity, string pathPrefix) { throw new System.NotImplementedException(); }


		// RVA: 0x467551C Offset: 0x467551C VA: 0x467551C
		private static string CombineFocusPath(string prefix, string relativePath) { throw new System.NotImplementedException(); }


		// RVA: 0x4675BE4 Offset: 0x4675BE4 VA: 0x4675BE4
		public static string ResolveAliasFilterValue(string alias, string path, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4675DC4 Offset: 0x4675DC4 VA: 0x4675DC4
		public static string ResolveCandidateFilterValue(string path, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4676070 Offset: 0x4676070 VA: 0x4676070
		public static string ResolveFeatureFilterValue(string prop, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4673324 Offset: 0x4673324 VA: 0x4673324
		private static string ResolveEntityPathValue(IGenesisEntity entity, string path) { throw new System.NotImplementedException(); }


		// RVA: 0x4673104 Offset: 0x4673104 VA: 0x4673104
		private static IGenesisEntity ResolvePathToEntity(IGenesisEntity entity, string path) { throw new System.NotImplementedException(); }


		// RVA: 0x467622C Offset: 0x467622C VA: 0x467622C
		private static IGenesisEntity TryHopSlot(IGenesisEntity entity, string slotPath) { throw new System.NotImplementedException(); }


		// RVA: 0x46763C8 Offset: 0x46763C8 VA: 0x46763C8
		private static IGenesisEntity TryResolveIdToEntity(IGenesisEntity entity, string idPropertyKey) { throw new System.NotImplementedException(); }


		// RVA: 0x4675658 Offset: 0x4675658 VA: 0x4675658
		private static bool TryReadEntityPropertyExact(IGenesisEntity entity, string key, out string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4676798 Offset: 0x4676798 VA: 0x4676798
		private static bool IsComputedRelationshipKey(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x46764DC Offset: 0x46764DC VA: 0x46764DC
		private static bool IsIdentityPropertyKey(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x4672DA0 Offset: 0x4672DA0 VA: 0x4672DA0
		private static bool TrySplitTerminalPronoun(string path, out string corePath, out string maleForm, out string femaleForm) { throw new System.NotImplementedException(); }


		// RVA: 0x4673288 Offset: 0x4673288 VA: 0x4673288
		private static string ResolvePronoun(IGenesisEntity entity, string maleForm, string femaleForm, string raw) { throw new System.NotImplementedException(); }


		// RVA: 0x4676838 Offset: 0x4676838 VA: 0x4676838
		private static bool TryGetEntityIsMale(IGenesisEntity entity, out bool isMale) { throw new System.NotImplementedException(); }


		// RVA: 0x4676A14 Offset: 0x4676A14 VA: 0x4676A14
		private static bool TryGetNpcGender(object npcObj, out GENDER gender) { throw new System.NotImplementedException(); }


		// RVA: 0x4675898 Offset: 0x4675898 VA: 0x4675898
		private static bool TryInterpretGenderString(string gender, out bool isMale) { throw new System.NotImplementedException(); }


		// RVA: 0x4676C0C Offset: 0x4676C0C VA: 0x4676C0C
		public static string get_FeatureRootName() { throw new System.NotImplementedException(); }


		// RVA: 0x466E12C Offset: 0x466E12C VA: 0x466E12C
		public static IGenesisEntity ResolveSlotHolderEntity(string rootAlias, ScenarioController controller, bool allowSoleRootFallback = True) { throw new System.NotImplementedException(); }

		// RVA: 0x4676C50 Offset: 0x4676C50 VA: 0x4676C50
		public static IGenesisEntity ResolveOwnedSlotHolderEntity(string rootAlias, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x466E224 Offset: 0x466E224 VA: 0x466E224
		public static IGenesisEntity ResolveSlotAssignedEntity(IGenesisEntity holder, string slotPath) { throw new System.NotImplementedException(); }


		// RVA: 0x4676E8C Offset: 0x4676E8C VA: 0x4676E8C
		public static List<GenesisMasterTags.TagValue> ExecuteDrawRules(string tagId, List<DrawRule> drawRules) { throw new System.NotImplementedException(); }


		// RVA: 0x46777A0 Offset: 0x46777A0 VA: 0x46777A0
		private static bool MatchesCategorization(GenesisMasterTags.TagValue value, DrawCondition condition) { throw new System.NotImplementedException(); }


		// RVA: 0x466F23C Offset: 0x466F23C VA: 0x466F23C
		public static void CacheSelection(string tagId, GenesisMasterTags.TagSelection selection, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4677858 Offset: 0x4677858 VA: 0x4677858
		internal static bool TryGetCachedReferenceValue(string tagId, string property, ScenarioController controller, out string value) { throw new System.NotImplementedException(); }


		// RVA: 0x466EEB4 Offset: 0x466EEB4 VA: 0x466EEB4
		private static GenesisMasterTags.TagSelection GetCachedSelection(string tagId, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x46692F8 Offset: 0x46692F8 VA: 0x46692F8
		public static void ClearCachedTag(string tagId, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4666244 Offset: 0x4666244 VA: 0x4666244
		public static string CleanTagId(string raw) { throw new System.NotImplementedException(); }


		// RVA: 0x4666364 Offset: 0x4666364 VA: 0x4666364
		private static int ParseWeight(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4677B7C Offset: 0x4677B7C VA: 0x4677B7C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
