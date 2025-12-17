using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Newtonsoft.Json;
using TMPro;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000BC1 RID: 3009
	public class AddFriendView : BaseUIView
	{
		// Token: 0x170012AB RID: 4779
		// (get) Token: 0x06006CF3 RID: 27891 RVA: 0x000E6315 File Offset: 0x000E4515
		private string searchText
		{
			get
			{
				return this.searchKeyInput.text.Trim();
			}
		}

		// Token: 0x06006CF4 RID: 27892 RVA: 0x000E6327 File Offset: 0x000E4527
		private void OnEnable()
		{
			this._searchInterval = HttpConstants.Current.common.searchFriendInterval;
			this._lastInputTime = Time.realtimeSinceStartup;
		}

		// Token: 0x06006CF5 RID: 27893 RVA: 0x000E6349 File Offset: 0x000E4549
		protected override void OnShown()
		{
			this.searchKeyInput.text = "";
			this.txtNoUserFound.SafeActive(false);
		}

		// Token: 0x06006CF6 RID: 27894 RVA: 0x000E6368 File Offset: 0x000E4568
		private void Update()
		{
			if (this._searchInterval > 0f && Time.realtimeSinceStartup - this._lastInputTime > this._searchInterval)
			{
				this._lastInputTime = Time.realtimeSinceStartup;
				if (!this._lastInputText.Equals(this.searchText, StringComparison.OrdinalIgnoreCase))
				{
					this._lastInputText = this.searchText;
					this.OnSubmitSearch();
				}
			}
		}

		// Token: 0x06006CF7 RID: 27895 RVA: 0x000E63C8 File Offset: 0x000E45C8
		public void OnSubmitSearch()
		{
			if (this.searchText.IsNullOrEmpty())
			{
				return;
			}
			if (this.searchText.isUuid())
			{
				GameServerAPI.Dispatch(FluxActions.GetProfile(this.searchText), delegate(FluxAction action)
				{
					IProfileData profile = GameServerAPI.AddressBookState.GetProfile(this.searchText);
					AddFriendView <>4__this = this;
					List<IProfileData> data;
					if (profile == null)
					{
						data = new List<IProfileData>();
					}
					else
					{
						(data = new List<IProfileData>()).Add(profile);
					}
					<>4__this.SetData(data);
				});
				return;
			}
			string myId = GameServerAPI.LoginState.userID;
			UnitySingleton<UIManager>.instance.ShowLoading("search", 6f, null);
			Predicate<IProfileData> <>9__2;
			GameServerAPI.Dispatch(FluxActions.SearchUser(this.searchText, 0, 100), delegate(FluxAction fluxAction)
			{
				UnitySingleton<UIManager>.instance.HideLoading("search");
				if (fluxAction.error == null)
				{
					SearchData searchData = JsonConvert.DeserializeObject<SearchData>(fluxAction.response);
					List<IProfileData> items = searchData.items;
					Predicate<IProfileData> match;
					if ((match = <>9__2) == null)
					{
						match = (<>9__2 = ((IProfileData x) => x.userID == myId));
					}
					items.RemoveAll(match);
					this.SetData(searchData.items);
					return;
				}
				this.SetData(new List<IProfileData>());
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, fluxAction.error.errorMessage2L, true, null, true);
			});
		}

		// Token: 0x06006CF8 RID: 27896 RVA: 0x000E645F File Offset: 0x000E465F
		public void OnSearchChanged()
		{
			this._lastInputTime = Time.realtimeSinceStartup;
		}

		// Token: 0x06006CF9 RID: 27897 RVA: 0x000E646C File Offset: 0x000E466C
		private void SetData(List<RankProfileData> list)
		{
			this.SetData(list.Cast<IProfileData>().ToList<IProfileData>());
		}

		// Token: 0x06006CFA RID: 27898 RVA: 0x000E6480 File Offset: 0x000E4680
		private void SetData(List<IProfileData> list)
		{
			string userID = GameServerAPI.LoginState.userID;
			list.RemoveAll((IProfileData x) => x.userID == userID);
			using (IEnumerator<FriendEntry> enumerator = GameServerAPI.FriendsState.Items.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					FriendEntry friend = enumerator.Current;
					list.RemoveAll((IProfileData x) => x.userID == friend.friendId);
				}
				goto IL_82;
			}
			IL_74:
			list.RemoveAt(list.Count - 1);
			IL_82:
			if (list.Count <= 30)
			{
				Utils.ShowCachedViews<IProfileData, UserView>(this.prefab, list, this.userViews, delegate(UserView view, IProfileData data)
				{
					view.SetInfo(data);
				});
				this.txtNoUserFound.SafeActive(list.Count <= 0);
				return;
			}
			goto IL_74;
		}

		// Token: 0x04002C2B RID: 11307
		public UserView prefab;

		// Token: 0x04002C2C RID: 11308
		public TMP_InputField searchKeyInput;

		// Token: 0x04002C2D RID: 11309
		public TMP_Text txtNoUserFound;

		// Token: 0x04002C2E RID: 11310
		private readonly List<UserView> userViews = new List<UserView>();

		// Token: 0x04002C2F RID: 11311
		private float _searchInterval;

		// Token: 0x04002C30 RID: 11312
		private float _lastInputTime;

		// Token: 0x04002C31 RID: 11313
		private string _lastInputText = "";
	}
}
