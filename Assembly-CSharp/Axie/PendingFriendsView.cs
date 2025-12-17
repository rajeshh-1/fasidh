using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000BDF RID: 3039
	public class PendingFriendsView : BaseUIView
	{
		// Token: 0x06006D88 RID: 28040 RVA: 0x000E8313 File Offset: 0x000E6513
		public virtual void Start()
		{
			GameServerAPI.RegisterStateChangeEvent<FriendsData>(new Action<FriendsData, FriendsData>(this.OnFriendsChanged));
			GameServerAPI.RegisterStateChangeEvent<FriendOnlinesData>(new Action<FriendOnlinesData, FriendOnlinesData>(this.OnFriendOnlinesChanged));
		}

		// Token: 0x06006D89 RID: 28041 RVA: 0x000E8337 File Offset: 0x000E6537
		public virtual void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			GameServerAPI.UnregisterStateChangeEvent<FriendsData>(new Action<FriendsData, FriendsData>(this.OnFriendsChanged));
			GameServerAPI.UnregisterStateChangeEvent<FriendOnlinesData>(new Action<FriendOnlinesData, FriendOnlinesData>(this.OnFriendOnlinesChanged));
		}

		// Token: 0x06006D8A RID: 28042 RVA: 0x000E8363 File Offset: 0x000E6563
		private void OnFriendOnlinesChanged(FriendOnlinesData oldState, FriendOnlinesData newState)
		{
			this.OnFillData();
		}

		// Token: 0x06006D8B RID: 28043 RVA: 0x000E8363 File Offset: 0x000E6563
		private void OnFriendsChanged(FriendsData oldState, FriendsData newState)
		{
			this.OnFillData();
		}

		// Token: 0x06006D8C RID: 28044 RVA: 0x000E8363 File Offset: 0x000E6563
		protected override void OnShown()
		{
			this.OnFillData();
		}

		// Token: 0x06006D8D RID: 28045 RVA: 0x000E836C File Offset: 0x000E656C
		private void OnFillData()
		{
			UserResponseData<FriendEntry> friendsState = GameServerAPI.FriendsState;
			List<FriendEntry> list = new List<FriendEntry>();
			foreach (FriendEntry friendEntry in friendsState.Items)
			{
				if (friendEntry.friendStatus == FriendStatus.Pending && !friendEntry.isMyRequest)
				{
					list.Add(friendEntry);
				}
			}
			this.pendingScroller.SetData<FriendEntry>(list);
			this.buttonRejectAll.SafeInteractable(list.Count > 0);
			this.canvasGroupButtonRejectAll.alpha = ((list.Count > 0) ? 1f : 0.5f);
			this.objectNoRequests.SafeActive(list.Count == 0);
		}

		// Token: 0x06006D8E RID: 28046 RVA: 0x000E8428 File Offset: 0x000E6628
		protected override void OnHided()
		{
			base.OnHided();
			UnityAction unityAction = this.onCloseAction;
			if (unityAction == null)
			{
				return;
			}
			unityAction();
		}

		// Token: 0x06006D8F RID: 28047 RVA: 0x000E8440 File Offset: 0x000E6640
		public void RejectAllFriendRequests()
		{
			string reject_all_friend_requests_message = I2L.reject_all_friend_requests_message;
			UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.warning, reject_all_friend_requests_message, false, delegate(bool ok)
			{
				if (ok)
				{
					GameServerAPI.Dispatch(FluxActions.RejectAllFriendRequests(), new Action<FluxAction>(PendingFriendsView.<RejectAllFriendRequests>g__onResponsed|12_1));
				}
			}, true);
		}

		// Token: 0x06006D91 RID: 28049 RVA: 0x000E8485 File Offset: 0x000E6685
		[CompilerGenerated]
		internal static void <RejectAllFriendRequests>g__onResponsed|12_1(FluxAction action)
		{
			if (action.error != null)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
			}
		}

		// Token: 0x04002C95 RID: 11413
		public PendingRequestScroller pendingScroller;

		// Token: 0x04002C96 RID: 11414
		public UnityAction onCloseAction;

		// Token: 0x04002C97 RID: 11415
		public Button buttonRejectAll;

		// Token: 0x04002C98 RID: 11416
		public CanvasGroup canvasGroupButtonRejectAll;

		// Token: 0x04002C99 RID: 11417
		public GameObject objectNoRequests;
	}
}
