using System;
using System.Collections.Generic;
using Axie;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MissionUI.Common
{
	// Token: 0x020000D1 RID: 209
	public class MilestoneItemView : MonoBehaviour
	{
		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x00011BB5 File Offset: 0x0000FDB5
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x00011BBD File Offset: 0x0000FDBD
		public void SetId(string id)
		{
			this.id = id;
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x00011BC6 File Offset: 0x0000FDC6
		public void SetPointIcon(Sprite spr)
		{
			this.imageStar.SafeSprite(spr);
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x00011BD4 File Offset: 0x0000FDD4
		public void SetRequirement(int quantity)
		{
			this.textStar.SafeText(quantity);
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x00011BE7 File Offset: 0x0000FDE7
		public void SetSelected(bool value)
		{
			this.button.interactable = !value;
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x00011BF8 File Offset: 0x0000FDF8
		public void SetSelectAction(Action<MilestoneItemView> action)
		{
			this.onSelect = action;
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x00011C01 File Offset: 0x0000FE01
		public void SetState(MilestoneItemView.State state)
		{
			this.state = state;
			this.imageIconNoti.gameObject.SafeActive(state == MilestoneItemView.State.Claimable);
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x00011C1E File Offset: 0x0000FE1E
		public void OnClicked()
		{
			Action<MilestoneItemView> action = this.onSelect;
			if (action == null)
			{
				return;
			}
			action(this);
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00011C34 File Offset: 0x0000FE34
		public void SetChest(string chestAddress, ItemView_Mission.IconType iconType)
		{
			List<RewardItem> datas = new List<RewardItem>
			{
				new ChestRewardItem
				{
					quantity = 1,
					chestImage = chestAddress
				}
			};
			Utils.ShowCachedViews<RewardItem, ItemView_Mission>(this.prefabItemView, datas, this.cachedItemViews, delegate(ItemView_Mission cell, RewardItem data)
			{
				cell.SetItem((ChestRewardItem)data);
				cell.ShowIconInfo(iconType);
				cell.SetItemBG((this.state == MilestoneItemView.State.Claimable) ? "item_bg_completed" : "item_bg_normal");
				cell.SetOverlay(this.state == MilestoneItemView.State.Claimed);
			});
		}

		// Token: 0x04000398 RID: 920
		[SerializeField]
		private Button button;

		// Token: 0x04000399 RID: 921
		[SerializeField]
		private ItemView_Mission prefabItemView;

		// Token: 0x0400039A RID: 922
		[SerializeField]
		private Image imageStar;

		// Token: 0x0400039B RID: 923
		[SerializeField]
		private Image imageIconNoti;

		// Token: 0x0400039C RID: 924
		[SerializeField]
		private TMP_Text textStar;

		// Token: 0x0400039D RID: 925
		private List<ItemView_Mission> cachedItemViews = new List<ItemView_Mission>();

		// Token: 0x0400039E RID: 926
		private Action<MilestoneItemView> onSelect;

		// Token: 0x0400039F RID: 927
		private MilestoneItemView.State state;

		// Token: 0x040003A0 RID: 928
		private bool claimable;

		// Token: 0x040003A1 RID: 929
		private string id;

		// Token: 0x020000D2 RID: 210
		public enum State
		{
			// Token: 0x040003A3 RID: 931
			Normal,
			// Token: 0x040003A4 RID: 932
			Claimable,
			// Token: 0x040003A5 RID: 933
			Claimed
		}
	}
}
