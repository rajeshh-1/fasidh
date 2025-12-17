using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000BDB RID: 3035
	public class FriendsView : BaseUIView
	{
		// Token: 0x06006D6C RID: 28012 RVA: 0x000E7CB4 File Offset: 0x000E5EB4
		private void Awake()
		{
			GameServerAPI.RegisterStateChangeEvent<FriendsData>(new Action<FriendsData, FriendsData>(this.OnFriendsChanged));
			GameServerAPI.RegisterStateChangeEvent<FriendOnlinesData>(new Action<FriendOnlinesData, FriendOnlinesData>(this.OnFriendOnlinesChanged));
			this.friendScrollSnap.onSelect.RemoveListener(new UnityAction<FriendEntryView>(this.OnSelectFriend));
			this.friendScrollSnap.onSelect.AddListener(new UnityAction<FriendEntryView>(this.OnSelectFriend));
		}

		// Token: 0x06006D6D RID: 28013 RVA: 0x000E7D1B File Offset: 0x000E5F1B
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			GameServerAPI.UnregisterStateChangeEvent<FriendsData>(new Action<FriendsData, FriendsData>(this.OnFriendsChanged));
			GameServerAPI.UnregisterStateChangeEvent<FriendOnlinesData>(new Action<FriendOnlinesData, FriendOnlinesData>(this.OnFriendOnlinesChanged));
		}

		// Token: 0x06006D6E RID: 28014 RVA: 0x000E7D47 File Offset: 0x000E5F47
		private void OnSelectFriend(FriendEntryView view)
		{
			this.friendDetailView.SetInfo(view.friendEntry);
			this.friendDetailView.SafeActive(true);
		}

		// Token: 0x06006D6F RID: 28015 RVA: 0x000E7D66 File Offset: 0x000E5F66
		private void OnEnable()
		{
			this.friendDetailView.SafeActive(false);
			this.RequestReloadFriendData();
		}

		// Token: 0x06006D70 RID: 28016 RVA: 0x000E7D7A File Offset: 0x000E5F7A
		private void OnFriendOnlinesChanged(FriendOnlinesData oldState, FriendOnlinesData newState)
		{
			this.OnFillData();
		}

		// Token: 0x06006D71 RID: 28017 RVA: 0x000E7D82 File Offset: 0x000E5F82
		private void OnFriendsChanged(FriendsData oldState, FriendsData newState)
		{
			this.OnFillData();
			if (this.friendDetailView.friendEntry != null && newState.Find(this.friendDetailView.friendEntry.Id) == null)
			{
				this.friendDetailView.SafeActive(false);
			}
		}

		// Token: 0x06006D72 RID: 28018 RVA: 0x000E7DBB File Offset: 0x000E5FBB
		private void RequestReloadFriendData()
		{
			GameServerAPI.Dispatch(FluxActions.GetFriends(0, 100));
			GameServerAPI.Dispatch(FluxActions.GetFriendsWithState(0, 100));
		}

		// Token: 0x06006D73 RID: 28019 RVA: 0x000E7DD8 File Offset: 0x000E5FD8
		protected override void OnShown()
		{
			base.OnShown();
			this.alertNumber.gameObject.SetActive(false);
			this.OnFillData();
			AddressBookStateCache.QuerySuggestFriends();
			this.bgRect.anchoredPosition = new Vector2(this.hidePosX, this.bgRect.anchoredPosition.y);
			this.bgRect.DOAnchorPosX(this.showPosX, 0.2f, false);
		}

		// Token: 0x06006D74 RID: 28020 RVA: 0x000E7E46 File Offset: 0x000E6046
		public override void Hide()
		{
			this.bgRect.DOAnchorPosX(this.hidePosX, 0.2f, false).OnComplete(delegate
			{
				base.Hide();
			});
		}

		// Token: 0x06006D75 RID: 28021 RVA: 0x000E7E74 File Offset: 0x000E6074
		public void OnAddFriendButtonClicked()
		{
			UnitySingleton<UIManager>.instance.Show("Home/AddFriend", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, true, null);
		}

		// Token: 0x06006D76 RID: 28022 RVA: 0x000E7EA4 File Offset: 0x000E60A4
		public void OnClickPendingRequest()
		{
			UnitySingleton<UIManager>.instance.Show("Home/PendingFriends", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, true, null);
		}

		// Token: 0x06006D77 RID: 28023 RVA: 0x000E7ED4 File Offset: 0x000E60D4
		public void OnClickBlacklist()
		{
			UnitySingleton<UIManager>.instance.Show("Home/Blacklist", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, true, null);
		}

		// Token: 0x06006D78 RID: 28024 RVA: 0x000E7F04 File Offset: 0x000E6104
		private void OnFillData()
		{
			UserResponseData<FriendEntry> friendsState = GameServerAPI.FriendsState;
			FriendOnlinesData friendOnlines = GameServerAPI.FriendOnlines;
			List<FriendEntry> list = new List<FriendEntry>();
			List<FriendEntry> list2 = new List<FriendEntry>();
			foreach (FriendEntry friendEntry in friendsState.Items)
			{
				if (friendEntry.friendStatus == FriendStatus.Pending && !friendEntry.isMyRequest)
				{
					list2.Add(friendEntry);
				}
				else
				{
					list.Add(friendEntry);
				}
			}
			if (list2.Count == 0)
			{
				this.alertNumber.gameObject.SetActive(false);
			}
			else
			{
				this.alertNumber.gameObject.SetActive(true);
				this.alertNumber.numberText.SafeText(list2.Count);
			}
			list.Sort(delegate(FriendEntry x, FriendEntry y)
			{
				RemoteStateData remoteStateData = friendOnlines.Find(x.friendId);
				RemoteStateData remoteStateData2 = friendOnlines.Find(y.friendId);
				if (remoteStateData == null || remoteStateData2 == null)
				{
					if (remoteStateData != null && remoteStateData.isOnline())
					{
						return 1;
					}
					if (remoteStateData2 != null && remoteStateData2.isOnline())
					{
						return -1;
					}
					return string.Compare(x.friendId, y.friendId, StringComparison.Ordinal);
				}
				else
				{
					if (remoteStateData.isOnline() && !remoteStateData2.isOnline())
					{
						return 1;
					}
					if (!remoteStateData.isOnline() && remoteStateData2.isOnline())
					{
						return -1;
					}
					if (remoteStateData.lastTimeOnline > 0L || remoteStateData2.lastTimeOnline > 0L)
					{
						return remoteStateData.lastTimeOnline.CompareTo(remoteStateData2.lastTimeOnline);
					}
					return string.Compare(x.friendId, y.friendId, StringComparison.Ordinal);
				}
			});
			list.Reverse();
			this.noFriendRect.SafeActive(list.Count == 0);
			this.friendScrollSnap.SetData<FriendEntry>(list);
		}

		// Token: 0x04002C82 RID: 11394
		public HomeFriendScroller friendScrollSnap;

		// Token: 0x04002C83 RID: 11395
		public AlertNumberController alertNumber;

		// Token: 0x04002C84 RID: 11396
		public RectTransform bgRect;

		// Token: 0x04002C85 RID: 11397
		public FriendEntryView friendDetailView;

		// Token: 0x04002C86 RID: 11398
		private float hidePosX = 461f;

		// Token: 0x04002C87 RID: 11399
		private float showPosX = 100f;

		// Token: 0x04002C88 RID: 11400
		[SerializeField]
		private RectTransform noFriendRect;
	}
}
