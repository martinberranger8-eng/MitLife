namespace Gadsme.Core.Native
{
	internal class IOSNativeInterface : IIOSNativeInterface // TypeDefIndex: 7309
	{
		// Methods

		// RVA: 0x488ADBC Offset: 0x488ADBC VA: 0x488ADBC
		public static extern IntPtr GDSPluginGetUpdateTextureCallback() { throw new System.NotImplementedException(); }

		// RVA: 0x488ADC0 Offset: 0x488ADC0 VA: 0x488ADC0
		public static extern void GDSPluginSetMessageCallback(IntPtr nativeMessageCallback) { throw new System.NotImplementedException(); }

		// RVA: 0x488ADC4 Offset: 0x488ADC4 VA: 0x488ADC4
		public static extern IntPtr GDSWebTexture_new(int width, int height) { throw new System.NotImplementedException(); }

		// RVA: 0x488ADC8 Offset: 0x488ADC8 VA: 0x488ADC8
		public static extern void GDSWebTexture_setGadsmeBridgeJavascript(string gadsmeBridgeJavascript, string addon) { throw new System.NotImplementedException(); }

		// RVA: 0x488AE10 Offset: 0x488AE10 VA: 0x488AE10
		public static extern void GDSWebTexture_setGadsmeSDKVersion(string sdkVersion) { throw new System.NotImplementedException(); }

		// RVA: 0x488AE38 Offset: 0x488AE38 VA: 0x488AE38
		public static extern void GDSWebTexture_setMediaBlockingRuleEnabled(bool enabled) { throw new System.NotImplementedException(); }

		// RVA: 0x488AE3C Offset: 0x488AE3C VA: 0x488AE3C
		public static extern void GDSWebTexture_setRemoteDebugEnabled(bool enabled) { throw new System.NotImplementedException(); }

		// RVA: 0x488AE40 Offset: 0x488AE40 VA: 0x488AE40
		public static extern void GDSWebTexture_setRemoteDebugBoolConfig(string name, bool value) { throw new System.NotImplementedException(); }

		// RVA: 0x488AE70 Offset: 0x488AE70 VA: 0x488AE70
		public static extern void GDSWebTexture_setRemoteDebugStringConfig(string name, string value) { throw new System.NotImplementedException(); }

		// RVA: 0x488AEB8 Offset: 0x488AEB8 VA: 0x488AEB8
		public static extern void GDSWebTexture_setRemoteDebugDoubleConfig(string name, double value) { throw new System.NotImplementedException(); }

		// RVA: 0x488AEF0 Offset: 0x488AEF0 VA: 0x488AEF0
		public static extern int GDSWebTexture_getInstanceId(IntPtr webViewTexturePtr) { throw new System.NotImplementedException(); }

		// RVA: 0x488AEF4 Offset: 0x488AEF4 VA: 0x488AEF4
		public static extern void GDSWebTexture_setUserAgent(IntPtr webViewTexturePtr, string userAgent) { throw new System.NotImplementedException(); }

		// RVA: 0x488AF2C Offset: 0x488AF2C VA: 0x488AF2C
		public static extern void GDSWebTexture_loadUrl(IntPtr webViewTexturePtr, string url) { throw new System.NotImplementedException(); }

		// RVA: 0x488AF64 Offset: 0x488AF64 VA: 0x488AF64
		public static extern void GDSWebTexture_loadHtml(IntPtr webViewTexturePtr, string html) { throw new System.NotImplementedException(); }

		// RVA: 0x488AF9C Offset: 0x488AF9C VA: 0x488AF9C
		public static extern void GDSWebTexture_setViewable(IntPtr webViewTexturePtr, bool viewable) { throw new System.NotImplementedException(); }

		// RVA: 0x488AFA0 Offset: 0x488AFA0 VA: 0x488AFA0
		public static extern void GDSWebTexture_render(IntPtr webViewTexturePtr) { throw new System.NotImplementedException(); }

		// RVA: 0x488AFA4 Offset: 0x488AFA4 VA: 0x488AFA4
		public static extern void GDSWebTexture_click(IntPtr webViewTexturePtr, int posX, int posY) { throw new System.NotImplementedException(); }

		// RVA: 0x488AFA8 Offset: 0x488AFA8 VA: 0x488AFA8
		public static extern void GDSWebTexture_setSkAdNetworkData(IntPtr webViewTexturePtr, string skAdNetworkDataString) { throw new System.NotImplementedException(); }

		// RVA: 0x488AFE0 Offset: 0x488AFE0 VA: 0x488AFE0
		public static extern void GDSWebTexture_destroy(IntPtr webViewTexturePtr) { throw new System.NotImplementedException(); }

		// RVA: 0x488AFE4 Offset: 0x488AFE4 VA: 0x488AFE4
		public static extern void GDSAdPresenter_presentURL(string url, string adNetworkData) { throw new System.NotImplementedException(); }

		// RVA: 0x488B02C Offset: 0x488B02C VA: 0x488B02C
		public static extern int GDSAdvertisingIdentifier_request(bool allowConsentDialog) { throw new System.NotImplementedException(); }

		// RVA: 0x488B030 Offset: 0x488B030 VA: 0x488B030
		public static extern IntPtr GDSVendorIdentifier_getIdentifier() { throw new System.NotImplementedException(); }

		// RVA: 0x488B034 Offset: 0x488B034 VA: 0x488B034
		public static extern IntPtr GDSSKAdNetwork_getAdNetworkIds() { throw new System.NotImplementedException(); }

		// RVA: 0x488B038 Offset: 0x488B038 VA: 0x488B038
		public static extern int GDSUserAgent_request() { throw new System.NotImplementedException(); }

		// RVA: 0x488B03C Offset: 0x488B03C VA: 0x488B03C
		public static extern IntPtr GDSTCF_getConsentString() { throw new System.NotImplementedException(); }

		// RVA: 0x488B040 Offset: 0x488B040 VA: 0x488B040
		public static extern float GDSAudio_requestAudioVolume() { throw new System.NotImplementedException(); }

		// RVA: 0x488B044 Offset: 0x488B044 VA: 0x488B044 Slot: 4
		public IntPtr PluginGetUpdateTextureCallback() { throw new System.NotImplementedException(); }

		// RVA: 0x488B048 Offset: 0x488B048 VA: 0x488B048 Slot: 5
		public void PluginSetMessageCallback(IntPtr nativeMessageCallback) { throw new System.NotImplementedException(); }

		// RVA: 0x488B050 Offset: 0x488B050 VA: 0x488B050 Slot: 6
		public IntPtr WebTexture_new(int width, int height) { throw new System.NotImplementedException(); }

		// RVA: 0x488B05C Offset: 0x488B05C VA: 0x488B05C Slot: 7
		public void WebTexture_setGadsmeBridgeJavascript(string gadsmeBridgeJavascript, string addon) { throw new System.NotImplementedException(); }

		// RVA: 0x488B0A8 Offset: 0x488B0A8 VA: 0x488B0A8 Slot: 8
		public void WebTexture_setGadsmeSDKVersion(string sdkVersion) { throw new System.NotImplementedException(); }

		// RVA: 0x488B0D4 Offset: 0x488B0D4 VA: 0x488B0D4 Slot: 9
		public void WebTexture_setMediaBlockingRuleEnabled(bool enabled) { throw new System.NotImplementedException(); }

		// RVA: 0x488B0DC Offset: 0x488B0DC VA: 0x488B0DC Slot: 10
		public void WebTexture_setRemoteDebugEnabled(bool enabled) { throw new System.NotImplementedException(); }

		// RVA: 0x488B0E4 Offset: 0x488B0E4 VA: 0x488B0E4 Slot: 27
		public void WebTexture_setRemoteDebugBoolConfig(string name, bool value) { throw new System.NotImplementedException(); }

		// RVA: 0x488B118 Offset: 0x488B118 VA: 0x488B118 Slot: 28
		public void WebTexture_setRemoteDebugStringConfig(string name, string value) { throw new System.NotImplementedException(); }

		// RVA: 0x488B164 Offset: 0x488B164 VA: 0x488B164 Slot: 29
		public void WebTexture_setRemoteDebugDoubleConfig(string name, double value) { throw new System.NotImplementedException(); }

		// RVA: 0x488B1A0 Offset: 0x488B1A0 VA: 0x488B1A0 Slot: 11
		public int WebTexture_getInstanceId(IntPtr webViewTexturePtr) { throw new System.NotImplementedException(); }

		// RVA: 0x488B1A8 Offset: 0x488B1A8 VA: 0x488B1A8 Slot: 12
		public void WebTexture_setUserAgent(IntPtr webViewTexturePtr, string userAgent) { throw new System.NotImplementedException(); }

		// RVA: 0x488B1E0 Offset: 0x488B1E0 VA: 0x488B1E0 Slot: 13
		public void WebTexture_loadUrl(IntPtr webViewTexturePtr, string url) { throw new System.NotImplementedException(); }

		// RVA: 0x488B218 Offset: 0x488B218 VA: 0x488B218 Slot: 14
		public void WebTexture_loadHtml(IntPtr webViewTexturePtr, string html) { throw new System.NotImplementedException(); }

		// RVA: 0x488B250 Offset: 0x488B250 VA: 0x488B250 Slot: 15
		public void WebTexture_setViewable(IntPtr webViewTexturePtr, bool viewable) { throw new System.NotImplementedException(); }

		// RVA: 0x488B25C Offset: 0x488B25C VA: 0x488B25C Slot: 16
		public void WebTexture_render(IntPtr webViewTexturePtr) { throw new System.NotImplementedException(); }

		// RVA: 0x488B264 Offset: 0x488B264 VA: 0x488B264 Slot: 17
		public void WebTexture_click(IntPtr webViewTexturePtr, int posX, int posY) { throw new System.NotImplementedException(); }

		// RVA: 0x488B274 Offset: 0x488B274 VA: 0x488B274 Slot: 18
		public void WebTexture_setSkAdNetworkData(IntPtr webViewTexturePtr, string skAdNetworkDataString) { throw new System.NotImplementedException(); }

		// RVA: 0x488B2AC Offset: 0x488B2AC VA: 0x488B2AC Slot: 19
		public void WebTexture_destroy(IntPtr webViewTexturePtr) { throw new System.NotImplementedException(); }

		// RVA: 0x488B2B4 Offset: 0x488B2B4 VA: 0x488B2B4 Slot: 20
		public void AdPresenter_presentURL(string url, string adNetworkData) { throw new System.NotImplementedException(); }

		// RVA: 0x488B300 Offset: 0x488B300 VA: 0x488B300 Slot: 21
		public int AdvertisingIdentifier_request(bool allowConsentDialog) { throw new System.NotImplementedException(); }

		// RVA: 0x488B308 Offset: 0x488B308 VA: 0x488B308 Slot: 22
		public IntPtr VendorIdentifier_getIdentifier() { throw new System.NotImplementedException(); }

		// RVA: 0x488B30C Offset: 0x488B30C VA: 0x488B30C Slot: 23
		public IntPtr SKAdNetwork_getAdNetworkIds() { throw new System.NotImplementedException(); }

		// RVA: 0x488B310 Offset: 0x488B310 VA: 0x488B310 Slot: 24
		public int UserAgent_request() { throw new System.NotImplementedException(); }

		// RVA: 0x488B314 Offset: 0x488B314 VA: 0x488B314 Slot: 25
		public IntPtr TCF_getConsentString() { throw new System.NotImplementedException(); }

		// RVA: 0x488B318 Offset: 0x488B318 VA: 0x488B318 Slot: 26
		public float Audio_requestAudioVolume() { throw new System.NotImplementedException(); }

		// RVA: 0x488ADAC Offset: 0x488ADAC VA: 0x488ADAC
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
