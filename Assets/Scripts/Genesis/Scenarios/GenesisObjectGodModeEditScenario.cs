namespace Genesis.Scenarios
{
	public sealed class GenesisObjectGodModeEditScenario : Scenario // TypeDefIndex: 6298
	{
		// Fields
		private readonly Life _life; // 0x188
		private readonly GenesisEntityContainer _entities; // 0x190
		private readonly GenesisDataEntity _target; // 0x198
		private readonly string _entityId; // 0x1A0
		private readonly string _containerId; // 0x1A8
		private readonly string _collectionName; // 0x1B0
		private readonly GenesisEntityDefinition _definition; // 0x1B8
		private readonly List<GenesisObjectGodModeEditScenario.Field> _fields; // 0x1C0
		private bool _closed; // 0x1C8
		private bool _formReady; // 0x1C9
		private Action _refreshPresentation; // 0x1D0
		[CompilerGenerated]
		private readonly bool <IsConfigured>k__BackingField; // 0x1D8
		[CompilerGenerated]
		private bool <SaveSucceeded>k__BackingField; // 0x1D9

		// Properties
		internal GenesisDataEntity Target { get; }
		public bool IsConfigured { get; }
		public bool SaveSucceeded { get; set; }

		// Methods

		// RVA: 0x454C6D8 Offset: 0x454C6D8 VA: 0x454C6D8
		internal GenesisDataEntity get_Target() { throw new System.NotImplementedException(); }

		// RVA: 0x454C6E0 Offset: 0x454C6E0 VA: 0x454C6E0
		internal void BindPresentationRefresh(Action refresh) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x454C6E8 Offset: 0x454C6E8 VA: 0x454C6E8
		public bool get_IsConfigured() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x454C6F0 Offset: 0x454C6F0 VA: 0x454C6F0
		public bool get_SaveSucceeded() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x454C6F8 Offset: 0x454C6F8 VA: 0x454C6F8
		private void set_SaveSucceeded(bool value) { throw new System.NotImplementedException(); }

		// RVA: 0x454C700 Offset: 0x454C700 VA: 0x454C700
		public void .ctor(Life life, GenesisDataEntity target, string containerId, string collectionName) { throw new System.NotImplementedException(); }

		// RVA: 0x454CD6C Offset: 0x454CD6C VA: 0x454CD6C Slot: 5
		public override void RefreshScenario() { throw new System.NotImplementedException(); }

		// RVA: 0x454D788 Offset: 0x454D788 VA: 0x454D788 Slot: 8
		public override void ChoiceSelectedAtIndex(int indexZI, ArrayList inputFieldStrings, ArrayList dropDownStrings, ArrayList sliderNumbers) { throw new System.NotImplementedException(); }

		// RVA: 0x454DDA0 Offset: 0x454DDA0 VA: 0x454DDA0 Slot: 6
		public override void DismissSelected() { throw new System.NotImplementedException(); }

		// RVA: 0x454D220 Offset: 0x454D220 VA: 0x454D220
		private static bool HasPermission() { throw new System.NotImplementedException(); }

		// RVA: 0x454D2E8 Offset: 0x454D2E8 VA: 0x454D2E8
		private bool IsCurrentTarget() { throw new System.NotImplementedException(); }

		// RVA: 0x454D698 Offset: 0x454D698 VA: 0x454D698
		private bool TryReadCurrentValue(GenesisObjectGodModeEditScenario.Field field, out int value) { throw new System.NotImplementedException(); }

		// RVA: 0x454DC04 Offset: 0x454DC04 VA: 0x454DC04
		private static bool TryReadSelection(object selected, GenesisObjectGodModeEditScenario.Field field, out int value) { throw new System.NotImplementedException(); }

		// RVA: 0x454C864 Offset: 0x454C864 VA: 0x454C864
		private static bool TryReadFields(GenesisEntityDefinition definition, List<GenesisObjectGodModeEditScenario.Field> fields) { throw new System.NotImplementedException(); }
	}

}
