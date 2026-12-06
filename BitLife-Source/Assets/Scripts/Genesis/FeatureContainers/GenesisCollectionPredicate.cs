namespace Genesis.FeatureContainers
{
	public static class GenesisCollectionPredicate // TypeDefIndex: 6574
	{
		// Fields
		public const string CountSuffix = "_count";
		public const string WhereKeyword = "_where_";
		public const string WhereAllKeyword = "_whereall_";
		public const string AllSeparator = "__and__";
		private static readonly Dictionary<string, string> OpWords; // 0x0

		// Methods

		// RVA: 0x45E7D24 Offset: 0x45E7D24 VA: 0x45E7D24
		public static bool TryParseAllPredicates(string body, out List<GenesisCollectionPredicate.MemberPredicate> predicates) { throw new System.NotImplementedException(); }


		// RVA: 0x45E8190 Offset: 0x45E8190 VA: 0x45E8190
		public static bool MatchesAll(IGenesisEntity entity, List<GenesisCollectionPredicate.MemberPredicate> predicates, IHeroRelationshipContext rel) { throw new System.NotImplementedException(); }


		// RVA: 0x45E881C Offset: 0x45E881C VA: 0x45E881C
		public static List<string> FilterMatchingAllIds(GenesisEntityContainer entities, List<string> ids, List<GenesisCollectionPredicate.MemberPredicate> predicates, IHeroRelationshipContext rel) { throw new System.NotImplementedException(); }


		// RVA: 0x45E8B28 Offset: 0x45E8B28 VA: 0x45E8B28
		public static bool TryParseFilteredCountKey(string key, out string collection, out string property, out string op, out string value) { throw new System.NotImplementedException(); }


		// RVA: 0x45E80D0 Offset: 0x45E80D0 VA: 0x45E80D0
		public static bool TryParsePredicate(string body, out string property, out string op, out string value) { throw new System.NotImplementedException(); }


		// RVA: 0x45E8CEC Offset: 0x45E8CEC VA: 0x45E8CEC
		private static bool TryParsePredicateBody(string body, out string property, out string op, out string value) { throw new System.NotImplementedException(); }


		// RVA: 0x45E8EAC Offset: 0x45E8EAC VA: 0x45E8EAC
		public static int CountMatching(GenesisFeatureContainer container, GenesisEntityContainer entities, string collection, string property, string op, string value, IHeroRelationshipContext rel) { throw new System.NotImplementedException(); }


		// RVA: 0x45E90BC Offset: 0x45E90BC VA: 0x45E90BC
		public static int CountMatchingIds(GenesisEntityContainer entities, List<string> ids, string property, string op, string value, IHeroRelationshipContext rel) { throw new System.NotImplementedException(); }


		// RVA: 0x45E916C Offset: 0x45E916C VA: 0x45E916C
		public static List<string> FilterMatchingIds(GenesisEntityContainer entities, List<string> ids, string property, string op, string value, IHeroRelationshipContext rel) { throw new System.NotImplementedException(); }


		// RVA: 0x45E9480 Offset: 0x45E9480 VA: 0x45E9480
		public static string TryResolveFilteredCount(GenesisFeatureContainer container, string key, IHeroRelationshipContext rel) { throw new System.NotImplementedException(); }


		// RVA: 0x45E9798 Offset: 0x45E9798 VA: 0x45E9798
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
