namespace Genesis.Entities.Bridge
{
	public static class GenesisBridgeNativeOperations // TypeDefIndex: 6709
	{
		// Fields
		public const string FormerJobTitleKey = "former_job_title";
		public const string FormerEmployerKey = "former_employer";
		private static readonly int[] JobEndDestinyEventTypes; // 0x0
		public const string CureAllToken = "all";
		public const string PromotionResultKey = "promotion_result";
		public const string PromotionLastAgeKey = "promotion_last_age";
		public const string HeroPromotionResultKey = "HeroPromotionResult";
		public const string HeroPromotionLastAgeKey = "HeroPromotionLastAge";
		public const string AppearanceAgeResultKey = "appearance_age_result";
		public const string AppearanceAgeOffsetKey = "appearance_age_offset";
		public const string AppearanceAgeExpiresAtKey = "appearance_age_expires_at";
		public const string HeroAppearanceAgeResultKey = "HeroAppearanceAgeResult";
		public const string HeroAppearanceAgeOffsetKey = "HeroAppearanceAgeOffset";
		public const string HeroAppearanceAgeExpiresAtKey = "HeroAppearanceAgeExpiresAt";
		public const string FireResultKey = "fire_result";
		public const string JobFeedbackReceiptIdKey = "job_feedback_receipt_id";
		public const string JobFeedbackReceiptKindKey = "job_feedback_receipt_kind";
		public const string JobFeedbackShownIdKey = "job_feedback_shown_id";
		public const string JobFeedbackBodyKey = "job_feedback_body";

		// Methods

		// RVA: 0x4647DDC Offset: 0x4647DDC VA: 0x4647DDC
		public static GenesisBridgeWriteSurface.WriteResult Kill(GenesisEntityContainer container, GenesisPersonBridgeStore bridgeStore, string handle, int cause) { throw new System.NotImplementedException(); }


		// RVA: 0x4648170 Offset: 0x4648170 VA: 0x4648170
		public static GenesisBridgeWriteSurface.WriteResult Injure(GenesisEntityContainer container, GenesisPersonBridgeStore bridgeStore, string handle, int severity) { throw new System.NotImplementedException(); }


		// RVA: 0x4648270 Offset: 0x4648270 VA: 0x4648270
		public static GenesisBridgeWriteSurface.WriteResult GiveDisease(GenesisEntityContainer container, GenesisPersonBridgeStore bridgeStore, string handle, string diseaseId, bool diagnosedImmediately) { throw new System.NotImplementedException(); }


		// RVA: 0x4648344 Offset: 0x4648344 VA: 0x4648344
		public static GenesisBridgeWriteSurface.WriteResult GiveDiseaseToPerson(SimPerson person, string diseaseId, bool diagnosedImmediately) { throw new System.NotImplementedException(); }


		// RVA: 0x46486DC Offset: 0x46486DC VA: 0x46486DC
		public static bool CountAddableEffects(SimPerson person, string effectToken, out int remaining) { throw new System.NotImplementedException(); }


		// RVA: 0x4648B48 Offset: 0x4648B48 VA: 0x4648B48
		public static GenesisBridgeWriteSurface.WriteResult CureDisease(GenesisEntityContainer container, GenesisPersonBridgeStore bridgeStore, string handle, string diseaseId) { throw new System.NotImplementedException(); }


		// RVA: 0x4648C20 Offset: 0x4648C20 VA: 0x4648C20
		public static GenesisBridgeWriteSurface.WriteResult CureDiseaseForPerson(SimPerson person, string diseaseId) { throw new System.NotImplementedException(); }


		// RVA: 0x46493C0 Offset: 0x46493C0 VA: 0x46493C0
		public static GenesisBridgeWriteSurface.WriteResult CureDiseaseInstanceForPerson(SimPerson person, SimDisease selected) { throw new System.NotImplementedException(); }


		// RVA: 0x4649840 Offset: 0x4649840 VA: 0x4649840
		public static GenesisBridgeWriteSurface.WriteResult GiveAddiction(GenesisEntityContainer container, GenesisPersonBridgeStore bridgeStore, string handle, string substanceId) { throw new System.NotImplementedException(); }


		// RVA: 0x4649A74 Offset: 0x4649A74 VA: 0x4649A74
		public static GenesisBridgeWriteSurface.WriteResult GiveAddictionToHero(SimHero hero, string substanceId) { throw new System.NotImplementedException(); }


