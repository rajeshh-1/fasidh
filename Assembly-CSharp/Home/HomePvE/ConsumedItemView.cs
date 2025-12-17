using System;
using Axie;
using AxieCore.Singleton;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Home.HomePvE
{
	// Token: 0x0200017C RID: 380
	public class ConsumedItemView : MonoBehaviour
	{
		// Token: 0x060009E4 RID: 2532 RVA: 0x0001C206 File Offset: 0x0001A406
		private void OnEnable()
		{
			this.SetupUI();
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x0001C210 File Offset: 0x0001A410
		private void SetupUI()
		{
			ItemInfo itemInfo;
			Locator<DataSystem>.Instance.Get<ItemInfos>(null).TryGet(this.itemId, out itemInfo);
			if (this.refItemView != null)
			{
				this.refItemView.Item = itemInfo;
			}
			if (itemInfo != null)
			{
				this.txtName.SafeText(itemInfo.LName());
				UnitySingleton<MasterAssetDB>.instance.LoadAsync<Sprite>(itemInfo.image, delegate(string s, Sprite sprite)
				{
					this.imgIcon.SafeSprite(sprite);
				}, null);
				return;
			}
			this.txtName.SafeText(string.Empty);
			this.imgIcon.SafeSprite(null);
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x0001C29E File Offset: 0x0001A49E
		public void SetItemId(string id)
		{
			this.itemId = id;
			this.SetupUI();
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x0001C2B0 File Offset: 0x0001A4B0
		public void SetQuantity(int quantity)
		{
			UserItem userItem = GameServerAPI.UserItems.Find(this.itemId);
			bool flag = ((userItem != null) ? userItem.quantity : 0) >= quantity;
			this.txtQuantity.text = "x" + quantity.Format();
			this.txtQuantity.color = (flag ? ConsumedItemView.colorNormal : ConsumedItemView.colorRed);
		}

		// Token: 0x040005E4 RID: 1508
		public string itemId;

		// Token: 0x040005E5 RID: 1509
		public Image imgIcon;

		// Token: 0x040005E6 RID: 1510
		public TextMeshProUGUI txtName;

		// Token: 0x040005E7 RID: 1511
		public TextMeshProUGUI txtQuantity;

		// Token: 0x040005E8 RID: 1512
		public RefItemView refItemView;

		// Token: 0x040005E9 RID: 1513
		private static readonly Color colorNormal = new Color(250f, 230f, 199f, 255f);

		// Token: 0x040005EA RID: 1514
		private static readonly Color colorRed = new Color(216f, 0f, 0f, 255f);
	}
}
