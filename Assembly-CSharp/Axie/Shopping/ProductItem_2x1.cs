using System;
using AxieCore.Singleton;
using UnityEngine;
using UnityEngine.UI;

namespace Axie.Shopping
{
	// Token: 0x020012D1 RID: 4817
	public class ProductItem_2x1 : ProductItem
	{
		// Token: 0x06008D16 RID: 36118 RVA: 0x0014E07A File Offset: 0x0014C27A
		public override void RefreshUI()
		{
			base.RefreshUI();
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(this._product.image, delegate(string s, Sprite sprite)
			{
				this._imgIcon.sprite = sprite;
			}, null);
		}

		// Token: 0x0400437E RID: 17278
		[SerializeField]
		private Image _imgIcon;
	}
}
