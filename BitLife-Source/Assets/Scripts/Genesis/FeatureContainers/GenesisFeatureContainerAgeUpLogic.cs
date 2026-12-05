namespace Genesis.FeatureContainers
{
	public static class GenesisFeatureContainerAgeUpLogic // TypeDefIndex: 6585
	{
		// Fields
		public const string LatchPropertyKey = "_on_age_up_logic_ran_age";
		public const string LineSeparator = ";;";
		private const int LatchUnset = -2147483648;
		private static readonly Regex FilteredLineGrammar; // 0x0
		private static readonly HashSet<Type> HeadlessApprovedBlueprintTypes; // 0x8
		private static readonly HashSet<Type> CommittedHeadlessApprovedTypes; // 0x10

		// Methods

		// RVA: 0x45F4C60 Offset: 0x45F4C60 VA: 0x45F4C60
		public static void RunOnAgeUpLogicChains(Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x45F517C Offset: 0x45F517C VA: 0x45F517C
		private static void RunSingleContainerDeclaration(Life life, GenesisFeatureContainer container, string declaration, int heroAge) { throw new System.NotImplementedException(); }


		// RVA: 0x45F5B9C Offset: 0x45F5B9C VA: 0x45F5B9C
		private static void RunSingleLine(GenesisFeatureContainer container, ScenarioController controller, GenesisFeatureContainerAgeUpLogic.DeclaredLine line) { throw new System.NotImplementedException(); }


		// RVA: 0x45F5F88 Offset: 0x45F5F88 VA: 0x45F5F88
		internal static bool TryRunCommittedDeclaration(string declaration, ScenarioController controller, Func<bool> ownerCurrent, Action completed, out string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x45F58F4 Offset: 0x45F58F4 VA: 0x45F58F4
		private static bool TryPreflightDeclaration(string declaration, ScenarioController controller, out List<GenesisFeatureContainerAgeUpLogic.DeclaredLine> lines, out string rejectionReason, HashSet<Type> approvedTypes) { throw new System.NotImplementedException(); }


		// RVA: 0x45F6440 Offset: 0x45F6440 VA: 0x45F6440
		private static string[] SplitDeclarationLines(string declaration) { throw new System.NotImplementedException(); }


		// RVA: 0x45F64DC Offset: 0x45F64DC VA: 0x45F64DC
		private static bool TryParseLine(string rawLine, int lineNumber, out GenesisFeatureContainerAgeUpLogic.DeclaredLine line, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x45F6844 Offset: 0x45F6844 VA: 0x45F6844
		private static bool TryPreflightHeadlessChain(string chain, ScenarioController controller, out string rejectionReason, HashSet<Type> approvedTypes) { throw new System.NotImplementedException(); }


		// RVA: 0x45F6D08 Offset: 0x45F6D08 VA: 0x45F6D08
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
