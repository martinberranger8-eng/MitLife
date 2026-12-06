namespace Game.Genesis.Components
{
	public class GenesisFilterParser // TypeDefIndex: 8209
	{
		// Fields
		private static readonly Regex TaggedGfcComparison; // 0x0
		private static readonly Regex ScalarOperandTag; // 0x8
		private static readonly Regex ScalarOperandBody; // 0x10

		// Methods

		// RVA: 0x492DA54 Offset: 0x492DA54 VA: 0x492DA54
		public static List<GenesisFilterModel> ParseFilter(string[] filterParts) { throw new System.NotImplementedException(); }


		// RVA: 0x492DEA0 Offset: 0x492DEA0 VA: 0x492DEA0
		internal static List<GenesisFilterModel> ParseFilterSyntax(string[] filterParts) { throw new System.NotImplementedException(); }


		// RVA: 0x492DADC Offset: 0x492DADC VA: 0x492DADC
		private static List<GenesisFilterModel> ParseFilterCore(string[] filterParts, bool enforcePrison) { throw new System.NotImplementedException(); }


		// RVA: 0x492DF28 Offset: 0x492DF28 VA: 0x492DF28
		private static GenesisFilterModel CreateFilterModel(string filter) { throw new System.NotImplementedException(); }


		// RVA: 0x492F51C Offset: 0x492F51C VA: 0x492F51C
		private static string RejoinPath(string[] command) { throw new System.NotImplementedException(); }


		// RVA: 0x492F5A4 Offset: 0x492F5A4 VA: 0x492F5A4
		private static GenesisFilterModel CreateRootPathCondition(GENESIS_FILTER filterSet, bool not, string fullPath, string rootAlias, object[] parameters, bool logIfMalformed) { throw new System.NotImplementedException(); }


		// RVA: 0x492F760 Offset: 0x492F760 VA: 0x492F760
		private static bool TrySplitOperator(string expr, out string left, out MATH_OPERATOR mathOperator, out string right) { throw new System.NotImplementedException(); }


		// RVA: 0x492F9D8 Offset: 0x492F9D8 VA: 0x492F9D8
		private static bool TrySplitOn(string expr, string token, MATH_OPERATOR op, ref string left, ref MATH_OPERATOR mathOperator, ref string right) { throw new System.NotImplementedException(); }


		// RVA: 0x492E910 Offset: 0x492E910 VA: 0x492E910
		private static GenesisFilterModel CreateHeroCondition(bool not, string target, string conditions, object[] parameters) { throw new System.NotImplementedException(); }


		// RVA: 0x492FA94 Offset: 0x492FA94 VA: 0x492FA94
		private static string[] SplitTaggedGfcComparison(string target, out MATH_OPERATOR mathOperator) { throw new System.NotImplementedException(); }


		// RVA: 0x492EF00 Offset: 0x492EF00 VA: 0x492EF00
		private static GenesisFilterModel CreateCondition(GENESIS_FILTER filterSet, bool not, string target, string conditions, object[] parameters) { throw new System.NotImplementedException(); }


		// RVA: 0x49301B0 Offset: 0x49301B0 VA: 0x49301B0
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x49301B8 Offset: 0x49301B8 VA: 0x49301B8
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
