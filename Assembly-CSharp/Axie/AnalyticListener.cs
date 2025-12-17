using System;
using System.Linq;
using Analytic;
using Axie.Analytic;
using AxieCore.Singleton;
using Core;
using Newtonsoft.Json;
using Origin.State;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020007B9 RID: 1977
	public class AnalyticListener : MonoBehaviour
	{
		// Token: 0x06005B26 RID: 23334 RVA: 0x000A7134 File Offset: 0x000A5334
		private void Awake()
		{
			if (AnalyticListener._instance != null)
			{
				UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			AnalyticListener._instance = this;
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			this._analytics = UnitySingleton<AnalyticManager>.instance;
			this.RegisterUIChanges();
			SignalHub.Bind<OpenUrlSignal>(new Action<OpenUrlSignal>(this.OnOpenUrlSignal));
			SignalHub.Bind<UseStickerSignal>(new Action<UseStickerSignal>(this.OnUseSticker));
			SignalHub.Bind<DrawPileSignal>(new Action<DrawPileSignal>(this.OnDrawPile));
			SignalHub.Bind<BanishPileSignal>(new Action<BanishPileSignal>(this.OnBanishPile));
			SignalHub.Bind<MatchEndedSignal>(new Action<MatchEndedSignal>(this.OnMatchEnded));
			SignalHub.Bind<OpenHistoryViewSignal>(new Action<OpenHistoryViewSignal>(this.OnOpenHistoryView));
			SignalHub.Bind<SurrenderSignal>(new Action<SurrenderSignal>(this.OnSurrendered));
			SignalHub.Bind<ReturnCardSignal>(new Action<ReturnCardSignal>(this.OnReturnCard));
			SignalHub.Bind<ShareLiveViewSignal>(new Action<ShareLiveViewSignal>(this.OnShareLiveView));
			SignalHub.Bind<ChangeAvatarSignal>(new Action<ChangeAvatarSignal>(this.OnChangeAvatar));
			SignalHub.Bind<ChangeBorderSignal>(new Action<ChangeBorderSignal>(this.OnChangeBorder));
			SignalHub.Bind<CraftRuneClickSignal>(new Action<CraftRuneClickSignal>(this.OnCraftRuneClicked));
			SignalHub.Bind<CraftMaxClickSignal>(new Action<CraftMaxClickSignal>(this.OnCraftMaxClicked));
			SignalHub.Bind<DisenchantSignal>(new Action<DisenchantSignal>(this.OnDisenchant));
			SignalHub.Bind<AxieSyncSignal>(new Action<AxieSyncSignal>(this.OnAxieSynced));
			SignalHub.Bind<AxieFilterSignal>(new Action<AxieFilterSignal>(this.OnAxieFiltered));
			SignalHub.Bind<AxieTileSignal>(new Action<AxieTileSignal>(this.OnAxieTile));
			SignalHub.Bind<AxieListSignal>(new Action<AxieListSignal>(this.OnAxieList));
			SignalHub.Bind<AxieSortSignal>(new Action<AxieSortSignal>(this.OnAxieSort));
			SignalHub.Bind<AxieFilterBodyPartAddedSignal>(new Action<AxieFilterBodyPartAddedSignal>(this.OnAxieFilterBodyPartAdded));
			SignalHub.Bind<AxieFilterAddBodyPartSignal>(new Action<AxieFilterAddBodyPartSignal>(this.OnAxieFilterAddBodyPart));
			SignalHub.Bind<AxieFilterCheckStarterSignal>(new Action<AxieFilterCheckStarterSignal>(this.OnAxieFilterCheckStarter));
			SignalHub.Bind<AxieFilterCheckPersonalSignal>(new Action<AxieFilterCheckPersonalSignal>(this.OnAxieFilterCheckPersonal));
			SignalHub.Bind<AxieFilterClearSignal>(new Action<AxieFilterClearSignal>(this.OnAxieFilterClear));
			SignalHub.Bind<AxieFilterPureUpSignal>(new Action<AxieFilterPureUpSignal>(this.OnAxieFilterPureUp));
			SignalHub.Bind<AxieFilterPureDownSignal>(new Action<AxieFilterPureDownSignal>(this.OnAxieFilterPureDown));
			SignalHub.Bind<AxieFilterAddBodyPartBackSignal>(new Action<AxieFilterAddBodyPartBackSignal>(this.OnAxieFilterAddBodyPartBack));
			SignalHub.Bind<UserRegisterSignal>(new Action<UserRegisterSignal>(this.OnUserRegistered));
			SignalHub.Bind<UserLoginSignal>(new Action<UserLoginSignal>(this.OnUserLoggedIn));
			SignalHub.Bind<UserLogoutSignal>(new Action<UserLogoutSignal>(this.OnUserLoggedOut));
			SignalHub.Bind<FriendRequestAcceptSignal>(new Action<FriendRequestAcceptSignal>(this.OnFriendRequestAccepted));
			SignalHub.Bind<FriendRequestCancelSignal>(new Action<FriendRequestCancelSignal>(this.OnFriendRequestCancelled));
			SignalHub.Bind<FriendBlockSignal>(new Action<FriendBlockSignal>(this.OnFriendBlocked));
			SignalHub.Bind<FriendRemoveSignal>(new Action<FriendRemoveSignal>(this.OnFriendRemoved));
			SignalHub.Bind<FriendAddSignal>(new Action<FriendAddSignal>(this.OnFriendAdded));
			SignalHub.Bind<AfkRewardSignal>(new Action<AfkRewardSignal>(this.OnAfkRewarded));
			SignalHub.Bind<InventorySearchSignal>(new Action<InventorySearchSignal>(this.OnInventorySearched));
			SignalHub.Bind<TutorialShowSignal>(new Action<TutorialShowSignal>(this.OnTutorialShown));
			SignalHub.Bind<TutorialPlaySignal>(new Action<TutorialPlaySignal>(this.OnTutorialPlayed));
			SignalHub.Bind<OpponentInfoSignal>(new Action<OpponentInfoSignal>(this.OnOpponentInfo));
			SignalHub.Bind<MatchStartSignal>(new Action<MatchStartSignal>(this.OnMatchStarted));
			SignalHub.Bind<ScreenChangeSignal>(new Action<ScreenChangeSignal>(this.OnScreenChanged));
			SignalHub.Bind<OpenTOSSignal>(new Action<OpenTOSSignal>(this.OnOpenTOS));
			SignalHub.Bind<AppOpenSignal>(new Action<AppOpenSignal>(this.OnAppOpened));
			SignalHub.Bind<AxieShieldSignal>(new Action<AxieShieldSignal>(this.OnAxieShield));
			SignalHub.Bind<AmplitudeTrackingSignal>(new Action<AmplitudeTrackingSignal>(this.OnAmplitudeTracking));
			SignalHub.Bind<InstallAttributionSignal>(new Action<InstallAttributionSignal>(this.OnInstallAttribution));
			SignalHub.Bind<ABTestingStartSignal>(new Action<ABTestingStartSignal>(this.OnABTesting));
			GameServerAPI.RegisterActionResponsedEvent(new GameServerAPI.OnActionEvent(this.OnApiResponsed));
			GameServerAPI.RegisterStateChangeEvent<ProfileData>(new Action<ProfileData, ProfileData>(AnalyticListener.OnProfileDataChanged));
			WebSocketConnector.jsonRequestEvent.AddListener(new UnityAction<RequestJson>(this.OnWebsocketRequest));
		}

		// Token: 0x06005B27 RID: 23335 RVA: 0x000A74E4 File Offset: 0x000A56E4
		private static void OnProfileDataChanged(ProfileData _, ProfileData data)
		{
			if (data == null)
			{
				return;
			}
			string roninAddress = data.roninAddress;
			UserAnalyticData userAnalyticData = Locator<DataSystem>.Instance.Get<UserAnalyticData>(null);
			string roninAddress2 = userAnalyticData.roninAddress;
			if (!string.IsNullOrEmpty(roninAddress))
			{
				if (!string.IsNullOrEmpty(roninAddress))
				{
					if (roninAddress == roninAddress2)
					{
						return;
					}
					AnalyticManager.Log("[am][superfine] wallet link:\n" + roninAddress);
					userAnalyticData.roninAddress = roninAddress;
					userAnalyticData.MarkDirty();
				}
				return;
			}
			if (string.IsNullOrEmpty(roninAddress2))
			{
				return;
			}
			AnalyticManager.Log("[am][superfine] wallet unlink:\n" + roninAddress2);
			userAnalyticData.roninAddress = string.Empty;
			userAnalyticData.MarkDirty();
		}

		// Token: 0x06005B28 RID: 23336 RVA: 0x000A7571 File Offset: 0x000A5771
		private void OnDestroy()
		{
			GameServerAPI.UnregisterActionResponsedEvent(new GameServerAPI.OnActionEvent(this.OnApiResponsed));
			GameServerAPI.UnregisterStateChangeEvent<ProfileData>(new Action<ProfileData, ProfileData>(AnalyticListener.OnProfileDataChanged));
			WebSocketConnector.jsonRequestEvent.RemoveListener(new UnityAction<RequestJson>(this.OnWebsocketRequest));
		}

		// Token: 0x06005B29 RID: 23337 RVA: 0x000A75AC File Offset: 0x000A57AC
		private void OnApiResponsed(FluxAction action)
		{
			Env.Analytic analytic = HttpConstants.Current.analytic;
			if (!analytic.trackApi)
			{
				return;
			}
			if (!analytic.trackApiMethods.Contains(action.method))
			{
				return;
			}
			if (!analytic.trackApiError && action.error != null)
			{
				return;
			}
			foreach (string value in analytic.ignoreApiRoots)
			{
				if (action.url.StartsWith(value))
				{
					return;
				}
			}
			object response = null;
			try
			{
				response = JsonConvert.DeserializeObject(action.response);
			}
			catch (Exception)
			{
			}
			TrackEventData data = new TrackEventData
			{
				action = "api_response",
				action_properties = new
				{
					type = action.GetActionType(),
					url = action.url,
					response = response
				}
			};
			this._analytics.AddEvent(EventTypes.track, data, "api_response", "root");
		}

		// Token: 0x06005B2A RID: 23338 RVA: 0x000A76A4 File Offset: 0x000A58A4
		private void OnWebsocketRequest(IRequest request)
		{
			if (!HttpConstants.Current.analytic.trackWebsocket)
			{
				return;
			}
			RequestJson requestJson = request as RequestJson;
			if (requestJson == null)
			{
				return;
			}
			RequestMessageType messageType = (RequestMessageType)requestJson.messageType;
			if (HttpConstants.Current.analytic.ignoreSocketEvents.Contains(messageType))
			{
				return;
			}
			TrackEventData data = new TrackEventData
			{
				action = "websocket_request",
				action_properties = request
			};
			this._analytics.AddEvent(EventTypes.track, data, "websocket_request", "root");
		}

		// Token: 0x06005B2B RID: 23339 RVA: 0x000A771C File Offset: 0x000A591C
		private void OnDrawPile(DrawPileSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "draw_pile", this.GetRefEventName(signal.isPVE));
		}

		// Token: 0x06005B2C RID: 23340 RVA: 0x000A773C File Offset: 0x000A593C
		private void OnOpenUrlSignal(OpenUrlSignal signal)
		{
			TrackEventData data = new TrackEventData
			{
				action = "open_url",
				action_properties = signal
			};
			this._analytics.AddEvent(EventTypes.track, data, "open_url", "root");
		}

		// Token: 0x06005B2D RID: 23341 RVA: 0x000A7778 File Offset: 0x000A5978
		private void OnUseSticker(UseStickerSignal signal)
		{
			TrackEventData data = new TrackEventData
			{
				action = "use_sticker",
				action_properties = signal
			};
			this._analytics.AddEvent(EventTypes.track, data, "use_sticker", "root");
		}

		// Token: 0x06005B2E RID: 23342 RVA: 0x000A77B4 File Offset: 0x000A59B4
		private void OnBanishPile(BanishPileSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "banish_pile", this.GetRefEventName(signal.isPVE));
		}

		// Token: 0x06005B2F RID: 23343 RVA: 0x000A77D3 File Offset: 0x000A59D3
		private void OnOpenHistoryView(OpenHistoryViewSignal signal)
		{
			this._analytics.AddEvent(EventTypes.screen, new ScreenEventData
			{
				screen = "history"
			}, "history", this.GetRefEventName(signal.isPVE));
		}

		// Token: 0x06005B30 RID: 23344 RVA: 0x000A7802 File Offset: 0x000A5A02
		private void OnSurrendered(SurrenderSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "surrender", this.GetRefEventName(signal.isPVE));
		}

		// Token: 0x06005B31 RID: 23345 RVA: 0x000A7821 File Offset: 0x000A5A21
		private void OnReturnCard(ReturnCardSignal returnCardSignal)
		{
			this._analytics.AddEvent(EventTypes.track, "return_card", null);
		}

		// Token: 0x06005B32 RID: 23346 RVA: 0x000A7835 File Offset: 0x000A5A35
		private void OnShareLiveView(ShareLiveViewSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "share_liveview", this.GetRefEventName(signal.isPVE));
		}

		// Token: 0x06005B33 RID: 23347 RVA: 0x000A7854 File Offset: 0x000A5A54
		private void OnChangeAvatar(ChangeAvatarSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "change_avatar", "avatar");
		}

		// Token: 0x06005B34 RID: 23348 RVA: 0x000A786C File Offset: 0x000A5A6C
		private void OnChangeBorder(ChangeBorderSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "change_border", "avatar");
		}

		// Token: 0x06005B35 RID: 23349 RVA: 0x000A7884 File Offset: 0x000A5A84
		private void OnCraftRuneClicked(CraftRuneClickSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "craft", "lobby_craft");
		}

		// Token: 0x06005B36 RID: 23350 RVA: 0x000A789C File Offset: 0x000A5A9C
		private void OnCraftMaxClicked(CraftMaxClickSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "max", "lobby_craft");
		}

		// Token: 0x06005B37 RID: 23351 RVA: 0x000A78B4 File Offset: 0x000A5AB4
		private void OnDisenchant(DisenchantSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "disenchent", "lobby_craft");
		}

		// Token: 0x06005B38 RID: 23352 RVA: 0x000A78CC File Offset: 0x000A5ACC
		private void OnAxieSynced(AxieSyncSignal signal)
		{
			AxieSyncEventData data = new AxieSyncEventData(signal.roninAddress);
			this._analytics.AddEvent(EventTypes.track, data, "axie_sync", "lobby_axie");
		}

		// Token: 0x06005B39 RID: 23353 RVA: 0x000A78FC File Offset: 0x000A5AFC
		private void OnAxieFiltered(AxieFilterSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "axie_filter", "lobby_axie");
		}

		// Token: 0x06005B3A RID: 23354 RVA: 0x000A7914 File Offset: 0x000A5B14
		private void OnAxieTile(AxieTileSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "axie_icon", "lobby_axie");
		}

		// Token: 0x06005B3B RID: 23355 RVA: 0x000A792C File Offset: 0x000A5B2C
		private void OnAxieList(AxieListSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "axie_list", "lobby_axie");
		}

		// Token: 0x06005B3C RID: 23356 RVA: 0x000A7944 File Offset: 0x000A5B44
		private void OnAxieSort(AxieSortSignal signal)
		{
			AxieSortMode sortMode = signal.sortMode;
			string text;
			if (sortMode != AxieSortMode.Level)
			{
				if (sortMode == AxieSortMode.ID)
				{
					text = "axie_sort_id";
				}
				else
				{
					text = "axie_sort_level";
				}
			}
			else
			{
				text = "axie_sort_level";
			}
			string eventName = text;
			this._analytics.AddEvent(EventTypes.track, eventName, "lobby_axie");
		}

		// Token: 0x06005B3D RID: 23357 RVA: 0x000A7989 File Offset: 0x000A5B89
		private void OnAxieFilterBodyPartAdded(AxieFilterBodyPartAddedSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "axie_filter_add_body_part_added", "axie_filter");
		}

		// Token: 0x06005B3E RID: 23358 RVA: 0x000A79A1 File Offset: 0x000A5BA1
		private void OnAxieFilterAddBodyPart(AxieFilterAddBodyPartSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "axie_filter_add_body_part", "axie_filter");
		}

		// Token: 0x06005B3F RID: 23359 RVA: 0x000A79B9 File Offset: 0x000A5BB9
		private void OnAxieFilterCheckStarter(AxieFilterCheckStarterSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "axie_filter_check_starter_axies", "axie_filter");
		}

		// Token: 0x06005B40 RID: 23360 RVA: 0x000A79D1 File Offset: 0x000A5BD1
		private void OnAxieFilterCheckPersonal(AxieFilterCheckPersonalSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "axie_filter_check_personal_axies", "axie_filter");
		}

		// Token: 0x06005B41 RID: 23361 RVA: 0x000A79E9 File Offset: 0x000A5BE9
		private void OnAxieFilterClear(AxieFilterClearSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "axie_filter_clear", "axie_filter");
		}

		// Token: 0x06005B42 RID: 23362 RVA: 0x000A7A01 File Offset: 0x000A5C01
		private void OnAxieFilterPureUp(AxieFilterPureUpSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "axie_filter_pure_up", "axie_filter");
		}

		// Token: 0x06005B43 RID: 23363 RVA: 0x000A7A19 File Offset: 0x000A5C19
		private void OnAxieFilterPureDown(AxieFilterPureDownSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "axie_filter_pure_down", "axie_filter");
		}

		// Token: 0x06005B44 RID: 23364 RVA: 0x000A7A31 File Offset: 0x000A5C31
		private void OnAxieFilterAddBodyPartBack(AxieFilterAddBodyPartBackSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "axie_filter_add_body_part_back", "axie_filter_add_body_part");
		}

		// Token: 0x06005B45 RID: 23365 RVA: 0x000A7A49 File Offset: 0x000A5C49
		private void OnAppOpened(AppOpenSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "open_app", "root");
		}

		// Token: 0x06005B46 RID: 23366 RVA: 0x000A7A64 File Offset: 0x000A5C64
		private void OnAxieShield(AxieShieldSignal signal)
		{
			if (Application.isEditor || Application.platform != RuntimePlatform.WindowsPlayer)
			{
				return;
			}
			try
			{
				AxieShield.DeviceFingerprintV1 finger = default(AxieShield.DeviceFingerprintV1);
				AxieShield.GetDeviceFingerprintDataV1(ref finger);
				AxieShieldEventData data = new AxieShieldEventData(finger);
				this._analytics.AddEvent(EventTypes.track, data, AnalyticEvents.AxieShield, string.Empty);
			}
			catch (Exception arg)
			{
				Debug.LogError(string.Format("Shield failed: {0}", arg));
			}
		}

		// Token: 0x06005B47 RID: 23367 RVA: 0x000072EE File Offset: 0x000054EE
		private void OnUserRegistered(UserRegisterSignal signal)
		{
		}

		// Token: 0x06005B48 RID: 23368 RVA: 0x000A7AD8 File Offset: 0x000A5CD8
		private void OnUserLoggedIn(UserLoginSignal signal)
		{
			AnalyticListener.OnProfileDataChanged(GameServerAPI.ProfileState, GameServerAPI.ProfileState);
			UserLoginEventData data = new UserLoginEventData(signal);
			this._analytics.userId = signal.userId;
			this._analytics.AddEvent(EventTypes.identify, data, "login", "root");
		}

		// Token: 0x06005B49 RID: 23369 RVA: 0x000A7B23 File Offset: 0x000A5D23
		private void OnUserLoggedOut(UserLogoutSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "logout", "lobby_settings");
		}

		// Token: 0x06005B4A RID: 23370 RVA: 0x000A7B3B File Offset: 0x000A5D3B
		private void OnFriendRequestAccepted(FriendRequestAcceptSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "friend_request_accepted", "lobby_friends");
		}

		// Token: 0x06005B4B RID: 23371 RVA: 0x000A7B53 File Offset: 0x000A5D53
		private void OnFriendRequestCancelled(FriendRequestCancelSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "friend_request_cancelled", "lobby_friends");
		}

		// Token: 0x06005B4C RID: 23372 RVA: 0x000A7B6B File Offset: 0x000A5D6B
		private void OnFriendBlocked(FriendBlockSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "block_friend", "lobby_friends");
		}

		// Token: 0x06005B4D RID: 23373 RVA: 0x000A7B83 File Offset: 0x000A5D83
		private void OnFriendRemoved(FriendRemoveSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "remove_friend", "lobby_friends");
		}

		// Token: 0x06005B4E RID: 23374 RVA: 0x000A7B9B File Offset: 0x000A5D9B
		private void OnFriendAdded(FriendAddSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "add_friend", "lobby_friends");
		}

		// Token: 0x06005B4F RID: 23375 RVA: 0x000A7BB3 File Offset: 0x000A5DB3
		private void OnScreenChanged(ScreenChangeSignal signal)
		{
			this._analytics.AddEvent(EventTypes.screen, new ScreenEventData
			{
				screen = signal.currentScreen
			}, signal.currentScreen, signal.lastScreen);
		}

		// Token: 0x06005B50 RID: 23376 RVA: 0x000A7BDE File Offset: 0x000A5DDE
		private void OnAfkRewarded(AfkRewardSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "afk_reward", "lobby_adventure");
		}

		// Token: 0x06005B51 RID: 23377 RVA: 0x000A7BF6 File Offset: 0x000A5DF6
		private void OnOpenTOS(OpenTOSSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "tos", "lobby_settings");
		}

		// Token: 0x06005B52 RID: 23378 RVA: 0x000A7C0E File Offset: 0x000A5E0E
		private void OnInventorySearched(InventorySearchSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "inventory_search", "lobby_inventory");
		}

		// Token: 0x06005B53 RID: 23379 RVA: 0x000A7C28 File Offset: 0x000A5E28
		private void OnTutorialShown(TutorialShowSignal signal)
		{
			AnalyticEventDataTutorial data = new AnalyticEventDataTutorial(signal.info.id, AnalyticEnums.ETutorialAction.show);
			this._analytics.AddEvent(EventTypes.track, data, "tutorial", "login");
		}

		// Token: 0x06005B54 RID: 23380 RVA: 0x000A7C60 File Offset: 0x000A5E60
		private void OnTutorialPlayed(TutorialPlaySignal signal)
		{
			AnalyticEnums.ETutorialAction action = signal.isPlay ? AnalyticEnums.ETutorialAction.play : AnalyticEnums.ETutorialAction.skip;
			AnalyticEventDataTutorial data = new AnalyticEventDataTutorial(signal.info.id, action);
			this._analytics.AddEvent(EventTypes.track, data, "tutorial", "login");
		}

		// Token: 0x06005B55 RID: 23381 RVA: 0x000A7CA4 File Offset: 0x000A5EA4
		private void OnOpponentInfo(OpponentInfoSignal signal)
		{
			string refEventName = signal.isPVE ? "stage" : "match_start";
			AnalyticEventDataOpponentInfo data = new AnalyticEventDataOpponentInfo("axie_id/" + signal.fighterName);
			this._analytics.AddEvent(EventTypes.track, data, "opponent_info", refEventName);
		}

		// Token: 0x06005B56 RID: 23382 RVA: 0x000A7CF0 File Offset: 0x000A5EF0
		private void OnMatchStarted(MatchStartSignal signal)
		{
			if (signal.battleInfo.battleType == "pve")
			{
				AnalyticEventDataStage data = new AnalyticEventDataStage((int)signal.battleInfo.battleState.PveNodeId.ValueOrDefault, AnalyticEnums.EStageStatus.start);
				this._analytics.AddEvent(EventTypes.track, data, "stage", "lobby_adventure");
				return;
			}
			AnalyticEventDataMatchStart data2 = new AnalyticEventDataMatchStart(signal.battleInfo.battleType);
			this._analytics.AddEvent(EventTypes.track, data2, "match_start", "queue");
		}

		// Token: 0x06005B57 RID: 23383 RVA: 0x000A7D70 File Offset: 0x000A5F70
		private void OnMatchEnded(MatchEndedSignal signal)
		{
			if (signal.battleInfo.battleType == "pve")
			{
				AnalyticEventDataStage data = new AnalyticEventDataStage((int)signal.battleInfo.battleState.PveNodeId.ValueOrDefault, AnalyticEnums.EStageStatus.end);
				this._analytics.AddEvent(EventTypes.track, data, "stage", string.Empty);
				return;
			}
			BattleState battleState = signal.battleInfo.battleState;
			int myIndex = battleState.myIndex;
			if (battleState.Players[myIndex].Afk)
			{
				this._analytics.AddEvent(EventTypes.track, "afk_lost", "match_start");
			}
			this._analytics.AddEvent(EventTypes.track, "match_ended", "match_start");
		}

		// Token: 0x06005B58 RID: 23384 RVA: 0x000A7E18 File Offset: 0x000A6018
		public void OnAmplitudeTracking(AmplitudeTrackingSignal signal)
		{
			this._analytics.AddEvent(EventTypes.track, "amplitude_" + signal.eventName, "root");
		}

		// Token: 0x06005B59 RID: 23385 RVA: 0x000A7E3C File Offset: 0x000A603C
		private void OnInstallAttribution(InstallAttributionSignal signal)
		{
			TrackEventData trackEventData = new TrackEventData
			{
				action = "install_attribution",
				action_properties = signal.data
			};
			this._analytics.AddEvent(EventTypes.track, trackEventData, trackEventData.action, "root");
		}

		// Token: 0x06005B5A RID: 23386 RVA: 0x000A7E80 File Offset: 0x000A6080
		public void OnABTesting(ABTestingStartSignal signal)
		{
			ABTestingEventData abtestingEventData = new ABTestingEventData(signal.feature, signal.scenarioId);
			this._analytics.AddEvent(EventTypes.track, abtestingEventData, abtestingEventData.action, "root");
		}

		// Token: 0x06005B5B RID: 23387 RVA: 0x000A7EB7 File Offset: 0x000A60B7
		private string GetRefEventName(bool isPVE)
		{
			if (!isPVE)
			{
				return "match_start";
			}
			return "stage";
		}

		// Token: 0x06005B5C RID: 23388 RVA: 0x000A7EC7 File Offset: 0x000A60C7
		private void RegisterUIChanges()
		{
			if (!HttpConstants.Current.analytic.logButtonClick)
			{
				return;
			}
			UIManager.onUIChanged.AddListener(new UnityAction<BaseLayerView, BaseUIView>(AnalyticListener.OnUIChanged));
			SceneManager.sceneLoaded += AnalyticListener.SceneManagerOnsceneLoaded;
		}

		// Token: 0x06005B5D RID: 23389 RVA: 0x000A7F04 File Offset: 0x000A6104
		private static void SceneManagerOnsceneLoaded(Scene arg0, LoadSceneMode arg1)
		{
			GameObject[] rootGameObjects = arg0.GetRootGameObjects();
			for (int i = 0; i < rootGameObjects.Length; i++)
			{
				AnalyticListener.AddAnalyticClickable(rootGameObjects[i]);
			}
		}

		// Token: 0x06005B5E RID: 23390 RVA: 0x000A7F2F File Offset: 0x000A612F
		private static void OnUIChanged(BaseLayerView arg0, BaseUIView arg1)
		{
			AnalyticListener.AddAnalyticClickable(arg1.gameObject);
		}

		// Token: 0x06005B5F RID: 23391 RVA: 0x000A7F3C File Offset: 0x000A613C
		private static void AddAnalyticClickable(GameObject go)
		{
			if (!HttpConstants.Current.analytic.logButtonClick)
			{
				return;
			}
			foreach (GameObject gameObject in (from x in go.GetComponentsInChildren<Selectable>(true)
			select x.gameObject).Distinct<GameObject>())
			{
				if (gameObject.GetComponent<AnalyticUIBehaviour>() == null)
				{
					gameObject.gameObject.AddComponent<AnalyticUIBehaviour>();
				}
			}
		}

		// Token: 0x04001C0E RID: 7182
		private static AnalyticListener _instance;

		// Token: 0x04001C0F RID: 7183
		private AnalyticManager _analytics;
	}
}
