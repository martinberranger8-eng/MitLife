namespace BitLife.UI
{
	public class InfoButtonController : MonoBehaviour // TypeDefIndex: 6880
	{
		// Fields
		private static InfoButtonController _instance; // 0x0
		public static Action InfoButtonControllerReady; // 0x8
		[SerializeField]
		private Transform buttonParent; // 0x20
		private List<GameObject> _buttons; // 0x28

		// Properties
		public static bool IsReady { get; }

		// Methods

		// RVA: 0x469E2D0 Offset: 0x469E2D0 VA: 0x469E2D0
		public static bool get_IsReady() { throw new System.NotImplementedException(); }


		[RuntimeInitializeOnLoadMethod(0)]
		// RVA: 0x469E3B8 Offset: 0x469E3B8 VA: 0x469E3B8
		private static void Init() { throw new System.NotImplementedException(); }


		// RVA: 0x469E4C0 Offset: 0x469E4C0 VA: 0x469E4C0
		private void Start() { throw new System.NotImplementedException(); }


		// RVA: 0x469E584 Offset: 0x469E584 VA: 0x469E584
		public static void AddButton(string name) { throw new System.NotImplementedException(); }


		// RVA: 0x469EB2C Offset: 0x469EB2C VA: 0x469EB2C
		public static void AddButton(string name, string resourcePath) { throw new System.NotImplementedException(); }


		// RVA: 0x469E704 Offset: 0x469E704 VA: 0x469E704
		public static void RemoveButton(string name) { throw new System.NotImplementedException(); }


		// RVA: 0x469ECB8 Offset: 0x469ECB8 VA: 0x469ECB8
		public static bool IsButtonOnScreen(string seasonsWelcome) { throw new System.NotImplementedException(); }


		// RVA: 0x469EDDC Offset: 0x469EDDC VA: 0x469EDDC
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
