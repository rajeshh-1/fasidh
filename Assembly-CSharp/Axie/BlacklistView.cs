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
	// Token: 0x02000BC7 RID: 3015
	public class BlacklistView : BaseUIView
	{
		// Token: 0x170012AC RID: 4780
		// (get) Token: 0x06006D09 RID: 27913 RVA: 0x000E66E8 File Offset: 0x000E48E8
		private string searchText
		{
			get
			{
				return this.searchKeyInput.text.Trim();
			}
		}

		// Token: 0x06006D0A RID: 27914 RVA: 0x000E66FA File Offset: 0x000E48FA
		private void Awake()
		{
			this.prefabUserView.SafeActive(false);
		}

		// Token: 0x06006D0B RID: 27915 RVA: 0x000E6708 File Offset: 0x000E4908
		protected override void OnShown()
		{
			this.searchKeyInput.text = "";
			this.titleText.SafeText(string.Empty);
			UnitySingleton<UIManager>.instance.ShowLoading("load_blacklist", 6f, null);
			GameServerAPI.Dispatch(FluxActions.GetBlockedUsers(0, 100), delegate(FluxAction action)
			{
				UnitySingleton<UIManager>.instance.HideLoading("load_blacklist");
				if (action.error == null)
				{
					BlacklistView.ResponseData responseData = JsonConvert.DeserializeObject<BlacklistView.ResponseData>(action.response);
					this.caches = (((responseData != null) ? responseData._items : null) ?? new List<BlacklistView.BlockedData>());
				}
				this.titleText.SafeText(I2L.your_blacklist_number.Replace("{number}", this.caches.Count.ToString()));
				this.titleText.SafeActive(this.caches.Count > 0);
				if (this.caches.Count > 0)
				{
					int count = 0;
					UnitySingleton<UIManager>.instance.ShowLoading("load_profile", 6f, null);
					using (List<BlacklistView.BlockedData>.Enumerator enumerator = this.caches.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							BlacklistView.BlockedData data = enumerator.Current;
							AddressBookStateCache.GetProfile(data.blockedID, delegate(IProfileData profileData)
							{
								data.name = profileData.name;
								int count = count;
								count++;
								if (count >= this.caches.Count)
								{
									this.OnSearchChanged();
									UnitySingleton<UIManager>.instance.HideLoading("load_profile");
								}
							});
						}
						return;
					}
				}
				this.OnSearchChanged();
			});
		}

		// Token: 0x06006D0C RID: 27916 RVA: 0x000E6764 File Offset: 0x000E4964
		public void OnSearchChanged()
		{
			string lowercase = this.searchText.ToLower();
			List<BlacklistView.BlockedData> list = lowercase.IsNullOrEmpty() ? this.caches : (from x in this.caches
			where x.name.ToLower().Contains(lowercase)
			select x).ToList<BlacklistView.BlockedData>();
			Utils.ShowCachedViews<BlacklistView.BlockedData, AsyncUserView>(this.prefabUserView, list, this.userViews, delegate(AsyncUserView view, BlacklistView.BlockedData data)
			{
				view.SetInfo(data.blockedID);
				view.onUnblocked = new Action<UserView>(this.OnUnblocked);
			});
			this.goEmptyList.SafeActive(list.Count == 0);
		}

		// Token: 0x06006D0D RID: 27917 RVA: 0x000E67F4 File Offset: 0x000E49F4
		private void OnUnblocked(UserView view)
		{
			AsyncUserView av = (AsyncUserView)view;
			this.caches.RemoveAll((BlacklistView.BlockedData x) => x.blockedID == av.userID);
			this.OnSearchChanged();
		}

		// Token: 0x04002C3A RID: 11322
		public TMP_InputField searchKeyInput;

		// Token: 0x04002C3B RID: 11323
		public TextMeshProUGUI titleText;

		// Token: 0x04002C3C RID: 11324
		public GameObject goEmptyList;

		// Token: 0x04002C3D RID: 11325
		public AsyncUserView prefabUserView;

		// Token: 0x04002C3E RID: 11326
		private readonly List<AsyncUserView> userViews = new List<AsyncUserView>();

		// Token: 0x04002C3F RID: 11327
		private List<BlacklistView.BlockedData> caches = new List<BlacklistView.BlockedData>();

		// Token: 0x02000BC8 RID: 3016
		public class BlockedData
		{
			// Token: 0x04002C40 RID: 11328
			public string blockedID;

			// Token: 0x04002C41 RID: 11329
			public string name;
		}

		// Token: 0x02000BC9 RID: 3017
		public class ResponseData
		{
			// Token: 0x04002C42 RID: 11330
			public List<BlacklistView.BlockedData> _items = new List<BlacklistView.BlockedData>();
		}
	}
}
