namespace Genesis.Lists.DataSources
{
	internal static class GenesisListDataSourceBootstrap // TypeDefIndex: 6386
	{
		// Fields
		private static bool _initialized; // 0x0

		// Methods

		[RuntimeInitializeOnLoadMethod(4)]
		// RVA: 0x45729AC Offset: 0x45729AC VA: 0x45729AC
		private static void RuntimeInitialize() { throw new System.NotImplementedException(); }

		// RVA: 0x4572D00 Offset: 0x4572D00 VA: 0x4572D00
		internal static void EnsureInitialized() { throw new System.NotImplementedException(); }

		// RVA: 0x45729B0 Offset: 0x45729B0 VA: 0x45729B0
		private static void Initialize() { throw new System.NotImplementedException(); }

		// RVA: 0x4572D04 Offset: 0x4572D04 VA: 0x4572D04
		private static IEnumerable<ValueTuple<string, IGenesisListDataSourceProvider>> DiscoverAnnotatedProviders() { throw new System.NotImplementedException(); }

		// RVA: 0x4572EB8 Offset: 0x4572EB8 VA: 0x4572EB8
		private static bool TryCreateProviderInstance(Type type, out IGenesisListDataSourceProvider provider) { throw new System.NotImplementedException(); }
	}

}
