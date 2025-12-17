using System;
using System.Collections.Generic;
using System.Linq;

namespace Axie
{
	// Token: 0x02000980 RID: 2432
	public class UnequipAllConfig
	{
		// Token: 0x060062CE RID: 25294 RVA: 0x000C3BC8 File Offset: 0x000C1DC8
		public UnequipAllConfig.Config GetActiveConfig()
		{
			long currentTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
			return this.configs.FirstOrDefault((UnequipAllConfig.Config config) => config.startTime <= currentTime && currentTime <= config.endTime);
		}

		// Token: 0x0400249E RID: 9374
		public List<UnequipAllConfig.Config> configs = new List<UnequipAllConfig.Config>();

		// Token: 0x02000981 RID: 2433
		public class Config
		{
			// Token: 0x0400249F RID: 9375
			public string id;

			// Token: 0x040024A0 RID: 9376
			public long startTime;

			// Token: 0x040024A1 RID: 9377
			public long endTime;

			// Token: 0x040024A2 RID: 9378
			public string title = "notice";

			// Token: 0x040024A3 RID: 9379
			public string content;

			// Token: 0x040024A4 RID: 9380
			public string actionBtnText = "ok";

			// Token: 0x040024A5 RID: 9381
			public string actionBtnPath;
		}
	}
}
