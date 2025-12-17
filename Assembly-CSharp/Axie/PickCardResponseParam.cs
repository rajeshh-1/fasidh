using System;

namespace Axie
{
	// Token: 0x02000827 RID: 2087
	public class PickCardResponseParam
	{
		// Token: 0x06005C9B RID: 23707 RVA: 0x000AE3EA File Offset: 0x000AC5EA
		public PickCardResponseParam(string cardUniqueId, bool valid)
		{
			this.cardUniqueId = cardUniqueId;
			this.valid = valid;
		}

		// Token: 0x04001DC3 RID: 7619
		public string cardUniqueId;

		// Token: 0x04001DC4 RID: 7620
		private bool valid;
	}
}
