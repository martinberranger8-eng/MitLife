namespace BitLife.UI.Utils
{
	public sealed class UIListPool<T> // TypeDefIndex: 6932
	{
		// Fields
		private readonly ObjectPool<T> _pool; // 0x0
		private readonly List<T> _active; // 0x0

		// Properties
		public IReadOnlyList<T> Active { get; }

		// Methods

		// RVA: -1 Offset: -1
		public IReadOnlyList<T> get_Active() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x5D6277C Offset: 0x5D6277C VA: 0x5D6277C
		|-UIListPool<object>.get_Active
		*/

		// RVA: -1 Offset: -1
		public void .ctor(T template, Transform parent, Action<T> onCreate) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x5D62784 Offset: 0x5D62784 VA: 0x5D62784
		|-UIListPool<object>..ctor
		*/

		// RVA: -1 Offset: -1
		public void Sync(int count, Action<T, int> bind) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x5D62D70 Offset: 0x5D62D70 VA: 0x5D62D70
		|-UIListPool<object>.Sync
		*/
	}

}
