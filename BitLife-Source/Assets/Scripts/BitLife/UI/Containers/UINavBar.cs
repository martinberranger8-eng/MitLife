namespace BitLife.UI.Containers
{
	public class UINavBar : MonoBehaviour // TypeDefIndex: 7278
	{
		// Fields
		private const float HEIGHT_O = 166;
		private const float HEIGHT = 107;
		private const float ACHIEVEMENT_POS_IS_BITIZEN = -229;
		private const float CHALLENGE_POS_IS_BITIZEN = -224;
		private const float CHALLENGE_REVEAL_DURATION = 0.25;
		private const float CHALLENGE_POS_TOP = 400;
		private int challengeRequirementCount; // 0x20
		private int challengeCompletedCount; // 0x24
		[SerializeField]
		private RectTransform rect; // 0x28
		[SerializeField]
		private CandyImage safeZoneBackground; // 0x30
		[SerializeField]
		private CandyImage background; // 0x38
		[SerializeField]
		private CandyImage backgroundOverlay; // 0x40
		[SerializeField]
		private CandyButton mainMenuButton; // 0x48
		[SerializeField]
		private CandyImage logo; // 0x50
		[SerializeField]
		private CandyButton bitizenButton; // 0x58
		[SerializeField]
		private CandyImage bitizenSeal; // 0x60
		[SerializeField]
		private CandyButton challengeButton; // 0x68
		[SerializeField]
		private CandyImage challengeBackground; // 0x70
		[SerializeField]
		private CandyImage challengePressedBackground; // 0x78
		[SerializeField]
		private int challengeCount; // 0x80
		[SerializeField]
		private CandyButton activeChallengeButton; // 0x88
		[SerializeField]
		private GameObject checkedBox; // 0x90
		[SerializeField]
		private GameObject uncheckedBox; // 0x98
		[SerializeField]
		private Transform topContainer; // 0xA0
		[SerializeField]
		private CandyText challengeName; // 0xA8
		[SerializeField]
		private CandyImage bottomBarImage; // 0xB0
		[SerializeField]
		private CandyText versionWatermark; // 0xB8
		private Vector2 noSize; // 0xC0
		private bool isInChallenge; // 0xC8
		private List<GameObject> checkboxes; // 0xD0
		private int activeChallengeID; // 0xD8
		private Coroutine revealAnim; // 0xE0
		private UISeasonsDailyBar dailyRewardBarView; // 0xE8
		private UINavBar.ObjectiveType objectiveType; // 0xF0
		private NAV_BAR_BECOME_TYPE becomeType; // 0xF4

		// Properties
		private bool objectiveButtonIsShowing { get; set; }

		// Methods

		// RVA: 0x487B3A4 Offset: 0x487B3A4 VA: 0x487B3A4
		private bool get_objectiveButtonIsShowing() { throw new System.NotImplementedException(); }


		// RVA: 0x487B3AC Offset: 0x487B3AC VA: 0x487B3AC
		private void set_objectiveButtonIsShowing(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x487B3B4 Offset: 0x487B3B4 VA: 0x487B3B4
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x487B5F4 Offset: 0x487B5F4 VA: 0x487B5F4
		private void OnDestroy() { throw new System.NotImplementedException(); }


		// RVA: 0x487B7D0 Offset: 0x487B7D0 VA: 0x487B7D0
		private void OnShowStreakView(UISeasonsStreakBar view, bool visible) { throw new System.NotImplementedException(); }


		// RVA: 0x487BEF0 Offset: 0x487BEF0 VA: 0x487BEF0
		private void OnShowDailyRewardView(UISeasonsDailyBar view, bool visible) { throw new System.NotImplementedException(); }


		// RVA: 0x487BFDC Offset: 0x487BFDC VA: 0x487BFDC
		private void OnRectTransformDimensionsChange() { throw new System.NotImplementedException(); }


		// RVA: 0x487BA28 Offset: 0x487BA28 VA: 0x487BA28
		private void LayoutDailyRewardBar() { throw new System.NotImplementedException(); }


		// RVA: 0x487BFE0 Offset: 0x487BFE0 VA: 0x487BFE0
		private float NavBarEdge(RectTransform element, bool right) { throw new System.NotImplementedException(); }


		// RVA: 0x487C0A0 Offset: 0x487C0A0 VA: 0x487C0A0
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x487C0A8 Offset: 0x487C0A8 VA: 0x487C0A8
		public void Init() { throw new System.NotImplementedException(); }


		// RVA: 0x487C644 Offset: 0x487C644 VA: 0x487C644
		public Vector2 GetActualSize() { throw new System.NotImplementedException(); }


		// RVA: 0x487C660 Offset: 0x487C660 VA: 0x487C660
		private void SetTheme(int themeIndex) { throw new System.NotImplementedException(); }


		// RVA: 0x487C130 Offset: 0x487C130 VA: 0x487C130
		private void UpdateChallengeNumbers() { throw new System.NotImplementedException(); }


		// RVA: 0x487C90C Offset: 0x487C90C VA: 0x487C90C
		public void SetMainMenuButtonOnClickDelegateMethod(Action delegateMethod) { throw new System.NotImplementedException(); }


		// RVA: 0x487C928 Offset: 0x487C928 VA: 0x487C928
		public void SetupWatermark() { throw new System.NotImplementedException(); }


		// RVA: 0x487C284 Offset: 0x487C284 VA: 0x487C284
		public void SetupNavBar() { throw new System.NotImplementedException(); }


		// RVA: 0x487CBA8 Offset: 0x487CBA8 VA: 0x487CBA8
		private void UpdateBecomeButton() { throw new System.NotImplementedException(); }


		// RVA: 0x487D2A0 Offset: 0x487D2A0 VA: 0x487D2A0
		public void UpdateLogoAndBitizenButton() { throw new System.NotImplementedException(); }


		// RVA: 0x487D2C4 Offset: 0x487D2C4 VA: 0x487D2C4
		private void UpdateTheme() { throw new System.NotImplementedException(); }


		// RVA: 0x487D464 Offset: 0x487D464 VA: 0x487D464
		public void UpdateNavBar() { throw new System.NotImplementedException(); }


		// RVA: 0x487D70C Offset: 0x487D70C VA: 0x487D70C
		public void UpdateNavBarTheme() { throw new System.NotImplementedException(); }


		// RVA: 0x487D1BC Offset: 0x487D1BC VA: 0x487D1BC
		public void UpdateChallengeButton() { throw new System.NotImplementedException(); }


		// RVA: 0x487D710 Offset: 0x487D710 VA: 0x487D710
		public void HideSnowWhenMenuOpensInTheWinter() { throw new System.NotImplementedException(); }


		// RVA: 0x487D714 Offset: 0x487D714 VA: 0x487D714
		public void UnHideSnowWhenMenuClosesInWinter() { throw new System.NotImplementedException(); }


		// RVA: 0x487D744 Offset: 0x487D744 VA: 0x487D744
		public void CompleteAchievement() { throw new System.NotImplementedException(); }


		// RVA: 0x487C7E8 Offset: 0x487C7E8 VA: 0x487C7E8
		private void SetHolidayOverlay() { throw new System.NotImplementedException(); }


		// RVA: 0x487C878 Offset: 0x487C878 VA: 0x487C878
		private void SetThemedOverlay() { throw new System.NotImplementedException(); }


		// RVA: 0x487C908 Offset: 0x487C908 VA: 0x487C908
		private void SetAchievementsPosTight() { throw new System.NotImplementedException(); }


		// RVA: 0x487C7B4 Offset: 0x487C7B4 VA: 0x487C7B4
		private void SetAchievementsPosNormal() { throw new System.NotImplementedException(); }


		// RVA: 0x487C7B8 Offset: 0x487C7B8 VA: 0x487C7B8
		private void TurnOnOverlay() { throw new System.NotImplementedException(); }


		// RVA: 0x487C6EC Offset: 0x487C6EC VA: 0x487C6EC
		private void TurnOffOverlay() { throw new System.NotImplementedException(); }


		// RVA: 0x487CFDC Offset: 0x487CFDC VA: 0x487CFDC
		private void SetLogoAndBitizenSeal() { throw new System.NotImplementedException(); }


		// RVA: 0x487D748 Offset: 0x487D748 VA: 0x487D748
		private void SwitchBecomeToBitizenSeal() { throw new System.NotImplementedException(); }


		// RVA: 0x487D74C Offset: 0x487D74C VA: 0x487D74C
		public void BecomeBitizen() { throw new System.NotImplementedException(); }


		// RVA: 0x487D7B0 Offset: 0x487D7B0 VA: 0x487D7B0
		private void ChallengeButtonPressed() { throw new System.NotImplementedException(); }


		// RVA: 0x487D82C Offset: 0x487D82C VA: 0x487D82C
		public void SetupObjectiveButtonForActiveChallenge(int overrideChallengeID = -1, bool forceUpdate = False) { throw new System.NotImplementedException(); }

		// RVA: 0x487DD60 Offset: 0x487DD60 VA: 0x487DD60
		private void CheckBoxTearDownForActiveChallengeButton() { throw new System.NotImplementedException(); }


		// RVA: 0x487DE5C Offset: 0x487DE5C VA: 0x487DE5C
		private void CheckBoxSetupForActiveChallengeButton() { throw new System.NotImplementedException(); }


		// RVA: 0x487E0AC Offset: 0x487E0AC VA: 0x487E0AC
		private void BecomeButtonPressed() { throw new System.NotImplementedException(); }


		// RVA: 0x487E5E4 Offset: 0x487E5E4 VA: 0x487E5E4
		private void ObjectiveButtonPressed() { throw new System.NotImplementedException(); }


		// RVA: 0x487D508 Offset: 0x487D508 VA: 0x487D508
		private void UpdateObjectiveButton() { throw new System.NotImplementedException(); }


		// RVA: 0x487E714 Offset: 0x487E714 VA: 0x487E714
		public void RevealObjectiveButton() { throw new System.NotImplementedException(); }


		// RVA: 0x487E808 Offset: 0x487E808 VA: 0x487E808
		private IEnumerator RevealObjectiveButtonAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x487E678 Offset: 0x487E678 VA: 0x487E678
		public void DismissObjectiveButtonForced() { throw new System.NotImplementedException(); }


		// RVA: 0x487E90C Offset: 0x487E90C VA: 0x487E90C
		public void DismissObjectiveButton() { throw new System.NotImplementedException(); }


		// RVA: 0x487E8A0 Offset: 0x487E8A0 VA: 0x487E8A0
		private IEnumerator RemoveObjectiveButtonAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x487E93C Offset: 0x487E93C VA: 0x487E93C
		private IEnumerator ChallengeVaultButtonFade(float endValue) { throw new System.NotImplementedException(); }


		// RVA: 0x487E9E4 Offset: 0x487E9E4 VA: 0x487E9E4
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
