using System;
using System.Collections.Generic;
using Core;

namespace Axie
{
	// Token: 0x0200080C RID: 2060
	public class APIGlobalSettingsMiddleware : IAPIMiddleware
	{
		// Token: 0x1700106D RID: 4205
		// (get) Token: 0x06005C3B RID: 23611 RVA: 0x000ACA7D File Offset: 0x000AAC7D
		// (set) Token: 0x06005C3C RID: 23612 RVA: 0x000ACA85 File Offset: 0x000AAC85
		public int Timeout { get; set; } = 20;

		// Token: 0x06005C3D RID: 23613 RVA: 0x000ACA8E File Offset: 0x000AAC8E
		public void SetHeader(string key, string value)
		{
			this._headers[key] = value;
		}

		// Token: 0x06005C3E RID: 23614 RVA: 0x000ACAA0 File Offset: 0x000AACA0
		public void OnRequestPreBuild(APIRequest request)
		{
			foreach (KeyValuePair<string, string> keyValuePair in this._headers)
			{
				request.SetHeader(keyValuePair.Key, keyValuePair.Value);
			}
			if (request.Timeout == 0)
			{
				request.Timeout = this.Timeout;
			}
		}

		// Token: 0x06005C3F RID: 23615 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnRequestPostSend(APIRequest request)
		{
		}

		// Token: 0x06005C40 RID: 23616 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnRequestPreSend(APIRequest request)
		{
		}

		// Token: 0x06005C41 RID: 23617 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnRequestCompleted(APIRequest request)
		{
		}

		// Token: 0x04001D44 RID: 7492
		private Dictionary<string, string> _headers = new Dictionary<string, string>();
	}
}
