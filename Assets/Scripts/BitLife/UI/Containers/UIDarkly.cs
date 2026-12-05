namespace BitLife.UI.Containers
{
	public class UIDarkly : MonoBehaviour // TypeDefIndex: 7117
	{
		// Fields
		public UIDarklyManager darklyManager; // 0x20
		public RectTransform rect; // 0x28
		public CandyImage background; // 0x30
		public CandyText title; // 0x38
		protected UIDARKLY_TYPE type; // 0x40
		protected Scenario scenario; // 0x48
		protected int challengeID; // 0x50
		protected int subGroupType; // 0x54
		protected DataCountry country; // 0x58

		// Properties
		public virtual bool ShouldTranslateUI { get; }

		// Methods

		// RVA: 0x47F591C Offset: 0x47F591C VA: 0x47F591C Slot: 4
		public virtual bool get_ShouldTranslateUI() { throw new System.NotImplementedException(); }

		// RVA: 0x47F5924 Offset: 0x47F5924 VA: 0x47F5924 Slot: 5
		protected virtual void Awake() { throw new System.NotImplementedException(); }

		// RVA: 0x47F59C4 Offset: 0x47F59C4 VA: 0x47F59C4 Slot: 6
		public virtual void DoVirtualOverrideMethodForAfterTransitionOntoScreen() { throw new System.NotImplementedException(); }

		// RVA: 0x47F59C8 Offset: 0x47F59C8 VA: 0x47F59C8 Slot: 7
		public virtual void UpdateDarklyButtons() { throw new System.NotImplementedException(); }

		// RVA: 0x47F59CC Offset: 0x47F59CC VA: 0x47F59CC Slot: 8
		public virtual void UpdateDarklyLayout() { throw new System.NotImplementedException(); }

		// RVA: 0x47F59D0 Offset: 0x47F59D0 VA: 0x47F59D0 Slot: 9
		public virtual void ChildPress(int index) { throw new System.NotImplementedException(); }

		// RVA: 0x47F5A78 Offset: 0x47F5A78 VA: 0x47F5A78 Slot: 10
		public virtual int GetChildIndex(int index) { throw new System.NotImplementedException(); }

		// RVA: 0x47F5A80 Offset: 0x47F5A80 VA: 0x47F5A80 Slot: 11
		public virtual void ChildPressMenu2(int index) { throw new System.NotImplementedException(); }

		// RVA: 0x47F5B28 Offset: 0x47F5B28 VA: 0x47F5B28 Slot: 12
		public virtual int GetChildIndexMenu2(int index) { throw new System.NotImplementedException(); }

		// RVA: 0x47F5B30 Offset: 0x47F5B30 VA: 0x47F5B30 Slot: 13
		public virtual void ChildSlide(float value, int index) { throw new System.NotImplementedException(); }

		// RVA: 0x47F5C08 Offset: 0x47F5C08 VA: 0x47F5C08 Slot: 14
		public virtual string GetFirstName() { throw new System.NotImplementedException(); }

		// RVA: 0x47F5C4C Offset: 0x47F5C4C VA: 0x47F5C4C Slot: 15
		public virtual string GetLastName() { throw new System.NotImplementedException(); }

		// RVA: 0x47F5C90 Offset: 0x47F5C90 VA: 0x47F5C90 Slot: 16
		public virtual int GetGender() { throw new System.NotImplementedException(); }

		// RVA: 0x47F5C98 Offset: 0x47F5C98 VA: 0x47F5C98 Slot: 17
		public virtual DataCountry GetCountry() { throw new System.NotImplementedException(); }

		// RVA: 0x47F5CF0 Offset: 0x47F5CF0 VA: 0x47F5CF0 Slot: 18
		public virtual GodModePersonConfig GetPersonConfig() { throw new System.NotImplementedException(); }

		// RVA: 0x47F5D80 Offset: 0x47F5D80 VA: 0x47F5D80 Slot: 19
		public virtual int GetSubGroupType() { throw new System.NotImplementedException(); }

		// RVA: 0x47F5D88 Offset: 0x47F5D88 VA: 0x47F5D88 Slot: 20
		public virtual string GetCity() { throw new System.NotImplementedException(); }

		// RVA: 0x47F5DCC Offset: 0x47F5DCC VA: 0x47F5DCC Slot: 21
		public virtual void RebuildUI() { throw new System.NotImplementedException(); }

		// RVA: 0x47F5DD0 Offset: 0x47F5DD0 VA: 0x47F5DD0
		public void SetPosition(Vector2 pos) { throw new System.NotImplementedException(); }

		// RVA: 0x47F5E9C Offset: 0x47F5E9C VA: 0x47F5E9C
		public void SetDarklyType(UIDARKLY_TYPE type) { throw new System.NotImplementedException(); }

		// RVA: 0x47F5EA4 Offset: 0x47F5EA4 VA: 0x47F5EA4
		public int GetDarklyType() { throw new System.NotImplementedException(); }

		// RVA: -1 Offset: -1
		protected IEnumerator QuickPool<T, D>(T template, List<T> items, List<D> data, Action<int, T, D> setData) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x58BFD8C Offset: 0x58BFD8C VA: 0x58BFD8C
		|-UIDarkly.QuickPool<object, object>
		|
		|-RVA: 0x58BFE30 Offset: 0x58BFE30 VA: 0x58BFE30
		|-UIDarkly.QuickPool<object, __Il2CppFullySharedGenericType>
		*/

		// RVA: 0x47F5EAC Offset: 0x47F5EAC VA: 0x47F5EAC
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
