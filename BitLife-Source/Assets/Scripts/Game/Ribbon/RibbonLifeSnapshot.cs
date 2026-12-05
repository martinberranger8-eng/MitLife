namespace Game.Ribbon
{
	[Serializable]
	public sealed class RibbonLifeSnapshot // TypeDefIndex: 8797
	{
		// Fields
		public string LifeGuid; // 0x10
		public string RibbonId; // 0x18
		public int XpEarned; // 0x20
		public int XpScenario; // 0x24
		public int XpTracked; // 0x28
		public int XpBaseline; // 0x2C
		public string Result; // 0x30
		public string ConnectionReason; // 0x38

		// Properties
		[JsonIgnore]
		public bool IsValid { get; }

		// Methods

		// RVA: 0x4A4CA98 Offset: 0x4A4CA98 VA: 0x4A4CA98
		public bool get_IsValid() { throw new System.NotImplementedException(); }


		// RVA: 0x4A44F1C Offset: 0x4A44F1C VA: 0x4A44F1C
		public static RibbonLifeSnapshot Capture() { throw new System.NotImplementedException(); }


		// RVA: 0x4A39990 Offset: 0x4A39990 VA: 0x4A39990
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
