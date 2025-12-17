using System;

namespace Axie
{
	// Token: 0x02000993 RID: 2451
	public class MaintenanceData
	{
		// Token: 0x17001133 RID: 4403
		// (get) Token: 0x060062FA RID: 25338 RVA: 0x000C5150 File Offset: 0x000C3350
		public bool isInMaintenance
		{
			get
			{
				if (MaintainCheater.passed)
				{
					return false;
				}
				DateTime dateTime = DateTime.UtcNow.ToUniversalTime();
				DateTime t = this.from.FromUnixTimeS();
				DateTime t2 = this.to.FromUnixTimeS();
				return t <= dateTime && dateTime <= t2;
			}
		}

		// Token: 0x04002500 RID: 9472
		public long from;

		// Token: 0x04002501 RID: 9473
		public long to;

		// Token: 0x04002502 RID: 9474
		public string message;
	}
}
