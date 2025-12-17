using System;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie.Shopping
{
	// Token: 0x020012C8 RID: 4808
	public class PriceItemView : MonoBehaviour
	{
		// Token: 0x17001827 RID: 6183
		// (get) Token: 0x06008CEC RID: 36076 RVA: 0x0014D7AC File Offset: 0x0014B9AC
		public TextMeshProUGUI TxtPrice
		{
			get
			{
				return this._txtPrice;
			}
		}

		// Token: 0x06008CED RID: 36077 RVA: 0x0014D7B4 File Offset: 0x0014B9B4
		public void SetUserItem(string itemId, int quantity, bool balanceCheck = false)
		{
			string text = string.Format("{0}", quantity);
			if (balanceCheck)
			{
				UserItem userItem = GameServerAPI.UserItems.Find(itemId);
				int num = (userItem != null) ? userItem.quantity : 0;
				bool positive = quantity <= num;
				text = Utils.FormatQuantity(quantity, positive);
			}
			this._txtPrice.SafeText(text);
			ItemInfo itemInfo;
			if (Locator<DataSystem>.Instance.Get<ItemInfos>(null).TryGet(itemId, out itemInfo))
			{
				this._imgIcon.SafeActive(true);
				this._imgIcon.LoadSpriteAsync(itemInfo.image, null);
			}
		}

		// Token: 0x06008CEE RID: 36078 RVA: 0x0014D83C File Offset: 0x0014BA3C
		public void SetIcon(string itemId)
		{
			ItemInfo itemInfo;
			if (Locator<DataSystem>.Instance.Get<ItemInfos>(null).TryGet(itemId, out itemInfo))
			{
				this._imgIcon.SafeActive(true);
				this._imgIcon.LoadSpriteAsync(itemInfo.image, null);
			}
		}

		// Token: 0x06008CEF RID: 36079 RVA: 0x0014D87C File Offset: 0x0014BA7C
		public void SetQuantityText(string quantity)
		{
			this._txtPrice.SafeText(quantity);
		}

		// Token: 0x06008CF0 RID: 36080 RVA: 0x0014D88A File Offset: 0x0014BA8A
		public void SetTextOnly(string text)
		{
			this._txtPrice.text = text;
			this._imgIcon.SafeActive(false);
		}

		// Token: 0x04004355 RID: 17237
		[SerializeField]
		private Image _imgIcon;

		// Token: 0x04004356 RID: 17238
		[SerializeField]
		private TextMeshProUGUI _txtPrice;
	}
}
