using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Core.UIScrollView;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Core
{
	// Token: 0x020013E8 RID: 5096
	[RequireComponent(typeof(ScrollRect))]
	public class ScrollView : UIBehaviour
	{
		// Token: 0x170018CA RID: 6346
		// (get) Token: 0x06009228 RID: 37416 RVA: 0x0015E127 File Offset: 0x0015C327
		public ScrollRect ScrollRect
		{
			get
			{
				return this._scrollRect;
			}
		}

		// Token: 0x170018CB RID: 6347
		// (get) Token: 0x06009229 RID: 37417 RVA: 0x0015E12F File Offset: 0x0015C32F
		public Rect ViewportRect
		{
			get
			{
				return this._viewportRect;
			}
		}

		// Token: 0x170018CC RID: 6348
		// (get) Token: 0x0600922A RID: 37418 RVA: 0x0015E137 File Offset: 0x0015C337
		public List<ScrollViewItem> ActiveItems
		{
			get
			{
				return this._activeItems.Values.ToList<ScrollViewItem>();
			}
		}

		// Token: 0x170018CD RID: 6349
		// (get) Token: 0x0600922B RID: 37419 RVA: 0x0015E149 File Offset: 0x0015C349
		// (set) Token: 0x0600922C RID: 37420 RVA: 0x0015E151 File Offset: 0x0015C351
		public IList DataSource { get; set; }

		// Token: 0x170018CE RID: 6350
		// (get) Token: 0x0600922D RID: 37421 RVA: 0x0015E15A File Offset: 0x0015C35A
		// (set) Token: 0x0600922E RID: 37422 RVA: 0x0015E162 File Offset: 0x0015C362
		public Func<int, string> FuncItemType { get; set; }

		// Token: 0x170018CF RID: 6351
		// (get) Token: 0x0600922F RID: 37423 RVA: 0x0015E16B File Offset: 0x0015C36B
		// (set) Token: 0x06009230 RID: 37424 RVA: 0x0015E173 File Offset: 0x0015C373
		public Action<ScrollViewItem> ActionItemCreate { get; set; }

		// Token: 0x170018D0 RID: 6352
		// (get) Token: 0x06009231 RID: 37425 RVA: 0x0015E17C File Offset: 0x0015C37C
		// (set) Token: 0x06009232 RID: 37426 RVA: 0x0015E184 File Offset: 0x0015C384
		public Action<ScrollViewItem> ActionItemSelection { get; set; }

		// Token: 0x170018D1 RID: 6353
		// (get) Token: 0x06009233 RID: 37427 RVA: 0x0015E18D File Offset: 0x0015C38D
		// (set) Token: 0x06009234 RID: 37428 RVA: 0x0015E195 File Offset: 0x0015C395
		public Action<ScrollViewItem> ActionItemHide { get; set; }

		// Token: 0x170018D2 RID: 6354
		// (get) Token: 0x06009235 RID: 37429 RVA: 0x0015E19E File Offset: 0x0015C39E
		// (set) Token: 0x06009236 RID: 37430 RVA: 0x0015E1A6 File Offset: 0x0015C3A6
		public Action<ScrollViewItem> ActionItemDisplay { get; set; }

		// Token: 0x170018D3 RID: 6355
		// (get) Token: 0x06009237 RID: 37431 RVA: 0x0015E1AF File Offset: 0x0015C3AF
		// (set) Token: 0x06009238 RID: 37432 RVA: 0x0015E1B7 File Offset: 0x0015C3B7
		public Func<int, Vector2> FuncItemSize { get; set; }

		// Token: 0x170018D4 RID: 6356
		// (get) Token: 0x06009239 RID: 37433 RVA: 0x0015E1C0 File Offset: 0x0015C3C0
		// (set) Token: 0x0600923A RID: 37434 RVA: 0x0015E1C8 File Offset: 0x0015C3C8
		public Action<RebuildType> OnRebuilt { get; set; }

		// Token: 0x0600923B RID: 37435 RVA: 0x0015E1D4 File Offset: 0x0015C3D4
		protected override void Awake()
		{
			base.Awake();
			this._scrollRect = base.GetComponent<ScrollRect>();
			this._scrollRect.onValueChanged.AddListener(new UnityAction<Vector2>(this.OnScrollRectChanged));
			this._templates.ForEach(delegate(ItemTemplate template)
			{
				template.prefab.gameObject.SetActive(false);
				this._templateDict[template.id] = template.prefab;
				this._itemPools[template.id] = new Pool<ScrollViewItem>(delegate()
				{
					ScrollViewItem scrollViewItem = UnityEngine.Object.Instantiate<ScrollViewItem>(template.prefab, this._scrollRect.content);
					scrollViewItem.gameObject.SetActive(true);
					scrollViewItem.TypeId = template.id;
					scrollViewItem.OnClick = new Action<ScrollViewItem>(this.OnItemSelected);
					Action<ScrollViewItem> actionItemCreate = this.ActionItemCreate;
					if (actionItemCreate != null)
					{
						actionItemCreate(scrollViewItem);
					}
					return scrollViewItem;
				});
			});
			this._contentLayout.Init(this);
		}

		// Token: 0x0600923C RID: 37436 RVA: 0x0015E232 File Offset: 0x0015C432
		private void OnScrollRectChanged(Vector2 vector2)
		{
			this._rebuildType |= RebuildType.ItemVisibility;
		}

		// Token: 0x0600923D RID: 37437 RVA: 0x0015E242 File Offset: 0x0015C442
		protected override void OnRectTransformDimensionsChange()
		{
			if (this._scrollRect == null)
			{
				return;
			}
			this._viewportRect = this._scrollRect.viewport.rect;
			this._rebuildType |= RebuildType.All;
		}

		// Token: 0x0600923E RID: 37438 RVA: 0x0015E277 File Offset: 0x0015C477
		public void Rebuild(RebuildType rebuildType = RebuildType.All)
		{
			this._rebuildType = rebuildType;
			this.Update();
		}

		// Token: 0x0600923F RID: 37439 RVA: 0x0015E288 File Offset: 0x0015C488
		private void Update()
		{
			if (this.DataSource == null || this._scrollRect == null)
			{
				return;
			}
			if (!this.EnsureViewportRect())
			{
				return;
			}
			if (this._rebuildType.HasFlag(RebuildType.DataSource))
			{
				this.RebuildDataSource();
			}
			if (this._rebuildType.HasFlag(RebuildType.ItemVisibility))
			{
				this.UpdateItemVisiblitity();
			}
			if (this._rebuildType != RebuildType.None)
			{
				Action<RebuildType> onRebuilt = this.OnRebuilt;
				if (onRebuilt != null)
				{
					onRebuilt(this._rebuildType);
				}
			}
			this._rebuildType = RebuildType.None;
		}

		// Token: 0x06009240 RID: 37440 RVA: 0x0015E317 File Offset: 0x0015C517
		private bool EnsureViewportRect()
		{
			if (this._viewportRect != Rect.zero)
			{
				return true;
			}
			this._viewportRect = this._scrollRect.viewport.rect;
			return this._viewportRect != Rect.zero;
		}

		// Token: 0x06009241 RID: 37441 RVA: 0x0015E353 File Offset: 0x0015C553
		private void RebuildDataSource()
		{
			this.ClearActiveItems();
			this._activeRange = Range.kInvalid;
			this._contentLayout.RebuildLayout();
		}

		// Token: 0x06009242 RID: 37442 RVA: 0x0015E374 File Offset: 0x0015C574
		private void ClearActiveItems()
		{
			for (int i = 0; i < this._activeRange.count; i++)
			{
				this.RemoveActiveItem(this._activeRange.from + i);
			}
		}

		// Token: 0x06009243 RID: 37443 RVA: 0x0015E3AA File Offset: 0x0015C5AA
		public void Clear()
		{
			this.DataSource = null;
			this.ClearActiveItems();
		}

		// Token: 0x06009244 RID: 37444 RVA: 0x0015E3BC File Offset: 0x0015C5BC
		private void UpdateItemVisiblitity()
		{
			this._viewportRect.position = -this._viewportRect.size - this._scrollRect.content.offsetMax;
			Range activeRange = this._activeRange;
			Range visibleItems = this._contentLayout.GetVisibleItems(this._viewportRect);
			if (activeRange == visibleItems)
			{
				return;
			}
			this._activeRange = visibleItems;
			List<int> exclusive = activeRange.GetExclusive(visibleItems);
			List<int> exclusive2 = visibleItems.GetExclusive(activeRange);
			exclusive.ForEach(delegate(int index)
			{
				this.RemoveActiveItem(index);
			});
			exclusive2.ForEach(delegate(int index)
			{
				this.AddActiveItem(index);
			});
			ListPool<int>.Release(exclusive);
			ListPool<int>.Release(exclusive2);
		}

		// Token: 0x06009245 RID: 37445 RVA: 0x0015E464 File Offset: 0x0015C664
		public void ReloadActiveItems()
		{
			foreach (ScrollViewItem obj in this._activeItems.Values)
			{
				Action<ScrollViewItem> actionItemDisplay = this.ActionItemDisplay;
				if (actionItemDisplay != null)
				{
					actionItemDisplay(obj);
				}
			}
		}

		// Token: 0x06009246 RID: 37446 RVA: 0x0015E4C8 File Offset: 0x0015C6C8
		public void FocusOnItem(int index, bool animation = false)
		{
			if (index >= 0 && index < this.DataSource.Count)
			{
				this._contentLayout.FocusOnItem(index, animation);
			}
		}

		// Token: 0x06009247 RID: 37447 RVA: 0x0015E4EC File Offset: 0x0015C6EC
		private void AddActiveItem(int index)
		{
			if (this._activeItems.ContainsKey(index))
			{
				return;
			}
			string typeIdAndCheck = this.GetTypeIdAndCheck(index);
			ScrollViewItem scrollViewItem = this._itemPools[typeIdAndCheck].Get();
			scrollViewItem.Index = index;
			scrollViewItem.name = string.Format("item_{0}_{1}", typeIdAndCheck, index);
			this._activeItems[index] = scrollViewItem;
			this._contentLayout.SetItemLayout(scrollViewItem);
			Action<ScrollViewItem> actionItemDisplay = this.ActionItemDisplay;
			if (actionItemDisplay == null)
			{
				return;
			}
			actionItemDisplay(scrollViewItem);
		}

		// Token: 0x06009248 RID: 37448 RVA: 0x0015E56C File Offset: 0x0015C76C
		private void RemoveActiveItem(int index)
		{
			ScrollViewItem scrollViewItem;
			if (!this._activeItems.TryGetValue(index, out scrollViewItem))
			{
				return;
			}
			Action<ScrollViewItem> actionItemHide = this.ActionItemHide;
			if (actionItemHide != null)
			{
				actionItemHide(scrollViewItem);
			}
			scrollViewItem.Index = -1;
			scrollViewItem.name = "item_" + scrollViewItem.TypeId + "_deactivated";
			this._activeItems.Remove(index);
			this._itemPools[scrollViewItem.TypeId].Release(scrollViewItem);
			this._contentLayout.SetItemLayout(scrollViewItem);
		}

		// Token: 0x06009249 RID: 37449 RVA: 0x0015E5F0 File Offset: 0x0015C7F0
		private string GetTypeIdAndCheck(int index)
		{
			string text = this.FuncItemType(index);
			if (!this._templateDict.ContainsKey(text))
			{
				throw new Exception("[ScrollView] No prefab template with TypeId [" + text + "] found!");
			}
			return text;
		}

		// Token: 0x0600924A RID: 37450 RVA: 0x0015E62F File Offset: 0x0015C82F
		private void OnItemSelected(ScrollViewItem viewItem)
		{
			Action<ScrollViewItem> actionItemSelection = this.ActionItemSelection;
			if (actionItemSelection == null)
			{
				return;
			}
			actionItemSelection(viewItem);
		}

		// Token: 0x0600924B RID: 37451 RVA: 0x0015E644 File Offset: 0x0015C844
		internal Vector2 GetItemSize(int index)
		{
			if (this.FuncItemSize != null)
			{
				return this.FuncItemSize(index);
			}
			string typeIdAndCheck = this.GetTypeIdAndCheck(index);
			return this._templateDict[typeIdAndCheck].RT.sizeDelta;
		}

		// Token: 0x04004721 RID: 18209
		[SerializeReference]
		[SubclassSelector]
		private IContentLayout _contentLayout;

		// Token: 0x04004722 RID: 18210
		[SerializeField]
		private List<ItemTemplate> _templates;

		// Token: 0x04004723 RID: 18211
		private Dictionary<string, ScrollViewItem> _templateDict = new Dictionary<string, ScrollViewItem>();

		// Token: 0x04004724 RID: 18212
		private ScrollRect _scrollRect;

		// Token: 0x04004725 RID: 18213
		private Dictionary<string, Pool<ScrollViewItem>> _itemPools = new Dictionary<string, Pool<ScrollViewItem>>();

		// Token: 0x04004726 RID: 18214
		private Dictionary<int, ScrollViewItem> _activeItems = new Dictionary<int, ScrollViewItem>();

		// Token: 0x04004727 RID: 18215
		private Range _activeRange = Range.kInvalid;

		// Token: 0x04004728 RID: 18216
		private Rect _viewportRect;

		// Token: 0x04004729 RID: 18217
		private RebuildType _rebuildType;
	}
}
