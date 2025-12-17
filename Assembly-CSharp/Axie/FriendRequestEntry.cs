using System;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Core;
using EasyButtons;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using WT.DynamicScroller;

namespace Axie
{
	// Token: 0x02000BD6 RID: 3030
	public class FriendRequestEntry : ScrollerCellView
	{
		// Token: 0x06006D51 RID: 27985 RVA: 0x000E7734 File Offset: 0x000E5934
		public void SetInfo(int index, FriendEntry entryData)
		{
			this.address = entryData;
			this.addressText.SafeText(entryData.friendId);
			AddressBookStateCache.GetProfile(entryData.friendId, delegate(IProfileData profile)
			{
				if (profile == null)
				{
					profile = new ProfileData
					{
						userID = entryData.friendId,
						name = entryData.friendId
					};
				}
				this.nameText.SafeText((profile != null) ? profile.name : null);
				this.avatarView.Setup(profile);
			});
		}

		// Token: 0x06006D52 RID: 27986 RVA: 0x000E7793 File Offset: 0x000E5993
		[Button]
		public void OnAcceptButtonClicked()
		{
			GameServerAPI.Dispatch(FluxActions.AccceptFriend(this.address.friendId), delegate(FluxAction fluxAction)
			{
				if (fluxAction.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, fluxAction.error.errorMessage2L, true, null, true);
					return;
				}
				base.gameObject.SetActive(false);
				GameServerAPI.Dispatch(FluxActions.GetFriends(0, 100));
			});
			SignalHub.Emit<FriendRequestAcceptSignal>(new FriendRequestAcceptSignal());
		}

		// Token: 0x06006D53 RID: 27987 RVA: 0x000E77C0 File Offset: 0x000E59C0
		[Button]
		public void OnRemoveButtonClicked()
		{
			GameServerAPI.Dispatch(FluxActions.RejectFriend(this.address.friendId), delegate(FluxAction fluxAction)
			{
				if (fluxAction.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, fluxAction.error.errorMessage2L, true, null, true);
					return;
				}
				base.gameObject.SetActive(false);
				GameServerAPI.Dispatch(FluxActions.GetFriends(0, 100));
			});
			SignalHub.Emit<FriendRequestCancelSignal>(new FriendRequestCancelSignal());
		}

		// Token: 0x06006D54 RID: 27988 RVA: 0x000E77ED File Offset: 0x000E59ED
		[Button]
		public void OnBlockClicked()
		{
			AddressBookStateCache.GetProfile(this.address.friendId, new UnityAction<IProfileData>(this.<OnBlockClicked>g__showConfirm|7_1));
			SignalHub.Emit<FriendBlockSignal>(new FriendBlockSignal());
		}

		// Token: 0x06006D58 RID: 27992 RVA: 0x000E78BD File Offset: 0x000E5ABD
		[CompilerGenerated]
		private void <OnBlockClicked>g__blockFriend|7_0()
		{
			GameServerAPI.Dispatch(FluxActions.BlockUser(this.address.friendId), delegate(FluxAction action)
			{
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
				}
			});
		}

		// Token: 0x06006D59 RID: 27993 RVA: 0x000E78F4 File Offset: 0x000E5AF4
		[CompilerGenerated]
		private void <OnBlockClicked>g__showConfirm|7_1(IProfileData profile)
		{
			if (profile == null)
			{
				profile = new ProfileData
				{
					userID = this.address.friendId,
					name = this.address.friendId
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
						this.<OnBlockClicked>g__blockFriend|7_0();
					}
				}
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x04002C73 RID: 11379
		[SerializeField]
		private TextMeshProUGUI nameText;

		// Token: 0x04002C74 RID: 11380
		[SerializeField]
		private TextMeshProUGUI addressText;

		// Token: 0x04002C75 RID: 11381
		[SerializeField]
		private UserAvatarView avatarView;

		// Token: 0x04002C76 RID: 11382
		private FriendEntry address;
	}
}
