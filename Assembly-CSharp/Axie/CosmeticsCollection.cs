using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Axie.UITransition;
using AxieCore.Singleton;
using Core;
using Core.UIScrollView;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000BA6 RID: 2982
	public class CosmeticsCollection : BaseUIView
	{
		// Token: 0x06006C8C RID: 27788 RVA: 0x000E4E3C File Offset: 0x000E303C
		private void Awake()
		{
			SignalHub.Bind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(this.OnLocalizationChanged));
			this.cosmeticToggleTemplate.SafeActive(false);
			this.currentCosmeticsType = 0;
			this.scrollView.FuncItemType = ((int _) => "cell");
			this.scrollView.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplay);
			this.scrollView.ActionItemHide = new Action<ScrollViewItem>(this.OnItemHide);
		}

		// Token: 0x06006C8D RID: 27789 RVA: 0x000E4EC5 File Offset: 0x000E30C5
		private void OnEnable()
		{
			UserItemService instance = UnitySingleton<UserItemService>.instance;
			instance.OnItemChange = (Action)Delegate.Combine(instance.OnItemChange, new Action(this.OnFilterInputChange));
		}

		// Token: 0x06006C8E RID: 27790 RVA: 0x000E4EED File Offset: 0x000E30ED
		private void OnDisable()
		{
			UserItemService instance = UnitySingleton<UserItemService>.instance;
			instance.OnItemChange = (Action)Delegate.Remove(instance.OnItemChange, new Action(this.OnFilterInputChange));
		}

		// Token: 0x06006C8F RID: 27791 RVA: 0x000E4F18 File Offset: 0x000E3118
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (((CosmeticsCollection.ViewData)initData) ?? new CosmeticsCollection.ViewData());
			HomeCentreView.collectionView = "NewUI/CosmeticCollection";
			if (this.listCosmeticToggle.Count == 0)
			{
				this.ShowCosmeticToggle();
			}
			this.selectedAvatar = GameServerAPI.ProfileState.avatarInfo;
			this.selectedBorder = GameServerAPI.ProfileState.borderInfo;
			this.OnInputSearchChange();
			this.inputSearch.SetTextWithoutNotify("");
			UITransitionController component = base.GetComponent<UITransitionController>();
			if (component != null)
			{
				component.TriggerTransition(this.viewData.transitionInName);
			}
			this.listCosmeticToggle[this.currentCosmeticsType].toggle.isOn = true;
			foreach (CosmeticToggle cosmeticToggle in this.listCosmeticToggle)
			{
				cosmeticToggle.SetNoticeNew();
			}
		}

		// Token: 0x06006C90 RID: 27792 RVA: 0x000E5008 File Offset: 0x000E3208
		protected override void OnHided()
		{
			ClientData.CheckSave();
			if (this.selectedAvatar == null || this.selectedBorder == null)
			{
				return;
			}
			UnitySingleton<UserItemService>.instance.RemoveNewItem(ItemType.Avatar);
			UnitySingleton<UserItemService>.instance.RemoveNewItem(ItemType.Border);
			UnitySingleton<UserItemService>.instance.RemoveNewItem(ItemType.Sticker);
			string text = this.selectedAvatar.GetIndex() + ";" + this.selectedBorder.GetIndex();
			if (GameServerAPI.ProfileState.avatar == text)
			{
				return;
			}
			GameServerAPI.Dispatch(FluxActions.UpdateAvatar(text), delegate(FluxAction action)
			{
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
				}
			});
		}

		// Token: 0x06006C91 RID: 27793 RVA: 0x000E50AB File Offset: 0x000E32AB
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			SignalHub.UnBind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(this.OnLocalizationChanged));
		}

		// Token: 0x06006C92 RID: 27794 RVA: 0x000E50C8 File Offset: 0x000E32C8
		private void ShowCosmeticToggle()
		{
			CosmeticsCollection.CosmeticType[] array = (CosmeticsCollection.CosmeticType[])Enum.GetValues(typeof(CosmeticsCollection.CosmeticType));
			for (int i = 0; i < array.Length; i++)
			{
				CosmeticsCollection.CosmeticType cosmeticType = array[i];
				CosmeticToggle cosmeticToggle = this.InitCosmeticToggle();
				cosmeticToggle.Setup(this.listKeyToggle[(int)cosmeticType], cosmeticType);
				int toggleType = (int)cosmeticType;
				cosmeticToggle.toggle.onValueChanged.AddListener(delegate(bool isOn)
				{
					this.OnValueChangeCosmeticType(toggleType, isOn);
				});
			}
		}

		// Token: 0x06006C93 RID: 27795 RVA: 0x000E5144 File Offset: 0x000E3344
		private CosmeticToggle InitCosmeticToggle()
		{
			CosmeticToggle cosmeticToggle = this.listCosmeticToggle.Find((CosmeticToggle r) => !r.gameObject.activeSelf);
			if (cosmeticToggle == null)
			{
				cosmeticToggle = UnityEngine.Object.Instantiate<CosmeticToggle>(this.cosmeticToggleTemplate, this.cosmeticToggleTemplate.transform.parent);
				cosmeticToggle.toggle.onValueChanged.RemoveAllListeners();
				this.listCosmeticToggle.Add(cosmeticToggle);
			}
			cosmeticToggle.SafeActive(true);
			return cosmeticToggle;
		}

		// Token: 0x06006C94 RID: 27796 RVA: 0x000E51BF File Offset: 0x000E33BF
		private void OnValueChangeCosmeticType(int toggleType, bool isOn)
		{
			if (!isOn)
			{
				return;
			}
			if (toggleType == this.currentCosmeticsType)
			{
				return;
			}
			this.currentCosmeticsType = toggleType;
			UITransitionController component = base.GetComponent<UITransitionController>();
			if (component != null)
			{
				component.TriggerTransition("transition_content_only");
			}
			this.OnFilterInputChange();
		}

		// Token: 0x06006C95 RID: 27797 RVA: 0x000E51F4 File Offset: 0x000E33F4
		private void OnLocalizationChanged(LocalizationUpdateSignal _ = null)
		{
			for (int i = 0; i < this.listKeyToggle.Count; i++)
			{
				this.listCosmeticToggle[i].RefreshLocalize();
			}
		}

		// Token: 0x06006C96 RID: 27798 RVA: 0x000E5228 File Offset: 0x000E3428
		public void OnFilterInputChange()
		{
			this.OnInputSearchChange();
		}

		// Token: 0x06006C97 RID: 27799 RVA: 0x000E5230 File Offset: 0x000E3430
		public void OnItemDisplay(ScrollViewItem viewItem)
		{
			int index = viewItem.Index;
			CosmeticView component = viewItem.GetComponent<CosmeticView>();
			UserItemsData userItems = GameServerAPI.UserItems;
			component.onSelect.RemoveAllListeners();
			switch (this.currentCosmeticsType)
			{
			case 0:
			{
				AvatarInfo avatarInfo = this.avatarList[index];
				component.data = avatarInfo;
				component.Setup(avatarInfo.image, "", avatarInfo.Item().LName(), avatarInfo.Item().rarity);
				component.SetSelected(avatarInfo.itemId == this.selectedAvatar.itemId);
				component.ShowFavorite = false;
				UserItem userItem = GameServerAPI.UserItems.SafeFind(avatarInfo.ItemId);
				component.IsLock = (!avatarInfo.unlocked && userItem.quantity == 0);
				component.SetNoticeNew(UnitySingleton<UserItemService>.instance.IsNew(ItemType.Avatar, avatarInfo.itemId));
				component.SetQuantity(userItem.quantity);
				component.onSelect.AddListener(new UnityAction<CosmeticView>(this.OnSelectAvatar));
				return;
			}
			case 1:
			{
				BorderInfo borderInfo = this.borderList[index];
				component.data = borderInfo;
				component.Setup(borderInfo.image, "", borderInfo.Item().LName(), borderInfo.Item().rarity);
				component.SetSelected(borderInfo.itemId == this.selectedBorder.itemId);
				component.ShowFavorite = false;
				UserItem userItem2 = GameServerAPI.UserItems.SafeFind(borderInfo.ItemId);
				component.IsLock = (!borderInfo.unlocked && userItem2.quantity == 0);
				component.SetNoticeNew(UnitySingleton<UserItemService>.instance.IsNew(ItemType.Border, borderInfo.itemId));
				component.SetQuantity(userItem2.quantity);
				component.onSelect.AddListener(new UnityAction<CosmeticView>(this.OnSelectBorder));
				return;
			}
			case 2:
			{
				StickerInfo stickerInfo = this.stickerList[index];
				bool favorite = ClientData.CommonData.IsFavoritItem(stickerInfo.ItemId);
				component.data = stickerInfo;
				component.Setup(stickerInfo.image, stickerInfo.prefab, stickerInfo.Item().LName(), stickerInfo.Item().rarity);
				component.SetSelected(false);
				UserItem userItem3 = GameServerAPI.UserItems.SafeFind(stickerInfo.ItemId);
				component.IsLock = (!stickerInfo.unlocked && userItem3.quantity == 0);
				component.ShowFavorite = !component.IsLock;
				component.SetNoticeNew(UnitySingleton<UserItemService>.instance.IsNew(ItemType.Sticker, stickerInfo.ItemId));
				component.SetQuantity(userItem3.quantity);
				component.SetFavorite(favorite);
				component.onSelect.AddListener(new UnityAction<CosmeticView>(this.OnSelectSticker));
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06006C98 RID: 27800 RVA: 0x000E54EB File Offset: 0x000E36EB
		private void OnItemHide(ScrollViewItem viewItem)
		{
			CosmeticView component = viewItem.GetComponent<CosmeticView>();
			component.onSelect.RemoveAllListeners();
			component.Release();
		}

		// Token: 0x06006C99 RID: 27801 RVA: 0x000E5504 File Offset: 0x000E3704
		private void OnSelectAvatar(CosmeticView selectedView)
		{
			foreach (ScrollViewItem scrollViewItem in this.scrollView.ActiveItems)
			{
				CosmeticView component = scrollViewItem.GetComponent<CosmeticView>();
				component.SetSelected(component == selectedView);
			}
			this.selectedAvatar = (AvatarInfo)selectedView.data;
			SignalHub.Emit<ChangeAvatarSignal>(new ChangeAvatarSignal());
		}

		// Token: 0x06006C9A RID: 27802 RVA: 0x000E5580 File Offset: 0x000E3780
		private void OnSelectBorder(CosmeticView selectedView)
		{
			foreach (ScrollViewItem scrollViewItem in this.scrollView.ActiveItems)
			{
				CosmeticView component = scrollViewItem.GetComponent<CosmeticView>();
				component.SetSelected(component == selectedView);
			}
			this.selectedBorder = (BorderInfo)selectedView.data;
			SignalHub.Emit<ChangeBorderSignal>(new ChangeBorderSignal());
		}

		// Token: 0x06006C9B RID: 27803 RVA: 0x000E55FC File Offset: 0x000E37FC
		private void OnSelectSticker(CosmeticView selectedView)
		{
			bool flag = !selectedView.IsFavorite();
			selectedView.SetFavorite(flag);
			StickerInfo stickerInfo = (StickerInfo)selectedView.data;
			if (flag)
			{
				ClientData.CommonData.SetFavoriteItem(stickerInfo.ItemId);
				if (ClientData.CommonData.favStickers.Count > HttpConstants.Current.common.stickerFavoriteCap)
				{
					ClientData.CommonData.RemoveFavoriteItem(stickerInfo.ItemId);
					selectedView.SetFavorite(false);
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, I2L.sticker_favorite_cap_limit, true, null, true);
					return;
				}
			}
			else
			{
				ClientData.CommonData.RemoveFavoriteItem(stickerInfo.ItemId);
			}
		}

		// Token: 0x06006C9C RID: 27804 RVA: 0x000E569C File Offset: 0x000E389C
		public void OnInputSearchChange()
		{
			this.avatarList = Locator<DataSystem>.Instance.Get<AvatarInfos>(null).ToList<AvatarInfo>();
			this.borderList = Locator<DataSystem>.Instance.Get<BorderInfos>(null).ToList<BorderInfo>();
			this.stickerList = Locator<DataSystem>.Instance.Get<StickerInfos>(null).ToList<StickerInfo>();
			this.avatarList.RemoveAll((AvatarInfo r) => this.ConditionDisplayCosmetic(r.Item()));
			this.borderList.RemoveAll((BorderInfo r) => this.ConditionDisplayCosmetic(r.Item()));
			this.stickerList.RemoveAll((StickerInfo r) => this.ConditionDisplayCosmetic(r.Item()));
			CommonData commonData = ClientData.CommonData;
			this.stickerList.Sort(delegate(StickerInfo a, StickerInfo b)
			{
				bool flag = commonData.IsFavoritItem(a.ItemId);
				bool flag2 = commonData.IsFavoritItem(b.ItemId);
				bool unlocked = a.unlocked;
				bool unlocked2 = b.unlocked;
				if (flag != flag2)
				{
					if (flag2)
					{
						return 1;
					}
					if (flag)
					{
						return -1;
					}
				}
				if (unlocked != unlocked2)
				{
					if (unlocked2)
					{
						return 1;
					}
					if (unlocked)
					{
						return -1;
					}
				}
				return b.Item().displayOrder.CompareTo(a.Item().displayOrder);
			});
			if (!string.IsNullOrEmpty(this.inputSearch.text))
			{
				switch (this.currentCosmeticsType)
				{
				case 0:
					this.avatarList.RemoveAll((AvatarInfo r) => !this.CheckMatchItem(this.inputSearch.text, r.Item().LName(), r.Item().LDesc()));
					this.scrollView.DataSource = this.avatarList;
					break;
				case 1:
					this.borderList.RemoveAll((BorderInfo r) => !this.CheckMatchItem(this.inputSearch.text, r.Item().LName(), r.Item().LDesc()));
					this.scrollView.DataSource = this.borderList;
					break;
				case 2:
					this.stickerList.RemoveAll((StickerInfo r) => !this.CheckMatchItem(this.inputSearch.text, r.Item().LName(), r.Item().LDesc()));
					this.scrollView.DataSource = this.stickerList;
					break;
				}
			}
			ScrollView scrollView = this.scrollView;
			IList dataSource;
			switch (this.currentCosmeticsType)
			{
			case 0:
				dataSource = this.avatarList;
				break;
			case 1:
				dataSource = this.borderList;
				break;
			case 2:
				dataSource = this.stickerList;
				break;
			default:
				dataSource = this.avatarList;
				break;
			}
			scrollView.DataSource = dataSource;
			this.scrollView.Rebuild(RebuildType.All);
		}

		// Token: 0x06006C9D RID: 27805 RVA: 0x000E5868 File Offset: 0x000E3A68
		private bool ConditionDisplayCosmetic(ItemInfo item)
		{
			UserItem userItem = GameServerAPI.UserItems.SafeFind(item.id);
			return !item.collectionDisplay && userItem.quantity == 0;
		}

		// Token: 0x06006C9E RID: 27806 RVA: 0x000E5899 File Offset: 0x000E3A99
		private bool CheckMatchItem(string keyword, string name, string description)
		{
			return (name.IsOk() && name.Contains(keyword, StringComparison.OrdinalIgnoreCase)) || (description.IsOk() && description.Contains(keyword, StringComparison.OrdinalIgnoreCase));
		}

		// Token: 0x04002BBA RID: 11194
		[SerializeField]
		private List<string> listKeyToggle = new List<string>();

		// Token: 0x04002BBB RID: 11195
		[SerializeField]
		private ScrollView scrollView;

		// Token: 0x04002BBC RID: 11196
		[SerializeField]
		private TMP_InputField inputSearch;

		// Token: 0x04002BBD RID: 11197
		[SerializeField]
		private CosmeticToggle cosmeticToggleTemplate;

		// Token: 0x04002BBE RID: 11198
		private AvatarInfo selectedAvatar;

		// Token: 0x04002BBF RID: 11199
		private BorderInfo selectedBorder;

		// Token: 0x04002BC0 RID: 11200
		private List<AvatarInfo> avatarList;

		// Token: 0x04002BC1 RID: 11201
		private List<BorderInfo> borderList;

		// Token: 0x04002BC2 RID: 11202
		private List<StickerInfo> stickerList;

		// Token: 0x04002BC3 RID: 11203
		private int currentCosmeticsType;

		// Token: 0x04002BC4 RID: 11204
		private List<CosmeticToggle> listCosmeticToggle = new List<CosmeticToggle>();

		// Token: 0x04002BC5 RID: 11205
		private CosmeticsCollection.ViewData viewData;

		// Token: 0x02000BA7 RID: 2983
		public enum CosmeticType
		{
			// Token: 0x04002BC7 RID: 11207
			Avatar,
			// Token: 0x04002BC8 RID: 11208
			Border,
			// Token: 0x04002BC9 RID: 11209
			Sticker
		}

		// Token: 0x02000BA8 RID: 2984
		public class ViewData
		{
			// Token: 0x04002BCA RID: 11210
			public string transitionInName = "transition_in";
		}
	}
}