		// RVA: 0x4649BE4 Offset: 0x4649BE4 VA: 0x4649BE4
		public static GenesisBridgeWriteSurface.WriteResult Fire(GenesisEntityContainer container, GenesisPersonBridgeStore bridgeStore, string handle, int terminationType) { throw new System.NotImplementedException(); }


		// RVA: 0x464A024 Offset: 0x464A024 VA: 0x464A024
		private static GenesisBridgeWriteSurface.WriteResult FireBridgedNpc(GenesisPersonBridge bridge, SimPerson person) { throw new System.NotImplementedException(); }


		// RVA: 0x464A1A4 Offset: 0x464A1A4 VA: 0x464A1A4
		private static bool ScriptHoldsAJob(SimThirdPersonScript script) { throw new System.NotImplementedException(); }


		// RVA: 0x464A53C Offset: 0x464A53C VA: 0x464A53C
		private static bool TrySaveFormerJobFailClosed(GenesisPersonBridge bridge, string title, string employer, out GenesisBridgeWriteSurface.WriteResult rejection) { throw new System.NotImplementedException(); }


		// RVA: 0x464AA30 Offset: 0x464AA30 VA: 0x464AA30
		private static void RestoreSidecarField(GenesisPersonBridge bridge, string key, bool existedBefore, string priorValue) { throw new System.NotImplementedException(); }


		// RVA: 0x4649F2C Offset: 0x4649F2C VA: 0x4649F2C
		public static GenesisBridgeWriteSurface.WriteResult FireHero(SimHero hero, int terminationType = 2) { throw new System.NotImplementedException(); }

		// RVA: 0x464A1CC Offset: 0x464A1CC VA: 0x464A1CC
		private static void CaptureFormerJob(SimPerson person, out string title, out string employer) { throw new System.NotImplementedException(); }


		// RVA: 0x464AA74 Offset: 0x464AA74 VA: 0x464AA74
		private static string SafeRead(Func<string> read) { throw new System.NotImplementedException(); }


