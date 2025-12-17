using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x020009F2 RID: 2546
	public class NewsData
	{
		// Token: 0x040025AE RID: 9646
		[JsonProperty("_items")]
		public List<NewsInfo> items = new List<NewsInfo>();

		// Token: 0x040025AF RID: 9647
		[JsonProperty("_range")]
		public Range range = new Range();
	}
}
