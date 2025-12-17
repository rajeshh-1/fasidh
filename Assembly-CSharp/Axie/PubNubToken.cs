using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x020011A8 RID: 4520
	public class PubNubToken
	{
		// Token: 0x04003FB2 RID: 16306
		public string token;

		// Token: 0x04003FB3 RID: 16307
		public List<string> channels = new List<string>();

		// Token: 0x04003FB4 RID: 16308
		public int ttl;

		// Token: 0x04003FB5 RID: 16309
		public long expires_at;
	}
}
