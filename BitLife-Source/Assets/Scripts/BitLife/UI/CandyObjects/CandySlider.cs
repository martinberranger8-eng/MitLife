namespace BitLife.UI.CandyObjects
{
	[RequireComponent(typeof(RectTransform))]
	public class CandySlider : MonoBehaviour, IguiObject // TypeDefIndex: 7093
	{
		// Fields
		[SerializeField]
		private RectTransform rect; // 0x20
		[SerializeField]
		private Slider slider; // 0x28
		[SerializeField]
		private CandyImage thumbHandle; // 0x30
		[SerializeField]
		private CandyText title; // 0x38
		[SerializeField]
		private CandyText value; // 0x40
		[SerializeField]
		private Image line; // 0x48
		[SerializeField]
		private ScrollRect parentScrollRect; // 0x50
		private CandySliderOptions.ReturnStringFromFloat delegateMethod_StringFromValue; // 0x58
		private Action<float> delegateMethod_SetValueLabelUsingValue; // 0x60
		private Action<CandySlider> poolCallback; // 0x68
		[SerializeField]
		private bool isPercentage; // 0x70
		private bool hideValue; // 0x71

		// Methods

		// RVA: 0x47E35B4 Offset: 0x47E35B4 VA: 0x47E35B4 Slot: 5
		public void Constructor(IguiOptions boxedOptions) { throw new System.NotImplementedException(); }


		// RVA: 0x47E37BC Offset: 0x47E37BC VA: 0x47E37BC
		public string GetTitleText() { throw new System.NotImplementedException(); }


		// RVA: 0x47E3814 Offset: 0x47E3814 VA: 0x47E3814
		public void SetTitleText(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x47E382C Offset: 0x47E382C VA: 0x47E382C
		public void SetValueText(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x47E3850 Offset: 0x47E3850 VA: 0x47E3850
		public void SetTitleEmoji(Texture2D texture) { throw new System.NotImplementedException(); }


		// RVA: 0x47E39B0 Offset: 0x47E39B0 VA: 0x47E39B0
		public void SetOnSlideDelegateMethod(Action<float> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x47E39B8 Offset: 0x47E39B8 VA: 0x47E39B8
		public void SetOnSlideDelegateMethod(CandySliderOptions.ReturnStringFromFloat callback) { throw new System.NotImplementedException(); }


		// RVA: 0x47E39C0 Offset: 0x47E39C0 VA: 0x47E39C0
		public void SetPoolCallback(Action<CandySlider> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x47E39C8 Offset: 0x47E39C8 VA: 0x47E39C8
		public void SetThumbHandleScale() { throw new System.NotImplementedException(); }


		// RVA: 0x47E3A3C Offset: 0x47E3A3C VA: 0x47E3A3C
		private float RecursivelyGetTotalScaleApplied(Transform child) { throw new System.NotImplementedException(); }


		// RVA: 0x47E3B98 Offset: 0x47E3B98 VA: 0x47E3B98
		public void OnSlide(float sliderValue) { throw new System.NotImplementedException(); }


		// RVA: 0x47E3C58 Offset: 0x47E3C58 VA: 0x47E3C58 Slot: 4
		public Vector2 GetActualSize() { throw new System.NotImplementedException(); }


		// RVA: 0x47E3C74 Offset: 0x47E3C74 VA: 0x47E3C74
		public float GetValue() { throw new System.NotImplementedException(); }


		// RVA: 0x47E3C98 Offset: 0x47E3C98 VA: 0x47E3C98
		public float SetSliderValue(float value) { throw new System.NotImplementedException(); }


		// RVA: 0x47E3CFC Offset: 0x47E3CFC VA: 0x47E3CFC Slot: 6
		public void SetHeightConstraint() { throw new System.NotImplementedException(); }


		// RVA: 0x47E3774 Offset: 0x47E3774 VA: 0x47E3774
		public void SetWidth(float width) { throw new System.NotImplementedException(); }


		// RVA: 0x47E3E84 Offset: 0x47E3E84 VA: 0x47E3E84 Slot: 7
		public void SetSize(Vector2 size) { throw new System.NotImplementedException(); }


		// RVA: 0x47E3ECC Offset: 0x47E3ECC VA: 0x47E3ECC
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
