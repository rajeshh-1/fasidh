using System;
using AxieCore.Singleton;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie.Shopping
{
	// Token: 0x020012C7 RID: 4807
	public class ItemView : MonoBehaviour, IItemView
	{
		// Token: 0x17001826 RID: 6182
		// (get) Token: 0x06008CE6 RID: 36070 RVA: 0x0014D683 File Offset: 0x0014B883
		// (set) Token: 0x06008CE7 RID: 36071 RVA: 0x0014D68B File Offset: 0x0014B88B
		public ItemInfo Item { get; private set; }

		// Token: 0x06008CE8 RID: 36072 RVA: 0x0014D694 File Offset: 0x0014B894
		public void ResetView()
		{
			this._txtQuantity.text = "0";
			this._imgIcon.SafeEnable(true);
			this._animatedSprite.SafeActive(false);
		}

		// Token: 0x06008CE9 RID: 36073 RVA: 0x0014D6C0 File Offset: 0x0014B8C0
		public void Setup(ItemInfo item, UserItem userItem)
		{
			this.Item = item;
			this.SetItemQuantity(this._txtQuantity, userItem.quantity);
			this.SetItemIcon(this._imgIcon);
			StickerInfo stickerInfo;
			if (Locator<DataSystem>.Instance.Get<StickerInfos>(null).TryGet(userItem.itemID, out stickerInfo))
			{
				string prefab2 = stickerInfo.prefab;
				if (prefab2.IsOk())
				{
					UnitySingleton<MasterAssetDB>.instance.LoadAsync<GameObject>(prefab2, delegate(string address, GameObject prefab)
					{
						if (prefab != null)
						{
							this._animatedSprite = UnityEngine.Object.Instantiate<GameObject>(prefab, this._imgIcon.transform);
							this._animatedSprite.transform.localScale = this._imgIcon.transform.localScale * this._stickerScale;
							this._imgIcon.SafeEnable(false);
						}
					}, null);
				}
			}
		}

		// Token: 0x04004350 RID: 17232
		[SerializeField]
		private Image _imgIcon;

		// Token: 0x04004351 RID: 17233
		[SerializeField]
		private TextMeshProUGUI _txtQuantity;

		// Token: 0x04004352 RID: 17234
		[SerializeField]
		private float _stickerScale = 0.6f;

		// Token: 0x04004353 RID: 17235
		private GameObject _animatedSprite;
	}
}
