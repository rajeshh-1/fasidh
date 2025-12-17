using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie.Shopping
{
	// Token: 0x020012D9 RID: 4825
	public class ShopDetail_Content : MonoBehaviour
	{
		// Token: 0x06008D37 RID: 36151 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void Awake()
		{
		}

		// Token: 0x06008D38 RID: 36152 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void Start()
		{
		}

		// Token: 0x06008D39 RID: 36153 RVA: 0x0014E9F4 File Offset: 0x0014CBF4
		public virtual void SetProduct(Product product)
		{
			this._product = product;
			this._txtProductName.text = I2L.SafeGet(this._product.name, this._product.name, null);
			this._expireTime.DateTime = this._product.endTime;
			this._resetTime.DateTime = this._product.resetTime;
			this._expireTime.SafeActive(this._product.endTime.Year > 2020);
			this._resetTime.SafeActive(this._product.resetTime.Year > 2020);
			this._imgLimited.SafeActive(this._product.buyLimitType == Product.LIMIT_TYPE__ACCOUNT);
			this.RebuildLayout_ForChildren((RectTransform)this._expireTime.transform.parent, null);
		}

		// Token: 0x06008D3A RID: 36154 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void SetItems(List<Tuple<UserItem, ItemInfo>> listItems, List<Tuple<UserItem, ItemInfo>> listAxies)
		{
		}

		// Token: 0x04004397 RID: 17303
		[SerializeField]
		protected CountdownTimer_Text _resetTime;

		// Token: 0x04004398 RID: 17304
		[SerializeField]
		protected CountdownTimer_Text _expireTime;

		// Token: 0x04004399 RID: 17305
		[SerializeField]
		protected TextMeshProUGUI _txtProductName;

		// Token: 0x0400439A RID: 17306
		[SerializeField]
		protected Image _imgLimited;

		// Token: 0x0400439B RID: 17307
		protected Product _product;
	}
}
