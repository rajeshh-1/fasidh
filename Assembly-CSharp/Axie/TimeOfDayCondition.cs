using System;

namespace Axie
{
	// Token: 0x02000947 RID: 2375
	public class TimeOfDayCondition : IAppCondition
	{
		// Token: 0x06006281 RID: 25217 RVA: 0x000C1D30 File Offset: 0x000BFF30
		public bool IsValid()
		{
			DateTime now = DateTime.Now;
			DateTime d = new DateTime(now.Year, now.Month, now.Day);
			double totalSeconds = (now - d).TotalSeconds;
			return totalSeconds >= (double)this.fromSecond && totalSeconds <= (double)this.toSecond;
		}

		// Token: 0x040022FF RID: 8959
		public int fromSecond;

		// Token: 0x04002300 RID: 8960
		public int toSecond;
	}
}
