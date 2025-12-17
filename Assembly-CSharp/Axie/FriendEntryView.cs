using System;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Core;
using EasyButtons;
using MobileConsole;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using WT.DynamicScroller;

namespace Axie
{
	// Token: 0x02000BD3 RID: 3027
	public class FriendEntryView : ScrollerCellView
	{
		// Token: 0x06006D30 RID: 27952 RVA: 0x000E6DC0 File Offset: 0x000E4FC0
		private void Start()
		{
			GameServerAPI.RegisterStateChangeEvent<FriendOnlinesData>(new Action<FriendOnlinesData, FriendOnlinesData>(this.OnFriendOnlinesChanged));
			GameServerAPI.RegisterStateChangeEvent<FriendsData>(new Action<FriendsData, FriendsData>(this.OnFriendsChanged));
		}

		// Token: 0x06006D31 RID: 27953 RVA: 0x000E6DE4 File Offset: 0x000E4FE4
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			GameServerAPI.UnregisterStateChangeEvent<FriendOnlinesData>(new Action<FriendOnlinesData, FriendOnlinesData>(this.OnFriendOnlinesChanged));
			GameServerAPI.UnregisterStateChangeEvent<FriendsData>(new Action<FriendsData, FriendsData>(this.OnFriendsChanged));
		}

		// Token: 0x06006D32 RID: 27954 RVA: 0x000E6E10 File Offset: 0x000E5010
		private void OnFriendsChanged(FriendsData arg1, FriendsData arg2)
		{
			if (this.friendEntry == null || arg1 == null || arg2 == null)
			{
				return;
			}
			FriendEntry other = arg1.Find(this.friendEntry.friendId);
			FriendEntry friendEntry = arg2.Find(this.friendEntry.friendId);
			if (friendEntry == null)
			{
				return;
			}
			if (!friendEntry.Equals(other))
			{
				this.SetInfo(friendEntry);
			}
		}

		// Token: 0x06006D33 RID: 27955 RVA: 0x000E6E64 File Offset: 0x000E5064
		private void OnFriendOnlinesChanged(FriendOnlinesData arg1, FriendOnlinesData arg2)
		{
			if (this.friendEntry == null || arg1 == null || arg2 == null)
			{
				return;
			}
			RemoteStateData obj = arg1.Find(this.friendEntry.friendId);
			RemoteStateData remoteStateData = arg2.Find(this.friendEntry.friendId);
			if (remoteStateData == null)
			{
				return;
			}
			if (!remoteStateData.Equals(obj))
			{
				this.SyncState();
			}
		}

		// Token: 0x06006D34 RID: 27956 RVA: 0x000E6EB8 File Offset: 0x000E50B8
		public void SetInfo(FriendEntry entryData)
		{
			this.friendEntry = entryData;
			this.idTxt.SafeText(this.friendEntry.friendId);
			this.addressObject.SafeActive(false);
			AddressBookStateCache.GetProfile(this.friendEntry.friendId, delegate(IProfileData profile)
			{
				if (profile != null)
				{
					this.rankTxt.SafeText(profile.rankTier2L());
					ProfileData profileData = profile as ProfileData;
					if (profileData != null)
					{
						this.addressText.SafeText(profileData.roninAddress);
						this.addressObject.SafeActive(profileData.roninAddress.IsOk());
					}
				}
				if (profile == null)
				{
					profile = new ProfileData
					{
						userID = entryData.friendId,
						name = this.friendEntry.friendId
					};
				}
				this.nameText.SafeText(profile.name);
				if (this.avatarView != null)
				{
					this.avatarView.Setup(profile);
				}
			});
			this.deleteButton.SafeInteractable(true);
			this.SyncState();
		}

