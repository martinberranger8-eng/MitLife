namespace Game.Genesis.BluePrints
{
	public class BluePrintCreateEntity : IBluePrint, IAbortBlueprintChainOnFailure // TypeDefIndex: 8226
	{
		// Fields
		private string _kind; // 0x10
		private string _entityType; // 0x18
		private Dictionary<string, string> _properties; // 0x20
		private BluePrintData _data; // 0x28
		private bool _parsed; // 0x30
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x34

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x493829C Offset: 0x493829C VA: 0x493829C Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49382A4 Offset: 0x49382A4 VA: 0x49382A4 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x49382AC Offset: 0x49382AC VA: 0x49382AC Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x493881C Offset: 0x493881C VA: 0x493881C Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x4939714 Offset: 0x4939714 VA: 0x4939714 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x493896C Offset: 0x493896C VA: 0x493896C
		private bool TryPrepareNpcCreation(out Nullable<int> overrideAge, out Nullable<int> overrideGender, out Dictionary<string, string> customProperties) { throw new System.NotImplementedException(); }


		// RVA: 0x4938D6C Offset: 0x4938D6C VA: 0x4938D6C
		private bool CreateNpc(Nullable<int> overrideAge, Nullable<int> overrideGender, Dictionary<string, string> customProperties) { throw new System.NotImplementedException(); }


		// RVA: 0x49394CC Offset: 0x49394CC VA: 0x49394CC
		private bool CreateObjectEntity(Dictionary<string, string> resolvedProperties) { throw new System.NotImplementedException(); }


		// RVA: 0x4939104 Offset: 0x4939104 VA: 0x4939104
		private bool TryResolveProperties(out Dictionary<string, string> resolvedProperties) { throw new System.NotImplementedException(); }


		// RVA: 0x493993C Offset: 0x493993C VA: 0x493993C
		private string ResolvePropertyValue(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x493971C Offset: 0x493971C VA: 0x493971C
		private static bool TryParseGenderOverride(string value, out Nullable<int> overrideGender) { throw new System.NotImplementedException(); }


		// RVA: 0x4939A54 Offset: 0x4939A54 VA: 0x4939A54
		private static bool ContainsResolutionSyntax(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x493864C Offset: 0x493864C VA: 0x493864C
		private void ParseProperties(string propsString) { throw new System.NotImplementedException(); }


		// RVA: 0x4939B70 Offset: 0x4939B70 VA: 0x4939B70
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
