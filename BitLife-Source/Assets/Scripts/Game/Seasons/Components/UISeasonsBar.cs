namespace Game.Seasons.Components
{
	public class UISeasonsBar : MonoBehaviour // TypeDefIndex: 8681
	{
		// Fields
		[SerializeField]
		private UISeasonsBar.SectionType activeSection; // 0x20
		[SerializeField]
		private List<UISeasonsBar.ItemSection> sections; // 0x28
		[SerializeField]
		private TextMeshProUGUI nextSeasonInfoBarLabel; // 0x30
		[SerializeField]
		private Animator animator; // 0x38
		[SerializeField]
		private THEME activeTheme; // 0x40
		private bool _animationActive; // 0x44
		private bool _countDownActive; // 0x45
		private int _realTimeSeconds; // 0x48

		// Methods

		// RVA: 0x4A1CED0 Offset: 0x4A1CED0 VA: 0x4A1CED0
		public void OnItemClicked(UISeasonsItem item) { throw new System.NotImplementedException(); }


		// RVA: 0x4A1D198 Offset: 0x4A1D198 VA: 0x4A1D198
		public void UpdateScreen() { throw new System.NotImplementedException(); }


		// RVA: 0x4A1D1F0 Offset: 0x4A1D1F0 VA: 0x4A1D1F0
		private void OnEnable() { throw new System.NotImplementedException(); }


		// RVA: 0x4A1D3CC Offset: 0x4A1D3CC VA: 0x4A1D3CC
		private void OnSeasonTimeChanged(SeasonTimeInfo info) { throw new System.NotImplementedException(); }


		// RVA: 0x4A1D70C Offset: 0x4A1D70C VA: 0x4A1D70C
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x4A1D8D8 Offset: 0x4A1D8D8 VA: 0x4A1D8D8
		private void OnUpdateCustomLifeStatus(Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x4A1B944 Offset: 0x4A1B944 VA: 0x4A1B944
		public void RefreshData(SeasonModel _) { throw new System.NotImplementedException(); }


		// RVA: 0x4A1D3E0 Offset: 0x4A1D3E0 VA: 0x4A1D3E0
		private void UpdateUiCountDown() { throw new System.NotImplementedException(); }


		// RVA: 0x4A1D9BC Offset: 0x4A1D9BC VA: 0x4A1D9BC
		private void SetNextSeasonMessage(string seasonName, Nullable<TimeSpan> timeUntilStart) { throw new System.NotImplementedException(); }


		// RVA: 0x4A1DBE4 Offset: 0x4A1DBE4 VA: 0x4A1DBE4
		private IEnumerator TransitionAnimation(UISeasonsBar.SectionType type) { throw new System.NotImplementedException(); }


		// RVA: 0x4A1DC84 Offset: 0x4A1DC84 VA: 0x4A1DC84
		private bool AnimationCondition() { throw new System.NotImplementedException(); }


		// RVA: 0x4A1D8DC Offset: 0x4A1D8DC VA: 0x4A1D8DC
		private void ShowSection(UISeasonsBar.SectionType sectionType) { throw new System.NotImplementedException(); }


		// RVA: 0x4A1DD54 Offset: 0x4A1DD54 VA: 0x4A1DD54
		private void ShowTheme(THEME theme) { throw new System.NotImplementedException(); }


		// RVA: 0x4A1DE0C Offset: 0x4A1DE0C VA: 0x4A1DE0C
		public void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A1DE14 Offset: 0x4A1DE14 VA: 0x4A1DE14
		private bool <OnItemClicked>b__8_0(UISeasonsBar.ItemSection i) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A1DE38 Offset: 0x4A1DE38 VA: 0x4A1DE38
		private void <ShowTheme>b__20_0(UISeasonsBar.ItemSection i) { throw new System.NotImplementedException(); }

	}

}
