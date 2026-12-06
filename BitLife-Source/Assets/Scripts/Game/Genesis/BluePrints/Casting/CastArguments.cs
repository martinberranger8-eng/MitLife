namespace Game.Genesis.BluePrints.Casting
{
	public static class CastArguments // TypeDefIndex: 8381
	{
		// Fields
		private static readonly Regex ItemIdPattern; // 0x0
		private const string TargetPrefix = "target=";
		private const string KindPrefix = "kind=";
		private const string RewardedVideoPrefix = "rv=";
		private const string ChaosDeathPrefix = "chaos_death=";
		private const string RetortPrefix = "retort=";

		// Methods

		// RVA: 0x49849F4 Offset: 0x49849F4 VA: 0x49849F4
		public static CastArguments.Result Parse(string raw) { throw new System.NotImplementedException(); }


		// RVA: 0x49853B4 Offset: 0x49853B4 VA: 0x49853B4
		private static bool TryParseKind(string value, out CastKindArg kind, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x49851E8 Offset: 0x49851E8 VA: 0x49851E8
		private static bool StartsWithIgnoreCase(string s, string prefix) { throw new System.NotImplementedException(); }


		// RVA: 0x4985264 Offset: 0x4985264 VA: 0x4985264
		private static string RejoinFrom(string[] segments, int startSegment) { throw new System.NotImplementedException(); }


		// RVA: 0x498550C Offset: 0x498550C VA: 0x498550C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
