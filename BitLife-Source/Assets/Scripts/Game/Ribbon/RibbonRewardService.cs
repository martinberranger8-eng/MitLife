namespace Game.Ribbon
{
	public sealed class RibbonRewardService : Service<RibbonRewardService> // TypeDefIndex: 8787
	{
		// Fields
		private ApiRequest _unfinished; // 0x18
		private string _unfinishedRewardId; // 0x20
		private bool _inFlight; // 0x28

		// Properties
		public static bool InFlight { get; }

		// Methods

		// RVA: 0x4A47374 Offset: 0x4A47374 VA: 0x4A47374
		public static bool get_InFlight() { throw new System.NotImplementedException(); }


		// RVA: 0x4A4749C Offset: 0x4A4749C VA: 0x4A4749C
		public static void Claim(RibbonReward reward, Action<int> completed) { throw new System.NotImplementedException(); }


		// RVA: 0x4A4770C Offset: 0x4A4770C VA: 0x4A4770C
		private void Send(RibbonReward reward, Action<int> completed) { throw new System.NotImplementedException(); }


		// RVA: 0x4A47854 Offset: 0x4A47854 VA: 0x4A47854
		private int Apply(string requestId, string rewardId, string body) { throw new System.NotImplementedException(); }


		// RVA: 0x4A3C8F4 Offset: 0x4A3C8F4 VA: 0x4A3C8F4
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