		// RVA: 0x464AB44 Offset: 0x464AB44 VA: 0x464AB44
		private static bool HasText(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x464A78C Offset: 0x464A78C VA: 0x464A78C
		private static void EndNativeEmployment(SimThirdPersonScript script) { throw new System.NotImplementedException(); }


		// RVA: 0x464AB60 Offset: 0x464AB60 VA: 0x464AB60
		public static GenesisBridgeWriteSurface.WriteResult ChangeDatingState(GenesisEntityContainer container, GenesisPersonBridgeStore bridgeStore, string handle, bool towardHero) { throw new System.NotImplementedException(); }


		// RVA: 0x464AD34 Offset: 0x464AD34 VA: 0x464AD34
		public static string GetPromotionState(SimPerson person, GenesisPersonBridge bridge, int cooldown = 2) { throw new System.NotImplementedException(); }

		// RVA: 0x464B030 Offset: 0x464B030 VA: 0x464B030
		public static GenesisBridgeWriteSurface.WriteResult PromoteNpc(GenesisEntityContainer container, GenesisPersonBridgeStore store, string handle, int cooldown = 2) { throw new System.NotImplementedException(); }

		// RVA: 0x464B8C4 Offset: 0x464B8C4 VA: 0x464B8C4
		public static string GetHeroPromotionState(SimHero hero, int cooldown = 2) { throw new System.NotImplementedException(); }

		// RVA: 0x464BBC4 Offset: 0x464BBC4 VA: 0x464BBC4
		public static GenesisBridgeWriteSurface.WriteResult PromoteHero(SimHero hero, int cooldown = 2) { throw new System.NotImplementedException(); }

		// RVA: 0x464C17C Offset: 0x464C17C VA: 0x464C17C
		public static Nullable<bool> WillDieWithinYears(SimPerson person, int years) { throw new System.NotImplementedException(); }


		// RVA: 0x464C2A0 Offset: 0x464C2A0 VA: 0x464C2A0
		public static GenesisBridgeWriteSurface.WriteResult ApplyAppearanceAge(GenesisEntityContainer container, GenesisPersonBridgeStore store, string handle, int offset, int duration = 1) { throw new System.NotImplementedException(); }

		// RVA: 0x464C5EC Offset: 0x464C5EC VA: 0x464C5EC
		public static GenesisBridgeWriteSurface.WriteResult ApplyHeroAppearanceAge(SimPerson person, int offset, int duration = 1) { throw new System.NotImplementedException(); }

		// RVA: 0x464C994 Offset: 0x464C994 VA: 0x464C994
		public static int ResolveAppearanceAge(SimPerson person, int nativeVisibleAge) { throw new System.NotImplementedException(); }


		// RVA: 0x464CD9C Offset: 0x464CD9C VA: 0x464CD9C
		public static GenesisBridgeWriteSurface.WriteResult FireNpcAttempt(GenesisEntityContainer container, GenesisPersonBridgeStore store, string handle) { throw new System.NotImplementedException(); }


		// RVA: 0x464D078 Offset: 0x464D078 VA: 0x464D078
		public static string GetFireAttemptState(SimPerson person) { throw new System.NotImplementedException(); }


		// RVA: 0x464B444 Offset: 0x464B444 VA: 0x464B444
		private static bool TryResolveCurrentNpc(GenesisEntityContainer container, GenesisPersonBridgeStore store, string handle, out GenesisPersonBridge bridge, out GenesisBridgeWriteSurface.WriteResult rejection) { throw new System.NotImplementedException(); }


		// RVA: 0x464B644 Offset: 0x464B644 VA: 0x464B644
		private static GenesisBridgeWriteSurface.WriteResult TryWriteSidecarFields(GenesisPersonBridge bridge, Dictionary<string, string> values) { throw new System.NotImplementedException(); }


		// RVA: 0x464D25C Offset: 0x464D25C VA: 0x464D25C
		public static GenesisBridgeWriteSurface.WriteResult AdjustStat(GenesisEntityContainer container, GenesisPersonBridgeStore bridgeStore, string handle, string statToken, int delta) { throw new System.NotImplementedException(); }


		// RVA: 0x464D540 Offset: 0x464D540 VA: 0x464D540
		public static GenesisBridgeWriteSurface.WriteResult SetStat(GenesisEntityContainer container, GenesisPersonBridgeStore bridgeStore, string handle, string statToken, int value) { throw new System.NotImplementedException(); }


		// RVA: 0x464D76C Offset: 0x464D76C VA: 0x464D76C
		public static bool TryReadStat(GenesisEntityContainer container, GenesisPersonBridgeStore bridgeStore, string handle, string statToken, out double value) { throw new System.NotImplementedException(); }


		// RVA: 0x464D9F8 Offset: 0x464D9F8 VA: 0x464D9F8
		public static GenesisBridgeWriteSurface.WriteResult AdjustStatOnHero(SimPerson hero, string statToken, int delta) { throw new System.NotImplementedException(); }


		// RVA: 0x464DDB8 Offset: 0x464DDB8 VA: 0x464DDB8
		public static GenesisBridgeWriteSurface.WriteResult SetStatOnHero(SimPerson hero, string statToken, int value) { throw new System.NotImplementedException(); }


		// RVA: 0x464DF10 Offset: 0x464DF10 VA: 0x464DF10
		public static bool TryReadStatOnHero(SimPerson hero, string statToken, out double value) { throw new System.NotImplementedException(); }


		// RVA: 0x464D43C Offset: 0x464D43C VA: 0x464D43C
		internal static bool TryValidateStat(GenesisPersonBridge bridge, string statToken, out GenesisBridgeStatFields.StatNativeBinding binding, out GenesisBridgeWriteSurface.WriteResult rejection) { throw new System.NotImplementedException(); }


		// RVA: 0x464DB08 Offset: 0x464DB08 VA: 0x464DB08
		internal static bool TryValidateStatForPerson(SimPerson person, string statToken, out GenesisBridgeStatFields.StatNativeBinding binding, out GenesisBridgeWriteSurface.WriteResult rejection) { throw new System.NotImplementedException(); }


		// RVA: 0x4648608 Offset: 0x4648608 VA: 0x4648608
		private static bool IsCurrentHero(SimPerson person, out SimHero hero) { throw new System.NotImplementedException(); }


		// RVA: 0x4647FF0 Offset: 0x4647FF0 VA: 0x4647FF0
		private static bool TryResolvePerson(GenesisEntityContainer container, GenesisPersonBridgeStore bridgeStore, string handle, out SimPerson person, out GenesisBridgeWriteSurface.WriteResult rejection) { throw new System.NotImplementedException(); }


		// RVA: 0x4649918 Offset: 0x4649918 VA: 0x4649918
		private static bool TryResolveHero(GenesisEntityContainer container, GenesisPersonBridgeStore bridgeStore, string handle, out SimHero hero, out GenesisBridgeWriteSurface.WriteResult rejection) { throw new System.NotImplementedException(); }


		// RVA: 0x464E004 Offset: 0x464E004 VA: 0x464E004
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
