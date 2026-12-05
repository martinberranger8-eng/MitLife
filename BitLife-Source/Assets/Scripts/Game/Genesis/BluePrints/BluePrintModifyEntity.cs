namespace Game.Genesis.BluePrints
{
	public class BluePrintModifyEntity : IBluePrint // TypeDefIndex: 8260
	{
		// Fields
		private string _entityKey; // 0x10
		private List<BluePrintModifyEntity.PropertyModification> _modifications; // 0x18
		private BluePrintData _data; // 0x20
		private bool _parsed; // 0x28
		private bool _strictIntegers; // 0x29
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x2C

		// Properties
		public bool RequiresStrictIntegerTransaction { get; }
		public BluePrintType BluePrintType { get; set; }

		// Methods

		// RVA: 0x49484E8 Offset: 0x49484E8 VA: 0x49484E8
		public bool get_RequiresStrictIntegerTransaction() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49484F0 Offset: 0x49484F0 VA: 0x49484F0 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49484F8 Offset: 0x49484F8 VA: 0x49484F8 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x4948500 Offset: 0x4948500 VA: 0x4948500 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x49494EC Offset: 0x49494EC VA: 0x49494EC Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x494AA70 Offset: 0x494AA70 VA: 0x494AA70 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4949EA0 Offset: 0x4949EA0 VA: 0x4949EA0
		private IGenesisEntity TryResolveSlotPathTarget() { throw new System.NotImplementedException(); }


		// RVA: 0x494A044 Offset: 0x494A044 VA: 0x494A044
		private IGenesisEntity TryResolveRelationalAliasTarget() { throw new System.NotImplementedException(); }


		// RVA: 0x494AA78 Offset: 0x494AA78 VA: 0x494AA78
		private bool HasLeakedIndexInModificationKey() { throw new System.NotImplementedException(); }


		// RVA: 0x494A0FC Offset: 0x494A0FC VA: 0x494A0FC
		private bool ApplyModificationsToBridge(GenesisPersonBridge bridge) { throw new System.NotImplementedException(); }


		// RVA: 0x494A5D8 Offset: 0x494A5D8 VA: 0x494A5D8
		private void ApplyModificationsToNpc(SimEntity entity) { throw new System.NotImplementedException(); }


		// RVA: 0x494A828 Offset: 0x494A828 VA: 0x494A828
		private void ApplyModificationsToDataEntity(GenesisDataEntity dataEntity) { throw new System.NotImplementedException(); }


		// RVA: 0x494ABF8 Offset: 0x494ABF8 VA: 0x494ABF8
		private string ResolveModValue(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4949238 Offset: 0x4949238 VA: 0x4949238
		private void ParseModifications(string propsString) { throw new System.NotImplementedException(); }


		// RVA: 0x49487BC Offset: 0x49487BC VA: 0x49487BC
		private bool TryReadStrictIntegerOption(ref string raw) { throw new System.NotImplementedException(); }


		// RVA: 0x4948C1C Offset: 0x4948C1C VA: 0x4948C1C
		private bool ParseStrictIntegerModifications(string properties) { throw new System.NotImplementedException(); }


		// RVA: 0x494991C Offset: 0x494991C VA: 0x494991C
		private bool ApplyStrictIntegerModifications(SimEntity entity) { throw new System.NotImplementedException(); }


		// RVA: 0x494AD00 Offset: 0x494AD00 VA: 0x494AD00
		private static bool RejectStrictInteger(string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x494ADB8 Offset: 0x494ADB8 VA: 0x494ADB8
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
