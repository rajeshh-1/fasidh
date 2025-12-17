using System;
using AxieCore.Singleton;
using UnityEngine;
using UnityEngine.UI;

namespace Axie.Shopping
{
	// Token: 0x020012D2 RID: 4818
	public class ProductItem_2x2 : ProductItem
	{
		// Token: 0x06008D19 RID: 36121 RVA: 0x0014E0B2 File Offset: 0x0014C2B2
		public override void RefreshUI()
		{
			base.RefreshUI();
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(this._product.image, delegate(string s, Sprite sprite)
			{
				this._imgIcon.sprite = sprite;
			}, null);
		}

		// Token: 0x0400437F RID: 17279
		[SerializeField]
		private Image _imgIcon;
	}
}
