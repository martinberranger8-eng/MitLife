namespace BitLife.UI.Utils
{
	public class FadeCandyImage : MonoBehaviour // TypeDefIndex: 6919
	{
		// Fields
		[SerializeField]
		private Image image; // 0x20
		[SerializeField]
		private Color startColor; // 0x28
		[SerializeField]
		private Color endColor; // 0x38
		[SerializeField]
		private float fadeDuration; // 0x48
		[SerializeField]
		private float fadeOutDuration; // 0x4C
		[SerializeField]
		private float elapsedTime; // 0x50
		[SerializeField]
		private bool isFadingInOnEnable; // 0x54

		// Properties
		public float FadeOutDuration { get; }

		// Methods

		// RVA: 0x46A65A4 Offset: 0x46A65A4 VA: 0x46A65A4
		public float get_FadeOutDuration() { throw new System.NotImplementedException(); }


		// RVA: 0x46A65AC Offset: 0x46A65AC VA: 0x46A65AC
		private void OnEnable() { throw new System.NotImplementedException(); }


		// RVA: 0x46A6784 Offset: 0x46A6784 VA: 0x46A6784
		public void FadeIn() { throw new System.NotImplementedException(); }


		// RVA: 0x46A67F8 Offset: 0x46A67F8 VA: 0x46A67F8
		private IEnumerator FadeInAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x46A6890 Offset: 0x46A6890 VA: 0x46A6890
		public void SetFadeOutDuration(float fadeOutDuration) { throw new System.NotImplementedException(); }


		// RVA: 0x46A6898 Offset: 0x46A6898 VA: 0x46A6898
		public void FadeOut(float delay = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x46A6964 Offset: 0x46A6964 VA: 0x46A6964
		public IEnumerator FadeOutAnimation(float delay = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x46A66CC Offset: 0x46A66CC VA: 0x46A66CC
		private void SetColor(Color color) { throw new System.NotImplementedException(); }


		// RVA: 0x46A6A0C Offset: 0x46A6A0C VA: 0x46A6A0C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
