using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000F38 RID: 3896
	public class ServerAssetData : ResponseData
	{
		// Token: 0x06007CE8 RID: 31976 RVA: 0x00116818 File Offset: 0x00114A18
		public ServerAssetInfo GetInfo(string type)
		{
			return this.items.Find((ServerAssetInfo item) => item.type == type);
		}

		// Token: 0x040037AF RID: 14255
		[JsonProperty("_items")]
		public List<ServerAssetInfo> items = new List<ServerAssetInfo>();
	}
}
