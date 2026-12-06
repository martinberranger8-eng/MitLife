namespace Genesis.FeatureContainers
{
	public static class GenesisEntityPredicate // TypeDefIndex: 6578
	{
		// Fields
		public static readonly string[] TwoCharOps; // 0x0
		public static readonly char[] OneCharOps; // 0x8

		// Methods

		// RVA: 0x45EB128 Offset: 0x45EB128 VA: 0x45EB128
		internal static bool MatchesOriginalObjectConstraints(Life life, GenesisDataEntity target, string containerId, string sourceCollection, IList<string> referenceKeys, IList<string> collectionKeys) { throw new System.NotImplementedException(); }


		// RVA: 0x45EC0C4 Offset: 0x45EC0C4 VA: 0x45EC0C4
		internal static bool TryParseObjectConstraintNames(string value, out List<string> names) { throw new System.NotImplementedException(); }


		// RVA: 0x45EB688 Offset: 0x45EB688 VA: 0x45EB688
		private static bool AreObjectConstraintNames(IList<string> names) { throw new System.NotImplementedException(); }


		// RVA: 0x45EB55C Offset: 0x45EB55C VA: 0x45EB55C
		private static bool IsObjectConstraintName(string name) { throw new System.NotImplementedException(); }


		// RVA: 0x45EBB00 Offset: 0x45EBB00 VA: 0x45EBB00
		private static bool HasOriginalObjectMembership(GenesisFeatureContainer owner, string collection, string id) { throw new System.NotImplementedException(); }


		// RVA: 0x45EC30C Offset: 0x45EC30C VA: 0x45EC30C
		public static bool TryParse(string predicate, out string property, out string op, out string value) { throw new System.NotImplementedException(); }


		// RVA: 0x45EC6D4 Offset: 0x45EC6D4 VA: 0x45EC6D4
		public static bool IsNumericOp(string op) { throw new System.NotImplementedException(); }


		// RVA: 0x45EC7B8 Offset: 0x45EC7B8 VA: 0x45EC7B8
		public static string ReadProperty(IGenesisEntity entity, string property, bool resolveNativeRelationshipKeys, IHeroRelationshipContext rel) { throw new System.NotImplementedException(); }


		// RVA: 0x45E84A4 Offset: 0x45E84A4 VA: 0x45E84A4
		public static bool Matches(IGenesisEntity entity, string property, string op, string rawValue, bool valueIsNumeric, double numericValue, bool resolveNativeRelationshipKeys, IHeroRelationshipContext rel) { throw new System.NotImplementedException(); }


		// RVA: 0x45ECBF8 Offset: 0x45ECBF8 VA: 0x45ECBF8
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
