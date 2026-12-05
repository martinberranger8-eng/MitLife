namespace Genesis.Services
{
	public static class GenesisRestoredOwnerPrograms // TypeDefIndex: 6525
	{
		// Fields
		public const string DeclarationKey = "on_first_safe_restore_logic";
		private static readonly ConditionalWeakTable<ScenarioController, GenesisRestoredOwnerProgram> Bindings; // 0x0
		private static readonly Regex Tags; // 0x8
		private static readonly Regex FilterLeftTags; // 0x10
		private static readonly Regex ProgramLine; // 0x18
		private static readonly Regex PositiveVacancyGuard; // 0x20

		// Methods

		// RVA: 0x45CB9C4 Offset: 0x45CB9C4 VA: 0x45CB9C4
		private static string DeclarationHash(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x45CBBA8 Offset: 0x45CBBA8 VA: 0x45CBBA8
		internal static void CleanupFinished(Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x45CBF44 Offset: 0x45CBF44 VA: 0x45CBF44
		private static bool HasVacancyFill(string declaration, string cluster, string type) { throw new System.NotImplementedException(); }


		// RVA: 0x45CC2CC Offset: 0x45CC2CC VA: 0x45CC2CC
		private static bool HeldVacancyOwners(Life life, GenesisFeatureContainer container, string slot, string alias, string type, out List<GenesisRestoreDeathClaim> claims) { throw new System.NotImplementedException(); }


		// RVA: 0x45CC8E8 Offset: 0x45CC8E8 VA: 0x45CC8E8
		private static bool HasHeldVacancyPrefix(GenesisRestoredOwnerProgram entry, string prefix) { throw new System.NotImplementedException(); }


		// RVA: 0x45CCD78 Offset: 0x45CCD78 VA: 0x45CCD78
		private static bool HasHeldVacancy(Life life, GenesisFeatureContainer owner, string declaration) { throw new System.NotImplementedException(); }


		// RVA: 0x45CD314 Offset: 0x45CD314 VA: 0x45CD314
		private static void CompleteTakeovers(GenesisRestoredOwnerProgram entry) { throw new System.NotImplementedException(); }


		// RVA: 0x45CDB78 Offset: 0x45CDB78 VA: 0x45CDB78
		internal static void StageAfterSavedLifeSetup(Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x45CEDE4 Offset: 0x45CEDE4 VA: 0x45CEDE4
		internal static bool IsCurrent(GenesisRestoredOwnerProgram entry) { throw new System.NotImplementedException(); }


		// RVA: 0x45CEF04 Offset: 0x45CEF04 VA: 0x45CEF04
		internal static void Drain(Life life, bool retryFailures) { throw new System.NotImplementedException(); }


		// RVA: 0x45CF258 Offset: 0x45CF258 VA: 0x45CF258
		private static bool TryRun(GenesisRestoredOwnerProgram entry) { throw new System.NotImplementedException(); }


		// RVA: 0x45CFB74 Offset: 0x45CFB74 VA: 0x45CFB74
		private static string Prepare(string declaration, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x45D0274 Offset: 0x45D0274 VA: 0x45D0274
		private static bool SameReference(GenesisRestoredOwnerProgram entry, string key, out string id) { throw new System.NotImplementedException(); }


		// RVA: 0x45D03B0 Offset: 0x45D03B0 VA: 0x45D03B0
		private static bool Vacancy(GenesisRestoredOwnerProgram entry, string slot, string alias, string type) { throw new System.NotImplementedException(); }


		// RVA: 0x45D0944 Offset: 0x45D0944 VA: 0x45D0944
		private static bool NoLiving(GenesisRestoredOwnerProgram entry, string collection) { throw new System.NotImplementedException(); }


		// RVA: 0x45D0B88 Offset: 0x45D0B88 VA: 0x45D0B88
		private static bool ContainsCapturedOriginal(GenesisRestoredOwnerProgram entry, string collection, string slot) { throw new System.NotImplementedException(); }


		// RVA: 0x45D0E74 Offset: 0x45D0E74 VA: 0x45D0E74
		private static bool PropertyMatchesOrMissing(GenesisRestoredOwnerProgram entry, string slot, string key, string expected) { throw new System.NotImplementedException(); }


		// RVA: 0x45D1140 Offset: 0x45D1140 VA: 0x45D1140
		private static bool TryRead(string key, GenesisRestoredOwnerProgram entry, out string value) { throw new System.NotImplementedException(); }


		// RVA: 0x45D00D8 Offset: 0x45D00D8 VA: 0x45D00D8
		internal static string ResolveTags(string text, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x45D1420 Offset: 0x45D1420 VA: 0x45D1420
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
