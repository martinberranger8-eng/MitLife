namespace Genesis.Services
{
	public static class GenesisMurderRecord // TypeDefIndex: 6468
	{
		// Fields
		public const string VictimIdKey = "murder_victim_id";
		public const string VictimCollectionsKey = "murder_victim_collections";
		private const char CollectionsSeparator = '\x7c';

		// Methods

		// RVA: 0x459C784 Offset: 0x459C784 VA: 0x459C784
		public static void Record(SimPerson victim) { throw new System.NotImplementedException(); }


		// RVA: 0x459D5D8 Offset: 0x459D5D8 VA: 0x459D5D8
		private static bool IsRegisteredOriginal(SimPerson victim, string id, Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x459D078 Offset: 0x459D078 VA: 0x459D078
		private static string ResolveVictimId(SimPerson victim, Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x459D160 Offset: 0x459D160 VA: 0x459D160
		private static string ResolveVictimCollections(string id, Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x459D798 Offset: 0x459D798 VA: 0x459D798
		public static string GetVictimId() { throw new System.NotImplementedException(); }


		// RVA: 0x459D988 Offset: 0x459D988 VA: 0x459D988
		public static string GetRecordedCollections() { throw new System.NotImplementedException(); }


		// RVA: 0x459C6A0 Offset: 0x459C6A0 VA: 0x459C6A0
		public static bool IsVictimInCollection(string containerDotCollection) { throw new System.NotImplementedException(); }


		// RVA: 0x459D8BC Offset: 0x459D8BC VA: 0x459D8BC
		private static string ReadString(string key) { throw new System.NotImplementedException(); }

	}

}
