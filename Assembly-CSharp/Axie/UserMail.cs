using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x020010D6 RID: 4310
	public class UserMail : IUserData
	{
		// Token: 0x170016D1 RID: 5841
		// (get) Token: 0x060083C1 RID: 33729 RVA: 0x00130200 File Offset: 0x0012E400
		// (set) Token: 0x060083C2 RID: 33730 RVA: 0x00130208 File Offset: 0x0012E408
		[JsonProperty]
		public string sender { private get; set; }

		// Token: 0x170016D2 RID: 5842
		// (get) Token: 0x060083C3 RID: 33731 RVA: 0x00130211 File Offset: 0x0012E411
		// (set) Token: 0x060083C4 RID: 33732 RVA: 0x00130219 File Offset: 0x0012E419
		[JsonProperty]
		public string title { private get; set; }

		// Token: 0x170016D3 RID: 5843
		// (get) Token: 0x060083C5 RID: 33733 RVA: 0x00130222 File Offset: 0x0012E422
		// (set) Token: 0x060083C6 RID: 33734 RVA: 0x0013022A File Offset: 0x0012E42A
		[JsonProperty]
		public string content { private get; set; }

		// Token: 0x170016D4 RID: 5844
		// (get) Token: 0x060083C7 RID: 33735 RVA: 0x00130233 File Offset: 0x0012E433
		public string Id
		{
			get
			{
				return this.id.ToString();
			}
		}

		// Token: 0x170016D5 RID: 5845
		// (get) Token: 0x060083C8 RID: 33736 RVA: 0x00130240 File Offset: 0x0012E440
		public string sender2L
		{
			get
			{
				string text = I2L.SafeGet(this.sender, this.sender, null);
				if (this.extraDatasLocal != null)
				{
					foreach (KeyValuePair<string, object> keyValuePair in this.extraDatasLocal)
					{
						text = text.Replace("{{" + keyValuePair.Key + "}}", keyValuePair.Value.ToString());
					}
				}
				return text;
			}
		}

		// Token: 0x170016D6 RID: 5846
		// (get) Token: 0x060083C9 RID: 33737 RVA: 0x001302D4 File Offset: 0x0012E4D4
		public string title2L
		{
			get
			{
				string text = I2L.SafeGet(this.title, this.title, null);
				if (this.extraDatasLocal != null)
				{
					foreach (KeyValuePair<string, object> keyValuePair in this.extraDatasLocal)
					{
						text = text.Replace("{{" + keyValuePair.Key + "}}", keyValuePair.Value.ToString());
					}
				}
				return text;
			}
		}

		// Token: 0x170016D7 RID: 5847
		// (get) Token: 0x060083CA RID: 33738 RVA: 0x00130368 File Offset: 0x0012E568
		public string content2L
		{
			get
			{
				string text = I2L.SafeGet(this.content, this.content, null);
				if (this.extraDatasLocal != null)
				{
					foreach (KeyValuePair<string, object> keyValuePair in this.extraDatasLocal)
					{
						text = text.Replace("{{" + keyValuePair.Key + "}}", keyValuePair.Value.ToString());
					}
				}
				Env.InjectMail injectMail = HttpConstants.Current.injectMail;
				object obj;
				if (this.extraData.TryGetValue(injectMail.keyEraTopRank, out obj))
				{
					text = text.Replace("{{" + injectMail.keyEraTopRank + "}}", "[" + obj.ToString() + "]");
				}
				foreach (KeyValuePair<string, object> keyValuePair2 in this.extraData)
				{
					if (keyValuePair2.Key.IsOk() && keyValuePair2.Value != null)
					{
						text = text.Replace("{{" + keyValuePair2.Key + "}}", string.Format("{0}", keyValuePair2.Value));
					}
				}
				return text;
			}
		}

		// Token: 0x170016D8 RID: 5848
		// (get) Token: 0x060083CB RID: 33739 RVA: 0x001304CC File Offset: 0x0012E6CC
		public bool claimable
		{
			get
			{
				return !this.isClaimed && this.reward != null && ((this.reward.items != null && this.reward.items.Count > 0) || (this.reward.packItems != null && this.reward.packItems.Count > 0));
			}
		}

		// Token: 0x04003D49 RID: 15689
		public long id;

		// Token: 0x04003D4D RID: 15693
		public bool isRead;

		// Token: 0x04003D4E RID: 15694
		public bool isClaimed;

		// Token: 0x04003D4F RID: 15695
		public long expiresAt;

		// Token: 0x04003D50 RID: 15696
		public UserMail.Reward reward = new UserMail.Reward();

		// Token: 0x04003D51 RID: 15697
		public Dictionary<string, object> extraDatasLocal = new Dictionary<string, object>();

		// Token: 0x04003D52 RID: 15698
		public Dictionary<string, object> extraData = new Dictionary<string, object>();

		// Token: 0x020010D7 RID: 4311
		public class Reward
		{
			// Token: 0x04003D53 RID: 15699
			public List<UserMail.PackItem> packItems = new List<UserMail.PackItem>();

			// Token: 0x04003D54 RID: 15700
			public List<UserMail.Item> items = new List<UserMail.Item>();
		}

		// Token: 0x020010D8 RID: 4312
		public class Item
		{
			// Token: 0x04003D55 RID: 15701
			public string itemID;

			// Token: 0x04003D56 RID: 15702
			public int quantity;
		}

		// Token: 0x020010D9 RID: 4313
		public class PackItem
		{
			// Token: 0x04003D57 RID: 15703
			public string packID;

			// Token: 0x04003D58 RID: 15704
			public int quantity;
		}
	}
}
