namespace BitLife.UI.Containers
{
	[RequireComponent(typeof(CandyText))]
	public sealed class TranslationConnectivityBody : MonoBehaviour, IScenarioComponentEvent // TypeDefIndex: 7106
	{
		// Fields
		public const string EventKey = "translation-connectivity";
		public const string Placeholder = "​";
		private const string OfflineMessage = "You\'re offline. Some text may appear in English until you reconnect.";
		[CompilerGenerated]
		private ScenarioComponentEvent <ScenarioEventData>k__BackingField; // 0x20
		private CandyText label; // 0x28
		private UIScenarioCard card; // 0x30
		private RectTransform bodyNode; // 0x38
		private Transform leadingSpacer; // 0x40

		// Properties
		public ScenarioComponentEvent ScenarioEventData { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x47F11EC Offset: 0x47F11EC VA: 0x47F11EC Slot: 5
		public ScenarioComponentEvent get_ScenarioEventData() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x47F11F4 Offset: 0x47F11F4 VA: 0x47F11F4
		private void set_ScenarioEventData(ScenarioComponentEvent value) { throw new System.NotImplementedException(); }


		// RVA: 0x47F11FC Offset: 0x47F11FC VA: 0x47F11FC Slot: 4
		public void SetScenarioEventData(ScenarioComponentEvent data) { throw new System.NotImplementedException(); }


		// RVA: 0x47F191C Offset: 0x47F191C VA: 0x47F191C
		private void OnConnectivityChanged() { throw new System.NotImplementedException(); }


		// RVA: 0x47F1474 Offset: 0x47F1474 VA: 0x47F1474
		private void UpdateBody(bool refreshLayout) { throw new System.NotImplementedException(); }


		// RVA: 0x47F1ACC Offset: 0x47F1ACC VA: 0x47F1ACC
		private void RefreshLayout() { throw new System.NotImplementedException(); }


		// RVA: 0x47F1E08 Offset: 0x47F1E08 VA: 0x47F1E08
		private void OnDestroy() { throw new System.NotImplementedException(); }


		// RVA: 0x47F1EB8 Offset: 0x47F1EB8 VA: 0x47F1EB8
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
