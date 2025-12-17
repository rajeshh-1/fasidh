using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E0E RID: 3598
	public class CraftingUtilitySlotInfo : IIdentifiable
	{
		// Token: 0x17001526 RID: 5414
		// (get) Token: 0x060078D8 RID: 30936 RVA: 0x0010D87C File Offset: 0x0010BA7C
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.id.ToString();
			}
		}

		// Token: 0x040033E5 RID: 13285
		public int id;

		// Token: 0x040033E6 RID: 13286
		public int minLevel;

		// Token: 0x040033E7 RID: 13287
		[JsonConverter(typeof(UTCDateTimeConverter))]
		public DateTime unlockAt;
	}
}
