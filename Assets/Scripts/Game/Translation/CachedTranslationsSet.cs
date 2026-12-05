namespace Game.Translation
{
	public class CachedTranslationsSet // TypeDefIndex: 8435
	{
		// Fields
		public const int DefaultComposedCapacity = 8192;
		private readonly HashSet<ulong> translatedIds; // 0x10
		private readonly int composedCapacity; // 0x18
		private int composedCount; // 0x1C
		private bool capLogged; // 0x20

		// Properties
		public int Count { get; }

		// Methods

		// RVA: 0x499B044 Offset: 0x499B044 VA: 0x499B044
		public void .ctor(int composedCapacity = 8192) { throw new System.NotImplementedException(); }

		// RVA: 0x499B0D8 Offset: 0x499B0D8 VA: 0x499B0D8
		public int get_Count() { throw new System.NotImplementedException(); }

		// RVA: 0x499B124 Offset: 0x499B124 VA: 0x499B124
		public bool Add(ulong translatedId, bool composed = False) { throw new System.NotImplementedException(); }

		// RVA: 0x499B298 Offset: 0x499B298 VA: 0x499B298
		public bool Contains(ulong translatedId) { throw new System.NotImplementedException(); }

		// RVA: 0x499B2FC Offset: 0x499B2FC VA: 0x499B2FC
		public void Clear() { throw new System.NotImplementedException(); }
	}

}
