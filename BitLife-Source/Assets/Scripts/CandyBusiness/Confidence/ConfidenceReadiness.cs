namespace CandyBusiness.Confidence
{
	public sealed class ConfidenceReadiness // TypeDefIndex: 9355
	{
		// Fields
		[CompilerGenerated]
		private static readonly ConfidenceReadiness <Shared>k__BackingField; // 0x0
		private readonly List<ConfidenceReadiness.ISubscription> subscriptions; // 0x10
		private IFeatureClient client; // 0x18
		private string accountId; // 0x20
		private int generation; // 0x28
		[CompilerGenerated]
		private string <LastFailure>k__BackingField; // 0x30

		// Properties
		public static ConfidenceReadiness Shared { get; }
		public string LastFailure { get; set; }
		public int Generation { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4B1B480 Offset: 0x4B1B480 VA: 0x4B1B480
		public static ConfidenceReadiness get_Shared() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B1B4FC Offset: 0x4B1B4FC VA: 0x4B1B4FC
		public string get_LastFailure() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B1B504 Offset: 0x4B1B504 VA: 0x4B1B504
		private void set_LastFailure(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4B1B50C Offset: 0x4B1B50C VA: 0x4B1B50C
		public int get_Generation() { throw new System.NotImplementedException(); }


		// RVA: 0x4B1B514 Offset: 0x4B1B514 VA: 0x4B1B514
		public int BeginResolution(string playerId) { throw new System.NotImplementedException(); }


		// RVA: 0x4B1278C Offset: 0x4B1278C VA: 0x4B1278C
		public void Invalidate(string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x4B1B530 Offset: 0x4B1B530 VA: 0x4B1B530
		public void Fail(int requestGeneration, string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x4B1B548 Offset: 0x4B1B548 VA: 0x4B1B548
		public void Publish(int requestGeneration, string playerId, IFeatureClient resolvedClient) { throw new System.NotImplementedException(); }


		// RVA: -1 Offset: -1
		public IDisposable WhenResolved<T>(string playerId, Func<IFeatureClient, ResolutionDetails<T>> evaluate, Func<T, bool> validate, Action<T> ready) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x568EDFC Offset: 0x568EDFC VA: 0x568EDFC
		|-ConfidenceReadiness.WhenResolved<bool>
		|
		|-RVA: 0x568EF80 Offset: 0x568EF80 VA: 0x568EF80
		|-ConfidenceReadiness.WhenResolved<object>
		|
		|-RVA: 0x568F104 Offset: 0x568F104 VA: 0x568F104
		|-ConfidenceReadiness.WhenResolved<__Il2CppFullySharedGenericType>
		*/

		// RVA: 0x4B1B630 Offset: 0x4B1B630 VA: 0x4B1B630
		private void TryDeliver(ConfidenceReadiness.ISubscription subscription) { throw new System.NotImplementedException(); }


		// RVA: 0x4B1B808 Offset: 0x4B1B808 VA: 0x4B1B808
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4B1B888 Offset: 0x4B1B888 VA: 0x4B1B888
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
