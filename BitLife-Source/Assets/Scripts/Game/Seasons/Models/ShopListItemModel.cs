namespace Game.Seasons.Models
{
	public class ShopListItemModel // TypeDefIndex: 8537
	{
		// Fields
		public string ItemId; // 0x10
		public string Title; // 0x18
		public string Subtitle; // 0x20
		public string Emoji; // 0x28
		public int Cost; // 0x30
		public string EventId; // 0x38
		public string ItemType; // 0x40
		public string TimeString; // 0x48
		public bool IsDivider; // 0x50

		// Methods

		// RVA: 0x49E13FC Offset: 0x49E13FC VA: 0x49E13FC
		public string GetEmojiString() { throw new System.NotImplementedException(); }


		// RVA: 0x49E14B8 Offset: 0x49E14B8 VA: 0x49E14B8
		public string GetTimeLocalEmojiString() { throw new System.NotImplementedException(); }


		// RVA: 0x49E1550 Offset: 0x49E1550 VA: 0x49E1550
		public int GetCostForTier(int tier = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x49E16E8 Offset: 0x49E16E8 VA: 0x49E16E8
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
