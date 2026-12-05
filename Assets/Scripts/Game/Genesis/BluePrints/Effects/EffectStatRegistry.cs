namespace Game.Genesis.BluePrints.Effects
{
	public static class EffectStatRegistry // TypeDefIndex: 8353
	{
		// Fields
		private const int PercentMin = 0;
		private const int PercentMax = 100;
		private static readonly Dictionary<string, EffectStatRegistry.StatDescriptor> ByToken; // 0x0

		// Methods

		// RVA: 0x4975324 Offset: 0x4975324 VA: 0x4975324
		private static void .cctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4975DC8 Offset: 0x4975DC8 VA: 0x4975DC8
		private static void Register(EffectStatRegistry.StatDescriptor descriptor) { throw new System.NotImplementedException(); }

		// RVA: 0x4971570 Offset: 0x4971570 VA: 0x4971570
		public static bool TryGet(string statToken, out EffectStatRegistry.StatDescriptor descriptor) { throw new System.NotImplementedException(); }

		// RVA: 0x4975E84 Offset: 0x4975E84 VA: 0x4975E84
		public static bool IsKnownStat(string statToken) { throw new System.NotImplementedException(); }
	}

}
