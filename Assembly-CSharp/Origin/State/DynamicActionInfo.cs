using System;
using System.Collections.Generic;
using Steit.Codec;

namespace Origin.State
{
	// Token: 0x02000217 RID: 535
	public class DynamicActionInfo
	{
		// Token: 0x040007E7 RID: 2023
		public uint tag;

		// Token: 0x040007E8 RID: 2024
		public int actions1Tag;

		// Token: 0x040007E9 RID: 2025
		public int actions2Tag;

		// Token: 0x040007EA RID: 2026
		public int actions3Tag;

		// Token: 0x040007EB RID: 2027
		public int actions4Tag;

		// Token: 0x040007EC RID: 2028
		public int actions5Tag;

		// Token: 0x040007ED RID: 2029
		public Dictionary<uint, WireType> wireTypes = new Dictionary<uint, WireType>();
	}
}
