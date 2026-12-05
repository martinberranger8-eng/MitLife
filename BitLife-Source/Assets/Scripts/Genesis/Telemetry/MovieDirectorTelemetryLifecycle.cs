namespace Genesis.Telemetry
{
	public static class MovieDirectorTelemetryLifecycle // TypeDefIndex: 6280
	{
		// Fields
		public const string ProjectAbandonedEventName = "BitLife_MovieDirectorProjectAbandoned";
		private const string ContainerId = "movie_director";
		private const string ActiveFilmCollection = "my_film";
		private const string FilmographyCollection = "filmography";
		private const string FilmEntityType = "movieDirector_film";
		private static readonly string[] CastFilledKeys; // 0x0

		// Methods

		// RVA: 0x45480D0 Offset: 0x45480D0 VA: 0x45480D0
		public static void EmitProjectAbandonedForLifeEnd(Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x4548368 Offset: 0x4548368 VA: 0x4548368
		public static bool TryBuildProjectAbandonedPayload(Life life, out Dictionary<string, string> payload) { throw new System.NotImplementedException(); }


		// RVA: 0x4548CB0 Offset: 0x4548CB0 VA: 0x4548CB0
		public static string GetCurrentLifeIsMovieDirectorValue(Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x4548A90 Offset: 0x4548A90 VA: 0x4548A90
		private static string ResolvePhase(Life life, GenesisFeatureContainer container) { throw new System.NotImplementedException(); }


		// RVA: 0x45487BC Offset: 0x45487BC VA: 0x45487BC
		private static bool ReadPersistentBool(Life life, GenesisFeatureContainer container, string key) { throw new System.NotImplementedException(); }


		// RVA: 0x45488D8 Offset: 0x45488D8 VA: 0x45488D8
		private static int ReadPersistentInt(Life life, GenesisFeatureContainer container, string key) { throw new System.NotImplementedException(); }


		// RVA: 0x4548F04 Offset: 0x4548F04 VA: 0x4548F04
		private static bool TryGetGenesisValue(Life life, string key, out object value) { throw new System.NotImplementedException(); }


		// RVA: 0x4549154 Offset: 0x4549154 VA: 0x4549154
		private static bool TryConvertBool(object value, out bool converted) { throw new System.NotImplementedException(); }


		// RVA: 0x454930C Offset: 0x454930C VA: 0x454930C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
