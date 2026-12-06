namespace Game.Seasons.Controllers
{
	public class SeasonsBarMessageController // TypeDefIndex: 8564
	{
		// Fields
		public static Action<string> OnNextMessage; // 0x0
		private static bool _hasStarted; // 0x8
		private const string _defaultMessage = "Welcome to Seasons!";
		private int _count; // 0x10
		private SeasonsSettings _settings; // 0x18
		private int _currentMessage; // 0x20
		private string _nextMessage; // 0x28

		// Methods

		// RVA: 0x49E5390 Offset: 0x49E5390 VA: 0x49E5390
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x49E5624 Offset: 0x49E5624 VA: 0x49E5624
		public void Init(SeasonsSettings seasonsSettings) { throw new System.NotImplementedException(); }

		// RVA: 0x49E562C Offset: 0x49E562C VA: 0x49E562C
		private void SetData(SeasonTimeInfo _) { throw new System.NotImplementedException(); }

		// RVA: 0x49E5874 Offset: 0x49E5874 VA: 0x49E5874
		private void ReportCurrentMessage() { throw new System.NotImplementedException(); }

		// RVA: 0x49E5774 Offset: 0x49E5774 VA: 0x49E5774
		private void GenerateNextMessage() { throw new System.NotImplementedException(); }

		// RVA: 0x49E5924 Offset: 0x49E5924 VA: 0x49E5924
		private List<string> GetListForState() { throw new System.NotImplementedException(); }

		// RVA: 0x49E5F54 Offset: 0x49E5F54 VA: 0x49E5F54
		private void OnGameSettingsAvailable() { throw new System.NotImplementedException(); }

		// RVA: 0x49E5FA4 Offset: 0x49E5FA4 VA: 0x49E5FA4
		public void Reset() { throw new System.NotImplementedException(); }
	}

}
