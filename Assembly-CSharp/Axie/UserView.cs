using System;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Core;
using EasyButtons;
using TMPro;
using UIManagement;
using UnityEngine.UI;
using WT.DynamicScroller;

namespace Axie
{
	// Token: 0x02000BE4 RID: 3044
	public class UserView : ScrollerCellView
	{
		// Token: 0x06006DA1 RID: 28065 RVA: 0x000E8608 File Offset: 0x000E6808
		public void SetInfo(IProfileData item)
		{
			this.profile = item;
			this.nameText.SafeText(item.name);
			this.addressText.SafeText(item.userID);
			if (this.avatarView != null)
			{
				this.avatarView.Setup(item);
			}
			this.RefreshButtons();
		}

		// Token: 0x06006DA2 RID: 28066 RVA: 0x000E8660 File Offset: 0x000E6860
		private void RefreshButtons()
		{
			FriendEntry friendEntry = GameServerAPI.FriendsState.Find(this.profile.userID);
			this.buttonAddFriend.SafeActive(friendEntry == null);
		}

		// Token: 0x06006DA3 RID: 28067 RVA: 0x000E8692 File Offset: 0x000E6892
		[Button]
		public void OnAddButtonClicked()
		{
			GameServerAPI.Dispatch(FluxActions.AddFriend(this.profile.userID), delegate(FluxAction action)
			{
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
				}
				else
				{
					Action<UserView> action2 = this.onFriendRequested;
					if (action2 != null)
					{
						action2(this);
					}
					base.gameObject.SetActive(false);
					SignalHub.Emit<FriendAddSignal>(new FriendAddSignal
					{
						userId = this.profile.userID
					});
				}
				this.RefreshButtons();
			});
		}

		// Token: 0x06006DA4 RID: 28068 RVA: 0x000E86B5 File Offset: 0x000E68B5
		[Button]
		public void OnBlockClicked()
		{
			this.<OnBlockClicked>g__showConfirm|11_1();
			SignalHub.Emit<FriendBlockSignal>(new FriendBlockSignal());
		}

		// Token: 0x06006DA5 RID: 28069 RVA: 0x000E86C7 File Offset: 0x000E68C7
		[Button]
		public void OnUnblockClick()
		{
			this.<OnUnblockClick>g__showConfirm|12_1();
		}

		// Token: 0x06006DA8 RID: 28072 RVA: 0x000E8744 File Offset: 0x000E6944
		[CompilerGenerated]
		private void <OnBlockClicked>g__blockFriend|11_0()
		{
			GameServerAPI.Dispatch(FluxActions.BlockUser(this.profile.userID), delegate(FluxAction action)
			{
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					return;
				}
				Action<UserView> action2 = this.onBlocked;
				if (action2 == null)
				{
					return;
				}
				action2(this);
			});
		}

		// Token: 0x06006DAA RID: 28074 RVA: 0x000E87A4 File Offset: 0x000E69A4
		[CompilerGenerated]
		private void <OnBlockClicked>g__showConfirm|11_1()
		{
			string message = I2L.confirm_block_user.Replace("{name}", this.profile.name);
			UnitySingleton<UIManager>.instance.Show("UserConfirmPopup", LayerType.Popup, ViewTransitionType.Active, null, new UserConfirmPopup.ViewData
			{
				title = I2L.block_player,
				titleColor = PopupFrame.TitleColor.Warning,
				closable = true,
				profile = this.profile,
				message = message,
				focusYes = true,
				buttonsLayout = UserConfirmPopup.ButtonsLayout.YesNo,
				onConfirm = delegate(bool ok)
				{
					if (ok)
					{
						this.<OnBlockClicked>g__blockFriend|11_0();
					}
				}
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06006DAC RID: 28076 RVA: 0x000E8847 File Offset: 0x000E6A47
		[CompilerGenerated]
		private void <OnUnblockClick>g__unblockUser|12_0()
		{
			GameServerAPI.Dispatch(FluxActions.UnblockUser(this.profile.userID), delegate(FluxAction action)
			{
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					return;
				}
				Action<UserView> action2 = this.onUnblocked;
				if (action2 == null)
				{
					return;
				}
				action2(this);
			});
		}

		// Token: 0x06006DAE RID: 28078 RVA: 0x000E88A4 File Offset: 0x000E6AA4
		[CompilerGenerated]
		private void <OnUnblockClick>g__showConfirm|12_1()
		{
			string message = I2L.confirm_unblock_user.Replace("{name}", this.profile.name);
			UnitySingleton<UIManager>.instance.Show("UserConfirmPopup", LayerType.Popup, ViewTransitionType.Active, null, new UserConfirmPopup.ViewData
			{
				title = I2L.unblock,
				titleColor = PopupFrame.TitleColor.Warning,
				closable = true,
				profile = this.profile,
				message = message,
				focusYes = false,
				buttonsLayout = UserConfirmPopup.ButtonsLayout.NoYes,
				onConfirm = delegate(bool ok)
				{
					if (ok)
					{
						this.<OnUnblockClick>g__unblockUser|12_0();
					}
				}
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x04002C9F RID: 11423
		public Button buttonAddFriend;

		// Token: 0x04002CA0 RID: 11424
		public TextMeshProUGUI nameText;

		// Token: 0x04002CA1 RID: 11425
		public TextMeshProUGUI addressText;

		// Token: 0x04002CA2 RID: 11426
		public UserAvatarView avatarView;

		// Token: 0x04002CA3 RID: 11427
		public IProfileData profile;

		// Token: 0x04002CA4 RID: 11428
		public Action<UserView> onBlocked;

		// Token: 0x04002CA5 RID: 11429
		public Action<UserView> onUnblocked;

		// Token: 0x04002CA6 RID: 11430
		public Action<UserView> onFriendRequested;
	}
}
