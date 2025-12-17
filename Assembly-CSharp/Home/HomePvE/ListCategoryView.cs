using System;
using System.Collections.Generic;
using System.Linq;
using Axie;
using AxieCore.Singleton;
using Core;
using UnityEngine;

namespace Home.HomePvE
{
	// Token: 0x02000187 RID: 391
	public class ListCategoryView : MonoBehaviour
	{
		// Token: 0x06000A2F RID: 2607 RVA: 0x0001D080 File Offset: 0x0001B280
		public void Init()
		{
			if (this.inited)
			{
				this.showingCategories = (from sprite in this.listCategorySprites
				select sprite.category).ToList<string>();
				foreach (CategoryToggle categoryToggle in this.listToggles)
				{
					bool active = this.showingCategories.IndexOf(categoryToggle.name) >= 0;
					categoryToggle.SafeActive(active);
				}
				return;
			}
			this.flagAnalytic = false;
			Utils.ShowCachedViews<ListCategoryView.CategorySprite, CategoryToggle>(this.templateTab, this.listCategorySprites, this.listToggles, delegate(CategoryToggle view, ListCategoryView.CategorySprite data)
			{
				view.image.sprite = data.iconSprite;
				view.image.SafeAlpha(this.defaultAlpha);
				view.name = data.category;
				view.toggle.onValueChanged.RemoveAllListeners();
				view.toggle.onValueChanged.AddListener(delegate(bool isOn)
				{
					this.OnToggleChanged(view, isOn);
				});
				CategoryNewItemBadge component = view.GetComponent<CategoryNewItemBadge>();
				if (component != null)
				{
					component.SetCategory(data.category);
					component.CheckNotify();
				}
				ExpireItemBadge component2 = view.GetComponent<ExpireItemBadge>();
				if (component2 != null)
				{
					component2.SetCategory(data.category);
					component2.CheckNotify();
				}
			});
			this.showingCategories = (from sprite in this.listCategorySprites
			select sprite.category).ToList<string>();
			this.inited = true;
			List<CategoryToggle> list = (from x in this.listToggles
			where x.gameObject.activeSelf
			select x).ToList<CategoryToggle>();
			if (list.Count > 0)
			{
				list.First<CategoryToggle>().toggle.SetIsOnWithoutNotify(true);
				this.OnToggleChanged(list.First<CategoryToggle>(), true);
			}
			this.flagAnalytic = true;
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x0001D1F0 File Offset: 0x0001B3F0
		public void SelectFirstShowingCategory()
		{
			CategoryToggle categoryToggle = this.listToggles.FirstOrDefault((CategoryToggle toggle) => toggle.gameObject.activeSelf);
			if (categoryToggle != null)
			{
				categoryToggle.toggle.SetIsOnWithoutNotify(true);
				this.OnToggleChanged(categoryToggle, true);
			}
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x0001D248 File Offset: 0x0001B448
		public void SelectCurrentCategory()
		{
			CategoryToggle categoryToggle = this.listToggles.FirstOrDefault((CategoryToggle toggle) => toggle.name == this.value.ToString());
			if (categoryToggle != null)
			{
				categoryToggle.toggle.SetIsOnWithoutNotify(true);
				this.OnToggleChanged(categoryToggle, true);
			}
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x0001D28A File Offset: 0x0001B48A
		public bool IsShowingValidCategory()
		{
			return this.showingCategories.IndexOf(this.value.ToString()) >= 0;
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x0001D2B0 File Offset: 0x0001B4B0
		public void HideCategories(List<string> listCategoryToHide)
		{
			foreach (CategoryToggle categoryToggle in this.listToggles)
			{
				if (listCategoryToHide.IndexOf(categoryToggle.name) >= 0)
				{
					categoryToggle.SafeActive(false);
					this.showingCategories.Remove(categoryToggle.name);
				}
			}
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x0001D32C File Offset: 0x0001B52C
		private void OnToggleChanged(CategoryToggle selectedToggle, bool isActive)
		{
			if (!this.inited)
			{
				return;
			}
			if (!isActive)
			{
				return;
			}
			if (this.selectingToggle == selectedToggle)
			{
				return;
			}
			this.selectingToggle = selectedToggle;
			this.UpdateTogglesAlpha();
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x0001D358 File Offset: 0x0001B558
		public void UpdateNotification()
		{
			foreach (CategoryToggle categoryToggle in this.listToggles)
			{
				if (categoryToggle == this.selectingToggle)
				{
					this.value = Enum.Parse<ItemCategory>(categoryToggle.name);
					if (this.value == ItemCategory.Pack)
					{
						UnitySingleton<UserItemService>.instance.RemoveNewItem(ItemType.Pack);
					}
				}
			}
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x0001D3D8 File Offset: 0x0001B5D8
		private void UpdateTogglesAlpha()
		{
			foreach (CategoryToggle categoryToggle in this.listToggles)
			{
				if (categoryToggle == this.selectingToggle)
				{
					categoryToggle.image.SafeAlpha(this.defaultAlpha);
					this.value = Enum.Parse<ItemCategory>(categoryToggle.name);
					StringUnityEvent onValueChanged = this.OnValueChanged;
					if (onValueChanged != null)
					{
						onValueChanged.Invoke(this.value.ToString());
					}
					this.CheckAnalyticOnToggleChange();
					if (this.value == ItemCategory.Pack)
					{
						UnitySingleton<UserItemService>.instance.RemoveNewItem(ItemType.Pack);
					}
				}
				else
				{
					categoryToggle.image.SafeAlpha(this.inactiveAlpha);
				}
			}
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x0001D4AC File Offset: 0x0001B6AC
		private void CheckAnalyticOnToggleChange()
		{
			if (this.flagAnalytic && this.value != this.prevValue)
			{
				this.prevValue = this.value;
				switch (this.value)
				{
				case ItemCategory.Pack:
					SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("inventory_pack", "lobby_inventory"));
					return;
				case ItemCategory.Material:
					SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("inventory_material", "lobby_inventory"));
					return;
				case ItemCategory.Axie:
					break;
				case ItemCategory.Special:
					SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("inventory_special", "lobby_inventory"));
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x04000627 RID: 1575
		public CategoryToggle templateTab;

		// Token: 0x04000628 RID: 1576
		public ItemCategory value = ItemCategory.Resource;

		// Token: 0x04000629 RID: 1577
		public StringUnityEvent OnValueChanged;

		// Token: 0x0400062A RID: 1578
		private List<CategoryToggle> listToggles = new List<CategoryToggle>();

		// Token: 0x0400062B RID: 1579
		private bool inited;

		// Token: 0x0400062C RID: 1580
		private float defaultAlpha = 1f;

		// Token: 0x0400062D RID: 1581
		private float inactiveAlpha = 0.6f;

		// Token: 0x0400062E RID: 1582
		[SerializeField]
		public List<ListCategoryView.CategorySprite> listCategorySprites;

		// Token: 0x0400062F RID: 1583
		[NonSerialized]
		public List<string> showingCategories;

		// Token: 0x04000630 RID: 1584
		private CategoryToggle selectingToggle;

		// Token: 0x04000631 RID: 1585
		private ItemCategory prevValue;

		// Token: 0x04000632 RID: 1586
		private bool flagAnalytic;

		// Token: 0x02000188 RID: 392
		[Serializable]
		public class CategorySprite
		{
			// Token: 0x04000633 RID: 1587
			public string category;

			// Token: 0x04000634 RID: 1588
			public Sprite iconSprite;
		}
	}
}