		// Token: 0x06006D35 RID: 27957 RVA: 0x000E6F38 File Offset: 0x000E5138
		[EasyButtons.Button]
		private void SyncState()
		{
			FriendEntry friendEntry = GameServerAPI.FriendsState.Find(this.friendEntry.friendId);
			RemoteStateData remoteStateData = GameServerAPI.FriendOnlines.Find(this.friendEntry.friendId);
			if (remoteStateData == null)
			{
				remoteStateData = new RemoteStateData
				{
					playerID = this.friendEntry.friendId
				};
			}
			bool flag = remoteStateData.isOnline();
			bool flag2 = remoteStateData.state == "idle";
			bool flag3 = friendEntry.friendStatus > FriendStatus.Pending;
			string userID = GameServerAPI.LoginState.userID;
			bool active = this.friendEntry.friendStatus == FriendStatus.Pending && this.friendEntry.fromUserID != userID;
			this.blockButton.SafeActive(active);
			this.challengeButton.SafeActive(flag3);
			this.watchButton.SafeActive(flag3);
			this.cancelRequestButton.SafeActive(!flag3);
			this.deleteButton.SafeActive(flag3);
			this.chatButton.SafeActive(flag3);
			this.rankTxt.SafeActive(flag3);
			this.challengeButton.SafeInteractable(flag2 && flag);
			this.watchButton.SafeInteractable(false);
			if (!flag3)
			{
				this.statusTxt.SafeText(string.Concat(new string[]
				{
					"<color=",
					this.colorCodePending,
					">",
					I2L.friend_status_pending_request,
					"</color>"
				}));
				Color color;
				ColorUtility.TryParseHtmlString(this.colorCodePending, out color);
				this.statusImg.color = color;
				return;
			}
			if (!flag)
			{
				this.statusTxt.SafeText(string.Concat(new string[]
				{
					"<color=",
					this.colorCodeOffline,
					">",
					I2L.friend_status_offline,
					"</color>"
				}));
				Color color2;
				ColorUtility.TryParseHtmlString(this.colorCodeOffline, out color2);
				this.statusImg.color = color2;
				return;
			}
			if (remoteStateData.isPvE())
			{
				this.statusTxt.SafeText(string.Concat(new string[]
				{
					"<color=",
					this.colorCodePve,
					">",
					I2L.friend_status_pve,
					"</color>"
				}));
				Color color3;
				ColorUtility.TryParseHtmlString(this.colorCodePve, out color3);
				this.statusImg.color = color3;
				this.watchButton.SafeInteractable(Application.isEditor);
				return;
			}
			if (remoteStateData.isPvP())
			{
				this.statusTxt.SafeText(string.Concat(new string[]
				{
					"<color=",
					this.colorCodePvp,
					">",
					I2L.friend_status_pvp,
					"</color>"
				}));
				Color color4;
				ColorUtility.TryParseHtmlString(this.colorCodePvp, out color4);
				this.statusImg.color = color4;
				this.watchButton.SafeInteractable(true);
				return;
			}
			this.statusTxt.SafeText(string.Concat(new string[]
			{
				"<color=",
				this.colorCodeOnline,
				">",
				I2L.friend_status_online,
				"</color>"
			}));
			Color color5;
			ColorUtility.TryParseHtmlString(this.colorCodeOnline, out color5);
			this.statusImg.color = color5;
		}

		// Token: 0x06006D36 RID: 27958 RVA: 0x000E7245 File Offset: 0x000E5445
		[EasyButtons.Button]
		public void OnSelectButtonClicked()
		{
			UnityEvent<FriendEntryView> unityEvent = this.onSelect;
			if (unityEvent == null)
			{
				return;
			}
			unityEvent.Invoke(this);
		}

		// Token: 0x06006D37 RID: 27959 RVA: 0x000E7258 File Offset: 0x000E5458
		[EasyButtons.Button]
		public void OnChallengeButtonClicked()
		{
			MatchMaker.ChallengeFriend(this.friendEntry.friendId);
		}

