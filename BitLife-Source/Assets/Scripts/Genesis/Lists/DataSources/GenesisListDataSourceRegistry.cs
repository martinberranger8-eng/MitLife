namespace Genesis.Lists.DataSources
{
	public static class GenesisListDataSourceRegistry // TypeDefIndex: 6387
	{
		// Fields
		private static readonly Dictionary<string, IGenesisListDataSourceProvider> Providers; // 0x0

		// Methods

		// RVA: 0x4572D70 Offset: 0x4572D70 VA: 0x4572D70
		public static void RegisterProvider(string key, IGenesisListDataSourceProvider provider) { throw new System.NotImplementedException(); }


		// RVA: 0x4573A4C Offset: 0x4573A4C VA: 0x4573A4C
		public static bool TryGetProvider(string key, out IGenesisListDataSourceProvider provider) { throw new System.NotImplementedException(); }


		// RVA: 0x4573B08 Offset: 0x4573B08 VA: 0x4573B08
		public static bool TryResolveProvider(string dataSource, out IGenesisListDataSourceProvider provider) { throw new System.NotImplementedException(); }


		// RVA: 0x4573C3C Offset: 0x4573C3C VA: 0x4573C3C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
