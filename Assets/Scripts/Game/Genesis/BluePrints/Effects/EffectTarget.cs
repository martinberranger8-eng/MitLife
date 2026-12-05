namespace Game.Genesis.BluePrints.Effects
{
	public struct EffectTarget // TypeDefIndex: 8357
	{
		// Fields
		public readonly IGenesisEntity Entity; // 0x0
		public readonly SimPerson HeroPerson; // 0x8

		// Properties
		public bool IsHero { get; }
		public bool IsResolved { get; }
		public string DescribeForLog { get; }

		// Methods

		// RVA: 0x4977E14 Offset: 0x4977E14 VA: 0x4977E14
		private void .ctor(IGenesisEntity entity, SimPerson heroPerson) { throw new System.NotImplementedException(); }

		// RVA: 0x497028C Offset: 0x497028C VA: 0x497028C
		public bool get_IsHero() { throw new System.NotImplementedException(); }

		// RVA: 0x496D670 Offset: 0x496D670 VA: 0x496D670
		public bool get_IsResolved() { throw new System.NotImplementedException(); }

		// RVA: 0x4977E1C Offset: 0x4977E1C VA: 0x4977E1C
		public string get_DescribeForLog() { throw new System.NotImplementedException(); }

		// RVA: 0x496D28C Offset: 0x496D28C VA: 0x496D28C
		public static EffectTarget ForEntity(IGenesisEntity entity) { throw new System.NotImplementedException(); }

		// RVA: 0x4977F18 Offset: 0x4977F18 VA: 0x4977F18
		public static EffectTarget ForHero(SimPerson heroPerson) { throw new System.NotImplementedException(); }
	}

}
