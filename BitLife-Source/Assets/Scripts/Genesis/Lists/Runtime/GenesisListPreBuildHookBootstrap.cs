namespace Genesis.Lists.Runtime
{
	internal static class GenesisListPreBuildHookBootstrap // TypeDefIndex: 6361
	{
		// Fields
		private static bool _initialized; // 0x0

		// Methods

		[RuntimeInitializeOnLoadMethod(4)]
		// RVA: 0x456E694 Offset: 0x456E694 VA: 0x456E694
		private static void RuntimeInitialize() { throw new System.NotImplementedException(); }


		// RVA: 0x456E698 Offset: 0x456E698 VA: 0x456E698
		internal static void EnsureInitialized() { throw new System.NotImplementedException(); }


		// RVA: 0x456EE1C Offset: 0x456EE1C VA: 0x456EE1C
		private static IEnumerable<GenesisListPreBuildHookBootstrap.GenesisListPreBuildHookRegistration> DiscoverHooks() { throw new System.NotImplementedException(); }


		// RVA: 0x456EEC0 Offset: 0x456EEC0 VA: 0x456EEC0
		private static bool TryCreateDelegate(MethodInfo method, out Action<GenesisListDefinition, ScenarioController> hook) { throw new System.NotImplementedException(); }

	}

}
