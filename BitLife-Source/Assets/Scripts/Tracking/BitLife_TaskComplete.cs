namespace Tracking
{
	public class BitLife_TaskComplete : GameTelemetryEvent // TypeDefIndex: 9154
	{
		// Fields
		private string TaskCompletedRightNow; // 0x10
		private string IsAbleToDoubleWithRV; // 0x18
		private string IsAbleToDoubleWithBitpass; // 0x20
		private string EarnedBitsBase; // 0x28
		private string EarnedBitsRV; // 0x30
		private string EarnedBitsBitpassBonus; // 0x38
		private Dictionary<ObjectiveType, ValueTuple<string, string>> TaskStatuses; // 0x40
		private Dictionary<ObjectiveType, string> TaskStatusNames; // 0x48

		// Methods

		// RVA: 0x4AC1028 Offset: 0x4AC1028 VA: 0x4AC1028
		public void .ctor(List<string> objectiveIds, int earnedBase, int earnedVideo, int earnedBitPass, bool videoAvailable) { throw new System.NotImplementedException(); }

		// RVA: 0x4AC1A68 Offset: 0x4AC1A68 VA: 0x4AC1A68 Slot: 5
		public override Dictionary<string, string> GetData() { throw new System.NotImplementedException(); }
	}

}
