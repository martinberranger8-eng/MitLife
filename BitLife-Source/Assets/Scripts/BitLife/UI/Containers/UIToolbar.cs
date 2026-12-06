namespace BitLife.UI.Containers
{
	public class UIToolbar : MonoBehaviour // TypeDefIndex: 7305
	{
		// Fields
		private const string INFANT = "Infant";
		private const string OCCUPATION = "Occupation";
		private const string SCHOOL = "School";
		private const string JOB = "Job";
		private const string PRISON = "Prison";
		private const string SEASON_DEAD = "Time is Up!";
		private const string JUVIE = "Juvie";
		private const string DEATH = "Death";
		private const string SMALLBUTTON2 = "Assets";
		private const string SMALLBUTTON3 = "Relationships";
		private const string SMALLBUTTON4 = "Activities";
		private const string AGEBUTTON = "Age";
		private const float HEIGHT = 252;
		private const float WIDTH = 1242;
		private const int SMALL_BUTTON_COUNT = 4;
		public readonly int SMALL_BUTTON_STATE_COUNT; // 0x20
		public readonly int BIG_BUTTON_STATE_COUNT; // 0x24
		public readonly int AGE_DOWN_STATE_COUNT; // 0x28
		public readonly int TOOLBAR_STATE_COUNT; // 0x2C
		private const float ALPHA_THRESHOLD = 0.001;
		private readonly Color grayColor; // 0x30
		[SerializeField]
		private AccessibleUIGroupRoot uapGroup; // 0x40
		[SerializeField]
		private CandyImage background; // 0x48
		[SerializeField]
		private CandyImage buttonsBackgroud; // 0x50
		public CandyButton smallButton1; // 0x58
		public CandyButton smallButton2; // 0x60
		public CandyButton smallButton3; // 0x68
		public CandyButton smallButton4; // 0x70
		public CandyButton ageDownButton; // 0x78
		public CandyButton bigButton_NewLife; // 0x80
		public CandyButton bigButton_AgeUp; // 0x88
		public AnimationImageSequence NewLifeSequence; // 0x90
		public AnimationImageSequence NewLifeSequencePressed; // 0x98
		public AccessibleCandyButton smallButton1UAP; // 0xA0
		[SerializeField]
		private GameObject partiallyDisabledOverlay; // 0xA8
		[SerializeField]
		private GameObject completelyDisabledOverlay; // 0xB0
		[SerializeField]
		private ConstraintScaleBgUI scale; // 0xB8
		private int currentState_ButtonOne; // 0xC0
		private UIStatesBigB currentState_BigButton; // 0xC4
		private UIStatesAgeDown currentState_AgeDown; // 0xC8
		private UIStatesToolbar currentState_Toolbar; // 0xCC
		private bool ageDownIsOff; // 0xD0
		private int fontType; // 0xD4
		private int themeIndex; // 0xD8

		// Properties
		public AccessibleUIGroupRoot UapGroup { get; }

		// Methods

		// RVA: 0x48866B8 Offset: 0x48866B8 VA: 0x48866B8
		public AccessibleUIGroupRoot get_UapGroup() { throw new System.NotImplementedException(); }


		// RVA: 0x48866C0 Offset: 0x48866C0 VA: 0x48866C0
		public void Init() { throw new System.NotImplementedException(); }


		// RVA: 0x4886814 Offset: 0x4886814 VA: 0x4886814
		public void SetAgeUpPartialClickablility() { throw new System.NotImplementedException(); }


		// RVA: 0x4886898 Offset: 0x4886898 VA: 0x4886898
		public int GetT1ButtonState() { throw new System.NotImplementedException(); }


		// RVA: 0x48868A0 Offset: 0x48868A0 VA: 0x48868A0
		public UIStatesBigB GetCurrentState_BigB() { throw new System.NotImplementedException(); }


		// RVA: 0x48868A8 Offset: 0x48868A8 VA: 0x48868A8
		public UIStatesAgeDown GetCurrentState_AgeDown() { throw new System.NotImplementedException(); }


		// RVA: 0x48868B0 Offset: 0x48868B0 VA: 0x48868B0
		public UIStatesToolbar GetCurrentState_Toolbar() { throw new System.NotImplementedException(); }


		// RVA: 0x48868B8 Offset: 0x48868B8 VA: 0x48868B8
		public void ChangeState_ButtonOne(int state) { throw new System.NotImplementedException(); }


		// RVA: 0x48868C0 Offset: 0x48868C0 VA: 0x48868C0
		private void UpdateT1() { throw new System.NotImplementedException(); }


		// RVA: 0x4886E5C Offset: 0x4886E5C VA: 0x4886E5C
		public void ChangeState_BigButton(UIStatesBigB state) { throw new System.NotImplementedException(); }


		// RVA: 0x4886F68 Offset: 0x4886F68 VA: 0x4886F68
		public void ChangeState_AgeDown(UIStatesAgeDown state) { throw new System.NotImplementedException(); }


		// RVA: 0x48872C8 Offset: 0x48872C8 VA: 0x48872C8
		public void SetToolbarState(int state) { throw new System.NotImplementedException(); }


		// RVA: 0x488761C Offset: 0x488761C VA: 0x488761C
		private void TurnOn_PartiallyDisabledOverlay() { throw new System.NotImplementedException(); }


		// RVA: 0x48876C4 Offset: 0x48876C4 VA: 0x48876C4
		private void TurnOff_PartiallyDisabledOverlay() { throw new System.NotImplementedException(); }


		// RVA: 0x4887768 Offset: 0x4887768 VA: 0x4887768
		private void TurnOn_CompletelyDisabledOverlay() { throw new System.NotImplementedException(); }


		// RVA: 0x4887810 Offset: 0x4887810 VA: 0x4887810
		private void TurnOff_CompletelyDisabledOverlay() { throw new System.NotImplementedException(); }


		// RVA: 0x488683C Offset: 0x488683C VA: 0x488683C
		private void ToolbarFresh() { throw new System.NotImplementedException(); }


		// RVA: 0x4887388 Offset: 0x4887388 VA: 0x4887388
		private void ToolbarAlive() { throw new System.NotImplementedException(); }


		// RVA: 0x488743C Offset: 0x488743C VA: 0x488743C
		private void ToolbarJailed() { throw new System.NotImplementedException(); }


		// RVA: 0x488754C Offset: 0x488754C VA: 0x488754C
		private void ToolbarSeasonTimeout() { throw new System.NotImplementedException(); }


		// RVA: 0x48874F0 Offset: 0x48874F0 VA: 0x48874F0
		private void ToolbarDead() { throw new System.NotImplementedException(); }


		// RVA: 0x4887950 Offset: 0x4887950 VA: 0x4887950
		public void HandleAgeDownState(int forcedState = -1) { throw new System.NotImplementedException(); }

		// RVA: 0x4887BE4 Offset: 0x4887BE4 VA: 0x4887BE4
		public bool IsTButtonActiveAndAvailable(int TIndex) { throw new System.NotImplementedException(); }


		// RVA: 0x4886EAC Offset: 0x4886EAC VA: 0x4886EAC
		private void NewLife() { throw new System.NotImplementedException(); }


		// RVA: 0x4886F0C Offset: 0x4886F0C VA: 0x4886F0C
		private void AgeUp() { throw new System.NotImplementedException(); }


		// RVA: 0x4886FD8 Offset: 0x4886FD8 VA: 0x4886FD8
		private void AgeDownOff() { throw new System.NotImplementedException(); }


		// RVA: 0x4887094 Offset: 0x4887094 VA: 0x4887094
		private void AgeDownDisabled() { throw new System.NotImplementedException(); }


		// RVA: 0x48871A8 Offset: 0x48871A8 VA: 0x48871A8
		private void AgeDownTimeMachine() { throw new System.NotImplementedException(); }


		// RVA: 0x4887B48 Offset: 0x4887B48 VA: 0x4887B48
		private void DisableSmallButtons2to4() { throw new System.NotImplementedException(); }


		// RVA: 0x48878B4 Offset: 0x48878B4 VA: 0x48878B4
		private void DisableAllSmallButtons() { throw new System.NotImplementedException(); }


		// RVA: 0x4887AAC Offset: 0x4887AAC VA: 0x4887AAC
		private void EnableAllSmallButttons() { throw new System.NotImplementedException(); }


		// RVA: 0x4887D2C Offset: 0x4887D2C VA: 0x4887D2C
		public void UpdateToolBar(int T1ButtonState) { throw new System.NotImplementedException(); }


		// RVA: 0x4886750 Offset: 0x4886750 VA: 0x4886750
		public void UpdateToolBarTheme() { throw new System.NotImplementedException(); }


		// RVA: 0x4887C68 Offset: 0x4887C68 VA: 0x4887C68
		private void SetNewLifeTheme() { throw new System.NotImplementedException(); }


		// RVA: 0x4888098 Offset: 0x4888098 VA: 0x4888098
		private void UpdateTs() { throw new System.NotImplementedException(); }


		// RVA: 0x4887F00 Offset: 0x4887F00 VA: 0x4887F00
		public void SetupBackground() { throw new System.NotImplementedException(); }


		// RVA: 0x4887FA4 Offset: 0x4887FA4 VA: 0x4887FA4
		public void SetupButtonBackground() { throw new System.NotImplementedException(); }


		// RVA: 0x4887D58 Offset: 0x4887D58 VA: 0x4887D58
		public void TranslateBar() { throw new System.NotImplementedException(); }


		// RVA: 0x48881F4 Offset: 0x48881F4 VA: 0x48881F4
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
