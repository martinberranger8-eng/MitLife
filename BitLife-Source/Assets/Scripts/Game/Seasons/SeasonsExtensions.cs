namespace Game.Seasons
{
	[Extension]
	public static class SeasonsExtensions // TypeDefIndex: 8498
	{
		// Fields
		private static Dictionary<ObjectiveType, string> ObjectiveTypeToId; // 0x0
		private static Dictionary<string, ObjectiveType> ObjectiveIdToType; // 0x8
		private static Dictionary<CommunityGoalType, string> CommunityGoalTypeToId; // 0x10
		private static Dictionary<SeasonsItemType, BitLifeUIClicks> SeasonsItemTypeToBitLifeUIClicks; // 0x18
		private static Dictionary<STREAK_STATUS, BitLifeUIClicks> StreakStatusToBitLifeUIClicks; // 0x20

		// Methods

		[Extension]
		// RVA: 0x49D4388 Offset: 0x49D4388 VA: 0x49D4388
		public static string ToObjectiveId(ObjectiveType self) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x49D442C Offset: 0x49D442C VA: 0x49D442C
		public static bool TryGetObjectiveType(string self, out ObjectiveType objectiveType) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x49D44D8 Offset: 0x49D44D8 VA: 0x49D44D8
		public static string ToCommunityGoalId(CommunityGoalType self) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x49D457C Offset: 0x49D457C VA: 0x49D457C
		public static BitLifeUIClicks ToBitLifeUIClicks(SeasonsItemType type) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x49D4620 Offset: 0x49D4620 VA: 0x49D4620
		public static BitLifeUIClicks ToBitLifeUIClicks(STREAK_STATUS type) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x49D46C4 Offset: 0x49D46C4 VA: 0x49D46C4
		public static string DisplayTime(TimeSpan self) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x49D4AD0 Offset: 0x49D4AD0 VA: 0x49D4AD0
		public static string DebugDisplayTime(TimeSpan self) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x49D4CB8 Offset: 0x49D4CB8 VA: 0x49D4CB8
		public static TimeSpan Max(TimeSpan self, TimeSpan value) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x49D4D30 Offset: 0x49D4D30 VA: 0x49D4D30
		public static TimeSpan Min(TimeSpan self, TimeSpan value) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x49D4DA8 Offset: 0x49D4DA8 VA: 0x49D4DA8
		public static string ToIso8601UtcString(DateTime dateTime) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x49D4E68 Offset: 0x49D4E68 VA: 0x49D4E68
		public static DateTime FromIso8601UtcString(string isoString) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x49D4F58 Offset: 0x49D4F58 VA: 0x49D4F58
		public static Texture2D CombineSpritesLeftToRight(IEnumerable<Sprite> self, int horizontalPadding = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x49D5748 Offset: 0x49D5748 VA: 0x49D5748
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
