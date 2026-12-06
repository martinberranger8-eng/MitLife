namespace Genesis.FeatureContainers
{
	public static class GenesisMagicModeAnnualSelection // TypeDefIndex: 6630
	{
		// Fields
		private static readonly Dictionary<GenesisMagicModeAnnualSelection.Family, GenesisMagicModeAnnualSelection.HistoryKeys> Histories; // 0x0

		// Methods

		// RVA: 0x4611A2C Offset: 0x4611A2C VA: 0x4611A2C
		public static string PrepareInstalled(Life life, IReadOnlyList<GenesisMagicModeAnnualSelection.Candidate> candidates, Func<int, int, int> draw, bool anotherRequiredLast = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4612204 Offset: 0x4612204 VA: 0x4612204
		public static string Prepare(Life life, IReadOnlyList<GenesisMagicModeAnnualSelection.Candidate> candidates, Func<int, int, int> draw, bool anotherRequiredLast = False) { throw new System.NotImplementedException(); }

		// RVA: 0x461380C Offset: 0x461380C VA: 0x461380C
		public static bool CanPresent(Life life, string scenarioId) { throw new System.NotImplementedException(); }


		// RVA: 0x4613C18 Offset: 0x4613C18 VA: 0x4613C18
		public static bool RecordShown(Life life, string scenarioId) { throw new System.NotImplementedException(); }


		// RVA: 0x4612FC0 Offset: 0x4612FC0 VA: 0x4612FC0
		private static bool HasPendingProphecy(Life life, GenesisFeatureContainer feature) { throw new System.NotImplementedException(); }


		// RVA: 0x4613740 Offset: 0x4613740 VA: 0x4613740
		private static bool HistoryAllows(GenesisFeatureContainer feature, GenesisMagicModeAnnualSelection.HistoryKeys history, int age, int cooldown) { throw new System.NotImplementedException(); }


		// RVA: 0x4612D54 Offset: 0x4612D54 VA: 0x4612D54
		private static void RefreshKnownGaps(GenesisFeatureContainer feature, int age) { throw new System.NotImplementedException(); }


		// RVA: 0x4613B00 Offset: 0x4613B00 VA: 0x4613B00
		private static bool TryReadActors(string json, out List<string> actorIds) { throw new System.NotImplementedException(); }


		// RVA: 0x4613224 Offset: 0x4613224 VA: 0x4613224
		private static bool ActorsRemainOriginalAndAlive(Life life, IReadOnlyList<string> actorIds) { throw new System.NotImplementedException(); }


		// RVA: 0x4613F6C Offset: 0x4613F6C VA: 0x4613F6C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
