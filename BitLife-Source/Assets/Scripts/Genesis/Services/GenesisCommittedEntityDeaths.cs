namespace Genesis.Services
{
	public static class GenesisCommittedEntityDeaths // TypeDefIndex: 6430
	{
		// Fields
		public const string DeclarationKey = "on_entity_death_logic";
		[ThreadStatic]
		private static int _actionDepth; // 0x80000000
		[ThreadStatic]
		private static bool _draining; // 0x80000004
		[ThreadStatic]
		private static long _actionId; // 0x80000008
		private static readonly ConditionalWeakTable<ScenarioController, GenesisCommittedEntityDeaths.Binding> Bindings; // 0x0
		private static readonly Regex Tags; // 0x8
		private static readonly Regex FilterLeftTags; // 0x10
		private static readonly Regex ProgramLine; // 0x18

		// Properties
		internal static long CurrentActionId { get; }
		public static bool IsActionInProgress { get; }

		// Methods

		// RVA: 0x4585DBC Offset: 0x4585DBC VA: 0x4585DBC
		internal static long get_CurrentActionId() { throw new System.NotImplementedException(); }


		// RVA: 0x4585E38 Offset: 0x4585E38 VA: 0x4585E38
		public static bool get_IsActionInProgress() { throw new System.NotImplementedException(); }


		// RVA: 0x4583960 Offset: 0x4583960 VA: 0x4583960
		public static IDisposable BeginAction() { throw new System.NotImplementedException(); }


		// RVA: 0x4585F04 Offset: 0x4585F04 VA: 0x4585F04
		internal static GenesisEntityDeathReceipt CaptureBeforeDeath(SimEntity npc) { throw new System.NotImplementedException(); }


		// RVA: 0x4586B84 Offset: 0x4586B84 VA: 0x4586B84
		internal static void ConfirmDeath(GenesisEntityDeathReceipt receipt) { throw new System.NotImplementedException(); }


		// RVA: 0x4586C90 Offset: 0x4586C90 VA: 0x4586C90
		private static bool IsCurrentOriginal(GenesisEntityDeathReceipt receipt) { throw new System.NotImplementedException(); }


		// RVA: 0x4586DFC Offset: 0x4586DFC VA: 0x4586DFC
		private static bool IsCurrentOwner(GenesisEntityDeathReceipt receipt, GenesisEntityDeathReceipt.Owner owner) { throw new System.NotImplementedException(); }


		// RVA: 0x4586F04 Offset: 0x4586F04 VA: 0x4586F04
		public static void DrainAtSafeBoundary(Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x4587784 Offset: 0x4587784 VA: 0x4587784
		public static void DrainUnscoped(Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x4587848 Offset: 0x4587848 VA: 0x4587848
		public static void RequestPendingRetry(Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x4587F70 Offset: 0x4587F70 VA: 0x4587F70
		public static int ReleaseHeldWork(Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x45878D0 Offset: 0x45878D0 VA: 0x45878D0
		private static int ReleasePending(Life life, bool heldOnly) { throw new System.NotImplementedException(); }


		// RVA: 0x4587FF8 Offset: 0x4587FF8 VA: 0x4587FF8
		public static string DescribeHeldWork(Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x4588A8C Offset: 0x4588A8C VA: 0x4588A8C
		internal static void PrepareAfterSavedLifeLoad(Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x4587034 Offset: 0x4587034 VA: 0x4587034
		private static void Drain(Life life, bool retryFailures) { throw new System.NotImplementedException(); }


		// RVA: 0x458900C Offset: 0x458900C VA: 0x458900C
		private static bool TryRun(GenesisEntityDeathReceipt receipt, GenesisEntityDeathReceipt.Owner owner) { throw new System.NotImplementedException(); }


		// RVA: 0x45897D8 Offset: 0x45897D8 VA: 0x45897D8
		private static string PrepareDeclaration(string declaration, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4589FF8 Offset: 0x4589FF8 VA: 0x4589FF8
		private static int ReadScalar(string key, GenesisCommittedEntityDeaths.Binding binding, out string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4589E4C Offset: 0x4589E4C VA: 0x4589E4C
		internal static string ResolveTags(string text, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x458A46C Offset: 0x458A46C VA: 0x458A46C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
