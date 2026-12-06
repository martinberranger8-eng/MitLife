namespace Genesis.Controllers
{
	public class GenesisMemory // TypeDefIndex: 6809
	{
		// Fields
		private const string GenesisDataSheetCommandPattern = "genesis\\.data\\.([A-Za-z\\-]+)\\.([A-Za-z]+)\\(([A-Za-z _0-9\\-:]*)\\)";
		public const string ObjectDataFocusMemoryKey = "focus_data";
		private readonly Dictionary<string, object> Data; // 0x10
		private readonly Dictionary<string, object> DataInternal; // 0x18
		private readonly Dictionary<string, object> ControllerTransient; // 0x20
		private readonly ScenarioController _owningScenarioController; // 0x28
		private readonly GenesisDataSheetImpacts _dataSheetImpacts; // 0x30

		// Properties
		private bool IsEventDeliveryContext { get; }
		internal bool HasPendingDataSheetImpacts { get; }

		// Methods

		// RVA: 0x467C9A8 Offset: 0x467C9A8 VA: 0x467C9A8
		internal bool UsesSavedData(Dictionary<string, object> data) { throw new System.NotImplementedException(); }

		// RVA: 0x467C9B8 Offset: 0x467C9B8 VA: 0x467C9B8
		internal static IDisposable PreserveSharedFocus(Dictionary<string, object> data) { throw new System.NotImplementedException(); }

		// RVA: 0x467CA20 Offset: 0x467CA20 VA: 0x467CA20
		private bool get_IsEventDeliveryContext() { throw new System.NotImplementedException(); }

		// RVA: 0x467CB04 Offset: 0x467CB04 VA: 0x467CB04
		public void .ctor(ScenarioController owningScenarioController, Dictionary<string, object> Source) { throw new System.NotImplementedException(); }

		// RVA: 0x467CC44 Offset: 0x467CC44 VA: 0x467CC44
		private void .ctor(ScenarioController owningScenarioController, GenesisMemory source) { throw new System.NotImplementedException(); }

		// RVA: 0x467CD48 Offset: 0x467CD48 VA: 0x467CD48
		internal GenesisMemory CreateResourceRoutingView(ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x467CDB4 Offset: 0x467CDB4 VA: 0x467CDB4
		internal GenesisMemory.TransactionSnapshot CaptureTransactionSnapshot() { throw new System.NotImplementedException(); }

		// RVA: 0x467CEB0 Offset: 0x467CEB0 VA: 0x467CEB0
		internal void RestoreTransactionSnapshot(GenesisMemory.TransactionSnapshot snapshot) { throw new System.NotImplementedException(); }

		// RVA: 0x467D208 Offset: 0x467D208 VA: 0x467D208
		internal GenesisMemory CreateEventDeliveryCopy(ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x4674AA8 Offset: 0x4674AA8 VA: 0x4674AA8
		public void SetObjectDataFocus(GenesisObjectDataFocus focus) { throw new System.NotImplementedException(); }

		// RVA: 0x467461C Offset: 0x467461C VA: 0x467461C
		public bool TryGetObjectDataFocus(out GenesisObjectDataFocus focus) { throw new System.NotImplementedException(); }

		// RVA: 0x46744B8 Offset: 0x46744B8 VA: 0x46744B8
		public void ClearObjectDataFocus() { throw new System.NotImplementedException(); }

		// RVA: 0x467D574 Offset: 0x467D574 VA: 0x467D574
		public void ClearFocusedEntityReference() { throw new System.NotImplementedException(); }

		// RVA: 0x467D610 Offset: 0x467D610 VA: 0x467D610
		public void ClearCurrentPersonReferences() { throw new System.NotImplementedException(); }

		// RVA: 0x467D700 Offset: 0x467D700 VA: 0x467D700
		internal void SetControllerTransientValue(string name, object value) { throw new System.NotImplementedException(); }

		// RVA: 0x467D7D8 Offset: 0x467D7D8 VA: 0x467D7D8
		internal void ClearControllerTransientValue(string name) { throw new System.NotImplementedException(); }

		// RVA: 0x467D8A8 Offset: 0x467D8A8 VA: 0x467D8A8
		internal bool TryGetControllerTransientValue(string name, out object value) { throw new System.NotImplementedException(); }

		// RVA: 0x467D95C Offset: 0x467D95C VA: 0x467D95C
		internal void ClearLegacySharedValue(string name) { throw new System.NotImplementedException(); }

		// RVA: 0x467DA00 Offset: 0x467DA00 VA: 0x467DA00
		private void SetEntityInternal(string name, object obj) { throw new System.NotImplementedException(); }

		// RVA: 0x467DE04 Offset: 0x467DE04 VA: 0x467DE04
		public void SetValue(string name, double value) { throw new System.NotImplementedException(); }

		// RVA: 0x467BDA8 Offset: 0x467BDA8 VA: 0x467BDA8
		public void SetValue(string name, string value) { throw new System.NotImplementedException(); }

		// RVA: 0x467DF0C Offset: 0x467DF0C VA: 0x467DF0C
		public void SetValue(string name, bool value) { throw new System.NotImplementedException(); }

		// RVA: 0x467E020 Offset: 0x467E020 VA: 0x467E020
		public void SetValue(string name, int value) { throw new System.NotImplementedException(); }

		// RVA: 0x467E134 Offset: 0x467E134 VA: 0x467E134
		public void SetValue(string name, float value) { throw new System.NotImplementedException(); }

		// RVA: 0x467E23C Offset: 0x467E23C VA: 0x467E23C
		public void SetEntity(string name, SimPerson person) { throw new System.NotImplementedException(); }

		// RVA: 0x467E320 Offset: 0x467E320 VA: 0x467E320
		public void SetEntity(string name, SimPet pet) { throw new System.NotImplementedException(); }

		// RVA: 0x467E3A0 Offset: 0x467E3A0 VA: 0x467E3A0
		public void SetEntity(string name, SimZooAnimal zooAnimal) { throw new System.NotImplementedException(); }

		// RVA: 0x467E420 Offset: 0x467E420 VA: 0x467E420
		public void SetEntity(string name, SimGhost ghost) { throw new System.NotImplementedException(); }

		// RVA: 0x467E4A0 Offset: 0x467E4A0 VA: 0x467E4A0
		public void SetEntity(string name, SimCar car) { throw new System.NotImplementedException(); }

		// RVA: 0x467E520 Offset: 0x467E520 VA: 0x467E520
		public void SetEntity(string name, SimHouse house) { throw new System.NotImplementedException(); }

		// RVA: 0x467E5A0 Offset: 0x467E5A0 VA: 0x467E5A0
		public void SetEntity(string id, GenesisList list) { throw new System.NotImplementedException(); }

		// RVA: 0x467E5A4 Offset: 0x467E5A4 VA: 0x467E5A4
		public void SetEntity(string id, GenesisSlider slider) { throw new System.NotImplementedException(); }

		// RVA: 0x467E5A8 Offset: 0x467E5A8 VA: 0x467E5A8
		public void SetEntity(string id, GenesisContent content) { throw new System.NotImplementedException(); }

		// RVA: 0x467E5E0 Offset: 0x467E5E0 VA: 0x467E5E0
		internal bool get_HasPendingDataSheetImpacts() { throw new System.NotImplementedException(); }

		// RVA: 0x467E5FC Offset: 0x467E5FC VA: 0x467E5FC
		public void ApplyPendingDataSheetImpacts() { throw new System.NotImplementedException(); }

		// RVA: 0x467E620 Offset: 0x467E620 VA: 0x467E620
		public void ApplyDataSheetImpactsForSheet(string sheetName) { throw new System.NotImplementedException(); }

		// RVA: 0x467E644 Offset: 0x467E644 VA: 0x467E644
		public void SetEntity(string name, GenesisDataEntity entity) { throw new System.NotImplementedException(); }

		// RVA: 0x467E6A0 Offset: 0x467E6A0 VA: 0x467E6A0
		public void SetEntity(string name, SimEntity entity) { throw new System.NotImplementedException(); }

		// RVA: 0x4671230 Offset: 0x4671230 VA: 0x4671230
		public void SetEntity(string name, object entity) { throw new System.NotImplementedException(); }

		// RVA: 0x467E734 Offset: 0x467E734 VA: 0x467E734
		public void SetEntity(string name, DataWeapon weapon) { throw new System.NotImplementedException(); }

		// RVA: 0x467E820 Offset: 0x467E820 VA: 0x467E820
		public void SetEntity(string name, DataHitman hitman) { throw new System.NotImplementedException(); }

		// RVA: 0x467E90C Offset: 0x467E90C VA: 0x467E90C
		public void SetEntity(string name, SimSecretAgent agent) { throw new System.NotImplementedException(); }

		// RVA: 0x467E9F8 Offset: 0x467E9F8 VA: 0x467E9F8
		public void SetEntity(string name, SimDealerStreetPerson dealerStreetPerson) { throw new System.NotImplementedException(); }

		// RVA: 0x466F838 Offset: 0x466F838 VA: 0x466F838
		public object GetEntity(string name) { throw new System.NotImplementedException(); }

		// RVA: 0x466A158 Offset: 0x466A158 VA: 0x466A158
		public string Inject(string valueContent) { throw new System.NotImplementedException(); }

		// RVA: 0x467EAE4 Offset: 0x467EAE4 VA: 0x467EAE4
		private string InjectCore(string valueContent) { throw new System.NotImplementedException(); }

		// RVA: 0x467EC50 Offset: 0x467EC50 VA: 0x467EC50
		private bool ProcessInject(string key, out string output) { throw new System.NotImplementedException(); }

		// RVA: 0x467FE20 Offset: 0x467FE20 VA: 0x467FE20
		public string ParseGenesisDataSheet(string text) { throw new System.NotImplementedException(); }

		// RVA: 0x4680DBC Offset: 0x4680DBC VA: 0x4680DBC
		private GenesisContent ResolveSelectedDataSheetContent(GenesisContent source) { throw new System.NotImplementedException(); }

		// RVA: 0x4680F1C Offset: 0x4680F1C VA: 0x4680F1C
		public static bool TryParseGenesisDataSheetCommandForTests(string text, out string sheetName, out string functionName, out string functionParams) { throw new System.NotImplementedException(); }

		// RVA: 0x467FC44 Offset: 0x467FC44 VA: 0x467FC44
		private static bool TryParseReflectionMethodCall(string expression, out string methodPath, out object[] arguments) { throw new System.NotImplementedException(); }

		// RVA: 0x46810F8 Offset: 0x46810F8 VA: 0x46810F8
		private static int FindReflectionMethodOpenParen(string expression) { throw new System.NotImplementedException(); }

		// RVA: 0x46811A8 Offset: 0x46811A8 VA: 0x46811A8
		private static object[] ParseReflectionArguments(string rawArguments) { throw new System.NotImplementedException(); }

		// RVA: 0x46813A0 Offset: 0x46813A0 VA: 0x46813A0
		private static List<string> SplitReflectionArguments(string rawArguments) { throw new System.NotImplementedException(); }

		// RVA: 0x4681660 Offset: 0x4681660 VA: 0x4681660
		private static object ParseReflectionArgument(string rawArgument) { throw new System.NotImplementedException(); }

		// RVA: 0x468093C Offset: 0x468093C VA: 0x468093C
		private bool ProcessInjectGenesis(object item, out string output, string[] dotSplit, object[] parameters) { throw new System.NotImplementedException(); }

		// RVA: 0x4680CE8 Offset: 0x4680CE8 VA: 0x4680CE8
		private static bool HasGenericMember(object target, string attribute) { throw new System.NotImplementedException(); }

		// RVA: 0x4680758 Offset: 0x4680758 VA: 0x4680758
		private static bool ProcessInjectGeneric(object target, out string output, string attribute, object[] parameters) { throw new System.NotImplementedException(); }

		// RVA: 0x467FE1C Offset: 0x467FE1C VA: 0x467FE1C
		public object Process(string processedValueString) { throw new System.NotImplementedException(); }

		// RVA: 0x46817C0 Offset: 0x46817C0 VA: 0x46817C0
		private object ProcessCore(string processedValueString) { throw new System.NotImplementedException(); }

		// RVA: 0x468192C Offset: 0x468192C VA: 0x468192C
		private string CleanupValue(string processedValueString) { throw new System.NotImplementedException(); }

		// RVA: 0x4681A48 Offset: 0x4681A48 VA: 0x4681A48
		public void SetEntity(ScenarioDefineModel define) { throw new System.NotImplementedException(); }

		// RVA: 0x4681B2C Offset: 0x4681B2C VA: 0x4681B2C
		public void SetVariable(ScenarioDefineModel define) { throw new System.NotImplementedException(); }

		// RVA: 0x4681C20 Offset: 0x4681C20 VA: 0x4681C20
		public Dictionary<string, object> GetData() { throw new System.NotImplementedException(); }

		// RVA: 0x467DB78 Offset: 0x467DB78 VA: 0x467DB78
		private bool IsLifeData(object item) { throw new System.NotImplementedException(); }

		// RVA: 0x4682028 Offset: 0x4682028 VA: 0x4682028
		public static void IncrementAge(Dictionary<string, object> data) { throw new System.NotImplementedException(); }

		// RVA: 0x4680C68 Offset: 0x4680C68 VA: 0x4680C68
		private static bool IsAutoValue(string itemKey) { throw new System.NotImplementedException(); }
	}

}
