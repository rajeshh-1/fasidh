using System;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000CE9 RID: 3305
	public class MorphMaterialView
	{
		// Token: 0x0600735A RID: 29530 RVA: 0x000FE006 File Offset: 0x000FC206
		public MorphMaterialView(ComponentLinker linker)
		{
			this._linker = linker;
		}

		// Token: 0x0600735B RID: 29531 RVA: 0x000FE018 File Offset: 0x000FC218
		public void Setup(ItemQuantity item, bool checkUserItem = true)
		{
			bool flag = GameServerAPI.UserItems.SafeFind(item.itemId).quantity >= item.quantity || !checkUserItem;
			this.Image.sprite = item.Item().GetSprite();
			this.Text.text = item.quantity.ToSeprateNumber(" ");
			this.Text.color = (flag ? ColorConstants.DefaultText : Color.red);
			if (this.Tooltip != null)
			{
				this.Tooltip.staticText = item.itemId;
			}
		}

		// Token: 0x170013A2 RID: 5026
		// (get) Token: 0x0600735C RID: 29532 RVA: 0x000FE0B4 File Offset: 0x000FC2B4
		public Image Image
		{
			get
			{
				return this._linker.UnsafeGet<Image>(0);
			}
		}

		// Token: 0x170013A3 RID: 5027
		// (get) Token: 0x0600735D RID: 29533 RVA: 0x000FE0C2 File Offset: 0x000FC2C2
		public TextMeshProUGUI Text
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(1);
			}
		}

		// Token: 0x170013A4 RID: 5028
		// (get) Token: 0x0600735E RID: 29534 RVA: 0x000FE0D0 File Offset: 0x000FC2D0
		public TooltipSource Tooltip
		{
			get
			{
				return this._linker.Get<TooltipSource>("Tooltip");
			}
		}

		// Token: 0x0400307F RID: 12415
		private ComponentLinker _linker;
	}
}
