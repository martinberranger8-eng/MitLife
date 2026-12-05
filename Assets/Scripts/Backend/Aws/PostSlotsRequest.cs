namespace Backend.Aws
{
	public class PostSlotsRequest // TypeDefIndex: 9896
	{
		// Fields
		[JsonProperty("USER_ID")]
		public string UserID; // 0x10
		public PlayerData BitSlots; // 0x18
		public string DeviceName; // 0x20
		public string LoginMethod; // 0x28

		// Methods

		// RVA: 0x4BB1770 Offset: 0x4BB1770 VA: 0x4BB1770
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
