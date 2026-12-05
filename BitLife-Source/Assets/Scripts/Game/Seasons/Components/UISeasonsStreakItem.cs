namespace Game.Seasons.Components
{
	public class UISeasonsStreakItem : MonoBehaviour // TypeDefIndex: 8697
	{
		// Fields
		[SerializeField]
		private STREAK_STATUS streakStatus; // 0x20
		[SerializeField]
		private bool showProgressImageBar; // 0x24
		[SerializeField]
		private TextMeshProUGUI textStreak; // 0x28
		[SerializeField]
		private TextMeshProUGUI textProgress; // 0x30
		[SerializeField]
		private Image imageProgressAmount; // 0x38
		[SerializeField]
		private Animator animator; // 0x40
		private SeasonTimeInfo _lastInfo; // 0x48
		[SerializeField]
		private UISeasonsStreakItem.FullAnimationState state; // 0x50

		// Methods

		// RVA: 0x4A231D0 Offset: 0x4A231D0 VA: 0x4A231D0
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x4A232E8 Offset: 0x4A232E8 VA: 0x4A232E8
		private void OnEnable() { throw new System.NotImplementedException(); }


		// RVA: 0x4A22FFC Offset: 0x4A22FFC VA: 0x4A22FFC
		public void Show(SeasonTimeInfo info) { throw new System.NotImplementedException(); }


		// RVA: 0x4A235F8 Offset: 0x4A235F8 VA: 0x4A235F8
		public void EnableTextUpdate() { throw new System.NotImplementedException(); }


		// RVA: 0x4A23308 Offset: 0x4A23308 VA: 0x4A23308
		private void SetLastStreakCount() { throw new System.NotImplementedException(); }


		// RVA: 0x4A23730 Offset: 0x4A23730 VA: 0x4A23730
		public void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A23744 Offset: 0x4A23744 VA: 0x4A23744
		private void <Awake>b__9_0() { throw new System.NotImplementedException(); }

	}

}
