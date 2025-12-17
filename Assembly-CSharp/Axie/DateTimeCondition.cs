using System;

namespace Axie
{
	// Token: 0x02000945 RID: 2373
	public class DateTimeCondition : IAppCondition
	{
		// Token: 0x0600627D RID: 25213 RVA: 0x000C1C74 File Offset: 0x000BFE74
		public bool IsValid()
		{
			long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
			return num >= this.startTime && num <= this.endTime;
		}

		// Token: 0x040022FC RID: 8956
		public long startTime;

		// Token: 0x040022FD RID: 8957
		public long endTime;
	}
}
