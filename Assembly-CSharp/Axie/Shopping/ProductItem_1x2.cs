using System;
using AxieCore.Singleton;
using UnityEngine;
using UnityEngine.UI;

namespace Axie.Shopping
{
	// Token: 0x020012D0 RID: 4816
	public class ProductItem_1x2 : ProductItem
	{
		// Token: 0x06008D13 RID: 36115 RVA: 0x0014E03A File Offset: 0x0014C23A
		public override void RefreshUI()
		{
			base.RefreshUI();
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(this._product.image, delegate(string s, Sprite sprite)
			{
				this._imgIcon.sprite = sprite;
			}, null);
		}

		// Token: 0x0400437D RID: 17277
		[SerializeField]
		private Image _imgIcon;
	}
}
