using System;
using AxieCore.Singleton;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000BAC RID: 2988
	public class CosmeticToggle : MonoBehaviour
	{
		// Token: 0x06006CB0 RID: 27824 RVA: 0x000E59D4 File Offset: 0x000E3BD4
		public void Setup(string keyTitle, CosmeticsCollection.CosmeticType type)
		{
			this.keyLocalize = keyTitle;
			this.txtName.text = I2L.SafeGet(keyTitle, null, null);
			this.cosmeticType = type;
		}

		// Token: 0x06006CB1 RID: 27825 RVA: 0x000E59F8 File Offset: 0x000E3BF8
		public void SetNoticeNew()
		{
			int num;
			switch (this.cosmeticType)
			{
			case CosmeticsCollection.CosmeticType.Avatar:
				num = UnitySingleton<UserItemService>.instance.HaveNewItem(ItemType.Avatar);
				break;
			case CosmeticsCollection.CosmeticType.Border:
				num = UnitySingleton<UserItemService>.instance.HaveNewItem(ItemType.Border);
				break;
			case CosmeticsCollection.CosmeticType.Sticker:
				num = UnitySingleton<UserItemService>.instance.HaveNewItem(ItemType.Sticker);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			this.txtNewQuantity.transform.parent.SafeActive(num > 0);
			this.txtNewQuantity.SafeText(num);
		}

		// Token: 0x06006CB2 RID: 27826 RVA: 0x000E5A7D File Offset: 0x000E3C7D
		public void RefreshLocalize()
		{
			this.txtName.text = I2L.SafeGet(this.keyLocalize, null, null);
		}

		// Token: 0x04002BD3 RID: 11219
		[SerializeField]
		private TextMeshProUGUI txtName;

		// Token: 0x04002BD4 RID: 11220
		[SerializeField]
		private TextMeshProUGUI txtNewQuantity;

		// Token: 0x04002BD5 RID: 11221
		public Toggle toggle;

		// Token: 0x04002BD6 RID: 11222
		private string keyLocalize = string.Empty;

		// Token: 0x04002BD7 RID: 11223
		private CosmeticsCollection.CosmeticType cosmeticType;
	}
}
