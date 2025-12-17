using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x020010DE RID: 4318
	public class ShopTab
	{
		// Token: 0x04003D65 RID: 15717
		public string id;

		// Token: 0x04003D66 RID: 15718
		public string name;

		// Token: 0x04003D67 RID: 15719
		public int displayOrder;

		// Token: 0x04003D68 RID: 15720
		public List<string> osDisplays = new List<string>();

		// Token: 0x04003D69 RID: 15721
		public string behaviorWhenEmpty;

		// Token: 0x04003D6A RID: 15722
		public const string EMPTY_BEHAVIOR__HIDE = "hide";

		// Token: 0x04003D6B RID: 15723
		public const string EMPTY_BEHAVIOR__SHOW = "show";

		// Token: 0x04003D6C RID: 15724
		public const string EMPTY_BEHAVIOR__COMING_SOON = "coming_soon";

		// Token: 0x04003D6D RID: 15725
		public const string OS_PC = "pc";

		// Token: 0x04003D6E RID: 15726
		public const string OS_ANDROID = "android";

		// Token: 0x04003D6F RID: 15727
		public const string OS_iOS = "ios";

		// Token: 0x04003D70 RID: 15728
		[JsonIgnore]
		public string shopID;

		// Token: 0x04003D71 RID: 15729
		[JsonIgnore]
		public List<Product> products = new List<Product>();
	}
}
