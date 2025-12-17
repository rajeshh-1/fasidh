using System;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie.Shopping
{
	// Token: 0x020012E9 RID: 4841
	public class SimpleItemView : MonoBehaviour, IItemView
	{
		// Token: 0x1700182D RID: 6189
		// (get) Token: 0x06008D92 RID: 36242 RVA: 0x001507B0 File Offset: 0x0014E9B0
		// (set) Token: 0x06008D93 RID: 36243 RVA: 0x001507B8 File Offset: 0x0014E9B8
		public ItemInfo Item { get; private set; }

		// Token: 0x06008D94 RID: 36244 RVA: 0x001507C4 File Offset: 0x0014E9C4
		public virtual void Setup(UserItem userItem)
		{
			ItemInfo item;
			if (Locator<DataSystem>.Instance.Get<ItemInfos>(null).TryGet(userItem.itemID, out item))
			{
				this.Setup(userItem, item);
			}
		}

		// Token: 0x06008D95 RID: 36245 RVA: 0x001507F3 File Offset: 0x0014E9F3
		public virtual void Setup(ItemQuantity itemQuantity)
		{
			this.Item = itemQuantity.Item();
			this._txtQuantity.SafeText(itemQuantity.quantity);
			this.SetItemIcon(this._imgIcon);
		}

		// Token: 0x06008D96 RID: 36246 RVA: 0x00150823 File Offset: 0x0014EA23
		public void Setup(UserItem userItem, ItemInfo item)
		{
			this.Item = item;
			if (userItem != null)
			{
				this._txtQuantity.SafeText(userItem.quantity);
			}
			this.SetItemIcon(this._imgIcon);
		}

		// Token: 0x040043E2 RID: 17378
		[SerializeField]
		protected Image _imgIcon;

		// Token: 0x040043E3 RID: 17379
		[SerializeField]
		protected TextMeshProUGUI _txtQuantity;
	}
}
