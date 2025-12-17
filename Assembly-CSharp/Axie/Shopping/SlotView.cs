using System;
using UnityEngine;

namespace Axie.Shopping
{
	// Token: 0x020012EA RID: 4842
	public class SlotView : MonoBehaviour
	{
		// Token: 0x06008D98 RID: 36248 RVA: 0x000072EE File Offset: 0x000054EE
		private void Awake()
		{
		}

		// Token: 0x06008D99 RID: 36249 RVA: 0x00150851 File Offset: 0x0014EA51
		public ProductItem Add(int slotIndex, Product product, ShopView.ProductSize size)
		{
			ProductItem result = this.CreateItem(slotIndex, product, size);
			this.Relayout();
			return result;
		}

		// Token: 0x06008D9A RID: 36250 RVA: 0x00150864 File Offset: 0x0014EA64
		private ProductItem CreateItem(int slotIndex, Product product, ShopView.ProductSize size)
		{
			GameObject gameObject;
			switch (size)
			{
			case ShopView.ProductSize.Size_1x1:
				gameObject = this._refItem_1x1;
				goto IL_3C;
			case ShopView.ProductSize.Size_2x1:
				gameObject = this._refItem_2x1;
				goto IL_3C;
			case ShopView.ProductSize.Size_1x2:
				gameObject = this._refItem_1x2;
				goto IL_3C;
			}
			gameObject = this._refItem_2x2;
			IL_3C:
			if (gameObject != null)
			{
				GameObject gameObject2 = gameObject.CreateInstance(base.transform, false);
				ProductItem component = gameObject2.GetComponent<ProductItem>();
				gameObject2.name = slotIndex.ToString() + "-" + product.id;
				gameObject2.SetActive(true);
				component.SetProduct(product);
				this._productItems[slotIndex] = component;
				return component;
			}
			return null;
		}

		// Token: 0x06008D9B RID: 36251 RVA: 0x00150900 File Offset: 0x0014EB00
		private void Relayout()
		{
			ProductItem productItem = this._productItems[0];
			ProductItem productItem2 = this._productItems[1];
			ProductItem productItem3 = this._productItems[2];
			ProductItem productItem4 = this._productItems[3];
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 0f;
			float num6 = 0f;
			float num7 = 0f;
			if (productItem != null)
			{
				Rect rect = productItem.GetRect();
				num = rect.width;
				num5 = rect.height;
			}
			if (productItem2 != null)
			{
				Rect rect2 = productItem2.GetRect();
				num2 = rect2.width;
				float height = rect2.height;
			}
			if (productItem3 != null)
			{
				Rect rect3 = productItem3.GetRect();
				num3 = rect3.width;
				num6 = rect3.height;
			}
			if (productItem4 != null)
			{
				Rect rect4 = productItem4.GetRect();
				num4 = rect4.width;
				num7 = rect4.height;
			}
			float height2 = base.transform.GetRect().height;
			float num8 = (num + num3 > num2) ? (num + num3) : num2;
			base.transform.SetWidth(num8);
			if (productItem != null)
			{
				float posX = -(num8 - num) / 2f;
				float posY = (height2 - num5) / 2f;
				productItem.transform.SetAnchoredPosition(posX, posY);
			}
			if (productItem2 != null)
			{
				float posX2 = -(num8 - num2) / 2f;
				float posY2 = -(height2 - num5) / 2f;
				productItem2.transform.SetAnchoredPosition(posX2, posY2);
			}
			if (productItem3 != null)
			{
				float posX3 = (num8 - num3) / 2f;
				float posY3 = (height2 - num6) / 2f;
				productItem3.transform.SetAnchoredPosition(posX3, posY3);
			}
			if (productItem4 != null)
			{
				float posX4 = (num8 - num4) / 2f;
				float posY4 = -(height2 - num7) / 2f;
				productItem4.transform.SetAnchoredPosition(posX4, posY4);
			}
		}

		// Token: 0x040043E5 RID: 17381
		[SerializeField]
		private GameObject _refItem_1x1;

		// Token: 0x040043E6 RID: 17382
		[SerializeField]
		private GameObject _refItem_2x1;

		// Token: 0x040043E7 RID: 17383
		[SerializeField]
		private GameObject _refItem_1x2;

		// Token: 0x040043E8 RID: 17384
		[SerializeField]
		private GameObject _refItem_2x2;

		// Token: 0x040043E9 RID: 17385
		private ProductItem[] _productItems = new ProductItem[4];
	}
}
