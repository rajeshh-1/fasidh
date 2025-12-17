using System;
using AxieCore.Singleton;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie.Crafting
{
	// Token: 0x0200131A RID: 4890
	public class GainedItemView : MonoBehaviour, IItemView
	{
		// Token: 0x06008EC0 RID: 36544 RVA: 0x000072EE File Offset: 0x000054EE
		private void Start()
		{
		}

		// Token: 0x17001874 RID: 6260
		// (get) Token: 0x06008EC1 RID: 36545 RVA: 0x00153C45 File Offset: 0x00151E45
		public ItemInfo Item
		{
			get
			{
				return this._item;
			}
		}

		// Token: 0x06008EC2 RID: 36546 RVA: 0x00153C50 File Offset: 0x00151E50
		public void Setup(ItemInfo item, int quantity, int quantity2)
		{
			this._item = item;
			string address = (item != null) ? item.image : "";
			this._txtQuantity.SafeText(quantity.Format());
			this._txtQuantity2.SafeText(quantity2.Format());
			UnitySingleton<MasterAssetDB>.instance.LoadAsync<Sprite>(address, delegate(string path, Sprite sprite)
			{
				this._imgIcon.sprite = sprite;
			}, null);
		}

		// Token: 0x04004488 RID: 17544
		[SerializeField]
		private Image _imgIcon;

		// Token: 0x04004489 RID: 17545
		[SerializeField]
		private TMP_Text _txtQuantity;

		// Token: 0x0400448A RID: 17546
		[SerializeField]
		private TMP_Text _txtQuantity2;

		// Token: 0x0400448B RID: 17547
		private ItemInfo _item;
	}
}
