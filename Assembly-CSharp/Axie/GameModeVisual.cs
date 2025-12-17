using System;

namespace Axie
{
	// Token: 0x02000976 RID: 2422
	public class GameModeVisual
	{
		// Token: 0x060062C3 RID: 25283 RVA: 0x000C3924 File Offset: 0x000C1B24
		public bool ShouldShowButton()
		{
			long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
			return this.startTime <= num && (this.endTime < 0L || (num >= this.startTime && num < this.endTime));
		}

		// Token: 0x0400247B RID: 9339
		public string gameMode;

		// Token: 0x0400247C RID: 9340
		public string title;

		// Token: 0x0400247D RID: 9341
		public string description;

		// Token: 0x0400247E RID: 9342
		public string icon;

		// Token: 0x0400247F RID: 9343
		public string subIcon;

		// Token: 0x04002480 RID: 9344
		public long startTime;

		// Token: 0x04002481 RID: 9345
		public long endTime = -1L;

		// Token: 0x04002482 RID: 9346
		public string nextMatch;

		// Token: 0x04002483 RID: 9347
		public float timeScale = 1f;

		// Token: 0x04002484 RID: 9348
		public int order = -1;
	}
}
