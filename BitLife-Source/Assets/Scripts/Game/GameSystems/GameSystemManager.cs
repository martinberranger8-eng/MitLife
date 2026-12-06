namespace Game.GameSystems
{
	public static class GameSystemManager // TypeDefIndex: 8974
	{
		// Fields
		[CompilerGenerated]
		private static bool <IsReady>k__BackingField; // 0x0
		[CompilerGenerated]
		private static float <InitStartTime>k__BackingField; // 0x4
		private static readonly List<GameSystem> Systems; // 0x8
		private static readonly List<IReadOnlyList<GameSystem>> Groups; // 0x10

		// Properties
		public static IReadOnlyList<GameSystem> AllSystems { get; }
		public static IReadOnlyList<IReadOnlyList<GameSystem>> AllGroups { get; }
		public static bool IsReady { get; set; }
		public static float InitStartTime { get; set; }

		// Methods

		// RVA: 0x4A8F680 Offset: 0x4A8F680 VA: 0x4A8F680
		public static IReadOnlyList<GameSystem> get_AllSystems() { throw new System.NotImplementedException(); }


		// RVA: 0x4A8F6FC Offset: 0x4A8F6FC VA: 0x4A8F6FC
		public static IReadOnlyList<IReadOnlyList<GameSystem>> get_AllGroups() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A8F778 Offset: 0x4A8F778 VA: 0x4A8F778
		public static bool get_IsReady() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A8F7F4 Offset: 0x4A8F7F4 VA: 0x4A8F7F4
		private static void set_IsReady(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A8F880 Offset: 0x4A8F880 VA: 0x4A8F880
		public static float get_InitStartTime() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A8F8FC Offset: 0x4A8F8FC VA: 0x4A8F8FC
		private static void set_InitStartTime(float value) { throw new System.NotImplementedException(); }


		[RuntimeInitializeOnLoadMethod(0)]
		// RVA: 0x4A8F988 Offset: 0x4A8F988 VA: 0x4A8F988
		private static void Init() { throw new System.NotImplementedException(); }


		// RVA: 0x4A8FDB0 Offset: 0x4A8FDB0 VA: 0x4A8FDB0
		private static IEnumerator InitializeAll() { throw new System.NotImplementedException(); }


		// RVA: 0x4A8FE38 Offset: 0x4A8FE38 VA: 0x4A8FE38
		private static IEnumerator Initialize(GameSystem[] group) { throw new System.NotImplementedException(); }


		// RVA: 0x4A8FED0 Offset: 0x4A8FED0 VA: 0x4A8FED0
		private static IEnumerator RestartStoppedOnceLoggedIn() { throw new System.NotImplementedException(); }


		// RVA: 0x4A8FF58 Offset: 0x4A8FF58 VA: 0x4A8FF58
		private static void RestartStopped(string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x4A90100 Offset: 0x4A90100 VA: 0x4A90100
		private static void OnAccountChanged() { throw new System.NotImplementedException(); }


		// RVA: 0x4A9033C Offset: 0x4A9033C VA: 0x4A9033C
		private static void OnConfidenceResolved(bool succeeded) { throw new System.NotImplementedException(); }


		// RVA: 0x4A9041C Offset: 0x4A9041C VA: 0x4A9041C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
