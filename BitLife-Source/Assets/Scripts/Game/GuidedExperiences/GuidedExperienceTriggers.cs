namespace Game.GuidedExperiences
{
	public sealed class GuidedExperienceTriggers : MonoBehaviour // TypeDefIndex: 8929
	{
		// Fields
		private const float FailureRetrySeconds = 1;
		private const string PrefRibbonFtueCompleted = "PF_RIBBON_FTUE_COMPLETED";
		private static bool _lifeEndFtueLatched; // 0x0
		private static bool _newLifeFtueLatched; // 0x1
		private static readonly List<GuidedExperienceTriggers.InactivityTrigger> Triggers; // 0x8
		private static readonly HashSet<string> RibbonGuidanceIds; // 0x10

		// Properties
		public static bool IsIntroductoryLife { get; }
		public static bool IsRibbonFtueCompleted { get; }
		public static bool IsRibbonFtuePending { get; }
		public static bool IsIntroductoryLifeEnd { get; }
		public static bool IsNewLifeFtue { get; }
		public static bool IsRibbonFtueActive { get; }
		public static bool IsFtueRibbons { get; }
		public static bool BlocksLifeStart { get; }
		public static bool ShouldPinIntroductoryDeathAge { get; }

		// Methods

		// RVA: 0x4A8000C Offset: 0x4A8000C VA: 0x4A8000C
		public static bool get_IsIntroductoryLife() { throw new System.NotImplementedException(); }


		// RVA: 0x4A80074 Offset: 0x4A80074 VA: 0x4A80074
		public static bool get_IsRibbonFtueCompleted() { throw new System.NotImplementedException(); }


		// RVA: 0x4A800CC Offset: 0x4A800CC VA: 0x4A800CC
		public static bool get_IsRibbonFtuePending() { throw new System.NotImplementedException(); }


		// RVA: 0x4A8020C Offset: 0x4A8020C VA: 0x4A8020C
		public static bool get_IsIntroductoryLifeEnd() { throw new System.NotImplementedException(); }


		// RVA: 0x4A803F8 Offset: 0x4A803F8 VA: 0x4A803F8
		public static bool get_IsNewLifeFtue() { throw new System.NotImplementedException(); }


		// RVA: 0x4A80724 Offset: 0x4A80724 VA: 0x4A80724
		public static bool get_IsRibbonFtueActive() { throw new System.NotImplementedException(); }


		// RVA: 0x4A807BC Offset: 0x4A807BC VA: 0x4A807BC
		public static bool get_IsFtueRibbons() { throw new System.NotImplementedException(); }


		// RVA: 0x4A80970 Offset: 0x4A80970 VA: 0x4A80970
		public static bool get_BlocksLifeStart() { throw new System.NotImplementedException(); }


		// RVA: 0x4A80AA0 Offset: 0x4A80AA0 VA: 0x4A80AA0
		public static void MarkRibbonFtueCompleted() { throw new System.NotImplementedException(); }


		// RVA: 0x4A80B8C Offset: 0x4A80B8C VA: 0x4A80B8C
		public static bool get_ShouldPinIntroductoryDeathAge() { throw new System.NotImplementedException(); }


		// RVA: 0x4A80DB0 Offset: 0x4A80DB0 VA: 0x4A80DB0
		public static void PinIntroductoryDeathAge() { throw new System.NotImplementedException(); }


		[RuntimeInitializeOnLoadMethod(4)]
		// RVA: 0x4A80F58 Offset: 0x4A80F58 VA: 0x4A80F58
		private static void ResetStatics() { throw new System.NotImplementedException(); }


		// RVA: 0x4A81010 Offset: 0x4A81010 VA: 0x4A81010
		public static void RegisterInactivity(string id, Func<bool> condition, Func<GuidedExperience> create, Func<float> seconds, bool immediate = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4A81214 Offset: 0x4A81214 VA: 0x4A81214
		public static void UnregisterInactivity(string id) { throw new System.NotImplementedException(); }


		// RVA: 0x4A81330 Offset: 0x4A81330 VA: 0x4A81330
		private static float Never() { throw new System.NotImplementedException(); }


		// RVA: 0x4A81338 Offset: 0x4A81338 VA: 0x4A81338
		private void Start() { throw new System.NotImplementedException(); }


		// RVA: 0x4A81B68 Offset: 0x4A81B68 VA: 0x4A81B68
		private void OnLifeLoaded(Life obj) { throw new System.NotImplementedException(); }


		// RVA: 0x4A81BFC Offset: 0x4A81BFC VA: 0x4A81BFC
		private void OnOnboardingFinished() { throw new System.NotImplementedException(); }


		// RVA: 0x4A806A4 Offset: 0x4A806A4 VA: 0x4A806A4
		private static bool IsCurrentDarkly(UIDARKLY_TYPE type) { throw new System.NotImplementedException(); }


		// RVA: 0x4A81C90 Offset: 0x4A81C90 VA: 0x4A81C90
		private void Update() { throw new System.NotImplementedException(); }


		// RVA: 0x4A82150 Offset: 0x4A82150 VA: 0x4A82150
		private static void Fire(GuidedExperienceManager manager, GuidedExperienceTriggers.InactivityTrigger trigger, float now) { throw new System.NotImplementedException(); }


		// RVA: 0x4A82614 Offset: 0x4A82614 VA: 0x4A82614
		private void OnEnable() { throw new System.NotImplementedException(); }


		// RVA: 0x4A82690 Offset: 0x4A82690 VA: 0x4A82690
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x4A8270C Offset: 0x4A8270C VA: 0x4A8270C
		private static void OnExperienceFailed(GuidedExperience experience) { throw new System.NotImplementedException(); }


		// RVA: 0x4A82450 Offset: 0x4A82450 VA: 0x4A82450
		private static void RetryAfterFailure(string id) { throw new System.NotImplementedException(); }


		// RVA: 0x4A82068 Offset: 0x4A82068 VA: 0x4A82068
		private static bool SafeCondition(GuidedExperienceTriggers.InactivityTrigger trigger) { throw new System.NotImplementedException(); }


		// RVA: 0x4A8277C Offset: 0x4A8277C VA: 0x4A8277C
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A82784 Offset: 0x4A82784 VA: 0x4A82784
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
