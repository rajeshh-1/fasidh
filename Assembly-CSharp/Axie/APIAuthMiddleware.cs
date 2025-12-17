using System;
using System.Security.Cryptography;
using System.Text;
using Core;

namespace Axie
{
	// Token: 0x0200080A RID: 2058
	public class APIAuthMiddleware : IAPIMiddleware
	{
		// Token: 0x1700106B RID: 4203
		// (get) Token: 0x06005C2F RID: 23599 RVA: 0x000AC9CE File Offset: 0x000AABCE
		// (set) Token: 0x06005C30 RID: 23600 RVA: 0x000AC9D6 File Offset: 0x000AABD6
		public string AccessKey { get; set; }

		// Token: 0x1700106C RID: 4204
		// (get) Token: 0x06005C31 RID: 23601 RVA: 0x000AC9DF File Offset: 0x000AABDF
		// (set) Token: 0x06005C32 RID: 23602 RVA: 0x000AC9E7 File Offset: 0x000AABE7
		public string SecretKey { get; set; }

		// Token: 0x06005C33 RID: 23603 RVA: 0x000AC9F0 File Offset: 0x000AABF0
		public void OnRequestPreBuild(APIRequest request)
		{
			APIAuthenType apiauthenType;
			if (!request.TryGetExtra<APIAuthenType>("APIAuthenType", out apiauthenType))
			{
				return;
			}
			if (apiauthenType == APIAuthenType.BearerToken)
			{
				this.AddBearer(request);
			}
		}

		// Token: 0x06005C34 RID: 23604 RVA: 0x000ACA18 File Offset: 0x000AAC18
		private static byte[] HmacSha256(string message, string key)
		{
			ASCIIEncoding asciiencoding = new ASCIIEncoding();
			HashAlgorithm hashAlgorithm = new HMACSHA256(asciiencoding.GetBytes(key));
			byte[] bytes = asciiencoding.GetBytes(message);
			return hashAlgorithm.ComputeHash(bytes);
		}

		// Token: 0x06005C35 RID: 23605 RVA: 0x000ACA45 File Offset: 0x000AAC45
		private void AddBearer(APIRequest request)
		{
			request.SetHeader("Authorization", "Bearer " + this.funcAccessToken());
		}

		// Token: 0x06005C36 RID: 23606 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnRequestPreSend(APIRequest request)
		{
		}

		// Token: 0x06005C37 RID: 23607 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnRequestPostSend(APIRequest request)
		{
		}

		// Token: 0x06005C38 RID: 23608 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnRequestCompleted(APIRequest request)
		{
		}

		// Token: 0x04001D41 RID: 7489
		public Func<string> funcAccessToken;
	}
}
