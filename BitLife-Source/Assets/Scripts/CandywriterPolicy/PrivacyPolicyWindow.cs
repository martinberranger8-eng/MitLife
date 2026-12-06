namespace CandywriterPolicy
{
	public class PrivacyPolicyWindow : MonoBehaviour // TypeDefIndex: 9241
	{
		// Fields
		[SerializeField]
		private TextMeshProUGUI title; // 0x20
		[SerializeField]
		private TextMeshProUGUI message; // 0x28
		[SerializeField]
		private RectTransform content; // 0x30
		[SerializeField]
		private Button button; // 0x38
		private Action localCallback; // 0x40

		// Methods

		// RVA: 0x4AC897C Offset: 0x4AC897C VA: 0x4AC897C
		private void OnDestroy() { throw new System.NotImplementedException(); }


		// RVA: 0x4AC89E8 Offset: 0x4AC89E8 VA: 0x4AC89E8
		public void SetupWindow(string title, string message, Action callback) { throw new System.NotImplementedException(); }


		// RVA: 0x4AC8B8C Offset: 0x4AC8B8C VA: 0x4AC8B8C
		private void DoCallback() { throw new System.NotImplementedException(); }


		// RVA: 0x4AC8BA8 Offset: 0x4AC8BA8 VA: 0x4AC8BA8
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
