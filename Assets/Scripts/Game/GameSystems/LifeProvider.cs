namespace Game.GameSystems
{
	public abstract class LifeProvider : Provider // TypeDefIndex: 9017
	{
		// Fields
		private static readonly List<LifeProvider> Instances; // 0x0
		private List<LifeData> _data; // 0x20
		[CompilerGenerated]
		private Life <SourceLife>k__BackingField; // 0x28
		[CompilerGenerated]
		private readonly List<LifeData> <Unreadable>k__BackingField; // 0x30
		private bool _loaded; // 0x38

		// Properties
		protected abstract LifeData[][] DataGroups { get; }
		public List<LifeData> Data { get; }
		public Life SourceLife { get; set; }
		public List<LifeData> Unreadable { get; }

		// Methods

		[RuntimeInitializeOnLoadMethod(1)]
		// RVA: 0x4A9941C Offset: 0x4A9941C VA: 0x4A9941C
		private static void Subscribe() { throw new System.NotImplementedException(); }

		// RVA: 0x4A995E8 Offset: 0x4A995E8 VA: 0x4A995E8
		private static void ReadAll(Life life) { throw new System.NotImplementedException(); }

		// RVA: 0x4A99CE8 Offset: 0x4A99CE8 VA: 0x4A99CE8
		private static void WriteAll(Life life, int slotIndex) { throw new System.NotImplementedException(); }

		// RVA: -1 Offset: -1
		public static void WriteNow<T>() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x572C968 Offset: 0x572C968 VA: 0x572C968
		|-LifeProvider.WriteNow<object>
		*/

		// RVA: -1 Offset: -1 Slot: 6
		protected abstract LifeData[][] get_DataGroups();

		// RVA: 0x4A9A3DC Offset: 0x4A9A3DC VA: 0x4A9A3DC
		public List<LifeData> get_Data() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A9A544 Offset: 0x4A9A544 VA: 0x4A9A544
		public Life get_SourceLife() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A9A54C Offset: 0x4A9A54C VA: 0x4A9A54C
		private void set_SourceLife(Life value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A9A554 Offset: 0x4A9A554 VA: 0x4A9A554
		public List<LifeData> get_Unreadable() { throw new System.NotImplementedException(); }

		// RVA: 0x4A9A55C Offset: 0x4A9A55C VA: 0x4A9A55C Slot: 4
		public override IEnumerator Load(Action<bool> onComplete) { throw new System.NotImplementedException(); }

		// RVA: 0x4A9A5F8 Offset: 0x4A9A5F8 VA: 0x4A9A5F8 Slot: 5
		public override void Unload() { throw new System.NotImplementedException(); }

		// RVA: 0x4A99878 Offset: 0x4A99878 VA: 0x4A99878
		private void Read(Life life) { throw new System.NotImplementedException(); }

		// RVA: 0x4A99F80 Offset: 0x4A99F80 VA: 0x4A99F80
		private void Write(Life life) { throw new System.NotImplementedException(); }

		// RVA: 0x4A9A854 Offset: 0x4A9A854 VA: 0x4A9A854
		protected void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A9A8D4 Offset: 0x4A9A8D4 VA: 0x4A9A8D4
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
