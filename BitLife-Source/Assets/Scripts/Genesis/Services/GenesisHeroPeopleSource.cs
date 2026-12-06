namespace Genesis.Services
{
	public static class GenesisHeroPeopleSource // TypeDefIndex: 6461
	{
		// Fields
		public const string DataSourceKey = "hero_people";
		public const string ChildrenDataSourceKey = "hero_children";
		public const int MinimumTargetableAge = 2;

		// Methods

		// RVA: 0x4597760 Offset: 0x4597760 VA: 0x4597760
		public static bool IsCurrentLivingChild(SimPerson person) { throw new System.NotImplementedException(); }


		// RVA: 0x4597A58 Offset: 0x4597A58 VA: 0x4597A58
		public static List<SimPerson> CollectLivingChildren() { throw new System.NotImplementedException(); }


		// RVA: 0x4597E68 Offset: 0x4597E68 VA: 0x4597E68
		public static bool IsDead(SimPerson person) { throw new System.NotImplementedException(); }


		// RVA: 0x4597E88 Offset: 0x4597E88 VA: 0x4597E88
		public static bool IsBaby(SimPerson person) { throw new System.NotImplementedException(); }


		// RVA: 0x4597E9C Offset: 0x4597E9C VA: 0x4597E9C
		public static List<SimPerson> CollectPeopleWithMenu() { throw new System.NotImplementedException(); }


		// RVA: 0x4598404 Offset: 0x4598404 VA: 0x4598404
		private static IEnumerable<SimPerson> EnumerateRelationshipMenuPeople(Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x45984B8 Offset: 0x45984B8 VA: 0x45984B8
		private static SimPerson SafeParent(SimParent parent) { throw new System.NotImplementedException(); }


		// RVA: 0x45984CC Offset: 0x45984CC VA: 0x45984CC
		private static IEnumerable<SimPerson> EnumerateArray(IEnumerable source) { throw new System.NotImplementedException(); }

	}

}
