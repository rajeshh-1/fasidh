using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000F37 RID: 3895
	public class ServerAssetInfo : IEquatable<ServerAssetInfo>
	{
		// Token: 0x06007CE6 RID: 31974 RVA: 0x00116804 File Offset: 0x00114A04
		public bool Equals(ServerAssetInfo other)
		{
			return this.type == other.type;
		}

		// Token: 0x040037AB RID: 14251
		public string type;

		// Token: 0x040037AC RID: 14252
		[JsonProperty("downloadUrl")]
		public string url;

		// Token: 0x040037AD RID: 14253
		public string checksum;

		// Token: 0x040037AE RID: 14254
		public string version;
	}
}
