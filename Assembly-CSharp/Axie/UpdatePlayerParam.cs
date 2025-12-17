using System;

namespace Axie
{
	// Token: 0x02000828 RID: 2088
	public class UpdatePlayerParam
	{
		// Token: 0x06005C9C RID: 23708 RVA: 0x000AE400 File Offset: 0x000AC600
		public UpdatePlayerParam(int teamNo, int value)
		{
			this.teamNo = teamNo;
			this.value = value;
		}

		// Token: 0x04001DC5 RID: 7621
		public int teamNo;

		// Token: 0x04001DC6 RID: 7622
		public int value;
	}
}
