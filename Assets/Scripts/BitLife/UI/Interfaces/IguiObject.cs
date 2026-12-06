namespace BitLife.UI.Interfaces
{
	public interface IguiObject // TypeDefIndex: 7064
	{
		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract Vector2 GetActualSize();

		// RVA: -1 Offset: -1 Slot: 1
		public abstract void Constructor(IguiOptions boxedOptions);

		// RVA: -1 Offset: -1 Slot: 2
		public abstract void SetHeightConstraint();

		// RVA: -1 Offset: -1 Slot: 3
		public abstract void SetSize(Vector2 size);
	}

}
