namespace Game.GuidedExperiences
{
	public interface IGuidedExperienceView // TypeDefIndex: 8939
	{
		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract void ShowHighlight(IReadOnlyList<UIComponent> targets, HighlightStyle style);

		// RVA: -1 Offset: -1 Slot: 1
		public abstract void ClearHighlight();

		// RVA: -1 Offset: -1 Slot: 2
		public abstract void ShowText(string text);

		// RVA: -1 Offset: -1 Slot: 3
		public abstract void ClearText();

		// RVA: -1 Offset: -1 Slot: 4
		public abstract void Clear();
	}

}
