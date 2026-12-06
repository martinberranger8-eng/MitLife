namespace Game.Seasons.Components
{
	public class UISeasonsItemAnimation : MonoBehaviour // TypeDefIndex: 8692
	{
		// Fields
		private const string pulseAnimationName = "pulse";
		[SerializeField]
		private Animator animator; // 0x20
		[SerializeField]
		private UISeasonsItem uiPanel; // 0x28
		[SerializeField]
		private bool blockUi; // 0x30
		[SerializeField]
		private ParticleSystem particleSystem; // 0x38
		[SerializeField]
		private bool forceRender; // 0x40
		private Dictionary<SeasonsItemType, string> animationActions; // 0x48
		private bool _forceRenderEnabled; // 0x50

		// Methods

		// RVA: 0x4A21EB4 Offset: 0x4A21EB4 VA: 0x4A21EB4
		private void Start() { throw new System.NotImplementedException(); }


		// RVA: 0x4A21FDC Offset: 0x4A21FDC VA: 0x4A21FDC
		private void OnDestroy() { throw new System.NotImplementedException(); }


		// RVA: 0x4A22104 Offset: 0x4A22104 VA: 0x4A22104
		private void OnPanelAnimationAction(SeasonsItemType panelType, SeasonPanelAnimationAction action) { throw new System.NotImplementedException(); }


		// RVA: 0x4A22138 Offset: 0x4A22138 VA: 0x4A22138
		private void BitsAnimation(SeasonPanelAnimationAction action) { throw new System.NotImplementedException(); }


		// RVA: 0x4A22338 Offset: 0x4A22338 VA: 0x4A22338
		private void Update() { throw new System.NotImplementedException(); }


		// RVA: 0x4A22404 Offset: 0x4A22404 VA: 0x4A22404
		private void CancelForceRender() { throw new System.NotImplementedException(); }


		// RVA: 0x4A2240C Offset: 0x4A2240C VA: 0x4A2240C
		private void AnimationEnd() { throw new System.NotImplementedException(); }


		// RVA: 0x4A224C0 Offset: 0x4A224C0 VA: 0x4A224C0
		private void PlayParticles() { throw new System.NotImplementedException(); }


		// RVA: 0x4A22578 Offset: 0x4A22578 VA: 0x4A22578
		private void PulseEnd() { throw new System.NotImplementedException(); }


		// RVA: 0x4A225DC Offset: 0x4A225DC VA: 0x4A225DC
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
