using System;
using Newtonsoft.Json;

namespace Axie.Sandbox
{
	// Token: 0x02001342 RID: 4930
	public class Card
	{
		// Token: 0x04004539 RID: 17721
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? card_id;

		// Token: 0x0400453A RID: 17722
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? player_index;

		// Token: 0x0400453B RID: 17723
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? fighter_index;

		// Token: 0x0400453C RID: 17724
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? energy_cost = new int?(1);

		// Token: 0x0400453D RID: 17725
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public bool? banish = new bool?(false);

		// Token: 0x0400453E RID: 17726
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public bool? retain = new bool?(false);

		// Token: 0x0400453F RID: 17727
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public bool? ethereal = new bool?(false);

		// Token: 0x04004540 RID: 17728
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? disabled = new int?(0);

		// Token: 0x04004541 RID: 17729
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? damage = new int?(0);

		// Token: 0x04004542 RID: 17730
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? hits = new int?(1);

		// Token: 0x04004543 RID: 17731
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? shield = new int?(0);

		// Token: 0x04004544 RID: 17732
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? healing = new int?(0);

		// Token: 0x04004545 RID: 17733
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public bool? innate = new bool?(false);

		// Token: 0x04004546 RID: 17734
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public bool? no_discard = new bool?(false);

		// Token: 0x04004547 RID: 17735
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public bool? unstable = new bool?(false);

		// Token: 0x04004548 RID: 17736
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public bool? degrade = new bool?(false);

		// Token: 0x04004549 RID: 17737
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? limit = new int?(0);

		// Token: 0x0400454A RID: 17738
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public bool? halt = new bool?(false);

		// Token: 0x0400454B RID: 17739
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? keep_in_hand = new int?(0);

		// Token: 0x0400454C RID: 17740
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public bool? cancelable = new bool?(true);

		// Token: 0x0400454D RID: 17741
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string tool_code = "Goo";
	}
}
