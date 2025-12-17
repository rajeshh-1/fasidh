using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Core;
using EasyButtons;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000B39 RID: 2873
	public class UseXpPotionPopup : MonoBehaviour
	{
		// Token: 0x06006A6B RID: 27243 RVA: 0x000DED5E File Offset: 0x000DCF5E
		private void Start()
		{
			this.RefreshPotion();
		}

		// Token: 0x06006A6C RID: 27244 RVA: 0x000DED66 File Offset: 0x000DCF66
		private void OnAxieDataChanged(AxiesData arg1, AxiesData arg2)
		{
			if (this.axieData == null)
			{
				return;
			}
			this.Setup(arg2.Find(this.axieData.PackedId));
		}

		// Token: 0x06006A6D RID: 27245 RVA: 0x000DED88 File Offset: 0x000DCF88
		private void OnUserItemsChanged(UserItemsData arg1, UserItemsData arg2)
		{
			if (this.axieData == null)
			{
				return;
			}
			this.Setup(this.axieData);
		}

		// Token: 0x06006A6E RID: 27246 RVA: 0x000DED9F File Offset: 0x000DCF9F
		public void Setup(AxieData data)
		{
			this.axieData = data;
			this.currentItem = null;
		}

		// Token: 0x06006A6F RID: 27247 RVA: 0x000DEDB0 File Offset: 0x000DCFB0
		private void OnEnable()
		{
			this.OnBeforeShow.Invoke();
			this.RefreshPotion();
			this.Refresh();
			if (this.currentItem == null && this._itemViews.Count > 0)
			{
				this.OnItemClicked(this._itemViews[0]);
			}
			GameServerAPI.RegisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemsChanged));
			GameServerAPI.RegisterStateChangeEvent<AxiesData>(new Action<AxiesData, AxiesData>(this.OnAxieDataChanged));
			this.OnShowed.Invoke();
		}

		// Token: 0x06006A70 RID: 27248 RVA: 0x000DEE2F File Offset: 0x000DD02F
		private void OnDisable()
		{
			GameServerAPI.UnregisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemsChanged));
			GameServerAPI.UnregisterStateChangeEvent<AxiesData>(new Action<AxiesData, AxiesData>(this.OnAxieDataChanged));
			this.OnHided.Invoke();
		}

		// Token: 0x06006A71 RID: 27249 RVA: 0x000DEE60 File Offset: 0x000DD060
		private void RefreshPotion()
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			ItemInfos items = instance.Get<ItemInfos>(null);
			UserItemsData userItems = GameServerAPI.UserItems;
			List<ValueTuple<ItemInfo, UserItem, PotionInfo>> collection = (from potion in instance.Get<PotionInfos>(null)
			select new ValueTuple<ItemInfo, PotionInfo>(items.Get(potion.id), potion) into x
			where x.Item1.itemType == ItemType.AxpPotion
			select x).Select(delegate([TupleElementNames(new string[]
			{
				"item",
				"potion"
			})] ValueTuple<ItemInfo, PotionInfo> x)
			{
				UserItem userItem;
				if ((userItem = userItems.Find(x.Item1.id)) == null)
				{
					UserItem userItem2 = new UserItem();
					userItem2.itemID = x.Item1.id;
					userItem = userItem2;
					userItem2.quantity = 0;
				}
				UserItem item = userItem;
				return new ValueTuple<ItemInfo, UserItem, PotionInfo>(x.Item1, item, x.Item2);
			}).ToList<ValueTuple<ItemInfo, UserItem, PotionInfo>>();
			this._items.Set(collection);
			Utils.ShowCachedViews<ValueTuple<ItemInfo, UserItem, PotionInfo>, ItemView_Potion>(this._refItemView, this._items, this._itemViews, delegate(ItemView_Potion view, ValueTuple<ItemInfo, UserItem, PotionInfo> data)
			{
				view.Setup(data.Item1, data.Item2, data.Item3);
				view.ClickedEvent.AddListener(new UnityAction<ItemView_Potion>(this.OnItemClicked));
			});
		}

		// Token: 0x06006A72 RID: 27250 RVA: 0x000DEF1A File Offset: 0x000DD11A
		private void OnItemClicked(ItemView_Potion itemView)
		{
			this._itemViews.ForEach(delegate(ItemView_Potion e)
			{
				e.SetSelected(false);
			});
			itemView.SetSelected(true);
			this.currentItem = itemView;
			this.Refresh();
		}

		// Token: 0x06006A73 RID: 27251 RVA: 0x000DEF5A File Offset: 0x000DD15A
		public void OnChangeQuantity(int val)
		{
			this.Refresh();
		}

		// Token: 0x1700123C RID: 4668
		// (get) Token: 0x06006A74 RID: 27252 RVA: 0x000DEF62 File Offset: 0x000DD162
		public UnityEvent OnBeforeShow { get; } = new UnityEvent();

		// Token: 0x1700123D RID: 4669
		// (get) Token: 0x06006A75 RID: 27253 RVA: 0x000DEF6A File Offset: 0x000DD16A
		public UnityEvent OnShowed { get; } = new UnityEvent();

		// Token: 0x1700123E RID: 4670
		// (get) Token: 0x06006A76 RID: 27254 RVA: 0x000DEF72 File Offset: 0x000DD172
		public UnityEvent OnHided { get; } = new UnityEvent();

		// Token: 0x1700123F RID: 4671
		// (get) Token: 0x06006A77 RID: 27255 RVA: 0x000DEF7A File Offset: 0x000DD17A
		public UnityEvent<int> OnUsePotionChanged { get; } = new UnityEvent<int>();

		// Token: 0x06006A78 RID: 27256 RVA: 0x000DEF84 File Offset: 0x000DD184
		private void Refresh()
		{
			if (this.currentItem == null)
			{
				return;
			}
			int usableQuantity = this.currentItem.UsableQuantity;
			int minQuantity = (usableQuantity > 0) ? 1 : 0;
			int num = Mathf.Min(usableQuantity, HttpConstants.Current.axp.maxUsingPotionPerTime);
			int quantity = this.quantitySelector.quantity;
			PotionInfo potionInfo = Locator<DataSystem>.Instance.Get<PotionInfos>(null).First((PotionInfo x) => x.id == this.currentItem.Item.id);
			int arg = potionInfo.minValue * quantity;
			string text = string.Format("+{0} - {1}", potionInfo.minValue * quantity, potionInfo.maxValue * quantity);
			if (potionInfo.minValue == potionInfo.maxValue)
			{
				text = string.Format("+{0}", potionInfo.minValue * quantity);
			}
			this.lableValues.SafeText(text);
			this.quantitySelector.Setup(this.quantitySelector.quantity, minQuantity, num, num, false);
			UserItem userItem;
			if ((userItem = GameServerAPI.UserItems.Find(this.currentItem.Item.id)) == null)
			{
				(userItem = new UserItem()).quantity = 0;
			}
			UserItem userItem2 = userItem;
			this.buttonUse.SafeInteractable(userItem2.quantity >= this.quantitySelector.quantity);
			this.RebuildLayout_ForChildren((RectTransform)this.lableValues.transform.parent, null);
			this.OnUsePotionChanged.Invoke(arg);
		}

		// Token: 0x06006A79 RID: 27257 RVA: 0x000DF0E8 File Offset: 0x000DD2E8
		[Button]
		public void OnClickUse()
		{
			if (this.currentItem == null || this.currentItem.Item == null)
			{
				return;
			}
			if (GameServerAPI.UserItems.Find(this.currentItem.Item.id).quantity <= 0)
			{
				return;
			}
			PotionInfo potionInfo = Locator<DataSystem>.Instance.Get<PotionInfos>(null).First((PotionInfo x) => x.id == this.currentItem.Item.id);
			int quantity = this.quantitySelector.quantity;
			int num = potionInfo.minValue * quantity;
			AxieLevelInfo byLevel = XPService.GetByLevel((long)this.axieData.xp.currentLevel);
			int num2 = 0;
			if (byLevel.nextLevelAscension)
			{
				int num3 = byLevel.totalAxp + this.axieData.xp.currentXP + num;
				AxieLevelInfo byTotalXP = XPService.GetByTotalXP((long)num3);
				if (byLevel.axieLevel != byTotalXP.axieLevel)
				{
					num2 = num3 - byTotalXP.totalAxp;
				}
			}
			if (num2 > 0)
			{
				string title = I2L.SafeGet("reaching_max_capacity_title", "Reaching max capacity", null);
				string text = I2L.SafeGet("excess_axp_comsumed_text", "Excess AXP(<color=#FFAA2B>{number}</color>) from Potions will be lost.\n Do you want to process?", null);
				text = text.Replace("{number}", num2.ToString() ?? "");
				UnitySingleton<UIManager>.instance.ShowConfirmPopup(title, text, true, delegate(bool isOk)
				{
					if (isOk)
					{
						this.<OnClickUse>g__Consume|31_1();
					}
				}, true);
				return;
			}
			this.<OnClickUse>g__Consume|31_1();
		}

		// Token: 0x06006A7E RID: 27262 RVA: 0x000DF2B0 File Offset: 0x000DD4B0
		[CompilerGenerated]
		private void <OnClickUse>g__Consume|31_1()
		{
			GameServerAPI.Dispatch(FluxActions.ConsumePotion(this.currentItem.Item.id, this.quantitySelector.quantity, new long?(this.axieData.id), AxieTypeUtils.GetString(this.axieData.axieType)), delegate(FluxAction action)
			{
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					return;
				}
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.success, I2L.success, true, null, true);
			});
		}

		// Token: 0x04002AAD RID: 10925
		public QuantitySelector quantitySelector;

		// Token: 0x04002AAE RID: 10926
		public ListUserItemView listUserItemView;

		// Token: 0x04002AAF RID: 10927
		public Button buttonUse;

		// Token: 0x04002AB0 RID: 10928
		public TextMeshProUGUI lableValues;

		// Token: 0x04002AB1 RID: 10929
		[SerializeField]
		private ItemView_Potion _refItemView;

		// Token: 0x04002AB2 RID: 10930
		private AxieData axieData;

		// Token: 0x04002AB3 RID: 10931
		private ItemView_Potion currentItem;

		// Token: 0x04002AB4 RID: 10932
		private List<ItemView_Potion> _itemViews = new List<ItemView_Potion>();

		// Token: 0x04002AB5 RID: 10933
		private List<ValueTuple<ItemInfo, UserItem, PotionInfo>> _items = new List<ValueTuple<ItemInfo, UserItem, PotionInfo>>();
	}
}
