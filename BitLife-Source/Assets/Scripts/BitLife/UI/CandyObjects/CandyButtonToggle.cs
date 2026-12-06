namespace BitLife.UI.CandyObjects
{
	public class CandyButtonToggle : MonoBehaviour // TypeDefIndex: 7079
	{
		// Fields
		[SerializeField]
		private bool isOn; // 0x20
		[SerializeField]
		private List<GameObject> toggleTargetsOff; // 0x28
		[SerializeField]
		private List<GameObject> toggleTargetsOn; // 0x30
		[SerializeField]
		private CandyButtonToggleGroup toggleGroup; // 0x38
		public Action<bool> OnValueChanged; // 0x40

		// Properties
		private CandyButton buttonTarget { get; }
		public bool IsOn { get; set; }

		// Methods

		// RVA: 0x47DD944 Offset: 0x47DD944 VA: 0x47DD944
		private CandyButton get_buttonTarget() { throw new System.NotImplementedException(); }


		// RVA: 0x47DD99C Offset: 0x47DD99C VA: 0x47DD99C
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x47DDBA8 Offset: 0x47DDBA8 VA: 0x47DDBA8
		public bool get_IsOn() { throw new System.NotImplementedException(); }


		// RVA: 0x47DDBB0 Offset: 0x47DDBB0 VA: 0x47DDBB0
		public void set_IsOn(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x47DDCA8 Offset: 0x47DDCA8 VA: 0x47DDCA8
		public void SetIsOnWithoutNotify(bool isOn) { throw new System.NotImplementedException(); }


		// RVA: 0x47DDA70 Offset: 0x47DDA70 VA: 0x47DDA70
		public void UpdateToggleIsOn(bool isOn) { throw new System.NotImplementedException(); }


		// RVA: 0x47DDCB8 Offset: 0x47DDCB8 VA: 0x47DDCB8
		public void Toggle() { throw new System.NotImplementedException(); }


		// RVA: 0x47DDCCC Offset: 0x47DDCCC VA: 0x47DDCCC
		public void SetText(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x47DDD00 Offset: 0x47DDD00 VA: 0x47DDD00
		private void SetText(List<GameObject> parents, string text) { throw new System.NotImplementedException(); }


		// RVA: 0x47DDBB8 Offset: 0x47DDBB8 VA: 0x47DDBB8
		private void Set(bool isOn, bool notifyValueChanged) { throw new System.NotImplementedException(); }


		// RVA: 0x47DDEC8 Offset: 0x47DDEC8 VA: 0x47DDEC8
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
