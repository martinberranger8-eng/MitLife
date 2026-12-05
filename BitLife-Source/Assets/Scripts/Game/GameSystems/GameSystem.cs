namespace Game.GameSystems
{
	public abstract class GameSystem // TypeDefIndex: 8966
	{
		// Fields
		[CompilerGenerated]
		private static Action<GameSystem, string> StopRequested; // 0x0
		[CompilerGenerated]
		private GameSystemStatus <Status>k__BackingField; // 0x10
		[CompilerGenerated]
		private float <StartTime>k__BackingField; // 0x14
		private List<Provider> _providers; // 0x18
		private List<Service> _services; // 0x20
		private bool _stopRequested; // 0x28
		private string _stopReason; // 0x30
		private bool _restartRequested; // 0x38
		private int _loadedGeneration; // 0x3C
		private readonly HashSet<object> _inflightTasks; // 0x40

		// Properties
		public GameSystemStatus Status { get; set; }
		public float StartTime { get; set; }
		public bool IsStoppingOrStopped { get; }
		public string StoppedError { get; }
		public bool HasStaleLiveConfig { get; }
		public bool IsStoppedOffline { get; }
		protected abstract Provider[][] ProviderGroups { get; }
		protected abstract Service[][] ServiceGroups { get; }
		public IReadOnlyList<Provider[]> ProviderStartGroups { get; }
		public IReadOnlyList<Service[]> ServiceStartGroups { get; }
		public List<Provider> Providers { get; }
		public List<Service> Services { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4A8B500 Offset: 0x4A8B500 VA: 0x4A8B500
		public static void add_StopRequested(Action<GameSystem, string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A8B5D0 Offset: 0x4A8B5D0 VA: 0x4A8B5D0
		public static void remove_StopRequested(Action<GameSystem, string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A8B6A0 Offset: 0x4A8B6A0 VA: 0x4A8B6A0
		public GameSystemStatus get_Status() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A8B6A8 Offset: 0x4A8B6A8 VA: 0x4A8B6A8
		private void set_Status(GameSystemStatus value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A8B6B0 Offset: 0x4A8B6B0 VA: 0x4A8B6B0
		public float get_StartTime() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A8B6B8 Offset: 0x4A8B6B8 VA: 0x4A8B6B8
		private void set_StartTime(float value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A8B6C0 Offset: 0x4A8B6C0 VA: 0x4A8B6C0
		public bool get_IsStoppingOrStopped() { throw new System.NotImplementedException(); }


		// RVA: 0x4A8B6E4 Offset: 0x4A8B6E4 VA: 0x4A8B6E4
		public string get_StoppedError() { throw new System.NotImplementedException(); }


		// RVA: 0x4A8BA84 Offset: 0x4A8BA84 VA: 0x4A8BA84
		public bool get_HasStaleLiveConfig() { throw new System.NotImplementedException(); }


		// RVA: 0x4A8BBC4 Offset: 0x4A8BBC4 VA: 0x4A8BBC4
		public bool get_IsStoppedOffline() { throw new System.NotImplementedException(); }


		// RVA: 0x4A8BD34 Offset: 0x4A8BD34 VA: 0x4A8BD34
		public bool IsTaskInFlight(object entry) { throw new System.NotImplementedException(); }


		// RVA: -1 Offset: -1 Slot: 4
		protected abstract Provider[][] get_ProviderGroups();

		// RVA: -1 Offset: -1 Slot: 5
		protected abstract Service[][] get_ServiceGroups();

		// RVA: 0x4A8BD98 Offset: 0x4A8BD98 VA: 0x4A8BD98
		public IReadOnlyList<Provider[]> get_ProviderStartGroups() { throw new System.NotImplementedException(); }


		// RVA: 0x4A8BDA4 Offset: 0x4A8BDA4 VA: 0x4A8BDA4
		public IReadOnlyList<Service[]> get_ServiceStartGroups() { throw new System.NotImplementedException(); }


		// RVA: 0x4A8B91C Offset: 0x4A8B91C VA: 0x4A8B91C
		public List<Provider> get_Providers() { throw new System.NotImplementedException(); }


		// RVA: 0x4A8BDB0 Offset: 0x4A8BDB0 VA: 0x4A8BDB0
		public List<Service> get_Services() { throw new System.NotImplementedException(); }


		// RVA: 0x4A8BF18 Offset: 0x4A8BF18 VA: 0x4A8BF18
		public IEnumerator Initialize() { throw new System.NotImplementedException(); }


		// RVA: 0x4A8BFDC Offset: 0x4A8BFDC VA: 0x4A8BFDC
		private IEnumerator InitializeRoutine() { throw new System.NotImplementedException(); }


		// RVA: 0x4A8C074 Offset: 0x4A8C074 VA: 0x4A8C074
		private IEnumerator StartServices() { throw new System.NotImplementedException(); }


		// RVA: 0x4A8C10C Offset: 0x4A8C10C VA: 0x4A8C10C
		public IEnumerator ReloadData() { throw new System.NotImplementedException(); }


		// RVA: 0x4A8C1D0 Offset: 0x4A8C1D0 VA: 0x4A8C1D0
		private IEnumerator ReloadDataRoutine() { throw new System.NotImplementedException(); }


		// RVA: 0x4A8C268 Offset: 0x4A8C268 VA: 0x4A8C268
		public void Stop(string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x4A8C67C Offset: 0x4A8C67C VA: 0x4A8C67C
		public void Restart(string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x4A8C510 Offset: 0x4A8C510 VA: 0x4A8C510
		private IEnumerator Teardown(string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x4A8C888 Offset: 0x4A8C888 VA: 0x4A8C888
		private IEnumerator TeardownRoutine(string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x4A8C924 Offset: 0x4A8C924 VA: 0x4A8C924
		private IEnumerator LoadProvider(Provider provider) { throw new System.NotImplementedException(); }


		// RVA: 0x4A8C9C0 Offset: 0x4A8C9C0 VA: 0x4A8C9C0
		private void OnProviderFailedAfterLoad(Provider provider) { throw new System.NotImplementedException(); }


		// RVA: 0x4A8CA50 Offset: 0x4A8CA50 VA: 0x4A8CA50
		private void StopIfFailed(object entry, string step, Nullable<bool> reply, string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x4A8CC4C Offset: 0x4A8CC4C VA: 0x4A8CC4C
		private IEnumerator Track(object entry, IEnumerator routine) { throw new System.NotImplementedException(); }


		// RVA: 0x4A8CCF8 Offset: 0x4A8CCF8 VA: 0x4A8CCF8
		private IEnumerator StartService(Service service) { throw new System.NotImplementedException(); }


		// RVA: 0x4A8CD94 Offset: 0x4A8CD94 VA: 0x4A8CD94
		private IEnumerator StopService(Service service) { throw new System.NotImplementedException(); }


		// RVA: 0x4A8CE84 Offset: 0x4A8CE84 VA: 0x4A8CE84
		private IEnumerator Run(Service service, string step, IEnumerator routine, Action onDone) { throw new System.NotImplementedException(); }


		// RVA: -1 Offset: -1
		private static IEnumerator RunInOrder<T>(T[][] groups, Func<T, IEnumerator> run, Func<bool> cancelled) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x570C3C4 Offset: 0x570C3C4 VA: 0x570C3C4
		|-GameSystem.RunInOrder<object>
		|
		|-RVA: 0x570C464 Offset: 0x570C464 VA: 0x570C464
		|-GameSystem.RunInOrder<__Il2CppFullySharedGenericType>
		*/

		// RVA: 0x4A8C5E0 Offset: 0x4A8C5E0 VA: 0x4A8C5E0
		private static string ReasonSuffix(string reason) { throw new System.NotImplementedException(); }


		// RVA: -1 Offset: -1 Slot: 6
		protected abstract void OnInitialized();

		// RVA: 0x4A8CF44 Offset: 0x4A8CF44 VA: 0x4A8CF44 Slot: 7
		protected virtual void OnStopped() { throw new System.NotImplementedException(); }

		// RVA: 0x4A8CF48 Offset: 0x4A8CF48 VA: 0x4A8CF48
		protected void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A8CFC8 Offset: 0x4A8CFC8 VA: 0x4A8CFC8
		private bool <InitializeRoutine>b__40_0() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A8CFD0 Offset: 0x4A8CFD0 VA: 0x4A8CFD0
		private bool <StartServices>b__41_0() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A8CFD8 Offset: 0x4A8CFD8 VA: 0x4A8CFD8
		private IEnumerator <ReloadDataRoutine>b__43_0(Provider provider) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A8D0B4 Offset: 0x4A8D0B4 VA: 0x4A8D0B4
		private bool <ReloadDataRoutine>b__43_1() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A8D0C4 Offset: 0x4A8D0C4 VA: 0x4A8D0C4
		private IEnumerator <TeardownRoutine>b__47_0(Service service) { throw new System.NotImplementedException(); }

	}

}
