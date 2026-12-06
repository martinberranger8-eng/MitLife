namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintGfcEnsureListData : IBluePrint, ISuppressFollowUp, IAbortBlueprintChainOnFailure // TypeDefIndex: 8323
	{
		// Fields
		private string _listId; // 0x10
		private BluePrintData _data; // 0x18
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x20
		[CompilerGenerated]
		private bool <IsValid>k__BackingField; // 0x24

		// Properties
		public BluePrintType BluePrintType { get; set; }
		public bool IsValid { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x49649B8 Offset: 0x49649B8 VA: 0x49649B8 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49649C0 Offset: 0x49649C0 VA: 0x49649C0 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49649C8 Offset: 0x49649C8 VA: 0x49649C8
		public bool get_IsValid() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49649D0 Offset: 0x49649D0 VA: 0x49649D0
		private void set_IsValid(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x49649D8 Offset: 0x49649D8 VA: 0x49649D8 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x4964AB8 Offset: 0x4964AB8 VA: 0x4964AB8 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x4966334 Offset: 0x4966334 VA: 0x4966334
		private static bool FocusBindingsMatch(Dictionary<string, object> expected, Dictionary<string, object> current) { throw new System.NotImplementedException(); }


		// RVA: 0x496521C Offset: 0x496521C VA: 0x496521C
		internal static bool TryLoadUniqueDefinition(string listId, out GenesisListDefinition definition) { throw new System.NotImplementedException(); }


		// RVA: 0x4965508 Offset: 0x4965508 VA: 0x4965508
		internal static bool TryValidateDefinition(GenesisListDefinition definition, out string containerId, out string collectionName) { throw new System.NotImplementedException(); }


		// RVA: 0x4965ADC Offset: 0x4965ADC VA: 0x4965ADC
		internal static bool TryValidateAcquiredData(GenesisFeatureContainer container, GenesisListDefinition definition, string collectionName, GenesisEntityContainer entityStore, List<string> selected) { throw new System.NotImplementedException(); }


		// RVA: 0x49666EC Offset: 0x49666EC VA: 0x49666EC Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x49666F4 Offset: 0x49666F4 VA: 0x49666F4
		public void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4966618 Offset: 0x4966618 VA: 0x4966618
		internal static bool <FocusBindingsMatch>g__IsFocusKey|12_0(string key) { throw new System.NotImplementedException(); }
	}

}
