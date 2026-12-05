namespace Game.Ribbon
{
	public class RibbonProgression // TypeDefIndex: 8743
	{
		// Fields
		public string RibbonId; // 0x10
		public int MaxLevel; // 0x18
		public int XpCapPerLife; // 0x1C
		public List<RibbonLevelXp> Progression; // 0x20

		// Properties
		[JsonIgnore]
		public int LevelCap { get; }

		// Methods

		// RVA: 0x4A36D6C Offset: 0x4A36D6C VA: 0x4A36D6C
		public int GetXpToReach(int level) { throw new System.NotImplementedException(); }


		// RVA: 0x4A369C0 Offset: 0x4A369C0 VA: 0x4A369C0
		public bool IsMaxLevel(int level) { throw new System.NotImplementedException(); }


		// RVA: 0x4A36B40 Offset: 0x4A36B40 VA: 0x4A36B40
		public int GetXpForNextLevel(int level) { throw new System.NotImplementedException(); }


		// RVA: 0x4A36524 Offset: 0x4A36524 VA: 0x4A36524
		public int get_LevelCap() { throw new System.NotImplementedException(); }


		// RVA: 0x4A36EBC Offset: 0x4A36EBC VA: 0x4A36EBC
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
