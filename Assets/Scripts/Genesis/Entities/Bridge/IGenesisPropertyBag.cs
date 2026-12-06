namespace Genesis.Entities.Bridge
{
	public interface IGenesisPropertyBag : IGenesisEntity // TypeDefIndex: 6741
	{
		// Properties
		public abstract string Handle { get; }
		public abstract IReadOnlyList<string> PropKeys { get; }

		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract string get_Handle();

		// RVA: -1 Offset: -1 Slot: 1
		public abstract void SetProp(string key, string value);

		// RVA: -1 Offset: -1 Slot: 2
		public abstract string GetProp(string key, string fallback = "");

		// RVA: -1 Offset: -1 Slot: 3
		public abstract int GetPropInt(string key, int fallback = 0);

		// RVA: -1 Offset: -1 Slot: 4
		public abstract float GetPropFloat(string key, float fallback = 0);

		// RVA: -1 Offset: -1 Slot: 5
		public abstract bool GetPropBool(string key, bool fallback = False);

		// RVA: -1 Offset: -1 Slot: 6
		public abstract bool HasProp(string key);

		// RVA: -1 Offset: -1 Slot: 7
		public abstract IReadOnlyList<string> get_PropKeys();

		// RVA: -1 Offset: -1 Slot: 8
		public abstract string GetNativeName();

		// RVA: -1 Offset: -1 Slot: 9
		public abstract int GetNativeAge();

		// RVA: -1 Offset: -1 Slot: 10
		public abstract int GetNativeGender();

		// RVA: -1 Offset: -1 Slot: 11
		public abstract bool GetNativeAlive();
	}

}
