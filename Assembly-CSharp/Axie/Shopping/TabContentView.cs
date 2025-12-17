using System;
using System.Collections.Generic;
using UnityEngine;

namespace Axie.Shopping
{
	// Token: 0x020012EB RID: 4843
	public class TabContentView : MonoBehaviour
	{
		// Token: 0x06008D9D RID: 36253 RVA: 0x00150B04 File Offset: 0x0014ED04
		private void Awake()
		{
			this._prefabSlot.SafeActive(false);
		}

		// Token: 0x1700182E RID: 6190
		// (get) Token: 0x06008D9E RID: 36254 RVA: 0x00150B12 File Offset: 0x0014ED12
		// (set) Token: 0x06008D9F RID: 36255 RVA: 0x00150B1A File Offset: 0x0014ED1A
		public string Id { get; set; }

		// Token: 0x1700182F RID: 6191
		// (get) Token: 0x06008DA0 RID: 36256 RVA: 0x00150B23 File Offset: 0x0014ED23
		// (set) Token: 0x06008DA1 RID: 36257 RVA: 0x00150B2B File Offset: 0x0014ED2B
		public DateTime ResetTime { get; set; }

		// Token: 0x17001830 RID: 6192
		// (get) Token: 0x06008DA2 RID: 36258 RVA: 0x00150B34 File Offset: 0x0014ED34
		// (set) Token: 0x06008DA3 RID: 36259 RVA: 0x00150B3C File Offset: 0x0014ED3C
		public DateTime ExpireTime { get; set; }

		// Token: 0x17001831 RID: 6193
		// (get) Token: 0x06008DA4 RID: 36260 RVA: 0x00150B45 File Offset: 0x0014ED45
		// (set) Token: 0x06008DA5 RID: 36261 RVA: 0x00150B4D File Offset: 0x0014ED4D
		public bool IsAllLimited { get; set; }

		// Token: 0x17001832 RID: 6194
		// (get) Token: 0x06008DA6 RID: 36262 RVA: 0x00150B56 File Offset: 0x0014ED56
		public GameObject PrefabSlot
		{
			get
			{
				return this._prefabSlot;
			}
		}

		// Token: 0x17001833 RID: 6195
		// (get) Token: 0x06008DA7 RID: 36263 RVA: 0x00150B5E File Offset: 0x0014ED5E
		// (set) Token: 0x06008DA8 RID: 36264 RVA: 0x00150B66 File Offset: 0x0014ED66
		public List<ShopView.SlotData> SlotDatas { get; private set; } = new List<ShopView.SlotData>();

		// Token: 0x17001834 RID: 6196
		// (get) Token: 0x06008DA9 RID: 36265 RVA: 0x00150B6F File Offset: 0x0014ED6F
		// (set) Token: 0x06008DAA RID: 36266 RVA: 0x00150B77 File Offset: 0x0014ED77
		public List<SlotView> SlotViews { get; private set; } = new List<SlotView>();

		// Token: 0x17001835 RID: 6197
		// (get) Token: 0x06008DAB RID: 36267 RVA: 0x00150B80 File Offset: 0x0014ED80
		// (set) Token: 0x06008DAC RID: 36268 RVA: 0x00150B88 File Offset: 0x0014ED88
		public List<ProductItem> ProductItems { get; private set; } = new List<ProductItem>();

		// Token: 0x17001836 RID: 6198
		// (get) Token: 0x06008DAD RID: 36269 RVA: 0x00150B91 File Offset: 0x0014ED91
		// (set) Token: 0x06008DAE RID: 36270 RVA: 0x00150B99 File Offset: 0x0014ED99
		public List<string> PriceTypes { get; private set; } = new List<string>();

		// Token: 0x06008DAF RID: 36271 RVA: 0x00150BA4 File Offset: 0x0014EDA4
		public void AddPriceTypes(List<UserItem> prices)
		{
			foreach (UserItem userItem in prices)
			{
				if (!this.PriceTypes.Contains(userItem.itemID))
				{
					this.PriceTypes.Add(userItem.itemID);
				}
			}
		}

		// Token: 0x040043EA RID: 17386
		[SerializeField]
		private GameObject _prefabSlot;
	}
}
