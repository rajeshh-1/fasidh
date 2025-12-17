using System;
using System.Collections.Generic;

namespace Axie.Sandbox
{
	// Token: 0x0200133E RID: 4926
	public class DurationDefine
	{
		// Token: 0x04004527 RID: 17703
		public const string none = "none";

		// Token: 0x04004528 RID: 17704
		public const string turns = "turns";

		// Token: 0x04004529 RID: 17705
		public const string uses = "uses";

		// Token: 0x0400452A RID: 17706
		public const string infinity = "infinity";

		// Token: 0x0400452B RID: 17707
		public static readonly List<string> types = new List<string>
		{
			"none",
			"turns",
			"uses",
			"infinity"
		};
	}
}
