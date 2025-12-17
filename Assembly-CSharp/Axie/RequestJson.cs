using System;
using Newtonsoft.Json.Linq;

namespace Axie
{
	// Token: 0x02000F4C RID: 3916
	public class RequestJson : IRequest
	{
		// Token: 0x06007D3B RID: 32059 RVA: 0x0011730A File Offset: 0x0011550A
		public RequestJson(int type)
		{
			this.messageType = type;
		}

		// Token: 0x17001622 RID: 5666
		// (get) Token: 0x06007D3C RID: 32060 RVA: 0x00117324 File Offset: 0x00115524
		public int messageType { get; }

		// Token: 0x17001623 RID: 5667
		// (get) Token: 0x06007D3D RID: 32061 RVA: 0x0011732C File Offset: 0x0011552C
		// (set) Token: 0x06007D3E RID: 32062 RVA: 0x00117334 File Offset: 0x00115534
		public JObject data { get; set; } = new JObject();
	}
}
