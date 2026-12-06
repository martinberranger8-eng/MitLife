namespace Genesis.Controllers
{
	public class GenesisController // TypeDefIndex: 6772
	{
		// Fields
		private static GenesisSettings _genesisSettings; // 0x0
		private static GenesisContentAdaptor _adaptor; // 0x8
		public static Action OnTimerTick; // 0x10
		private static TimerComponent _timer; // 0x18
		private static TextureController _textureController; // 0x20
		private static List<ScenarioController> _scenarioControllers; // 0x28
		private static ScenarioController _lastScenarioController; // 0x30
		private static ScenarioController _dynamicListController; // 0x38
		private static readonly Dictionary<string, ScenarioController> _buildListControllersByResource; // 0x40
		private static List<GenesisController.AgeUpPlacementResource> _ageUpPlacementResourceCatalog; // 0x48
		private static readonly HashSet<string> _preparingNativeEventResources; // 0x50
		private static int _totalSessionSeconds; // 0x58
		private static bool _isSystemReady; // 0x5C
		private static readonly Dictionary<string, GenesisController.NativeEventResourceMetadata> _nativeEventMetadata; // 0x60
		private static TextAsset _nativeOwnerAsset; // 0x68
		private static int _nativeOwnerGeneration; // 0x70
		private static List<GenesisController.ScenarioResourceOwner> _nativeOwnerDeclarations; // 0x78
		[CompilerGenerated]
		private static int <NativeEventMetadataParseCount>k__BackingField; // 0x80

		// Properties
		public static GenesisContentAdaptor Adaptor { get; }
		internal static int NativeEventMetadataParseCount { get; set; }

		// Methods

		// RVA: 0x4658220 Offset: 0x4658220 VA: 0x4658220
		public static GenesisContentAdaptor get_Adaptor() { throw new System.NotImplementedException(); }

		[RuntimeInitializeOnLoadMethod(1)]
		// RVA: 0x465829C Offset: 0x465829C VA: 0x465829C
		private static void Init() { throw new System.NotImplementedException(); }

		// RVA: 0x4658710 Offset: 0x4658710 VA: 0x4658710
		public static void ResetScenarios() { throw new System.NotImplementedException(); }

		// RVA: 0x46589F4 Offset: 0x46589F4 VA: 0x46589F4
		private static void CountTimeThisSession() { throw new System.NotImplementedException(); }

		// RVA: 0x4658A58 Offset: 0x4658A58 VA: 0x4658A58
		public static void LoadTexture(string id) { throw new System.NotImplementedException(); }

		// RVA: 0x4658B28 Offset: 0x4658B28 VA: 0x4658B28
		public static bool IsTextureReady(string id) { throw new System.NotImplementedException(); }

		// RVA: 0x4658BF0 Offset: 0x4658BF0 VA: 0x4658BF0
		public static Texture2D GetTexture2D(string id) { throw new System.NotImplementedException(); }

		// RVA: 0x4657F90 Offset: 0x4657F90 VA: 0x4657F90
		public static void LoadResourceAndShow(string resourceName, bool show, bool usesLifeData, Action<string, Scenario> giveItemAction) { throw new System.NotImplementedException(); }

		// RVA: 0x4658D3C Offset: 0x4658D3C VA: 0x4658D3C
		public static void LoadAndShowScenario(string csvText, bool show, bool usesLifeData, Action<string, Scenario> giveItemAction) { throw new System.NotImplementedException(); }

		// RVA: 0x46592F8 Offset: 0x46592F8 VA: 0x46592F8
		public static Scenario LoadResourceAsQueuedScenario(string csvFileName, ScenarioController existingController) { throw new System.NotImplementedException(); }

		// RVA: 0x4659CE8 Offset: 0x4659CE8 VA: 0x4659CE8
		public static Scenario LoadGfcScenario(string resourceId) { throw new System.NotImplementedException(); }

		// RVA: 0x465A474 Offset: 0x465A474 VA: 0x465A474
		public static Scenario LoadGfcEventScenario(string resourceId, GenesisFeatureContainer owner, TriggerEvent trigger) { throw new System.NotImplementedException(); }

		// RVA: 0x4659D54 Offset: 0x4659D54 VA: 0x4659D54
		private static Scenario LoadGfcScenarioCore(string resourceId, string eventOwnerId, string eventCounter, int eventValue = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x465ABB0 Offset: 0x465ABB0 VA: 0x465ABB0
		public static List<Scenario> LoadGfcFilteredScenarios(string resourceId) { throw new System.NotImplementedException(); }

		// RVA: 0x465BA64 Offset: 0x465BA64 VA: 0x465BA64
		private static bool GfcFilterFailsToParse(List<GenesisFilterModel> parsedFilters) { throw new System.NotImplementedException(); }

		// RVA: 0x465BAC0 Offset: 0x465BAC0 VA: 0x465BAC0
		private static void InvokeSelectedActions(List<GenesisFilterModel> winnerFilters) { throw new System.NotImplementedException(); }

		// RVA: 0x465979C Offset: 0x465979C VA: 0x465979C
		private static string LoadCsvText(string resourceId) { throw new System.NotImplementedException(); }

		// RVA: 0x46599A4 Offset: 0x46599A4 VA: 0x46599A4
		private static string StripCsvExtension(string resourceId) { throw new System.NotImplementedException(); }

		// RVA: 0x465A770 Offset: 0x465A770 VA: 0x465A770
		private static void AssociateOwningContainer(ScenarioController controller, string resourceId) { throw new System.NotImplementedException(); }

		// RVA: 0x465BC10 Offset: 0x465BC10 VA: 0x465BC10
		private static string ResolveDeclaredScenarioOwner(string resourceName, string json) { throw new System.NotImplementedException(); }

		// RVA: 0x465BFC8 Offset: 0x465BFC8 VA: 0x465BFC8
		public static void AssociateScenarioFileOwningContainerIfUnset(ScenarioController controller, string scenarioFile) { throw new System.NotImplementedException(); }

		// RVA: 0x465C0B0 Offset: 0x465C0B0 VA: 0x465C0B0
		public static bool TryDeriveListOwningContainerId(GenesisListDefinition listDefinition, out string containerId) { throw new System.NotImplementedException(); }

		// RVA: 0x465C34C Offset: 0x465C34C VA: 0x465C34C
		public static void AssociateListOwningContainer(ScenarioController controller, GenesisListDefinition listDefinition) { throw new System.NotImplementedException(); }

		// RVA: 0x465C428 Offset: 0x465C428 VA: 0x465C428
		public static Scenario LoadScenario(string id) { throw new System.NotImplementedException(); }

		// RVA: 0x465C6F0 Offset: 0x465C6F0 VA: 0x465C6F0
		public static Scenario LoadScenario(string id, string resourceName, ScenarioController preferredController) { throw new System.NotImplementedException(); }

		// RVA: 0x465C4F8 Offset: 0x465C4F8 VA: 0x465C4F8
		private static ScenarioController FindScenarioController(string id) { throw new System.NotImplementedException(); }

		// RVA: 0x465CC00 Offset: 0x465CC00 VA: 0x465CC00
		public static bool TryGetScenarioRow(string id, string resourceName, ScenarioController preferredController, out string[] row, out bool isDesignerFormat) { throw new System.NotImplementedException(); }

		// RVA: 0x465CD3C Offset: 0x465CD3C VA: 0x465CD3C
		private static ScenarioController ResolveScenarioDataOwner(string id, string resourceName, ScenarioController preferredController) { throw new System.NotImplementedException(); }

		// RVA: 0x465CB68 Offset: 0x465CB68 VA: 0x465CB68
		private static void TransferObjectDataFocus(ScenarioController source, ScenarioController target) { throw new System.NotImplementedException(); }

		// RVA: 0x465CFA0 Offset: 0x465CFA0 VA: 0x465CFA0
		public static int GetTotalSecondsInSession() { throw new System.NotImplementedException(); }

		// RVA: 0x465D01C Offset: 0x465D01C VA: 0x465D01C
		public static Scenario LoadScenarioForFilter(GENESIS_FILTER filter) { throw new System.NotImplementedException(); }

		// RVA: 0x465D2E4 Offset: 0x465D2E4 VA: 0x465D2E4
		public static List<ValueTuple<AgeUpPlacement, Scenario>> LoadAgeUpPlacementScenarios() { throw new System.NotImplementedException(); }

		// RVA: 0x465E23C Offset: 0x465E23C VA: 0x465E23C
		public static bool HasOtherEligibleLastAgeUpPlacement(string excludedIdA, string excludedIdB, string excludedIdC, string excludedIdD, IReadOnlyList<string> declaredOrdinaryIds) { throw new System.NotImplementedException(); }

		// RVA: 0x465D8D4 Offset: 0x465D8D4 VA: 0x465D8D4
		private static void EnsureAgeUpPlacementResourcesLoaded() { throw new System.NotImplementedException(); }

		// RVA: 0x465E804 Offset: 0x465E804 VA: 0x465E804
		private static void EnsureAgeUpPlacementResourceCatalog() { throw new System.NotImplementedException(); }

		// RVA: 0x465EC84 Offset: 0x465EC84 VA: 0x465EC84
		private static List<string> FindAgeUpPlacementScenarioIds(string csvText) { throw new System.NotImplementedException(); }

		// RVA: 0x465F0D0 Offset: 0x465F0D0 VA: 0x465F0D0
		public static string GetBasePathForCsv(string id) { throw new System.NotImplementedException(); }

		// RVA: 0x465F190 Offset: 0x465F190 VA: 0x465F190
		public static string GetStringFromMemory(string key) { throw new System.NotImplementedException(); }

		// RVA: 0x465F474 Offset: 0x465F474 VA: 0x465F474
		public static bool HasValueInMemory(string key) { throw new System.NotImplementedException(); }

		// RVA: 0x465F708 Offset: 0x465F708 VA: 0x465F708
		public static float GetFloatFromMemory(string key, float defaultValue = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x465FA50 Offset: 0x465FA50 VA: 0x465FA50
		private static bool TryConvertToFloat(object value, out float result) { throw new System.NotImplementedException(); }

		// RVA: 0x465FC90 Offset: 0x465FC90 VA: 0x465FC90
		public static void Inject(string postProcess, ScenarioController owningController) { throw new System.NotImplementedException(); }

		// RVA: 0x465FD38 Offset: 0x465FD38 VA: 0x465FD38
		public static bool ShowList(string resourceName) { throw new System.NotImplementedException(); }

		// RVA: 0x465FE98 Offset: 0x465FE98 VA: 0x465FE98
		public static bool ShowList(string resourceName, ScenarioController controller, bool dismissAllFirst = False) { throw new System.NotImplementedException(); }

		// RVA: 0x465FF14 Offset: 0x465FF14 VA: 0x465FF14
		public static bool ShowList(string resourceName, ScenarioController controller, GenesisListInvocationSource invocationSource, bool dismissAllFirst = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4660084 Offset: 0x4660084 VA: 0x4660084
		public static List BuildList(string resourceName) { throw new System.NotImplementedException(); }

		// RVA: 0x4658FE8 Offset: 0x4658FE8 VA: 0x4658FE8
		private static void RegisterScenarioController(ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x46591B8 Offset: 0x46591B8 VA: 0x46591B8
		private static void RegisterEventListenersForLoadedController(ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x46602F4 Offset: 0x46602F4 VA: 0x46602F4
		internal static ScenarioController GetDynamicListController() { throw new System.NotImplementedException(); }

		// RVA: 0x4660484 Offset: 0x4660484 VA: 0x4660484
		public static bool IsSharedDynamicListController(ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x4660500 Offset: 0x4660500 VA: 0x4660500
		public static ScenarioController GetListActionController(ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x4660718 Offset: 0x4660718 VA: 0x4660718
		public static bool PrepareColdScenarioEventListeners(ScenarioController controller, string resourceName) { throw new System.NotImplementedException(); }

		// RVA: 0x4660784 Offset: 0x4660784 VA: 0x4660784
		internal static bool PrepareColdScenarioEventListeners(ScenarioController controller, string resourceName, bool registerEventListeners) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4660F38 Offset: 0x4660F38 VA: 0x4660F38
		internal static int get_NativeEventMetadataParseCount() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4660FB4 Offset: 0x4660FB4 VA: 0x4660FB4
		private static void set_NativeEventMetadataParseCount(int value) { throw new System.NotImplementedException(); }

		// RVA: 0x4658944 Offset: 0x4658944 VA: 0x4658944
		public static void InvalidateNativeEventMetadata() { throw new System.NotImplementedException(); }

		// RVA: 0x4661040 Offset: 0x4661040 VA: 0x4661040
		private static List<GenesisController.NativeEventListenerDeclaration> GetNativeEventListeners(string resource, string eventName) { throw new System.NotImplementedException(); }

		// RVA: 0x4661A90 Offset: 0x4661A90 VA: 0x4661A90
		internal static void PrepareColdNativeEventListeners(string eventName, Life originalLife) { throw new System.NotImplementedException(); }

		// RVA: 0x4662F38 Offset: 0x4662F38 VA: 0x4662F38
		private static bool IsNativeEventResourceName(string value) { throw new System.NotImplementedException(); }

		// RVA: 0x4661408 Offset: 0x4661408 VA: 0x4661408
		private static List<GenesisController.NativeEventListenerDeclaration> FindNativeEventListeners(string csv, string eventName) { throw new System.NotImplementedException(); }

		// RVA: 0x4658CB8 Offset: 0x4658CB8 VA: 0x4658CB8
		private static bool TryLoadScenarioResource(string resourceName, ScenarioController controller, bool show, Action<string, Scenario> giveItemAction) { throw new System.NotImplementedException(); }

		// RVA: 0x4660BA4 Offset: 0x4660BA4 VA: 0x4660BA4
		private static bool TryLoadScenarioResourceCore(string resourceName, ScenarioController controller, bool show, Action<string, Scenario> giveItemAction, bool registerEventListeners) { throw new System.NotImplementedException(); }

		// RVA: 0x4662FE0 Offset: 0x4662FE0 VA: 0x4662FE0
		public static void EnsureGlobalReferenceTagsLoaded(bool force = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4659A3C Offset: 0x4659A3C VA: 0x4659A3C
		private static void TryLoadReferenceCsvs(string resourceName, ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x46630A8 Offset: 0x46630A8 VA: 0x46630A8
		public static void TryLoadRemoteReferenceCsvs(string resourceName, string ref1Csv, string ref2Csv) { throw new System.NotImplementedException(); }

		// RVA: 0x466319C Offset: 0x466319C VA: 0x466319C
		public static void TryLoadRemoteReferenceCsvs(string resourceName, Action onComplete) { throw new System.NotImplementedException(); }

		// RVA: 0x466333C Offset: 0x466333C VA: 0x466333C
		public static ScenarioController GetCurrentController() { throw new System.NotImplementedException(); }

		// RVA: 0x46633B8 Offset: 0x46633B8 VA: 0x46633B8
		public static string GetGenesisData(string command, bool isBody) { throw new System.NotImplementedException(); }

		// RVA: 0x4663524 Offset: 0x4663524 VA: 0x4663524
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x466352C Offset: 0x466352C VA: 0x466352C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
