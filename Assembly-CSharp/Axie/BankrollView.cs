using System;
using Core;
using TMPro;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000CE3 RID: 3299
	public class BankrollView
	{
		// Token: 0x17001395 RID: 5013
		// (get) Token: 0x06007337 RID: 29495 RVA: 0x000FD81C File Offset: 0x000FBA1C
		public Image Image
		{
			get
			{
				return this._linker.UnsafeGet<Image>(0);
			}
		}

		// Token: 0x17001396 RID: 5014
		// (get) Token: 0x06007338 RID: 29496 RVA: 0x000FD82A File Offset: 0x000FBA2A
		public TextMeshProUGUI Text
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(1);
			}
		}

		// Token: 0x17001397 RID: 5015
		// (get) Token: 0x06007339 RID: 29497 RVA: 0x000FD838 File Offset: 0x000FBA38
		public TooltipSource Tooltip
		{
			get
			{
				return this._linker.UnsafeGet<TooltipSource>(2);
			}
		}

		// Token: 0x0600733A RID: 29498 RVA: 0x000FD846 File Offset: 0x000FBA46
		public BankrollView(ComponentLinker linker, string itemId)
		{
			this._linker = linker;
			this._itemId = itemId;
			this.InitUI();
			this.RefreshValue();
		}

		// Token: 0x0600733B RID: 29499 RVA: 0x000FD868 File Offset: 0x000FBA68
		private void InitUI()
		{
			if (this._itemId.IsNotOk())
			{
				return;
			}
			ItemInfo itemInfo = Locator<DataSystem>.Instance.Get<ItemInfos>(null).Get(this._itemId);
			this.Image.sprite = itemInfo.GetSprite();
			this.Tooltip.staticText = itemInfo.id;
		}

		// Token: 0x0600733C RID: 29500 RVA: 0x000FD8BC File Offset: 0x000FBABC
		public void RefreshValue()
		{
			if (this._itemId.IsNotOk())
			{
				return;
			}
			UserItem userItem = GameServerAPI.UserItems.SafeFind(this._itemId);
			this.Text.text = userItem.quantity.ToSeprateNumber(" ");
		}

		// Token: 0x0400306C RID: 12396
		private ComponentLinker _linker;

		// Token: 0x0400306D RID: 12397
		private string _itemId;
	}
}
