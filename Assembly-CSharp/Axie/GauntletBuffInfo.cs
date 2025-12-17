using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000E1D RID: 3613
	public class GauntletBuffInfo
	{
		// Token: 0x0400340C RID: 13324
		public string id;

		// Token: 0x0400340D RID: 13325
		public string code;

		// Token: 0x0400340E RID: 13326
		[CSVIgnore]
		public List<string> gameModes = new List<string>();

		// Token: 0x0400340F RID: 13327
		[CSVIgnore]
		public List<string> pools = new List<string>();

		// Token: 0x04003410 RID: 13328
		[CSVIgnore]
		public bool showWiki;
	}
}
