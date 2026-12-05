namespace AvoEx
{
	public static class BackwardsCompatibilityEncryptor // TypeDefIndex: 7306
	{
		// Fields
		private const int keySize = 32;
		private const string keyString = "ThisthekeyforGroomLakeDevelopmentApps";
		private const int IvLength = 16;
		private static readonly UTF8Encoding encoder; // 0x0
		private static readonly AesManaged aes; // 0x8

		// Methods

		// RVA: 0x4888210 Offset: 0x4888210 VA: 0x4888210
		private static void .cctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4888360 Offset: 0x4888360 VA: 0x4888360
		public static byte[] GenerateIV() { throw new System.NotImplementedException(); }

		// RVA: 0x4888408 Offset: 0x4888408 VA: 0x4888408
		public static byte[] Encrypt(byte[] buffer) { throw new System.NotImplementedException(); }

		// RVA: 0x48886DC Offset: 0x48886DC VA: 0x48886DC
		public static byte[] Decrypt(byte[] buffer) { throw new System.NotImplementedException(); }

		// RVA: 0x4888950 Offset: 0x4888950 VA: 0x4888950
		public static byte[] EncryptIV(byte[] buffer, byte[] IV) { throw new System.NotImplementedException(); }

		// RVA: 0x4888C30 Offset: 0x4888C30 VA: 0x4888C30
		public static byte[] DecryptIV(byte[] buffer, byte[] IV) { throw new System.NotImplementedException(); }

		// RVA: 0x48889F4 Offset: 0x48889F4 VA: 0x48889F4
		public static byte[] EncryptKeyIV(byte[] buffer, byte[] key, byte[] IV) { throw new System.NotImplementedException(); }

		// RVA: 0x4888CD4 Offset: 0x4888CD4 VA: 0x4888CD4
		public static byte[] DecryptKeyIV(byte[] buffer, byte[] key, byte[] IV) { throw new System.NotImplementedException(); }

		// RVA: 0x4888F10 Offset: 0x4888F10 VA: 0x4888F10
		public static string Encrypt(string unencrypted) { throw new System.NotImplementedException(); }

		[Obsolete("Decrypt(string) has been made obsolete. Please use the DecryptString(string).")]
		// RVA: 0x4888FF8 Offset: 0x4888FF8 VA: 0x4888FF8
		public static string Decrypt(string encrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x4889114 Offset: 0x4889114 VA: 0x4889114
		public static string DecryptString(string encrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x48891E8 Offset: 0x48891E8 VA: 0x48891E8
		public static string DecryptString(byte[] encrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x4889298 Offset: 0x4889298 VA: 0x4889298
		public static string EncryptIV(string unencrypted, byte[] vector) { throw new System.NotImplementedException(); }

		// RVA: 0x48893FC Offset: 0x48893FC VA: 0x48893FC
		public static string DecryptIV(string encrypted, byte[] vector) { throw new System.NotImplementedException(); }

		// RVA: 0x4889544 Offset: 0x4889544 VA: 0x4889544
		public static string Encrypt(bool unencrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x4889618 Offset: 0x4889618 VA: 0x4889618
		public static bool DecryptBool(string encrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x4889704 Offset: 0x4889704 VA: 0x4889704
		public static bool DecryptBool(byte[] encrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x4889770 Offset: 0x4889770 VA: 0x4889770
		public static string Encrypt(char unencrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x4889844 Offset: 0x4889844 VA: 0x4889844
		public static char DecryptChar(string encrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x4889930 Offset: 0x4889930 VA: 0x4889930
		public static char DecryptChar(byte[] encrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x488999C Offset: 0x488999C VA: 0x488999C
		public static string Encrypt(double unencrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x4889A6C Offset: 0x4889A6C VA: 0x4889A6C
		public static double DecryptDouble(string encrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x4889B58 Offset: 0x4889B58 VA: 0x4889B58
		public static double DecryptDouble(byte[] encrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x4889BC4 Offset: 0x4889BC4 VA: 0x4889BC4
		public static string Encrypt(float unencrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x4889C94 Offset: 0x4889C94 VA: 0x4889C94
		public static float DecryptFloat(string encrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x4889D80 Offset: 0x4889D80 VA: 0x4889D80
		public static float DecryptFloat(byte[] encrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x4889DEC Offset: 0x4889DEC VA: 0x4889DEC
		public static string Encrypt(int unencrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x4889EC0 Offset: 0x4889EC0 VA: 0x4889EC0
		public static int DecryptInt(string encrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x4889FAC Offset: 0x4889FAC VA: 0x4889FAC
		public static int DecryptInt(byte[] encrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x488A018 Offset: 0x488A018 VA: 0x488A018
		public static string Encrypt(long unencrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x488A0EC Offset: 0x488A0EC VA: 0x488A0EC
		public static long DecryptLong(string encrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x488A1D8 Offset: 0x488A1D8 VA: 0x488A1D8
		public static long DecryptLong(byte[] encrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x488A244 Offset: 0x488A244 VA: 0x488A244
		public static string Encrypt(short unencrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x488A318 Offset: 0x488A318 VA: 0x488A318
		public static short DecryptShort(string encrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x488A404 Offset: 0x488A404 VA: 0x488A404
		public static short DecryptShort(byte[] encrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x488A470 Offset: 0x488A470 VA: 0x488A470
		public static string Encrypt(uint unencrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x488A544 Offset: 0x488A544 VA: 0x488A544
		public static uint DecryptUInt(string encrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x488A630 Offset: 0x488A630 VA: 0x488A630
		public static uint DecryptUInt(byte[] encrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x488A69C Offset: 0x488A69C VA: 0x488A69C
		public static string Encrypt(ulong unencrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x488A770 Offset: 0x488A770 VA: 0x488A770
		public static ulong DecryptULong(string encrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x488A85C Offset: 0x488A85C VA: 0x488A85C
		public static ulong DecryptULong(byte[] encrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x488A8C8 Offset: 0x488A8C8 VA: 0x488A8C8
		public static string Encrypt(ushort unencrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x488A99C Offset: 0x488A99C VA: 0x488A99C
		public static ushort DecryptUShort(string encrypted) { throw new System.NotImplementedException(); }

		// RVA: 0x488AA88 Offset: 0x488AA88 VA: 0x488AA88
		public static ushort DecryptUShort(byte[] encrypted) { throw new System.NotImplementedException(); }
	}

}
