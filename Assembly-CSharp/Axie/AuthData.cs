using System;

namespace Axie
{
	// Token: 0x0200101A RID: 4122
	public class AuthData
	{
		// Token: 0x0600808B RID: 32907 RVA: 0x001243A2 File Offset: 0x001225A2
		public static AuthData None()
		{
			return new AuthData
			{
				auth = Auth.none
			};
		}

		// Token: 0x0600808C RID: 32908 RVA: 0x001243B0 File Offset: 0x001225B0
		public static AuthData Token(string token = "")
		{
			return new AuthData
			{
				auth = Auth.token,
				token = token
			};
		}

		// Token: 0x0600808D RID: 32909 RVA: 0x001243C5 File Offset: 0x001225C5
		public static AuthData Signature(string accessKey, string secretKey)
		{
			return new AuthData
			{
				auth = Auth.signature,
				accessKey = accessKey,
				secretKey = secretKey
			};
		}

		// Token: 0x0600808E RID: 32910 RVA: 0x001243E1 File Offset: 0x001225E1
		public static AuthData SignatureHmac(string accessKey, string secretKey, string token)
		{
			return new AuthData
			{
				auth = Auth.signatureHmac,
				accessKey = accessKey,
				secretKey = secretKey,
				token = token
			};
		}

		// Token: 0x04003AB5 RID: 15029
		public Auth auth;

		// Token: 0x04003AB6 RID: 15030
		public string accessKey;

		// Token: 0x04003AB7 RID: 15031
		public string secretKey;

		// Token: 0x04003AB8 RID: 15032
		public string token;
	}
}
