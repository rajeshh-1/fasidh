using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x020010DF RID: 4319
	public class Product : IUserData
	{
		// Token: 0x170016DB RID: 5851
		// (get) Token: 0x060083DA RID: 33754 RVA: 0x00130670 File Offset: 0x0012E870
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x04003D72 RID: 15730
		public string id;

		// Token: 0x04003D73 RID: 15731
		public string name;

		// Token: 0x04003D74 RID: 15732
		public string image;

		// Token: 0x04003D75 RID: 15733
		public string frameSize;

		// Token: 0x04003D76 RID: 15734
		public List<string> tags = new List<string>();

		// Token: 0x04003D77 RID: 15735
		public object hashtags;

		// Token: 0x04003D78 RID: 15736
		public string productType;

		// Token: 0x04003D79 RID: 15737
		public int displayOrder;

		// Token: 0x04003D7A RID: 15738
		public string priceType;

		// Token: 0x04003D7B RID: 15739
		public string buyLimitType;

		// Token: 0x04003D7C RID: 15740
		public int buyLimit;

		// Token: 0x04003D7D RID: 15741
		public int remaining;

		// Token: 0x04003D7E RID: 15742
		[JsonConverter(typeof(UTCDateTimeConverter))]
		public DateTime resetTime;

		// Token: 0x04003D7F RID: 15743
		public List<UserItem> prices = new List<UserItem>();

		// Token: 0x04003D80 RID: 15744
		public List<UserItem> items = new List<UserItem>();

		// Token: 0x04003D81 RID: 15745
		public string defaultState;

		// Token: 0x04003D82 RID: 15746
		[JsonConverter(typeof(UTCDateTimeConverter))]
		public DateTime startTime;

		// Token: 0x04003D83 RID: 15747
		[JsonConverter(typeof(UTCDateTimeConverter))]
		public DateTime endTime;

		// Token: 0x04003D84 RID: 15748
		[JsonIgnore]
		public string shopID;

		// Token: 0x04003D85 RID: 15749
		[JsonIgnore]
		public string tabID;

		// Token: 0x04003D86 RID: 15750
		public const int MIN_YEAR = 2020;

		// Token: 0x04003D87 RID: 15751
		public const string FRAME_SIZE__BIG = "feature_big";

		// Token: 0x04003D88 RID: 15752
		public const string FRAME_SIZE__NORMAL = "feature_normal";

		// Token: 0x04003D89 RID: 15753
		public const string FRAME_SIZE__COMPACT = "feature_compact";

		// Token: 0x04003D8A RID: 15754
		public const string FRAME_SIZE__REGULAR = "regular";

		// Token: 0x04003D8B RID: 15755
		public const string PRICE_TYPE__FREE = "free";

		// Token: 0x04003D8C RID: 15756
		public const string PRICE_TYPE__GAME_CURRENCY = "game_currency";

		// Token: 0x04003D8D RID: 15757
		public static string TAG__BEST_VALUE = "best_value";

		// Token: 0x04003D8E RID: 15758
		public static string TAG__HOT = "hot";

		// Token: 0x04003D8F RID: 15759
		public static string TAG__NEW = "new";

		// Token: 0x04003D90 RID: 15760
		public static string TAG__EVENT = "event";

		// Token: 0x04003D91 RID: 15761
		public static string LIMIT_TYPE__ACCOUNT = "account";

		// Token: 0x04003D92 RID: 15762
		public static string LIMIT_TYPE__NO_LIMIT = "no_limit";

		// Token: 0x04003D93 RID: 15763
		public static string LIMIT_TYPE__DAILY = "daily";

		// Token: 0x04003D94 RID: 15764
		public static string LIMIT_TYPE__WEEKLY = "weekly";
	}
}