		// Token: 0x06006D38 RID: 27960 RVA: 0x000E726A File Offset: 0x000E546A
		[EasyButtons.Button]
		public void OnChatButtonClicked()
		{
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, I2L.coming_soon, true, null, true);
		}

		// Token: 0x06006D39 RID: 27961 RVA: 0x000E7284 File Offset: 0x000E5484
		[EasyButtons.Button]
		public void OnClickCancelRequestClicked()
		{
			GameServerAPI.Dispatch(FluxActions.RejectFriend(this.friendEntry.friendId), delegate(FluxAction action)
			{
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					return;
				}
				GameServerAPI.Dispatch(FluxActions.GetFriends(0, 100));
			});
			this.SafeActive(false);
		}

		// Token: 0x06006D3A RID: 27962 RVA: 0x000E72C4 File Offset: 0x000E54C4
		[EasyButtons.Button]
		public void OnSettingButtonClick()
		{
			UnitySingleton<UIManager>.instance.Show("FriendPopups/FriendSettingPopup", LayerType.Popup, ViewTransitionType.Active, null, new FriendSettingView.ViewData
			{
				friendEntry = this.friendEntry,
				onFriendRemoved = delegate()
				{
					base.gameObject.SetActive(false);
					GameServerAPI.Dispatch(FluxActions.GetFriends(0, 100));
				},
				onFriendBlocked = delegate()
				{
					base.gameObject.SetActive(false);
					GameServerAPI.Dispatch(FluxActions.GetFriends(0, 100));
				}
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06006D3B RID: 27963 RVA: 0x000E7325 File Offset: 0x000E5525
		[EasyButtons.Button]
		public void OnWatchButtonClicked()
		{
			MatchMaker.WatchFriend(GameServerAPI.FriendOnlines.Find(this.friendEntry.friendId));
		}

		// Token: 0x06006D3C RID: 27964 RVA: 0x000E7341 File Offset: 0x000E5541
		[EasyButtons.Button]
		public void OnCopyAddressClicked()
		{
			Utils.CopyToClipboard(this.addressText.text);
		}

		// Token: 0x06006D3D RID: 27965 RVA: 0x000E7353 File Offset: 0x000E5553
		[EasyButtons.Button]
		public void OnCopyIdClicked()
		{
			Utils.CopyToClipboard(this.idTxt.text);
		}

		// Token: 0x06006D3E RID: 27966 RVA: 0x000E7365 File Offset: 0x000E5565
		[MobileConsole.Button]
		public void OnUnfriendClicked()
		{
			AddressBookStateCache.GetProfile(this.friendEntry.friendId, new UnityAction<IProfileData>(this.<OnUnfriendClicked>g__showConfirm|36_1));
			SignalHub.Emit<FriendRemoveSignal>(new FriendRemoveSignal());
		}

		// Token: 0x06006D3F RID: 27967 RVA: 0x000E738D File Offset: 0x000E558D
		[MobileConsole.Button]
		public void OnBlockClicked()
		{
			AddressBookStateCache.GetProfile(this.friendEntry.friendId, new UnityAction<IProfileData>(this.<OnBlockClicked>g__showConfirm|37_1));
			SignalHub.Emit<FriendBlockSignal>(new FriendBlockSignal());
		}

		// Token: 0x06006D40 RID: 27968 RVA: 0x000E73B5 File Offset: 0x000E55B5
		public void SetSelected(bool selected)
		{
			this.imgSelected.SafeAlpha(selected ? 0.2f : 0f);
		}

		// Token: 0x06006D44 RID: 27972 RVA: 0x000E742B File Offset: 0x000E562B
		[CompilerGenerated]
		private void <OnUnfriendClicked>g__removeFriend|36_0()
		{
			GameServerAPI.Dispatch(FluxActions.Unfriend(this.friendEntry.friendId), delegate(FluxAction action)
			{
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
				}
			});
		}

		// Token: 0x06006D45 RID: 27973 RVA: 0x000E7464 File Offset: 0x000E5664
		[CompilerGenerated]
		private void <OnUnfriendClicked>g__showConfirm|36_1(IProfileData profile)
		{
			if (profile == null)
			{
				profile = new ProfileData
				{
					userID = this.friendEntry.friendId,
					name = this.friendEntry.friendId
				};
			}
			string message = I2L.confirm_remove_friend.Replace("{name}", profile.name);
			UnitySingleton<UIManager>.instance.Show("UserConfirmPopup", LayerType.Popup, ViewTransitionType.Active, null, new UserConfirmPopup.ViewData
			{
				title = I2L.remove_friend,
				titleColor = PopupFrame.TitleColor.Warning,
				closable = true,
				profile = profile,
				message = message,
				focusYes = true,
				buttonsLayout = UserConfirmPopup.ButtonsLayout.YesNo,
				onConfirm = delegate(bool ok)
				{
					if (ok)
					{
						this.<OnUnfriendClicked>g__removeFriend|36_0();
					}
				}
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06006D47 RID: 27975 RVA: 0x000E7529 File Offset: 0x000E5729
		[CompilerGenerated]
		private void <OnBlockClicked>g__blockFriend|37_0()
		{
			GameServerAPI.Dispatch(FluxActions.BlockUser(this.friendEntry.friendId), delegate(FluxAction action)
			{
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
				}
			});
		}

		// Token: 0x06006D48 RID: 27976 RVA: 0x000E7560 File Offset: 0x000E5760
		[CompilerGenerated]
		private void <OnBlockClicked>g__showConfirm|37_1(IProfileData profile)
		{
			if (profile == null)
			{
				profile = new ProfileData
				{
					userID = this.friendEntry.friendId,
					name = this.friendEntry.friendId
				};
			}
			string message = I2L.confirm_block_user.Replace("{name}", profile.name);
			UnitySingleton<UIManager>.instance.Show("UserConfirmPopup", LayerType.Popup, ViewTransitionType.Active, null, new UserConfirmPopup.ViewData
			{
				title = I2L.block_player,
				titleColor = PopupFrame.TitleColor.Warning,
				closable = true,
				profile = profile,
				message = message,
				focusYes = true,
				buttonsLayout = UserConfirmPopup.ButtonsLayout.YesNo,
				onConfirm = delegate(bool ok)
				{
					if (ok)
					{
						this.<OnBlockClicked>g__blockFriend|37_0();
					}
				}
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x04002C57 RID: 11351
		[SerializeField]
		public UnityEvent<FriendEntryView> onSelect;

		// Token: 0x04002C58 RID: 11352
		[SerializeField]
		private Button blockButton;

		// Token: 0x04002C59 RID: 11353
		[SerializeField]
		private Button deleteButton;

		// Token: 0x04002C5A RID: 11354
		[SerializeField]
		private Button challengeButton;

		// Token: 0x04002C5B RID: 11355
		[SerializeField]
		private Button watchButton;

		// Token: 0x04002C5C RID: 11356
		[SerializeField]
		private Button chatButton;

		// Token: 0x04002C5D RID: 11357
		[SerializeField]
		private Button cancelRequestButton;

		// Token: 0x04002C5E RID: 11358
		[SerializeField]
		private Image statusImg;

		// Token: 0x04002C5F RID: 11359
		[SerializeField]
		private Image imgSelected;

		// Token: 0x04002C60 RID: 11360
		[SerializeField]
		private TextMeshProUGUI statusTxt;

		// Token: 0x04002C61 RID: 11361
		[SerializeField]
		private TextMeshProUGUI nameText;

		// Token: 0x04002C62 RID: 11362
		[SerializeField]
		private TextMeshProUGUI addressText;

		// Token: 0x04002C63 RID: 11363
		[SerializeField]
		private TextMeshProUGUI rankTxt;

		// Token: 0x04002C64 RID: 11364
		[SerializeField]
		private TextMeshProUGUI idTxt;

		// Token: 0x04002C65 RID: 11365
		[SerializeField]
		private GameObject addressObject;

		// Token: 0x04002C66 RID: 11366
		[SerializeField]
		private UserAvatarView avatarView;

		// Token: 0x04002C67 RID: 11367
		public FriendEntry friendEntry;

		// Token: 0x04002C68 RID: 11368
		private string colorCodePending = "#FFC701";

		// Token: 0x04002C69 RID: 11369
		private string colorCodeOffline = "#9B9B9B";

		// Token: 0x04002C6A RID: 11370
		private string colorCodeOnline = "#8CD430";

		// Token: 0x04002C6B RID: 11371
		private string colorCodePve = "#1AB3E3";

		// Token: 0x04002C6C RID: 11372
		private string colorCodePvp = "#41BAFE";
	}
}
