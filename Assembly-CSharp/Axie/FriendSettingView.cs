using System;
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
	// Token: 0x02000BD9 RID: 3033
	public class FriendSettingView : BaseUIView
	{
		// Token: 0x170012AF RID: 4783
		// (get) Token: 0x06006D60 RID: 28000 RVA: 0x000E7A2E File Offset: 0x000E5C2E
		private FriendEntry friendEntry
		{
			get
			{
				return this.viewData.friendEntry;
			}
		}

		// Token: 0x06006D61 RID: 28001 RVA: 0x000E7A3C File Offset: 0x000E5C3C
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (((FriendSettingView.ViewData)initData) ?? new FriendSettingView.ViewData());
			AddressBookStateCache.GetProfile(this.friendEntry.friendId, delegate(IProfileData profile)
			{
				if (profile == null)
				{
					profile = new ProfileData
					{
						userID = this.friendEntry.friendId,
						name = this.friendEntry.friendId
					};
				}
				this.titleTxt.SafeText(profile.name);
			});
			string userID = GameServerAPI.LoginState.userID;
			bool active = this.friendEntry.friendStatus == FriendStatus.Pending && this.friendEntry.fromUserID != userID;
			this.buttonBlock.SafeActive(active);
			this.buttonRemove.SafeActive(this.friendEntry.friendStatus == FriendStatus.Accepted);
		}

		// Token: 0x06006D62 RID: 28002 RVA: 0x000E7ACC File Offset: 0x000E5CCC
		[Button]
		public void OnBlockClicked()
		{
			GameServerAPI.Dispatch(FluxActions.BlockUser(this.viewData.friendEntry.friendId), delegate(FluxAction action)
			{
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					return;
				}
				this.Hide();
				Action onFriendBlocked = this.viewData.onFriendBlocked;
				if (onFriendBlocked == null)
				{
					return;
				}
				onFriendBlocked();
			});
			SignalHub.Emit<FriendBlockSignal>(new FriendBlockSignal());
		}

		// Token: 0x06006D63 RID: 28003 RVA: 0x000E7AFE File Offset: 0x000E5CFE
		[Button]
		public void OnClickRemoveFriend()
		{
			AddressBookStateCache.GetProfile(this.viewData.friendEntry.friendId, new UnityAction<IProfileData>(this.<OnClickRemoveFriend>g__showConfirm|8_1));
			SignalHub.Emit<FriendRemoveSignal>(new FriendRemoveSignal());
		}

		// Token: 0x06006D67 RID: 28007 RVA: 0x000E7BBB File Offset: 0x000E5DBB
		[CompilerGenerated]
		private void <OnClickRemoveFriend>g__removeFriend|8_0()
		{
			GameServerAPI.Dispatch(FluxActions.Unfriend(this.viewData.friendEntry.friendId), delegate(FluxAction action)
			{
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					return;
				}
				this.Hide();
				Action onFriendRemoved = this.viewData.onFriendRemoved;
				if (onFriendRemoved == null)
				{
					return;
				}
				onFriendRemoved();
			});
		}

		// Token: 0x06006D69 RID: 28009 RVA: 0x000E7C34 File Offset: 0x000E5E34
		[CompilerGenerated]
		private void <OnClickRemoveFriend>g__showConfirm|8_1(IProfileData profile)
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
			string remove = I2L.remove;
			UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.warning, message, false, remove, delegate(bool isAccept)
			{
				if (isAccept)
				{
					this.<OnClickRemoveFriend>g__removeFriend|8_0();
				}
			}, true);
		}

		// Token: 0x04002C7B RID: 11387
		[SerializeField]
		private TextMeshProUGUI titleTxt;

		// Token: 0x04002C7C RID: 11388
		[SerializeField]
		private Button buttonBlock;

		// Token: 0x04002C7D RID: 11389
		[SerializeField]
		private Button buttonRemove;

		// Token: 0x04002C7E RID: 11390
		private FriendSettingView.ViewData viewData;

		// Token: 0x02000BDA RID: 3034
		public class ViewData
		{
			// Token: 0x04002C7F RID: 11391
			public FriendEntry friendEntry;

			// Token: 0x04002C80 RID: 11392
			public Action onFriendRemoved;

			// Token: 0x04002C81 RID: 11393
			public Action onFriendBlocked;
		}
	}
}
