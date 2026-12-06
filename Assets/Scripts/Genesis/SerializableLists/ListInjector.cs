namespace Genesis.SerializableLists
{
	public class ListInjector // TypeDefIndex: 6287
	{
		// Fields
		private SimValueProvider _valueProvider; // 0x10
		private string _dataProviderName; // 0x18

		// Methods

		// RVA: 0x454A3B0 Offset: 0x454A3B0 VA: 0x454A3B0
		public void .ctor(SimValueProvider valueProvider, string dataProviderName) { throw new System.NotImplementedException(); }

		// RVA: 0x454A3E8 Offset: 0x454A3E8 VA: 0x454A3E8
		public void InjectItems(ArrayList legacyList, SerializableList serializableList) { throw new System.NotImplementedException(); }

		// RVA: 0x454B208 Offset: 0x454B208 VA: 0x454B208
		private void InjectToParent(ArrayList legacyList, SerializableMenuItem item, ListItem newListItem) { throw new System.NotImplementedException(); }

		// RVA: 0x454B4B0 Offset: 0x454B4B0 VA: 0x454B4B0
		private int FindGroupSize(ArrayList legacyList, int groupPosition) { throw new System.NotImplementedException(); }

		// RVA: 0x454B2CC Offset: 0x454B2CC VA: 0x454B2CC
		private int FindSeparatorPosition(ArrayList legacyList, string serializableListTitle) { throw new System.NotImplementedException(); }

		// RVA: 0x454A9C8 Offset: 0x454A9C8 VA: 0x454A9C8
		private bool EvaluateDisabledCondition(SerializableMenuItem item) { throw new System.NotImplementedException(); }

		// RVA: 0x454AA24 Offset: 0x454AA24 VA: 0x454AA24
		private List<SerializableMenuItem> SerializableMenuItems(SerializableMenuItem item) { throw new System.NotImplementedException(); }

		// RVA: 0x454ACE4 Offset: 0x454ACE4 VA: 0x454ACE4
		private List BuildSubItems(List<SerializableMenuItem> subItems, string title) { throw new System.NotImplementedException(); }

		// RVA: 0x454A860 Offset: 0x454A860 VA: 0x454A860
		private ListItem BuildListItem(SerializableMenuItem item, bool isDisabled = False) { throw new System.NotImplementedException(); }

		// RVA: 0x454B5C0 Offset: 0x454B5C0 VA: 0x454B5C0
		private ListItem BuildListCategorySeparation(string category) { throw new System.NotImplementedException(); }

		// RVA: 0x454A83C Offset: 0x454A83C VA: 0x454A83C
		private string GetSimData(string rawValue) { throw new System.NotImplementedException(); }
	}

}
