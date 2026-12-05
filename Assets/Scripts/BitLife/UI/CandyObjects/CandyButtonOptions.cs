namespace BitLife.UI.CandyObjects
{
	public class CandyButtonOptions : IguiOptions // TypeDefIndex: 7076
	{
		// Fields
		public Action onClickMethod; // 0x10
		public UnityAction<int> onClickMethodIndexed; // 0x18
		public Vector2 size; // 0x20
		public Color color; // 0x28
		public GameObject displayObjectNormal; // 0x38
		public GameObject displayObjectPressed; // 0x40
		public int soundIndex; // 0x48
		public ScenarioChoice choice; // 0x50
		public int choiceIndex; // 0x58
		public string uapLabel; // 0x60

		// Methods

		// RVA: 0x47DD87C Offset: 0x47DD87C VA: 0x47DD87C
		public void .ctor(Action onClickMethod, Vector2 size, Color color, GameObject displayObjectNormal, GameObject displayObjectPressed, int soundIndex = 0, ScenarioChoice choice, UnityAction<int> onClickMethodIndexed, int choiceIndex = -1, string uapLabel) { throw new System.NotImplementedException(); }

		// RVA: 0x47DD934 Offset: 0x47DD934 VA: 0x47DD934 Slot: 4
		public Vector2 GetSize() { throw new System.NotImplementedException(); }

		// RVA: 0x47DD93C Offset: 0x47DD93C VA: 0x47DD93C Slot: 5
		public bool HasTexture() { throw new System.NotImplementedException(); }
	}

}
