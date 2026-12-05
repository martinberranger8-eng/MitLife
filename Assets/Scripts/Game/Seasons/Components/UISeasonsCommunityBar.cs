namespace Game.Seasons.Components
{
	public class UISeasonsCommunityBar : UISeasonsBehaviour // TypeDefIndex: 8688
	{
		// Fields
		[SerializeField]
		private Image background; // 0x40
		[SerializeField]
		private TextMeshProUGUI label; // 0x48
		private SeasonTimeInfo _timeData; // 0x50
		private string _seasonsCommunityGoalTextTemplate; // 0x58
		private string _seasonsCommunityGoalTextTemplateTranslated; // 0x60

		// Methods

		// RVA: 0x4A1F434 Offset: 0x4A1F434 VA: 0x4A1F434
		private void OnEnable() { throw new System.NotImplementedException(); }

		// RVA: 0x4A1F960 Offset: 0x4A1F960 VA: 0x4A1F960
		private void OnDisable() { throw new System.NotImplementedException(); }

		// RVA: 0x4A1FD08 Offset: 0x4A1FD08 VA: 0x4A1FD08 Slot: 7
		protected override void ApplyTheme() { throw new System.NotImplementedException(); }

		// RVA: 0x4A1FD34 Offset: 0x4A1FD34 VA: 0x4A1FD34
		private void TimeData(SeasonTimeInfo timeData) { throw new System.NotImplementedException(); }

		// RVA: 0x4A1F838 Offset: 0x4A1F838 VA: 0x4A1F838
		private void OnGameSettingsAvailable() { throw new System.NotImplementedException(); }

		// RVA: 0x4A1FD3C Offset: 0x4A1FD3C VA: 0x4A1FD3C
		private void OnLanguageChanged(string value) { throw new System.NotImplementedException(); }

		// RVA: 0x4A1FF58 Offset: 0x4A1FF58 VA: 0x4A1FF58
		private void OnNextMessage(string message) { throw new System.NotImplementedException(); }

		// RVA: 0x4A1BD90 Offset: 0x4A1BD90 VA: 0x4A1BD90
		public void SetData(SeasonModel data) { throw new System.NotImplementedException(); }

		// RVA: 0x4A201D0 Offset: 0x4A201D0 VA: 0x4A201D0
		private string GetParsedUniversalString(string text, Dictionary<string, string> dict) { throw new System.NotImplementedException(); }

		// RVA: 0x4A20390 Offset: 0x4A20390 VA: 0x4A20390
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
