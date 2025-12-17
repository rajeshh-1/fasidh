using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000CB3 RID: 3251
	public class ListUserItemView : MonoBehaviour
	{
		// Token: 0x0600721D RID: 29213 RVA: 0x000FA470 File Offset: 0x000F8670
		public void Setup(IList<UserItem> theUserItems, bool selectable)
		{
			this.ClearFilter();
			this.isChanged = false;
			this.userItems = theUserItems;
			Utils.ShowCachedViews<UserItem, ItemView>(this.template, this.userItems, this.itemViews, delegate(ItemView view, UserItem item)
			{
				view.Setup(item);
				view.OnClicked.RemoveAllListeners();
				if (selectable)
				{
					view.OnClicked.AddListener(new UnityAction<ItemView>(this.OnItemChange));
				}
			});
			this.SetTooltip(false);
		}

		// Token: 0x0600721E RID: 29214 RVA: 0x000FA4CF File Offset: 0x000F86CF
		public void ClearFilter()
		{
			this.SetCategory(ItemCategory.None);
			this.SetIds(null);
			this.SetSearchText(string.Empty);
		}

		// Token: 0x0600721F RID: 29215 RVA: 0x000FA4EA File Offset: 0x000F86EA
		public void SetCategory(ItemCategory theCategory)
		{
			if (this.category == theCategory)
			{
				return;
			}
			this.isChanged = true;
			this.category = theCategory;
		}

		// Token: 0x06007220 RID: 29216 RVA: 0x000FA504 File Offset: 0x000F8704
		public void SetIds(List<string> theItemIDs)
		{
			if (theItemIDs == null || this.itemIds == null)
			{
				if (theItemIDs == this.itemIds)
				{
					return;
				}
			}
			else if (theItemIDs.SequenceEqual(this.itemIds))
			{
				return;
			}
			this.isChanged = true;
			this.itemIds = theItemIDs;
		}

		// Token: 0x06007221 RID: 29217 RVA: 0x000FA538 File Offset: 0x000F8738
		public void SetSearchText(string theSearchTxt)
		{
			if (this.searchTxt == theSearchTxt)
			{
				return;
			}
			this.isChanged = true;
			this.searchTxt = theSearchTxt.ToLower();
		}

		// Token: 0x06007222 RID: 29218 RVA: 0x000FA55C File Offset: 0x000F875C
		public void RefreshIfChanged()
		{
			if (!this.isChanged)
			{
				return;
			}
			this.isChanged = false;
			this.itemViews.ForEach(delegate(ItemView view)
			{
				view.SafeActive(false);
			});
			int num = 0;
			while (num < this.userItems.Count && num < this.itemViews.Count)
			{
				ItemView view = this.itemViews[num];
				if (view.item != null && (this.category == ItemCategory.None || view.item.category == this.category) && (this.itemIds == null || this.itemIds.Contains(view.item.id)))
				{
					if (!this.searchTxt.IsNullOrEmpty())
					{
						ListUserItemView.ItemRawText itemRawText = ListUserItemView.itemTexts.FirstOrDefault((ListUserItemView.ItemRawText itemText) => itemText.item == view.item);
						if (itemRawText == null)
						{
							itemRawText = new ListUserItemView.ItemRawText
							{
								item = view.item,
								name = view.item.LName().WithoutRichText(),
								description = view.item.LDesc().WithoutRichText()
							};
							ListUserItemView.itemTexts.Add(itemRawText);
						}
						bool flag = itemRawText.item.id.ToLower().Contains(this.searchTxt);
						bool flag2 = itemRawText.name.ToLower().Contains(this.searchTxt);
						bool flag3 = itemRawText.description.ToLower().Contains(this.searchTxt);
						if (!flag && !flag2 && !flag3)
						{
							goto IL_195;
						}
					}
					view.SafeActive(true);
				}
				IL_195:
				num++;
			}
		}

		// Token: 0x06007223 RID: 29219 RVA: 0x000FA724 File Offset: 0x000F8924
		public ItemView SelectFirstItem()
		{
			ItemView itemView = this.itemViews.FirstOrDefault((ItemView x) => x.gameObject.activeSelf);
			if (itemView != null)
			{
				itemView.OnPointerClick(null);
			}
			else
			{
				this.OnItemChange(null);
			}
			return itemView;
		}

		// Token: 0x06007224 RID: 29220 RVA: 0x000FA778 File Offset: 0x000F8978
		public void OnItemChange(ItemView view)
		{
			bool flag = this.currentView != view;
			this.currentView = view;
			this.itemViews.ForEach(delegate(ItemView x)
			{
				x.SetActive(x == view);
			});
			if (this.isIgnoreSelectSameItem && !flag)
			{
				return;
			}
			ItemViewEvent onItemChanged = this.OnItemChanged;
			if (onItemChanged == null)
			{
				return;
			}
			onItemChanged.Invoke(view);
		}

		// Token: 0x06007225 RID: 29221 RVA: 0x000FA7EC File Offset: 0x000F89EC
		public void OnItemChangeWithoutNoti(ItemView view)
		{
			this.currentView = view;
			this.itemViews.ForEach(delegate(ItemView x)
			{
				x.SetActive(x == view);
			});
		}

		// Token: 0x06007226 RID: 29222 RVA: 0x000FA82C File Offset: 0x000F8A2C
		public void SetTooltip(bool isDynamic)
		{
			foreach (ItemView itemView in this.itemViews)
			{
				if (itemView != null && itemView.tooltipSource != null && isDynamic)
				{
					itemView.tooltipSource.side = TooltipSide.Auto;
				}
			}
		}

		// Token: 0x06007227 RID: 29223 RVA: 0x000FA8A0 File Offset: 0x000F8AA0
		public bool IsShowing(UserItem item)
		{
			if (this.userItems.IndexOf(item) < 0)
			{
				return false;
			}
			foreach (ItemView itemView in this.itemViews)
			{
				UserItem userItem = itemView.userItem;
				if (((userItem != null) ? userItem.itemID : null) == item.itemID)
				{
					return itemView.gameObject.activeSelf;
				}
			}
			return false;
		}

		// Token: 0x04002FB3 RID: 12211
		public ItemView template;

		// Token: 0x04002FB4 RID: 12212
		[HideInInspector]
		public List<ItemView> itemViews = new List<ItemView>();

		// Token: 0x04002FB5 RID: 12213
		public bool isIgnoreSelectSameItem;

		// Token: 0x04002FB6 RID: 12214
		public ItemViewEvent OnItemChanged;

		// Token: 0x04002FB7 RID: 12215
		private ItemCategory category;

		// Token: 0x04002FB8 RID: 12216
		private List<string> itemIds;

		// Token: 0x04002FB9 RID: 12217
		private string searchTxt;

		// Token: 0x04002FBA RID: 12218
		private static readonly List<ListUserItemView.ItemRawText> itemTexts = new List<ListUserItemView.ItemRawText>();

		// Token: 0x04002FBB RID: 12219
		private bool isChanged;

		// Token: 0x04002FBC RID: 12220
		private IList<UserItem> userItems = new List<UserItem>();

		// Token: 0x04002FBD RID: 12221
		private ItemView currentView;

		// Token: 0x02000CB4 RID: 3252
		private class ItemRawText
		{
			// Token: 0x04002FBE RID: 12222
			public ItemInfo item;

			// Token: 0x04002FBF RID: 12223
			public string name;

			// Token: 0x04002FC0 RID: 12224
			public string description;
		}
	}
}
