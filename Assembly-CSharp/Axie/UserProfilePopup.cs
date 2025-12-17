using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;
using Core.UIScrollView;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000A3C RID: 2620
	public class UserProfilePopup : BaseUIView
	{
		// Token: 0x060064BD RID: 25789 RVA: 0x000CAB8C File Offset: 0x000C8D8C
		private void Awake()
		{
			this._view.BtnCopyRoninAddress.onClick.AddListener(new UnityAction(this.OnCopyRoninClicked));
			this._view.BtnCopyMPCAddress.onClick.AddListener(new UnityAction(this.OnCopyMPCClicked));
			this._view.BtnCopyUserId.onClick.AddListener(new UnityAction(this.OnCopyUserIdClicked));
			this._view.BtnEditName.onClick.AddListener(new UnityAction(this.OnEditNameClicked));
			this._view.TabAvatar.onClick.AddListener(new UnityAction(this.OnAvatarTabClicked));
			this._view.TabBorder.onClick.AddListener(new UnityAction(this.OnBorderTabClicked));
			this._view.BtnLinkAccount.onClick.AddListener(new UnityAction(this.OnLinkAccountClicked));
			this._view.BtnBadgeInfo.onClick.AddListener(new UnityAction(this.OnBadgeInfoClicked));
			this._view.InitBadgesPool();
		}

		// Token: 0x060064BE RID: 25790 RVA: 0x000CACAC File Offset: 0x000C8EAC
		protected override void OnShown()
		{
			base.OnShown();
			this._model.Reload();
			this.UpdateProfileInfos();
			this.UpdateRoninAddress();
			this.UpdateUserId();
			this.UpdateProfileBadges();
			this.OnAvatarTabClicked();
		}

		// Token: 0x060064BF RID: 25791 RVA: 0x000CACDD File Offset: 0x000C8EDD
		protected override void OnHided()
		{
			this._model.UpdateAvatarAndBorderIfChanged();
		}

		// Token: 0x060064C0 RID: 25792 RVA: 0x000CACEC File Offset: 0x000C8EEC
		private void UpdateRoninAddress()
		{
			if (HttpConstants.Current.common.showMultipleAddressInProfile && this._model.HasMultipleAddresses)
			{
				string seedPhraseAddress = this._model.SeedPhraseAddress;
				this._view.TextRoninAddress.text = this.FormatAddress(seedPhraseAddress);
				this._view.TextRoninAddress.GetComponent<TooltipSource>().staticText = seedPhraseAddress;
				this._view.TfRoninAddress.gameObject.SetActive(seedPhraseAddress.IsOk());
				string mpcaddress = this._model.MPCAddress;
				this._view.TextMPCAddress.text = this.FormatAddress(mpcaddress);
				this._view.TextMPCAddress.GetComponent<TooltipSource>().staticText = mpcaddress;
				this._view.TfMPCAddress.gameObject.SetActive(mpcaddress.IsOk());
			}
			else
			{
				string seedPhraseAddress2 = this._model.SeedPhraseAddress;
				bool active = seedPhraseAddress2.IsOk();
				this._view.TfMPCAddress.gameObject.SetActive(false);
				this._view.TextRoninAddress.text = this.FormatAddress(seedPhraseAddress2);
				this._view.TextRoninAddress.GetComponent<TooltipSource>().staticText = this._view.TextRoninAddress.text;
				this._view.TfRoninAddress.gameObject.SetActive(active);
			}
			this._view.TfLinkAccount.gameObject.SetActive(!this._model.HasLinkAccount);
			this._view.TooltipCopyRoninAddress.localScale = Vector3.zero;
			this._view.TooltipCopyMPCAddress.localScale = Vector3.zero;
		}

		// Token: 0x060064C1 RID: 25793 RVA: 0x000CAE90 File Offset: 0x000C9090
		private void UpdateUserId()
		{
			this._view.TextUserId.text = this.FormatAddress(this._model.UserId);
			this._view.TextUserId.GetComponent<TooltipSource>().staticText = this._model.UserId;
			this._view.TooltipCopyUserId.localScale = Vector3.zero;
		}

		// Token: 0x060064C2 RID: 25794 RVA: 0x000CAEF4 File Offset: 0x000C90F4
		private void UpdateProfileInfos()
		{
			this._view.TextProfileName.text = this._model.ProfileName;
			this._view.ImgProfileAvatar.LoadSpriteAsync(this._model.selectedAvatar.image, null);
			this._view.ImgProfileBorder.LoadSpriteAsync(this._model.selectedBorder.image, null);
		}

		// Token: 0x060064C3 RID: 25795 RVA: 0x000CAF60 File Offset: 0x000C9160
		private void UpdateProfileBadges()
		{
			UserBadgeData badgeInfos = this._model.badgeInfos;
			List<BadgeInfo> badgeInfos2 = badgeInfos.badgeInfos;
			bool flag = badgeInfos2 != null && badgeInfos2.Count > 0 && HttpConstants.Current.common.enableProfileBadge;
			this._view.TfBadgeGroup.gameObject.SetActive(flag);
			if (!flag)
			{
				return;
			}
			this._view.BadgePool.ReleaseActiveItems();
			this._view.TextBadge.text = I2L.profile_badges.Replace("{total}", badgeInfos.badgeInfos.Count.ToString());
			foreach (BadgeInfo badgeInfo in badgeInfos.badgeInfos)
			{
				Sprite sprite;
				badgeInfos.badgeSprites.TryGetValue(badgeInfo.id, out sprite);
				if (!(sprite == null))
				{
					Image image = this._view.BadgePool.Get();
					image.sprite = sprite;
					image.GetComponent<TooltipSource>().staticText = "<b><color=#EE9B00>" + badgeInfo.name + "</b></color>\n" + badgeInfo.description;
				}
			}
		}

		// Token: 0x060064C4 RID: 25796 RVA: 0x000CB0A0 File Offset: 0x000C92A0
		private void OnAvatarTabClicked()
		{
			this._view.TabAvatar.interactable = false;
			this._view.TabBorder.interactable = true;
			ScrollView scrollview = this._view.Scrollview;
			scrollview.FuncItemType = ((int _) => "cell");
			scrollview.ActionItemDisplay = new Action<ScrollViewItem>(this.OnAvatarDisplayed);
			scrollview.ActionItemSelection = new Action<ScrollViewItem>(this.OnAvatarSelected);
			scrollview.DataSource = this._model.avatars;
			scrollview.Rebuild(RebuildType.All);
		}

		// Token: 0x060064C5 RID: 25797 RVA: 0x000CB13C File Offset: 0x000C933C
		private void OnBorderTabClicked()
		{
			this._view.TabAvatar.interactable = true;
			this._view.TabBorder.interactable = false;
			ScrollView scrollview = this._view.Scrollview;
			scrollview.FuncItemType = ((int _) => "cell");
			scrollview.ActionItemDisplay = new Action<ScrollViewItem>(this.OnBorderDisplayed);
			scrollview.ActionItemSelection = new Action<ScrollViewItem>(this.OnBorderSelected);
			scrollview.DataSource = this._model.borders;
			scrollview.Rebuild(RebuildType.All);
		}

		// Token: 0x060064C6 RID: 25798 RVA: 0x000CB1D6 File Offset: 0x000C93D6
		private void OnCopyRoninClicked()
		{
			Utils.CopyToClipboard(this._model.SeedPhraseAddress);
			this.AnimateTooltip(this._view.TooltipCopyRoninAddress);
		}

		// Token: 0x060064C7 RID: 25799 RVA: 0x000CB1F9 File Offset: 0x000C93F9
		private void OnCopyMPCClicked()
		{
			Utils.CopyToClipboard(this._model.MPCAddress);
			this.AnimateTooltip(this._view.TooltipCopyMPCAddress);
		}

		// Token: 0x060064C8 RID: 25800 RVA: 0x000CB21C File Offset: 0x000C941C
		private void OnCopyUserIdClicked()
		{
			Utils.CopyToClipboard(this._model.UserId);
			this.AnimateTooltip(this._view.TooltipCopyUserId);
		}

		// Token: 0x060064C9 RID: 25801 RVA: 0x000CB240 File Offset: 0x000C9440
		private void OnEditNameClicked()
		{
			if (this._model.TimesOfNameChanged > 1)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.used_up_change_name, true, null, true);
				return;
			}
			UnitySingleton<UIManager>.instance.Show("CommonPromt", LayerType.Popup, ViewTransitionType.Active, null, new CommonPromt.ViewData
			{
				defaultValue = this._model.ProfileName,
				title = I2L.edit_player_name_title,
				minLength = new int?(1),
				maxLength = new int?(48),
				onOk = new Action<string>(this.SubmitNewName)
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x060064CA RID: 25802 RVA: 0x000CB2E0 File Offset: 0x000C94E0
		private void SubmitNewName(string newName)
		{
			string message = I2L.confirm_edit_player_name.Replace("{name}", newName);
			Action <>9__1;
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, message, true, delegate()
			{
				UserProfilePopup.Model model = this._model;
				string newName2 = newName;
				Action onCompleted;
				if ((onCompleted = <>9__1) == null)
				{
					onCompleted = (<>9__1 = delegate()
					{
						this.UpdateProfileInfos();
					});
				}
				model.UpdateName(newName2, onCompleted);
			}, true);
		}

		// Token: 0x060064CB RID: 25803 RVA: 0x000CB338 File Offset: 0x000C9538
		private void OnAvatarDisplayed(ScrollViewItem item)
		{
			SelectableImage component = item.GetComponent<SelectableImage>();
			AvatarInfo avatarInfo = this._model.avatars[item.Index];
			component.data = avatarInfo;
			component.Setup(avatarInfo.image);
			component.SetSelected(avatarInfo.itemId == this._model.selectedAvatar.itemId);
		}

		// Token: 0x060064CC RID: 25804 RVA: 0x000CB398 File Offset: 0x000C9598
		private void OnBorderDisplayed(ScrollViewItem item)
		{
			SelectableImage component = item.GetComponent<SelectableImage>();
			BorderInfo borderInfo = this._model.borders[item.Index];
			component.data = borderInfo;
			component.Setup(borderInfo.image);
			component.SetSelected(borderInfo.itemId == this._model.selectedBorder.itemId);
		}

		// Token: 0x060064CD RID: 25805 RVA: 0x000CB3F8 File Offset: 0x000C95F8
		private void OnAvatarSelected(ScrollViewItem item)
		{
			SelectableImage component = item.GetComponent<SelectableImage>();
			this._model.selectedAvatar = (AvatarInfo)component.data;
			this.UpdateProfileInfos();
			this._view.Scrollview.ReloadActiveItems();
			SignalHub.Emit<ChangeAvatarSignal>(new ChangeAvatarSignal());
		}

		// Token: 0x060064CE RID: 25806 RVA: 0x000CB444 File Offset: 0x000C9644
		private void OnBorderSelected(ScrollViewItem item)
		{
			SelectableImage component = item.GetComponent<SelectableImage>();
			this._model.selectedBorder = (BorderInfo)component.data;
			this.UpdateProfileInfos();
			this._view.Scrollview.ReloadActiveItems();
			SignalHub.Emit<ChangeBorderSignal>(new ChangeBorderSignal());
		}

		// Token: 0x060064CF RID: 25807 RVA: 0x000CB490 File Offset: 0x000C9690
		private void OnLinkAccountClicked()
		{
			UnitySingleton<UIManager>.instance.Show("SignInPopup", LayerType.Popup, ViewTransitionType.Active, null, new SignInPopup.ViewData
			{
				type = SignInPopup.Type.SignIn
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x060064D0 RID: 25808 RVA: 0x000CB4C8 File Offset: 0x000C96C8
		private void OnBadgeInfoClicked()
		{
			Application.OpenURL(HttpConstants.Current.appDotAxie.badgesUrl.Replace("{address}", this._model.SeedPhraseAddress));
		}

		// Token: 0x060064D1 RID: 25809 RVA: 0x000CB4F4 File Offset: 0x000C96F4
		private void AnimateTooltip(RectTransform rt)
		{
			rt.DOKill(false);
			Sequence sequence = DOTween.Sequence();
			sequence.Append(rt.DOScale(1f, 0.25f).SetEase(Ease.OutBack));
			sequence.AppendInterval(1.5f);
			sequence.AppendCallback(delegate
			{
				rt.localScale = Vector3.zero;
			});
			sequence.SetTarget(rt);
		}

		// Token: 0x060064D2 RID: 25810 RVA: 0x000CB570 File Offset: 0x000C9770
		private string FormatAddress(string address)
		{
			if (string.IsNullOrEmpty(address))
			{
				return null;
			}
			if (address.StartsWith("0x"))
			{
				string text = address;
				address = text.Substring(2, text.Length - 2);
			}
			if (address.Length < 6)
			{
				return address;
			}
			string str = address.Substring(0, 3);
			string str2 = "...";
			string text2 = address;
			int length = text2.Length;
			int num = length - 3;
			return str + str2 + text2.Substring(num, length - num);
		}

		// Token: 0x04002681 RID: 9857
		[SerializeField]
		private UserProfilePopup.View _view;

		// Token: 0x04002682 RID: 9858
		private UserProfilePopup.Model _model = new UserProfilePopup.Model();

		// Token: 0x02000A3D RID: 2621
		private class Model
		{
			// Token: 0x17001159 RID: 4441
			// (get) Token: 0x060064D4 RID: 25812 RVA: 0x000CB5EC File Offset: 0x000C97EC
			public string SeedPhraseAddress
			{
				get
				{
					ProfileData profileState = GameServerAPI.ProfileState;
					string result;
					if ((result = ((profileState != null) ? profileState.roninAddress : null)) == null)
					{
						ProfileData profileState2 = GameServerAPI.ProfileState;
						if (profileState2 == null)
						{
							return null;
						}
						result = profileState2.GetSeedPhraseAddress();
					}
					return result;
				}
			}

			// Token: 0x1700115A RID: 4442
			// (get) Token: 0x060064D5 RID: 25813 RVA: 0x000CB614 File Offset: 0x000C9814
			public bool HasMultipleAddresses
			{
				get
				{
					ProfileData profileState = GameServerAPI.ProfileState;
					if (profileState == null)
					{
						return false;
					}
					List<RoninAddress> addresses = profileState.addresses;
					int? num = (addresses != null) ? new int?(addresses.Count) : null;
					int num2 = 0;
					return num.GetValueOrDefault() > num2 & num != null;
				}
			}

			// Token: 0x1700115B RID: 4443
			// (get) Token: 0x060064D6 RID: 25814 RVA: 0x000CB65F File Offset: 0x000C985F
			public string MPCAddress
			{
				get
				{
					ProfileData profileState = GameServerAPI.ProfileState;
					if (profileState == null)
					{
						return null;
					}
					return profileState.GetMPCAddress();
				}
			}

			// Token: 0x1700115C RID: 4444
			// (get) Token: 0x060064D7 RID: 25815 RVA: 0x000CB671 File Offset: 0x000C9871
			public List<RoninAddress> Addresses
			{
				get
				{
					ProfileData profileState = GameServerAPI.ProfileState;
					if (profileState == null)
					{
						return null;
					}
					return profileState.addresses;
				}
			}

			// Token: 0x1700115D RID: 4445
			// (get) Token: 0x060064D8 RID: 25816 RVA: 0x000CB683 File Offset: 0x000C9883
			public string UserId
			{
				get
				{
					return GameServerAPI.LoginState.userID;
				}
			}

			// Token: 0x1700115E RID: 4446
			// (get) Token: 0x060064D9 RID: 25817 RVA: 0x000CB68F File Offset: 0x000C988F
			public string ProfileName
			{
				get
				{
					return GameServerAPI.ProfileState.name;
				}
			}

			// Token: 0x1700115F RID: 4447
			// (get) Token: 0x060064DA RID: 25818 RVA: 0x000CB69B File Offset: 0x000C989B
			public bool HasLinkAccount
			{
				get
				{
					return !GameServerAPI.LoginState.payload.isGuest;
				}
			}

			// Token: 0x17001160 RID: 4448
			// (get) Token: 0x060064DB RID: 25819 RVA: 0x000CB6AF File Offset: 0x000C98AF
			public int TimesOfNameChanged
			{
				get
				{
					ProfileData profileState = GameServerAPI.ProfileState;
					if (profileState == null)
					{
						return 0;
					}
					return profileState.timesOfNameChanged;
				}
			}

			// Token: 0x17001161 RID: 4449
			// (get) Token: 0x060064DC RID: 25820 RVA: 0x000CB6C1 File Offset: 0x000C98C1
			public UserBadgeData badgeInfos
			{
				get
				{
					return Locator<DataSystem>.Instance.Get<UserBadgeData>(null);
				}
			}

			// Token: 0x060064DD RID: 25821 RVA: 0x000CB6D0 File Offset: 0x000C98D0
			public void Reload()
			{
				DataSystem dataSystem = Locators.DataSystem;
				UserItemsData userItems = GameServerAPI.UserItems;
				this.avatars = (from item in dataSystem.Get<AvatarInfos>(null)
				where item.unlocked || userItems.SafeFind(item.ItemId).quantity > 0
				select item).ToList<AvatarInfo>();
				this.borders = (from item in dataSystem.Get<BorderInfos>(null)
				where item.unlocked || userItems.SafeFind(item.ItemId).quantity > 0
				select item).ToList<BorderInfo>();
				this.selectedAvatar = GameServerAPI.ProfileState.avatarInfo;
				this.selectedBorder = GameServerAPI.ProfileState.borderInfo;
			}

			// Token: 0x060064DE RID: 25822 RVA: 0x000CB75C File Offset: 0x000C995C
			public void UpdateAvatarAndBorderIfChanged()
			{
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

			// Token: 0x060064DF RID: 25823 RVA: 0x000CB7C8 File Offset: 0x000C99C8
			public void UpdateName(string newName, Action onCompleted)
			{
				GameServerAPI.Dispatch(FluxActions.UpdateName(newName), delegate(FluxAction action)
				{
					Action onCompleted2 = onCompleted;
					if (onCompleted2 != null)
					{
						onCompleted2();
					}
					if (action.error != null)
					{
						UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					}
				});
			}

			// Token: 0x04002683 RID: 9859
			public List<AvatarInfo> avatars;

			// Token: 0x04002684 RID: 9860
			public List<BorderInfo> borders;

			// Token: 0x04002685 RID: 9861
			public AvatarInfo selectedAvatar;

			// Token: 0x04002686 RID: 9862
			public BorderInfo selectedBorder;
		}

		// Token: 0x02000A41 RID: 2625
		[Serializable]
		private class View
		{
			// Token: 0x17001162 RID: 4450
			// (get) Token: 0x060064E9 RID: 25833 RVA: 0x000CB8B0 File Offset: 0x000C9AB0
			public ScrollView Scrollview
			{
				get
				{
					return this._linker.UnsafeGet<ScrollView>(0);
				}
			}

			// Token: 0x17001163 RID: 4451
			// (get) Token: 0x060064EA RID: 25834 RVA: 0x000CB8BE File Offset: 0x000C9ABE
			public Button BtnEditName
			{
				get
				{
					return this._linker.UnsafeGet<Button>(1);
				}
			}

			// Token: 0x17001164 RID: 4452
			// (get) Token: 0x060064EB RID: 25835 RVA: 0x000CB8CC File Offset: 0x000C9ACC
			public Button BtnCopyRoninAddress
			{
				get
				{
					return this._linker.UnsafeGet<Button>(2);
				}
			}

			// Token: 0x17001165 RID: 4453
			// (get) Token: 0x060064EC RID: 25836 RVA: 0x000CB8DA File Offset: 0x000C9ADA
			public Button BtnCopyUserId
			{
				get
				{
					return this._linker.UnsafeGet<Button>(3);
				}
			}

			// Token: 0x17001166 RID: 4454
			// (get) Token: 0x060064ED RID: 25837 RVA: 0x000CB8E8 File Offset: 0x000C9AE8
			public Button BtnCopyMPCAddress
			{
				get
				{
					return this._linker.UnsafeGet<Button>(4);
				}
			}

			// Token: 0x17001167 RID: 4455
			// (get) Token: 0x060064EE RID: 25838 RVA: 0x000CB8F6 File Offset: 0x000C9AF6
			public Button TabAvatar
			{
				get
				{
					return this._linker.UnsafeGet<Button>(5);
				}
			}

			// Token: 0x17001168 RID: 4456
			// (get) Token: 0x060064EF RID: 25839 RVA: 0x000CB904 File Offset: 0x000C9B04
			public Button TabBorder
			{
				get
				{
					return this._linker.UnsafeGet<Button>(6);
				}
			}

			// Token: 0x17001169 RID: 4457
			// (get) Token: 0x060064F0 RID: 25840 RVA: 0x000CB912 File Offset: 0x000C9B12
			public RectTransform TfRoninAddress
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(7);
				}
			}

			// Token: 0x1700116A RID: 4458
			// (get) Token: 0x060064F1 RID: 25841 RVA: 0x000CB920 File Offset: 0x000C9B20
			public TextMeshProUGUI TextRoninAddress
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(8);
				}
			}

			// Token: 0x1700116B RID: 4459
			// (get) Token: 0x060064F2 RID: 25842 RVA: 0x000CB92E File Offset: 0x000C9B2E
			public RectTransform TooltipCopyRoninAddress
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(9);
				}
			}

			// Token: 0x1700116C RID: 4460
			// (get) Token: 0x060064F3 RID: 25843 RVA: 0x000CB93D File Offset: 0x000C9B3D
			public RectTransform TfMPCAddress
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(10);
				}
			}

			// Token: 0x1700116D RID: 4461
			// (get) Token: 0x060064F4 RID: 25844 RVA: 0x000CB94C File Offset: 0x000C9B4C
			public TextMeshProUGUI TextMPCAddress
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(11);
				}
			}

			// Token: 0x1700116E RID: 4462
			// (get) Token: 0x060064F5 RID: 25845 RVA: 0x000CB95B File Offset: 0x000C9B5B
			public RectTransform TooltipCopyMPCAddress
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(12);
				}
			}

			// Token: 0x1700116F RID: 4463
			// (get) Token: 0x060064F6 RID: 25846 RVA: 0x000CB96A File Offset: 0x000C9B6A
			public RectTransform TooltipCopyUserId
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(13);
				}
			}

			// Token: 0x17001170 RID: 4464
			// (get) Token: 0x060064F7 RID: 25847 RVA: 0x000CB979 File Offset: 0x000C9B79
			public TextMeshProUGUI TextUserId
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(14);
				}
			}

			// Token: 0x17001171 RID: 4465
			// (get) Token: 0x060064F8 RID: 25848 RVA: 0x000CB988 File Offset: 0x000C9B88
			public Image ImgProfileAvatar
			{
				get
				{
					return this._linker.UnsafeGet<Image>(15);
				}
			}

			// Token: 0x17001172 RID: 4466
			// (get) Token: 0x060064F9 RID: 25849 RVA: 0x000CB997 File Offset: 0x000C9B97
			public Image ImgProfileBorder
			{
				get
				{
					return this._linker.UnsafeGet<Image>(16);
				}
			}

			// Token: 0x17001173 RID: 4467
			// (get) Token: 0x060064FA RID: 25850 RVA: 0x000CB9A6 File Offset: 0x000C9BA6
			public RectTransform TfLinkAccount
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(17);
				}
			}

			// Token: 0x17001174 RID: 4468
			// (get) Token: 0x060064FB RID: 25851 RVA: 0x000CB9B5 File Offset: 0x000C9BB5
			public Button BtnLinkAccount
			{
				get
				{
					return this._linker.UnsafeGet<Button>(18);
				}
			}

			// Token: 0x17001175 RID: 4469
			// (get) Token: 0x060064FC RID: 25852 RVA: 0x000CB9C4 File Offset: 0x000C9BC4
			public TextMeshProUGUI TextProfileName
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(19);
				}
			}

			// Token: 0x17001176 RID: 4470
			// (get) Token: 0x060064FD RID: 25853 RVA: 0x000CB9D3 File Offset: 0x000C9BD3
			public TextMeshProUGUI TextBadge
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(20);
				}
			}

			// Token: 0x17001177 RID: 4471
			// (get) Token: 0x060064FE RID: 25854 RVA: 0x000CB9E2 File Offset: 0x000C9BE2
			public Button BtnBadgeInfo
			{
				get
				{
					return this._linker.UnsafeGet<Button>(21);
				}
			}

			// Token: 0x17001178 RID: 4472
			// (get) Token: 0x060064FF RID: 25855 RVA: 0x000CB9F1 File Offset: 0x000C9BF1
			public ScrollRect ScrollViewBadge
			{
				get
				{
					return this._linker.UnsafeGet<ScrollRect>(22);
				}
			}

			// Token: 0x17001179 RID: 4473
			// (get) Token: 0x06006500 RID: 25856 RVA: 0x000CBA00 File Offset: 0x000C9C00
			public Image PrefabBadge
			{
				get
				{
					return this._linker.UnsafeGet<Image>(23);
				}
			}

			// Token: 0x1700117A RID: 4474
			// (get) Token: 0x06006501 RID: 25857 RVA: 0x000CBA0F File Offset: 0x000C9C0F
			public RectTransform TfBadgeGroup
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(24);
				}
			}

			// Token: 0x06006502 RID: 25858 RVA: 0x000CBA1E File Offset: 0x000C9C1E
			public void InitBadgesPool()
			{
				this.BadgePool = new MonoPool<Image>(() => UnityEngine.Object.Instantiate<Image>(this.PrefabBadge, this.ScrollViewBadge.content));
			}

			// Token: 0x0400268B RID: 9867
			[SerializeField]
			private ComponentLinker _linker;

			// Token: 0x0400268C RID: 9868
			public MonoPool<Image> BadgePool;
		}
	}
}
