using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x0200097A RID: 2426
	public class DebugConfig
	{
		// Token: 0x04002492 RID: 9362
		public DebugConfig.UnlockRuneAndCharm unlockRuneAndCharm = new DebugConfig.UnlockRuneAndCharm();

		// Token: 0x0200097B RID: 2427
		public class UnlockRuneAndCharm
		{
			// Token: 0x04002493 RID: 9363
			public List<string> includes = new List<string>
			{
				"(?:^rune_|^ecard_)",
				"^feature_"
			};

			// Token: 0x04002494 RID: 9364
			public List<string> excludes = new List<string>
			{
				".+_(?<!neutral_)[0-9]{4}$"
			};
		}
	}
}
