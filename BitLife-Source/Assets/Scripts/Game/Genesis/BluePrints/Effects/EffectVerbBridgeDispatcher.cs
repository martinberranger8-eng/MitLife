namespace Game.Genesis.BluePrints.Effects
{
	public static class EffectVerbBridgeDispatcher // TypeDefIndex: 8367
	{
		// Fields
		public const string NpcAddictionKeyPrefix = "magicmode.addiction.";
		private const int HurtMinor = 10;
		private const int HurtMajor = 30;
		private const int HurtSevere = 60;
		private const DEATH_TYPE DefaultKillCause = 3;
		private const JOB_TERMINATION_TYPE DefaultTermination = 2;
		private static readonly Dictionary<string, EffectVerbBridgeDispatcher.VerbBinding> Tier1; // 0x0
		private const string RandomIdToken = "random";
		private const string CureOneToken = "one";

		// Properties
		private static GenesisEntityContainer Container { get; }
		private static GenesisPersonBridgeStore Store { get; }

		// Methods

		// RVA: 0x497A3F8 Offset: 0x497A3F8 VA: 0x497A3F8
		private static GenesisEntityContainer get_Container() { throw new System.NotImplementedException(); }


		// RVA: 0x497A464 Offset: 0x497A464 VA: 0x497A464
		private static GenesisPersonBridgeStore get_Store() { throw new System.NotImplementedException(); }


		// RVA: 0x497A4D0 Offset: 0x497A4D0 VA: 0x497A4D0
		public static bool IsTier1Verb(EffectToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x497A7FC Offset: 0x497A7FC VA: 0x497A7FC
		public static bool TryValidate(EffectToken token, IGenesisEntity focus, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x497AE74 Offset: 0x497AE74 VA: 0x497AE74
		public static GenesisBridgeWriteSurface.WriteResult Execute(EffectToken token, IGenesisEntity focus) { throw new System.NotImplementedException(); }


		// RVA: 0x497B128 Offset: 0x497B128 VA: 0x497B128
		internal static bool TryValidateNpcOriginKill(EffectToken token, EffectTarget target, GenesisActorEffectContext source, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x497B71C Offset: 0x497B71C VA: 0x497B71C
		internal static GenesisBridgeWriteSurface.WriteResult ExecuteNpcOriginKill(EffectToken token, EffectTarget target, GenesisActorEffectContext source) { throw new System.NotImplementedException(); }


		// RVA: 0x497BA94 Offset: 0x497BA94 VA: 0x497BA94
		public static bool TryValidate(EffectToken token, EffectTarget target, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x497C268 Offset: 0x497C268 VA: 0x497C268
		public static GenesisBridgeWriteSurface.WriteResult Execute(EffectToken token, EffectTarget target) { throw new System.NotImplementedException(); }


		// RVA: 0x497C2E4 Offset: 0x497C2E4 VA: 0x497C2E4
		public static GenesisBridgeWriteSurface.WriteResult Execute(EffectToken token, EffectTarget target, EffectResultRecord report) { throw new System.NotImplementedException(); }


		// RVA: 0x497C744 Offset: 0x497C744 VA: 0x497C744
		private static GenesisBridgeWriteSurface.WriteResult ExecuteDispatch(EffectToken token, EffectTarget target) { throw new System.NotImplementedException(); }


		// RVA: 0x497C3C0 Offset: 0x497C3C0 VA: 0x497C3C0
		private static bool IsReportingVerb(EffectToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x497C478 Offset: 0x497C478 VA: 0x497C478
		private static GenesisBridgeWriteSurface.WriteResult ExecuteReporting(EffectToken token, EffectTarget target, EffectResultRecord report) { throw new System.NotImplementedException(); }


		// RVA: 0x497DC14 Offset: 0x497DC14 VA: 0x497DC14
		private static SimPerson ResolveTargetPerson(EffectTarget target) { throw new System.NotImplementedException(); }


		// RVA: 0x497DCB4 Offset: 0x497DCB4 VA: 0x497DCB4
		private static GenesisBridgeWriteSurface.WriteResult ExecuteGiveDisease(EffectToken token, SimPerson person, EffectResultRecord report) { throw new System.NotImplementedException(); }


		// RVA: 0x497DE20 Offset: 0x497DE20 VA: 0x497DE20
		private static GenesisBridgeWriteSurface.WriteResult ExecuteCureDisease(EffectToken token, SimPerson person, EffectResultRecord report) { throw new System.NotImplementedException(); }


		// RVA: 0x497E420 Offset: 0x497E420 VA: 0x497E420
		private static GenesisBridgeWriteSurface.WriteResult ExecuteAddiction(EffectToken token, EffectTarget target, SimPerson person, EffectResultRecord report) { throw new System.NotImplementedException(); }


		// RVA: 0x4980640 Offset: 0x4980640 VA: 0x4980640
		public static bool NpcHasAddiction(GenesisPersonBridge bridge, string substanceName) { throw new System.NotImplementedException(); }


		// RVA: 0x4980744 Offset: 0x4980744 VA: 0x4980744
		private static string NpcAddictionKey(string substanceName) { throw new System.NotImplementedException(); }


		// RVA: 0x4980050 Offset: 0x4980050 VA: 0x4980050
		private static string ResolveSubstanceNameForNpc(string id, GenesisPersonBridge bridge, out bool noneLeft) { throw new System.NotImplementedException(); }


		// RVA: 0x497FA0C Offset: 0x497FA0C VA: 0x497FA0C
		private static bool IsHeroTarget(EffectTarget target, SimPerson person) { throw new System.NotImplementedException(); }


		// RVA: 0x497E908 Offset: 0x497E908 VA: 0x497E908
		private static string ResolveDiseaseNameForPerson(string id, SimPerson person, out bool noneLeft) { throw new System.NotImplementedException(); }


		// RVA: 0x49807B8 Offset: 0x49807B8 VA: 0x49807B8
		private static HashSet<string> CarriedDiseaseNames(SimPerson person) { throw new System.NotImplementedException(); }


		// RVA: 0x497F204 Offset: 0x497F204 VA: 0x497F204
		private static IEnumerable DiseaseListFor(SimPerson person) { throw new System.NotImplementedException(); }


		// RVA: 0x497EE88 Offset: 0x497EE88 VA: 0x497EE88
		private static string DescribeCarriedDisease(SimPerson person, string diseaseName) { throw new System.NotImplementedException(); }


		// RVA: 0x497F350 Offset: 0x497F350 VA: 0x497F350
		private static List<string> CaptureCuredDescriptions(SimPerson person, string scope) { throw new System.NotImplementedException(); }


		// RVA: 0x497FA94 Offset: 0x497FA94 VA: 0x497FA94
		private static string ResolveSubstanceNameForHero(string id, SimHero hero, out bool noneLeft) { throw new System.NotImplementedException(); }


		// RVA: 0x4980BF0 Offset: 0x4980BF0 VA: 0x4980BF0
		private static HashSet<string> HeroAddictedSubstanceNames() { throw new System.NotImplementedException(); }


		// RVA: 0x497FF94 Offset: 0x497FF94 VA: 0x497FF94
		private static string SubstanceDisplayName(string substanceId) { throw new System.NotImplementedException(); }


		// RVA: 0x497F7BC Offset: 0x497F7BC VA: 0x497F7BC
		private static string ToEnglishList(List<string> names) { throw new System.NotImplementedException(); }


		// RVA: 0x497ACB0 Offset: 0x497ACB0 VA: 0x497ACB0
		private static string ValidateTarget(EffectTargetClass targetClass, IGenesisEntity focus) { throw new System.NotImplementedException(); }


		// RVA: 0x497A5CC Offset: 0x497A5CC VA: 0x497A5CC
		private static bool IsDatingMode(EffectToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x497B320 Offset: 0x497B320 VA: 0x497B320
		private static string TryBindKillCause(EffectToken token, out int cause) { throw new System.NotImplementedException(); }


		// RVA: 0x498101C Offset: 0x498101C VA: 0x498101C
		private static string TryBindSeverity(EffectToken token, out int severity) { throw new System.NotImplementedException(); }


		// RVA: 0x497CC24 Offset: 0x497CC24 VA: 0x497CC24
		private static string TryBindRequiredId(EffectToken token, string verb, out string id) { throw new System.NotImplementedException(); }


		// RVA: 0x497CE2C Offset: 0x497CE2C VA: 0x497CE2C
		private static string ResolveDiseaseId(string id) { throw new System.NotImplementedException(); }


		// RVA: 0x497D16C Offset: 0x497D16C VA: 0x497D16C
		private static string ResolveSubstanceId(string id) { throw new System.NotImplementedException(); }


		// RVA: 0x497CF98 Offset: 0x497CF98 VA: 0x497CF98
		private static string BindCureScope(EffectToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x497AB04 Offset: 0x497AB04 VA: 0x497AB04
		private static bool IsFireAttempt(EffectToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x497DA04 Offset: 0x497DA04 VA: 0x497DA04
		private static string TryBindPromotion(EffectToken token, out int cooldown) { throw new System.NotImplementedException(); }


		// RVA: 0x497BDFC Offset: 0x497BDFC VA: 0x497BDFC
		private static string TryBindAppearanceAge(EffectToken token, out int offset, out int duration) { throw new System.NotImplementedException(); }


		// RVA: 0x497D5EC Offset: 0x497D5EC VA: 0x497D5EC
		private static string TryBindTermination(EffectToken token, out int termination) { throw new System.NotImplementedException(); }


		// RVA: 0x4981570 Offset: 0x4981570 VA: 0x4981570
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
