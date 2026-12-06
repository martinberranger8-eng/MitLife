namespace Game.Seasons.Models
{
	public class CommunityGoalDataModel // TypeDefIndex: 8535
	{
		// Fields
		public string EventId; // 0x10
		public int RequiredCompletions; // 0x18
		public string ObjectiveText; // 0x20
		public bool Active; // 0x28
		public string ObjectiveTitle; // 0x30
		public string Emoji; // 0x38
		public string ObjectiveSubTitle; // 0x40
		public int TotalCompletions; // 0x48
		public int AmountToGain; // 0x4C

		// Properties
		public bool IsComplete { get; }

		// Methods

		// RVA: 0x49E0F68 Offset: 0x49E0F68 VA: 0x49E0F68
		public int GetCompletion() { throw new System.NotImplementedException(); }


		// RVA: 0x49E13C0 Offset: 0x49E13C0 VA: 0x49E13C0
		public bool get_IsComplete() { throw new System.NotImplementedException(); }


		// RVA: 0x49E13D4 Offset: 0x49E13D4 VA: 0x49E13D4
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
