using System;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E32 RID: 3634
	public class ItemInfo : TooltipRefInfo, IIdentifiable
	{
		// Token: 0x17001542 RID: 5442
		// (get) Token: 0x0600792A RID: 31018 RVA: 0x0010DE2F File Offset: 0x0010C02F
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x0400345B RID: 13403
		public string id;

		// Token: 0x0400345C RID: 13404
		public string image;

		// Token: 0x0400345D RID: 13405
		[JsonProperty("c")]
		public ItemCategory category;

		// Token: 0x0400345E RID: 13406
		[JsonProperty("order")]
		public int displayOrder;

		// Token: 0x0400345F RID: 13407
		[JsonProperty("inv")]
		public bool inventoryDisplay;

		// Token: 0x04003460 RID: 13408
		[JsonProperty("col")]
		public bool collectionDisplay;

		// Token: 0x04003461 RID: 13409
		[DefaultValue(-1)]
		public int maxCopies = -1;

		// Token: 0x04003462 RID: 13410
		public string packId;

		// Token: 0x04003463 RID: 13411
		public Rarity rarity;

		// Token: 0x04003464 RID: 13412
		public bool seasonal;

		// Token: 0x04003465 RID: 13413
		public bool isNft;

		// Token: 0x04003466 RID: 13414
		[JsonConverter(typeof(UTCDateTimeConverter))]
		public DateTime expiresAt;

		// Token: 0x04003467 RID: 13415
		[JsonConverter(typeof(UTCDateTimeConverter))]
		public DateTime usableAt;

		// Token: 0x04003468 RID: 13416
		[CSVIgnore]
		public ItemType itemType;
	}
}
