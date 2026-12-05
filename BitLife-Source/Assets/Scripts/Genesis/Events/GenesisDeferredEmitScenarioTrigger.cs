namespace Genesis.Events
{
	public sealed class GenesisDeferredEmitScenarioTrigger : TriggerManager.ITriggerScenario // TypeDefIndex: 6635
	{
		// Fields
		private static readonly Queue<Scenario> _pending; // 0x0
		private static GenesisDeferredEmitScenarioTrigger _instance; // 0x8

		// Properties
		public static GenesisDeferredEmitScenarioTrigger Instance { get; }
		public static int PendingCount { get; }

		// Methods

		// RVA: 0x4617748 Offset: 0x4617748 VA: 0x4617748
		public static GenesisDeferredEmitScenarioTrigger get_Instance() { throw new System.NotImplementedException(); }


		// RVA: 0x461780C Offset: 0x461780C VA: 0x461780C
		public static void Enqueue(Scenario scenario) { throw new System.NotImplementedException(); }


		// RVA: 0x46178A8 Offset: 0x46178A8 VA: 0x46178A8
		public static int get_PendingCount() { throw new System.NotImplementedException(); }


		// RVA: 0x4617934 Offset: 0x4617934 VA: 0x4617934
		public static void Clear() { throw new System.NotImplementedException(); }


		// RVA: 0x46179C8 Offset: 0x46179C8 VA: 0x46179C8 Slot: 4
		public Scenario GetScenario(List<TriggerEvent> triggers) { throw new System.NotImplementedException(); }


		// RVA: 0x4617804 Offset: 0x4617804 VA: 0x4617804
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4617AA8 Offset: 0x4617AA8 VA: 0x4617AA8
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
