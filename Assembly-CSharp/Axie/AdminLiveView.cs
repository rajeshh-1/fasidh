using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using EasyButtons;
using JetBrains.Annotations;
using Newtonsoft.Json;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000A26 RID: 2598
	public class AdminLiveView : BaseUIView
	{
		// Token: 0x0600645C RID: 25692 RVA: 0x000C9C02 File Offset: 0x000C7E02
		protected override void OnShown()
		{
			this.inputSearch.SetTextWithoutNotify(string.Empty);
			this.Reload();
		}

		// Token: 0x0600645D RID: 25693 RVA: 0x000C9C1C File Offset: 0x000C7E1C
		private void Reload()
		{
			string searchText = this.inputSearch.text.Trim().ToLower();
			if (string.IsNullOrEmpty(searchText))
			{
				this.SetData(AdminService.GetPlayers());
				return;
			}
			List<IProfileData> list = AdminService.GetPlayers().ToList<IProfileData>();
			list.RemoveAll((IProfileData x) => !x.name.ToLower().Contains(searchText));
			this.SetData(list);
		}

		// Token: 0x0600645E RID: 25694 RVA: 0x000C9C88 File Offset: 0x000C7E88
		private void SetData(IEnumerable<IProfileData> list)
		{
			List<IProfileData> list2 = new List<IProfileData>(list);
			list2.Reverse();
			Utils.ShowCachedViews<IProfileData, PlayerProfileView>(this.template, list2, this.views, delegate(PlayerProfileView view, IProfileData data)
			{
				view.SetInfo(data);
				view.onWatch = new UnityAction<PlayerProfileView>(this.OnWatch);
			});
		}

		// Token: 0x0600645F RID: 25695 RVA: 0x000C9CC0 File Offset: 0x000C7EC0
		public void ClearSearch()
		{
			this.inputSearch.text = "";
		}

		// Token: 0x06006460 RID: 25696 RVA: 0x000C9CD4 File Offset: 0x000C7ED4
		public void OnSearchChanged()
		{
			bool flag = this.inputSearch.text.Trim().Length > 0;
			this.buttonClear.SafeActive(flag);
			this.buttonSearch.SafeInteractable(flag);
			this.Reload();
		}

		// Token: 0x06006461 RID: 25697 RVA: 0x000C9D18 File Offset: 0x000C7F18
		public void OnSubmitSearch()
		{
			string searchText = this.inputSearch.text.Trim().ToLower();
			if (string.IsNullOrEmpty(searchText))
			{
				return;
			}
			if (searchText.isUuid())
			{
				GameServerAPI.Dispatch(FluxActions.GetProfile(searchText), delegate(FluxAction action)
				{
					IProfileData profile = GameServerAPI.AddressBookState.GetProfile(searchText);
					AdminLiveView <>4__this = this;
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
			GameServerAPI.Dispatch(FluxActions.SearchUser(searchText, 0, 100), delegate(FluxAction fluxAction)
			{
				UnitySingleton<UIManager>.instance.HideLoading("search");
				if (fluxAction.error == null)
				{
					SearchData searchData = JsonConvert.DeserializeObject<SearchData>(fluxAction.response);
					if (searchData != null)
					{
						List<IProfileData> items = searchData.items;
						Predicate<IProfileData> match;
						if ((match = <>9__2) == null)
						{
							match = (<>9__2 = ((IProfileData x) => x.userID == myId));
						}
						items.RemoveAll(match);
					}
					this.SetData((searchData != null) ? searchData.items : null);
					return;
				}
				this.SetData(new List<IProfileData>());
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, fluxAction.error.errorMessage2L, true, null, true);
			});
		}

		// Token: 0x17001154 RID: 4436
		// (get) Token: 0x06006462 RID: 25698 RVA: 0x000C9DCA File Offset: 0x000C7FCA
		private RemoteStateData stateData
		{
			get
			{
				return this.currentView.stateData;
			}
		}

		// Token: 0x17001155 RID: 4437
		// (get) Token: 0x06006463 RID: 25699 RVA: 0x000C9DD7 File Offset: 0x000C7FD7
		private IProfileData profile
		{
			get
			{
				return this.currentView.profile;
			}
		}

		// Token: 0x06006464 RID: 25700 RVA: 0x000C9DE4 File Offset: 0x000C7FE4
		private void OnWatch(PlayerProfileView view)
		{
			this.currentView = view;
			if (this.profile == null)
			{
				return;
			}
			RemoteStateData stateData = this.stateData;
			if (((stateData != null) ? new bool?(stateData.isInGame()) : null).GetValueOrDefault())
			{
				AdminLiveView.RequestLiveView(this.stateData);
				return;
			}
			base.StartCoroutine("WaitForLiveview");
		}

		// Token: 0x06006465 RID: 25701 RVA: 0x000C9E42 File Offset: 0x000C8042
		public void CancelWait()
		{
			base.StopCoroutine("WaitForLiveview");
			this.loading.SafeActive(false);
		}

		// Token: 0x06006466 RID: 25702 RVA: 0x000C9E5B File Offset: 0x000C805B
		private IEnumerator WaitForLiveview()
		{
			AdminLiveView.<>c__DisplayClass19_0 CS$<>8__locals1 = new AdminLiveView.<>c__DisplayClass19_0();
			CS$<>8__locals1.<>4__this = this;
			this.loading.SafeActive(true);
			WaitForSeconds wait = new WaitForSeconds(3f);
			CS$<>8__locals1.finished = false;
			while (!CS$<>8__locals1.finished)
			{
				AdminLiveView.<>c__DisplayClass19_1 CS$<>8__locals2 = new AdminLiveView.<>c__DisplayClass19_1();
				CS$<>8__locals2.CS$<>8__locals1 = CS$<>8__locals1;
				CS$<>8__locals2.done = false;
				GameServerAPI.Dispatch(FluxActions.GetUserState(this.profile.userID), delegate(FluxAction action)
				{
					CS$<>8__locals2.CS$<>8__locals1.<>4__this.currentView.stateData = JsonConvert.DeserializeObject<RemoteStateData>(action.response, GameDefines.serializerSettings);
					CS$<>8__locals2.CS$<>8__locals1.<>4__this.currentView.Refresh();
					if (CS$<>8__locals2.CS$<>8__locals1.<>4__this.stateData != null && CS$<>8__locals2.CS$<>8__locals1.<>4__this.stateData.isInGame())
					{
						CS$<>8__locals2.CS$<>8__locals1.<>4__this.loading.SafeActive(false);
						AdminLiveView.RequestLiveView(CS$<>8__locals2.CS$<>8__locals1.<>4__this.stateData);
						CS$<>8__locals2.CS$<>8__locals1.finished = true;
					}
					CS$<>8__locals2.done = true;
				});
				yield return new WaitUntil(() => CS$<>8__locals2.done);
				if (CS$<>8__locals2.CS$<>8__locals1.finished)
				{
					yield break;
				}
				yield return wait;
				CS$<>8__locals2 = null;
			}
			yield break;
		}

		// Token: 0x06006467 RID: 25703 RVA: 0x000C9E6C File Offset: 0x000C806C
		private static void RequestLiveView(RemoteStateData friendStateData)
		{
			if (MatchMaker.stateType == "unknown" || MatchMaker.stateType == "idle")
			{
				MatchMaker.WaitForOK(() => UnitySingleton<MatchMaker>.InstanceExists && !UnitySingleton<MatchMaker>.instance.fetching && MatchMaker.stateType == "idle", () => !UnitySingleton<MatchMaker>.InstanceExists, delegate
				{
					MatchMaker.WatchFriend(friendStateData);
				}, 10, null);
				return;
			}
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.invalid_state, true, null, true);
		}

		// Token: 0x06006468 RID: 25704 RVA: 0x000C9F14 File Offset: 0x000C8114
		[Button]
		[UsedImplicitly]
		public void AddById(string streamerId)
		{
			UnitySingleton<UIManager>.instance.ShowLoading(base.viewProperty.Name, -1f, null);
			GameServerAPI.Dispatch(FluxActions.GetProfile(streamerId), delegate(FluxAction action)
			{
				UnitySingleton<UIManager>.instance.HideLoading(this.viewProperty.Name);
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					return;
				}
				IProfileData profile = GameServerAPI.AddressBookState.GetProfile(streamerId);
				if (profile == null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.not_found, true, null, true);
					return;
				}
				AdminService.AddPlayer(new IProfileData[]
				{
					profile
				});
				this.Reload();
			});
		}

		// Token: 0x04002640 RID: 9792
		public TMP_InputField inputSearch;

		// Token: 0x04002641 RID: 9793
		public GameObject loading;

		// Token: 0x04002642 RID: 9794
		public Button buttonClear;

		// Token: 0x04002643 RID: 9795
		public Button buttonSearch;

		// Token: 0x04002644 RID: 9796
		public PlayerProfileView template;

		// Token: 0x04002645 RID: 9797
		private readonly List<PlayerProfileView> views = new List<PlayerProfileView>();

		// Token: 0x04002646 RID: 9798
		private PlayerProfileView currentView;
	}
}
