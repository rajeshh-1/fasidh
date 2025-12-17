using System;
using Newtonsoft.Json.Linq;

namespace Axie
{
	// Token: 0x02000F48 RID: 3912
	public interface IResponseJson : IResponse
	{
		// Token: 0x1700161A RID: 5658
		// (get) Token: 0x06007D33 RID: 32051
		string json { get; }

		// Token: 0x1700161B RID: 5659
		// (get) Token: 0x06007D34 RID: 32052
		JObject jData { get; }

		// Token: 0x1700161C RID: 5660
		// (get) Token: 0x06007D35 RID: 32053
		long requestId { get; }

		// Token: 0x1700161D RID: 5661
		// (get) Token: 0x06007D36 RID: 32054
		bool success { get; }

		// Token: 0x1700161E RID: 5662
		// (get) Token: 0x06007D37 RID: 32055
		string error { get; }

		// Token: 0x1700161F RID: 5663
		// (get) Token: 0x06007D38 RID: 32056
		int messageType { get; }

		// Token: 0x17001620 RID: 5664
		// (get) Token: 0x06007D39 RID: 32057
		string messageName { get; }
	}
}
