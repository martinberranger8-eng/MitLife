namespace Game.GuidedExperiences
{
	public sealed class GuidedExperienceManager : MonoBehaviour // TypeDefIndex: 8921
	{
		// Fields
		[CompilerGenerated]
		private static GuidedExperienceManager <Inst>k__BackingField; // 0x0
		[CompilerGenerated]
		private static Action<GuidedExperience> OnStarted; // 0x8
		[CompilerGenerated]
		private static Action<GuidedExperience, int> OnStepStarted; // 0x10
		[CompilerGenerated]
		private static Action<GuidedExperience> OnCompleted; // 0x18
		[CompilerGenerated]
		private static Action<GuidedExperience> OnCancelled; // 0x20
		[CompilerGenerated]
		private static Action<GuidedExperience> OnFailed; // 0x28
		[CompilerGenerated]
		private GuidedExperience <Current>k__BackingField; // 0x20
		[CompilerGenerated]
		private int <StepIndex>k__BackingField; // 0x28
		[CompilerGenerated]
		private IGuidedExperienceView <View>k__BackingField; // 0x30
		[CompilerGenerated]
		private InactivityTracker <Inactivity>k__BackingField; // 0x38
		private readonly List<GuidedAction> _activeActions; // 0x40

		// Properties
		public static GuidedExperienceManager Inst { get; set; }
		public GuidedExperience Current { get; set; }
		public int StepIndex { get; set; }
		public bool IsRunning { get; }
		public IGuidedExperienceView View { get; set; }
		public InactivityTracker Inactivity { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4A7AFD0 Offset: 0x4A7AFD0 VA: 0x4A7AFD0
		public static GuidedExperienceManager get_Inst() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A7B01C Offset: 0x4A7B01C VA: 0x4A7B01C
		private static void set_Inst(GuidedExperienceManager value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A7B074 Offset: 0x4A7B074 VA: 0x4A7B074
		public static void add_OnStarted(Action<GuidedExperience> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A7B148 Offset: 0x4A7B148 VA: 0x4A7B148
		public static void remove_OnStarted(Action<GuidedExperience> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A7B21C Offset: 0x4A7B21C VA: 0x4A7B21C
		public static void add_OnStepStarted(Action<GuidedExperience, int> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A7B2F0 Offset: 0x4A7B2F0 VA: 0x4A7B2F0
		public static void remove_OnStepStarted(Action<GuidedExperience, int> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A7B3C4 Offset: 0x4A7B3C4 VA: 0x4A7B3C4
		public static void add_OnCompleted(Action<GuidedExperience> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A7B498 Offset: 0x4A7B498 VA: 0x4A7B498
		public static void remove_OnCompleted(Action<GuidedExperience> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A7B56C Offset: 0x4A7B56C VA: 0x4A7B56C
		public static void add_OnCancelled(Action<GuidedExperience> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A7B640 Offset: 0x4A7B640 VA: 0x4A7B640
		public static void remove_OnCancelled(Action<GuidedExperience> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A7B714 Offset: 0x4A7B714 VA: 0x4A7B714
		public static void add_OnFailed(Action<GuidedExperience> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A7B7E8 Offset: 0x4A7B7E8 VA: 0x4A7B7E8
		public static void remove_OnFailed(Action<GuidedExperience> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A7B8BC Offset: 0x4A7B8BC VA: 0x4A7B8BC
		public GuidedExperience get_Current() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A7B8C4 Offset: 0x4A7B8C4 VA: 0x4A7B8C4
		private void set_Current(GuidedExperience value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A7B8CC Offset: 0x4A7B8CC VA: 0x4A7B8CC
		public int get_StepIndex() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A7B8D4 Offset: 0x4A7B8D4 VA: 0x4A7B8D4
		private void set_StepIndex(int value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A7B8DC Offset: 0x4A7B8DC VA: 0x4A7B8DC
		public bool get_IsRunning() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A7B8EC Offset: 0x4A7B8EC VA: 0x4A7B8EC
		public IGuidedExperienceView get_View() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A7B8F4 Offset: 0x4A7B8F4 VA: 0x4A7B8F4
		private void set_View(IGuidedExperienceView value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A7B8FC Offset: 0x4A7B8FC VA: 0x4A7B8FC
		public InactivityTracker get_Inactivity() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A7B904 Offset: 0x4A7B904 VA: 0x4A7B904
		private void set_Inactivity(InactivityTracker value) { throw new System.NotImplementedException(); }


		[RuntimeInitializeOnLoadMethod(0)]
		// RVA: 0x4A7B90C Offset: 0x4A7B90C VA: 0x4A7B90C
		private static void Bootstrap() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7BA68 Offset: 0x4A7BA68 VA: 0x4A7BA68
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7BCCC Offset: 0x4A7BCCC VA: 0x4A7BCCC
		private void OnDestroy() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7BDD8 Offset: 0x4A7BDD8 VA: 0x4A7BDD8
		public void SetView(IGuidedExperienceView view) { throw new System.NotImplementedException(); }


		// RVA: 0x4A7BE90 Offset: 0x4A7BE90 VA: 0x4A7BE90
		public bool StartExperience(GuidedExperience experience) { throw new System.NotImplementedException(); }


		// RVA: 0x4A7C338 Offset: 0x4A7C338 VA: 0x4A7C338
		public void Advance() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7C0F0 Offset: 0x4A7C0F0 VA: 0x4A7C0F0
		private bool TryBeginStep() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7C748 Offset: 0x4A7C748 VA: 0x4A7C748
		private void Fail(Exception e) { throw new System.NotImplementedException(); }


		// RVA: 0x4A7C628 Offset: 0x4A7C628 VA: 0x4A7C628
		public void Complete() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7C97C Offset: 0x4A7C97C VA: 0x4A7C97C
		public void Cancel() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7CA9C Offset: 0x4A7CA9C VA: 0x4A7CA9C
		private void Update() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7C8C0 Offset: 0x4A7C8C0 VA: 0x4A7C8C0
		private GuidedExperience Finish() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7C488 Offset: 0x4A7C488 VA: 0x4A7C488
		private void EndActiveActions() { throw new System.NotImplementedException(); }


		// RVA: 0x4A7CCD4 Offset: 0x4A7CCD4 VA: 0x4A7CCD4
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
