namespace Backend.GameCenter
{
	public class GameCenterAchievements // TypeDefIndex: 9665
	{
		// Fields
		private const string GAME_CENTER_ID_PREFIX = "com.candywriter.bitlife.achievement.early.";
		private const float COMPLETE_PROGRESS = 100;
		private bool _isDebug; // 0x10
		private HashSet<string> _bitLifeAchievementIds; // 0x18

		// Methods

		// RVA: 0x4B76F14 Offset: 0x4B76F14 VA: 0x4B76F14
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4B77570 Offset: 0x4B77570 VA: 0x4B77570
		public bool ToggleIsDebug() { throw new System.NotImplementedException(); }

		// RVA: 0x4B7758C Offset: 0x4B7758C VA: 0x4B7758C
		public bool ContainsBitLifeId(string bitLifeAchievementId) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(GameCenterAchievements.<CompleteByBitLifeId>d__7))]
		// RVA: 0x4B775F0 Offset: 0x4B775F0 VA: 0x4B775F0
		public void CompleteByBitLifeId(string bitLifeAchievementId) { throw new System.NotImplementedException(); }

		// RVA: 0x4B7768C Offset: 0x4B7768C VA: 0x4B7768C
		private string FormatGameCenterIdByBitLifeId(string bitLifeAchievementId) { throw new System.NotImplementedException(); }
	}

}
