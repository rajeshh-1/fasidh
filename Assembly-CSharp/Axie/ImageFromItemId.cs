using System;
using AxieCore.Singleton;
using Core;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020011E3 RID: 4579
	public class ImageFromItemId : MonoBehaviour
	{
		// Token: 0x06008816 RID: 34838 RVA: 0x0013CAE6 File Offset: 0x0013ACE6
		private void Start()
		{
			this.UpdateItemAndImage();
		}

		// Token: 0x06008817 RID: 34839 RVA: 0x0013CAF0 File Offset: 0x0013ACF0
		private void UpdateItemAndImage()
		{
			this.currentItemId = this.itemId;
			this.item = Locator<DataSystem>.Instance.Get<ItemInfos>(null).Get(this.itemId);
			if (this.item != null)
			{
				UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(this.item.image, delegate(string s, Sprite sprite)
				{
					this.image.SafeSprite(sprite);
				}, null);
			}
		}

		// Token: 0x04004075 RID: 16501
		[SerializeField]
		private Image image;

		// Token: 0x04004076 RID: 16502
		[SerializeField]
		private string itemId;

		// Token: 0x04004077 RID: 16503
		private string currentItemId;

		// Token: 0x04004078 RID: 16504
		private ItemInfo item;
	}
}
