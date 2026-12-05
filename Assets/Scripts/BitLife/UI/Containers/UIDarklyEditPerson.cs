namespace BitLife.UI.Containers
{
	public class UIDarklyEditPerson : UIDarkly // TypeDefIndex: 7154
	{
		// Fields
		[SerializeField]
		private CandyImage titleEmoji; // 0x60
		[SerializeField]
		private RectTransform titleContainer; // 0x68
		[SerializeField]
		private CandyText details; // 0x70
		[SerializeField]
		private CandyButton nameButton; // 0x78
		[SerializeField]
		private CandyButton appearanceButton; // 0x80
		[SerializeField]
		private CandyButton attributesButton; // 0x88
		[SerializeField]
		private CandyButton specialTalentButton; // 0x90
		[SerializeField]
		private GameObject specialTalentButtonSpacer; // 0x98
		[SerializeField]
		private CandyButton saveButton; // 0xA0
		[SerializeField]
		private RectTransform saveButtonSpacer; // 0xA8
		[SerializeField]
		private RectTransform stack; // 0xB0
		private GodModePersonConfig personConfig; // 0xB8
		private int gender; // 0xC0
		private string firstName; // 0xC8
		private string lastName; // 0xD0
		private int originalAccessoryHeadwear; // 0xD8
		private int originalAccessorySunglasses; // 0xDC
		private int originalAccessoryMasks; // 0xE0
		private int originalAccessoryForeheadTattoo; // 0xE4
		private int originalAccessoryLeftCheekTattoo; // 0xE8
		private int originalAccessoryRightCheekTattoo; // 0xEC
		private string originalVoltronData; // 0xF0

		// Methods

		// RVA: 0x480A214 Offset: 0x480A214 VA: 0x480A214
		public void Setup(Scenario scenario) { throw new System.NotImplementedException(); }

		// RVA: 0x480A2B4 Offset: 0x480A2B4 VA: 0x480A2B4
		public void Setup() { throw new System.NotImplementedException(); }

		// RVA: 0x480A954 Offset: 0x480A954 VA: 0x480A954
		public int UpdateSpecialTalentButton() { throw new System.NotImplementedException(); }

		// RVA: 0x480A78C Offset: 0x480A78C VA: 0x480A78C
		private void RebuildNameButton() { throw new System.NotImplementedException(); }

		// RVA: 0x480AB84 Offset: 0x480AB84 VA: 0x480AB84
		private void ChooseName() { throw new System.NotImplementedException(); }

		// RVA: 0x480ABA8 Offset: 0x480ABA8 VA: 0x480ABA8
		private void ChooseAppearance() { throw new System.NotImplementedException(); }

		// RVA: 0x480AC58 Offset: 0x480AC58 VA: 0x480AC58
		private void ChooseAttributes() { throw new System.NotImplementedException(); }

		// RVA: 0x480AD08 Offset: 0x480AD08 VA: 0x480AD08
		private void SaveButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x480AD0C Offset: 0x480AD0C VA: 0x480AD0C
		private void SaveEditedPerson() { throw new System.NotImplementedException(); }

		// RVA: 0x480AE54 Offset: 0x480AE54 VA: 0x480AE54
		public void BackButtonProcessing() { throw new System.NotImplementedException(); }

		// RVA: 0x480AEA8 Offset: 0x480AEA8 VA: 0x480AEA8 Slot: 14
		public override string GetFirstName() { throw new System.NotImplementedException(); }

		// RVA: 0x480AEB0 Offset: 0x480AEB0 VA: 0x480AEB0 Slot: 15
		public override string GetLastName() { throw new System.NotImplementedException(); }

		// RVA: 0x480AEB8 Offset: 0x480AEB8 VA: 0x480AEB8 Slot: 16
		public override int GetGender() { throw new System.NotImplementedException(); }

		// RVA: 0x480AEC0 Offset: 0x480AEC0 VA: 0x480AEC0 Slot: 17
		public override DataCountry GetCountry() { throw new System.NotImplementedException(); }

		// RVA: 0x480AEC8 Offset: 0x480AEC8 VA: 0x480AEC8 Slot: 18
		public override GodModePersonConfig GetPersonConfig() { throw new System.NotImplementedException(); }

		// RVA: 0x480AED0 Offset: 0x480AED0 VA: 0x480AED0
		public void UpdateWithPersonConfig(GodModePersonConfig personConfig) { throw new System.NotImplementedException(); }

		// RVA: 0x480AED8 Offset: 0x480AED8 VA: 0x480AED8
		public void UpdateWithNames(string firstName, string lastName) { throw new System.NotImplementedException(); }

		// RVA: 0x480B030 Offset: 0x480B030 VA: 0x480B030
		public void UpdateWithSpecialTalent(int specialTalent) { throw new System.NotImplementedException(); }

		// RVA: 0x480B064 Offset: 0x480B064 VA: 0x480B064
		public void ChooseSpecialTalent() { throw new System.NotImplementedException(); }

		// RVA: 0x480B088 Offset: 0x480B088 VA: 0x480B088
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
