namespace Game.Util
{
	[NullableContext(1)]
	[Nullable(0)]
	public static class PlayerPrefUtils // TypeDefIndex: 8407
	{
		// Methods

		// RVA: 0x498F714 Offset: 0x498F714 VA: 0x498F714
		public static void SaveBoolOverride(string key, Nullable<bool> value) { throw new System.NotImplementedException(); }


		// RVA: 0x498F8A0 Offset: 0x498F8A0 VA: 0x498F8A0
		public static bool TryGetBoolOverride(string key, out bool value) { throw new System.NotImplementedException(); }


		[NullableContext(0)]
		// RVA: -1 Offset: -1
		public static bool TryGetPlayerPrefsProviderOverride<T>(string playerPrefsKey, out T provider) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x57B10F8 Offset: 0x57B10F8 VA: 0x57B10F8
		|-PlayerPrefUtils.TryGetPlayerPrefsProviderOverride<Int32Enum>
		|
		|-RVA: 0x57B1284 Offset: 0x57B1284 VA: 0x57B1284
		|-PlayerPrefUtils.TryGetPlayerPrefsProviderOverride<__Il2CppFullySharedGenericStructType>
		*/

		// RVA: 0x498F9D4 Offset: 0x498F9D4 VA: 0x498F9D4
		public static bool TryGetPlayerPrefsProviderOverride(string playerPrefsKey, out string provider) { throw new System.NotImplementedException(); }


		// RVA: 0x498FB24 Offset: 0x498FB24 VA: 0x498FB24
		public static void SaveProviderToPlayerPrefs(string key, string provider) { throw new System.NotImplementedException(); }

	}

}
