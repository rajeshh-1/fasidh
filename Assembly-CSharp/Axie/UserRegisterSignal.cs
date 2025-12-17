using System;

namespace Axie
{
	// Token: 0x020009A0 RID: 2464
	public class UserRegisterSignal
	{
		// Token: 0x06006313 RID: 25363 RVA: 0x000C5527 File Offset: 0x000C3727
		public UserRegisterSignal(string _userId, FluxActions.Type _method)
		{
			this.userId = _userId;
			this.method = _method;
		}

		// Token: 0x0400254D RID: 9549
		public string userId;

		// Token: 0x0400254E RID: 9550
		public FluxActions.Type method;
	}
}
