namespace Game.GameSystems
{
	public interface IConfigSource // TypeDefIndex: 9009
	{
		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract IEnumerator Fetch(string configId, Action<string> onLoaded);
	}

}
