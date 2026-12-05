namespace Genesis.FeatureContainers
{
	public static class GenesisAnnualPrograms // TypeDefIndex: 6572
	{
		// Fields
		private static readonly Regex Identifier; // 0x0
		private static readonly Regex Property; // 0x8
		private static readonly Regex Resource; // 0x10
		private static readonly Regex FilterPart; // 0x18
		private static readonly ConditionalWeakTable<ScenarioController, GenesisAnnualPrograms.BoundContext> Contexts; // 0x20
		private static readonly Regex SubtypeTag; // 0x28

		// Methods

		// RVA: 0x45D4114 Offset: 0x45D4114 VA: 0x45D4114
		public static bool TryValidate(GenesisFeatureContainerDefinition definition, out string diagnostic) { throw new System.NotImplementedException(); }


		// RVA: 0x45D7E1C Offset: 0x45D7E1C VA: 0x45D7E1C
		public static bool IsDeclared(GenesisFeatureContainerDefinition definition) { throw new System.NotImplementedException(); }


		// RVA: 0x45D7E40 Offset: 0x45D7E40 VA: 0x45D7E40
		public static bool IsSupportedFilter(string text, bool actorFilter) { throw new System.NotImplementedException(); }


		// RVA: 0x45D80E0 Offset: 0x45D80E0 VA: 0x45D80E0
		private static bool Evaluate(Life life, string filter, SimPerson actor) { throw new System.NotImplementedException(); }


		// RVA: 0x45D84BC Offset: 0x45D84BC VA: 0x45D84BC
		public static IReadOnlyList<string> GetOrdinaryScenarioIds(string group) { throw new System.NotImplementedException(); }


		// RVA: 0x45D881C Offset: 0x45D881C VA: 0x45D881C
		public static IReadOnlyList<GenesisAnnualPrograms.Candidate> PrepareCandidates(Life life, string group, Func<int, int, int> draw) { throw new System.NotImplementedException(); }


		// RVA: 0x45DBEBC Offset: 0x45DBEBC VA: 0x45DBEBC
		internal static bool ValidateCandidate(Life life, GenesisAnnualPrograms.Candidate candidate) { throw new System.NotImplementedException(); }


		// RVA: 0x45DC22C Offset: 0x45DC22C VA: 0x45DC22C
		internal static void Select(GenesisAnnualPrograms.Candidate candidate) { throw new System.NotImplementedException(); }


		// RVA: 0x45DC254 Offset: 0x45DC254 VA: 0x45DC254
		internal static void ClearSelection(Life life, string group) { throw new System.NotImplementedException(); }


		// RVA: 0x45DC81C Offset: 0x45DC81C VA: 0x45DC81C
		public static bool IsSelected(Life life, string scenario) { throw new System.NotImplementedException(); }


		// RVA: 0x45DCF28 Offset: 0x45DCF28 VA: 0x45DCF28
		public static bool TryGetActor(ScenarioController controller, string role, out SimPerson actor) { throw new System.NotImplementedException(); }


		// RVA: 0x45DD500 Offset: 0x45DD500 VA: 0x45DD500
		public static bool TryGetNpcActor(ScenarioController controller, string role, out SimEntity actor) { throw new System.NotImplementedException(); }


		// RVA: 0x45DDA3C Offset: 0x45DDA3C VA: 0x45DDA3C
		public static bool CanPresent(Life life, ScenarioController controller, string scenario) { throw new System.NotImplementedException(); }


		// RVA: 0x45DD7CC Offset: 0x45DD7CC VA: 0x45DD7CC
		internal static bool IsCurrentActionOwner(Life life, ScenarioController controller, string scenario) { throw new System.NotImplementedException(); }


		// RVA: 0x45DE170 Offset: 0x45DE170 VA: 0x45DE170
		private static bool HasStoredSelection(Life life, string scenario) { throw new System.NotImplementedException(); }


		// RVA: 0x45DE3D4 Offset: 0x45DE3D4 VA: 0x45DE3D4
		internal static bool CanPresentSelected(Life life, string scenario) { throw new System.NotImplementedException(); }


		// RVA: 0x45DE4AC Offset: 0x45DE4AC VA: 0x45DE4AC
		internal static bool CompletePresentation(Life life, ScenarioController controller, string scenario) { throw new System.NotImplementedException(); }


		// RVA: 0x45DE678 Offset: 0x45DE678 VA: 0x45DE678
		public static bool RecordShown(Life life, ScenarioController controller, string scenario) { throw new System.NotImplementedException(); }


		// RVA: 0x45DE918 Offset: 0x45DE918 VA: 0x45DE918
		private static bool Settle(GenesisFeatureContainer feature, GenesisAnnualPrograms.Program program, GenesisAnnualPrograms.Receipt receipt) { throw new System.NotImplementedException(); }


		// RVA: 0x45D99C4 Offset: 0x45D99C4 VA: 0x45D99C4
		private static GenesisFeatureContainer Existing(Life life, string containerId) { throw new System.NotImplementedException(); }


		// RVA: 0x45DD210 Offset: 0x45DD210 VA: 0x45DD210
		private static bool BoundCurrent(ScenarioController controller, GenesisAnnualPrograms.BoundContext bound) { throw new System.NotImplementedException(); }


		// RVA: 0x45DE27C Offset: 0x45DE27C VA: 0x45DE27C
		private static bool MatchesResource(ScenarioController controller, GenesisAnnualPrograms.Program program) { throw new System.NotImplementedException(); }


		// RVA: 0x45DE068 Offset: 0x45DE068 VA: 0x45DE068
		private static bool DeclaresScenario(string scenario) { throw new System.NotImplementedException(); }


		// RVA: 0x45DC8A0 Offset: 0x45DC8A0 VA: 0x45DC8A0
		private static bool TryGetSelected(Life life, string scenario, out GenesisFeatureContainer feature, out GenesisAnnualPrograms.Program program, out GenesisAnnualPrograms.Receipt receipt) { throw new System.NotImplementedException(); }


		// RVA: 0x45DC080 Offset: 0x45DC080 VA: 0x45DC080
		private static bool TryFindProgram(GenesisAnnualPrograms.Receipt receipt, out GenesisAnnualPrograms.Program program) { throw new System.NotImplementedException(); }


		// RVA: 0x45D9A94 Offset: 0x45D9A94 VA: 0x45D9A94
		private static bool ValidateReceipt(Life life, GenesisFeatureContainer feature, GenesisAnnualPrograms.Program program, GenesisAnnualPrograms.Receipt receipt, bool selected) { throw new System.NotImplementedException(); }


		// RVA: 0x45DA308 Offset: 0x45DA308 VA: 0x45DA308
		private static bool HistoryAllows(GenesisFeatureContainer feature, GenesisAnnualPrograms.Program program, int age) { throw new System.NotImplementedException(); }


		// RVA: 0x45D4190 Offset: 0x45D4190 VA: 0x45D4190
		private static bool TryParse(GenesisFeatureContainerDefinition definition, out List<GenesisAnnualPrograms.Program> programs, out string diagnostic) { throw new System.NotImplementedException(); }


		// RVA: 0x45E0E50 Offset: 0x45E0E50 VA: 0x45E0E50
		private static void DeclaredProperty(GenesisFeatureContainerDefinition def, string key, string type) { throw new System.NotImplementedException(); }


		// RVA: 0x45E034C Offset: 0x45E034C VA: 0x45E034C
		private static JObject Obj(JToken value) { throw new System.NotImplementedException(); }


		// RVA: 0x45DFE6C Offset: 0x45DFE6C VA: 0x45DFE6C
		private static void Keys(JObject item, string[] names) { throw new System.NotImplementedException(); }


		// RVA: 0x45E0454 Offset: 0x45E0454 VA: 0x45E0454
		private static void OptionalKeys(JObject item, string[] required, string[] optional) { throw new System.NotImplementedException(); }


		// RVA: 0x45E01DC Offset: 0x45E01DC VA: 0x45E01DC
		private static JArray Array(JObject item, string key, int minimum, int maximum) { throw new System.NotImplementedException(); }


		// RVA: 0x45E0828 Offset: 0x45E0828 VA: 0x45E0828
		private static string Text(JObject item, string key, int maximum) { throw new System.NotImplementedException(); }


		// RVA: 0x45E0724 Offset: 0x45E0724 VA: 0x45E0724
		private static string Name(JObject item, string key) { throw new System.NotImplementedException(); }


		// RVA: 0x45E0D4C Offset: 0x45E0D4C VA: 0x45E0D4C
		private static string PropertyName(JObject item, string key) { throw new System.NotImplementedException(); }


		// RVA: 0x45E0A78 Offset: 0x45E0A78 VA: 0x45E0A78
		private static string Filter(JObject item, string key, bool actor) { throw new System.NotImplementedException(); }


		// RVA: 0x45DFFF4 Offset: 0x45DFFF4 VA: 0x45DFFF4
		private static int Int(JObject item, string key, int minimum, int maximum) { throw new System.NotImplementedException(); }


		// RVA: 0x45E0B58 Offset: 0x45E0B58 VA: 0x45E0B58
		private static string Hash(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x45E107C Offset: 0x45E107C VA: 0x45E107C
		private static bool ValidOpaqueId(string id) { throw new System.NotImplementedException(); }


		// RVA: 0x45DFE1C Offset: 0x45DFE1C VA: 0x45DFE1C
		private static void Require(bool condition, string diagnostic) { throw new System.NotImplementedException(); }


		// RVA: 0x45E117C Offset: 0x45E117C VA: 0x45E117C
		private static bool TrySnapshot(GenesisEntitySubtypeDefinition row, string source, out GenesisAnnualPrograms.SubtypeSnapshot snapshot) { throw new System.NotImplementedException(); }


		// RVA: 0x45DA474 Offset: 0x45DA474 VA: 0x45DA474
		private static bool TryChooseSubtype(Life life, GenesisFeatureContainer feature, GenesisAnnualPrograms.Program program, Func<int, int, int> draw, out GenesisAnnualPrograms.SubtypeSnapshot snapshot) { throw new System.NotImplementedException(); }


		// RVA: 0x45E1DEC Offset: 0x45E1DEC VA: 0x45E1DEC
		private static bool SourceMatchesSubtype(GenesisAnnualPrograms.Source source, GenesisAnnualPrograms.SubtypeSnapshot row) { throw new System.NotImplementedException(); }


		// RVA: 0x45E1F10 Offset: 0x45E1F10 VA: 0x45E1F10
		private static IEnumerable<SimPerson> NativeRole(Life life, string role) { throw new System.NotImplementedException(); }


		// RVA: 0x45DD400 Offset: 0x45DD400 VA: 0x45DD400
		private static SimPerson ResolveActor(Life life, GenesisAnnualPrograms.ActorReference reference) { throw new System.NotImplementedException(); }


		// RVA: 0x45DB014 Offset: 0x45DB014 VA: 0x45DB014
		private static bool TryActorPool(Life life, GenesisFeatureContainer feature, GenesisAnnualPrograms.Selector selector, GenesisAnnualPrograms.SubtypeSnapshot subtype, out List<GenesisAnnualPrograms.ActorReference> pool) { throw new System.NotImplementedException(); }


		// RVA: 0x45E1888 Offset: 0x45E1888 VA: 0x45E1888
		private static bool TryObjectDependency(Life life, GenesisFeatureContainer feature, GenesisAnnualPrograms.SubtypeSnapshot row, bool capture) { throw new System.NotImplementedException(); }


		// RVA: 0x45DFA10 Offset: 0x45DFA10 VA: 0x45DFA10
		private static bool ValidSubtype(Life life, GenesisAnnualPrograms.Program program, GenesisAnnualPrograms.Receipt receipt) { throw new System.NotImplementedException(); }


		// RVA: 0x45E26C0 Offset: 0x45E26C0 VA: 0x45E26C0
		public static bool TryBindSubtypeTemplate(ScenarioController controller, string[] template, Func<string, string> parseBody, Func<string, string> parseJournal, out string[] bound) { throw new System.NotImplementedException(); }


		// RVA: 0x45E38FC Offset: 0x45E38FC VA: 0x45E38FC
		internal static bool CommitSubtypeChoice(ScenarioController controller, int choice) { throw new System.NotImplementedException(); }


		// RVA: 0x45E52B0 Offset: 0x45E52B0 VA: 0x45E52B0
		private static void .cctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x45E1708 Offset: 0x45E1708 VA: 0x45E1708
		internal static bool <TrySnapshot>g__Add|56_0(string key, string value, ref GenesisAnnualPrograms.<>c__DisplayClass56_0 ) { throw new System.NotImplementedException(); }
	}

}
