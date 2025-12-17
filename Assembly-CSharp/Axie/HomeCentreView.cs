using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Axie.Notice;
using Axie.Toast.Core;
using Axie.Tutorial;
using AxieCore.Singleton;
using Core;
using EasyButtons;
using Home.RoguelikePVE;
using JetBrains.Annotations;
using Newtonsoft.Json;
using Spine.Unity;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000BFB RID: 3067
	public class HomeCentreView : BaseUIView
	{
		// Token: 0x06006E1C RID: 28188 RVA: 0x000EA280 File Offset: 0x000E8480
		private void UpdateBlessings()
		{
			if (!HttpConstants.Current.common.enableBlessings)
			{
				return;
			}
			if (HomeCentreView.lastTimeLoadBlessings < 0f)
			{
				HomeCentreView.lastTimeLoadBlessings = Time.realtimeSinceStartup;
				return;
			}
			if (Time.realtimeSinceStartup - HomeCentreView.lastTimeLoadBlessings < (float)HttpConstants.Current.common.loadBlessingsInterval)
			{
				return;
			}
			HomeCentreView.lastTimeLoadBlessings = Time.realtimeSinceStartup;
			new LoadBlessingData().Start();
		}

		// Token: 0x06006E1D RID: 28189 RVA: 0x000EA2E8 File Offset: 0x000E84E8
		private void Awake()
		{
			GameServerAPI.RegisterStateChangeEvent<FriendsData>(new Action<FriendsData, FriendsData>(this.OnFriendsChanged));
			GameServerAPI.RegisterStateChangeEvent<FriendOnlinesData>(new Action<FriendOnlinesData, FriendOnlinesData>(this.OnFriendOnlinesChanged));
			GameServerAPI.RegisterStateChangeEvent<TeamsData>(new Action<TeamsData, TeamsData>(this.OnTeamsChanged));
			GameServerAPI.RegisterStateChangeEvent<ClientData>(new Action<ClientData, ClientData>(this.OnUserCommonChanged));
			CommonData.OnMainTeamChange += delegate(int _)
			{
				this.RequestShowMainTeam();
			};
			this.panelPlay.SafeActive(false);
			this.btnLevelProgression.SafeActive(false);
		}

		// Token: 0x06006E1E RID: 28190 RVA: 0x000EA364 File Offset: 0x000E8564
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			GameServerAPI.UnregisterStateChangeEvent<FriendsData>(new Action<FriendsData, FriendsData>(this.OnFriendsChanged));
			GameServerAPI.UnregisterStateChangeEvent<FriendOnlinesData>(new Action<FriendOnlinesData, FriendOnlinesData>(this.OnFriendOnlinesChanged));
			GameServerAPI.UnregisterStateChangeEvent<TeamsData>(new Action<TeamsData, TeamsData>(this.OnTeamsChanged));
			GameServerAPI.UnregisterStateChangeEvent<ClientData>(new Action<ClientData, ClientData>(this.OnUserCommonChanged));
			CommonData.OnMainTeamChange -= delegate(int _)
			{
				this.RequestShowMainTeam();
			};
		}

		// Token: 0x06006E1F RID: 28191 RVA: 0x000EA3CE File Offset: 0x000E85CE
		private void Start()
		{
			HomeCentreView.RequestReloadFriendData();
			this.RequestReloadMailsData();
			this.SetupBackground();
			this.RequestShowMainTeam();
			ToastManager.Unlock();
			base.StartCoroutine(this.CheckExpiredAvatar());
			this.RequestRoguelikeLevel();
		}

		// Token: 0x06006E20 RID: 28192 RVA: 0x000EA3FF File Offset: 0x000E85FF
		private void OnTeamsChanged(TeamsData _, TeamsData __)
		{
			this.RequestShowMainTeam();
		}

		// Token: 0x06006E21 RID: 28193 RVA: 0x000EA408 File Offset: 0x000E8608
		private void OnUserCommonChanged(ClientData arg1, ClientData arg2)
		{
			if (arg2 == null)
			{
				return;
			}
			bool flag;
			if (arg1 == null)
			{
				flag = (null != null);
			}
			else
			{
				ClientData.Data data = arg1.data;
				flag = (((data != null) ? data.common : null) != null);
			}
			if (!flag || arg2.data.common.CurrentTeam != arg1.data.common.CurrentTeam)
			{
				this.RequestShowMainTeam();
			}
			this.SetupEsport();
		}

		// Token: 0x06006E22 RID: 28194 RVA: 0x000EA461 File Offset: 0x000E8661
		private void Update()
		{
			this.UpdateFriends();
			this.UpdateMails();
			this.UpdateBlessings();
			HomeCentreView.UpdateShops();
		}

		// Token: 0x06006E23 RID: 28195 RVA: 0x000EA47C File Offset: 0x000E867C
		protected override void OnShown()
		{
			base.OnShown();
			this.SetupEsport();
			this.UpdateFriendTab();
			this.CheckNews();
			this.buttonAppDotAxie.SafeActive(HttpConstants.Current.appDotAxie.enable);
			this.btnLevelProgression.SafeActive(HttpConstants.Current.common.enableLevelProgression);
			JugglingConfirmPopup.TryToShow(null);
		}

		// Token: 0x06006E24 RID: 28196 RVA: 0x000EA4DC File Offset: 0x000E86DC
		private void SetupBackground()
		{
			HomeCentreView.<SetupBackground>d__16 <SetupBackground>d__;
			<SetupBackground>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<SetupBackground>d__.<>4__this = this;
			<SetupBackground>d__.<>1__state = -1;
			<SetupBackground>d__.<>t__builder.Start<HomeCentreView.<SetupBackground>d__16>(ref <SetupBackground>d__);
		}

		// Token: 0x06006E25 RID: 28197 RVA: 0x000EA514 File Offset: 0x000E8714
		[UsedImplicitly]
		public void OnInventoryClicked()
		{
			UnitySingleton<UIManager>.instance.Show("Home/Inventory", LayerType.Panel, ViewTransitionType.Active, null, null, LayerQueueType.FreezeAllOthers, "", 0f, false, delegate(IBaseUIView view)
			{
				SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_home", "lobby_inventory"));
			});
			SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_inventory", "lobby_home"));
		}

		// Token: 0x06006E26 RID: 28198 RVA: 0x000EA574 File Offset: 0x000E8774
		[Button]
		public void OnClickLevelProgression()
		{
			UnitySingleton<UIManager>.instance.Show("NewUI/LevelProgression", LayerType.Panel, ViewTransitionType.Active, null, null, LayerQueueType.FreezeAllOthers, "", 0f, false, null);
		}

		// Token: 0x06006E27 RID: 28199 RVA: 0x000EA5A1 File Offset: 0x000E87A1
		public void OnPlayButtonClicked()
		{
			if (HttpConstants.Current.common.lockRoguelike)
			{
				this.OnPvPButtonClick();
				return;
			}
			this.ShowPlayPopup();
		}

		// Token: 0x06006E28 RID: 28200 RVA: 0x000EA5C4 File Offset: 0x000E87C4
		public void OnClick_Roguelike()
		{
			PlayerStats.PveBattleStats pveBattleStats = GameServerAPI.PlayerStats.pveBattleStats;
			RoguelikeData roguelikeData = Locators.RoguelikeData;
			int num = RoguelikeData.UNVALID_NODE_ID;
			int level = 1;
			int lastPlayedUniqueId = RoguelikeData.LastPlayedUniqueId;
			if (RoguelikeData.IsValidBattleStats(pveBattleStats))
			{
				num = pveBattleStats.pveStage;
				level = pveBattleStats.level;
			}
			int roguelikeTeamId = RoguelikeData.RoguelikeTeamId;
			TeamData roguelikeTeamData = RoguelikeData.RoguelikeTeamData;
			object mapData = roguelikeData.GetMapData(level);
			bool flag = roguelikeTeamData != null && roguelikeTeamData.fighters.Count == 3;
			if ((mapData != null & (num > 0 || lastPlayedUniqueId > 0)) && flag)
			{
				RoguelikeMap.ShowPopup(level, num);
				return;
			}
			RoguelikeData.SetLastPlayedUniqueId(RoguelikeData.UNVALID_NODE_ID);
			RoguelikeLobby.ShowPopup();
			if (roguelikeTeamId > 0 && !flag)
			{
				ClientData.CommonData.roguelikeTeamId = 0;
				ClientData.Save(null);
				RoguelikeAbandoned.ShowPopup();
			}
		}

		// Token: 0x06006E29 RID: 28201 RVA: 0x000EA67C File Offset: 0x000E887C
		public void ShowPlayPopup()
		{
			RemoteStateData remoteState = UnitySingleton<MatchMaker>.instance.remoteState;
			if (remoteState.ban != null && remoteState.ban.banStatus && remoteState.ban.banUntil > DateTime.UtcNow.ToUnixTimeS())
			{
				DateTime dateTime = remoteState.ban.banUntil.FromUnixTimeSLocal();
				string message = I2L.you_were_banned_until.Replace("{time}", dateTime.ToString("dddd, dd MMMM yyyy HH:mm:ss"));
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, message, true, null, true);
				return;
			}
			if (GameServerAPI.TeamsState.Find(ClientData.CommonData.CurrentTeam) == null)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.no_team_to_play, true, null, true);
				return;
			}
			this.panelPlay.SafeActive(true);
			SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_play", "lobby_home"));
		}

		// Token: 0x06006E2A RID: 28202 RVA: 0x000EA751 File Offset: 0x000E8951
		public void OnClosePlay()
		{
			this.panelPlay.SafeActive(false);
		}

		// Token: 0x06006E2B RID: 28203 RVA: 0x000EA760 File Offset: 0x000E8960
		[UsedImplicitly]
		public void StartTutorialFromReplay(string data)
		{
			string battleType = data.Split(',', StringSplitOptions.None)[0];
			string fileReplay = data.Split(',', StringSplitOptions.None)[1];
			TutorialManager.StartTutorialFromReplay(battleType, fileReplay);
		}

		// Token: 0x06006E2C RID: 28204 RVA: 0x000EA78A File Offset: 0x000E898A
		[UsedImplicitly]
		public void TrackTutorial(string id)
		{
			TutorialManager.TrackTutorial(id);
		}

		// Token: 0x06006E2D RID: 28205 RVA: 0x000EA792 File Offset: 0x000E8992
		public void OnPvEButtonClicked()
		{
			this.panelPlay.SafeActive(false);
			this.OnClick_Roguelike();
		}

		// Token: 0x06006E2E RID: 28206 RVA: 0x000EA7A8 File Offset: 0x000E89A8
		public void OnPvPButtonClick()
		{
			this.panelPlay.SafeActive(false);
			UnitySingleton<UIManager>.instance.ShowPanel("PvP/PvPLobby", null, delegate(IBaseUIView _)
			{
				SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_home", "lobby_arena"));
			}, null);
			SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_arena", "lobby_play"));
		}

		// Token: 0x06006E2F RID: 28207 RVA: 0x000EA805 File Offset: 0x000E8A05
		[UsedImplicitly]
		public void OnClickCollections()
		{
			UnitySingleton<UIManager>.instance.ShowPanel(HomeCentreView.collectionView, null, null, null);
			SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_collection", "lobby_home"));
		}

		// Token: 0x06006E30 RID: 28208 RVA: 0x000EA830 File Offset: 0x000E8A30
		[UsedImplicitly]
		public void OnMyAxiesButtonClicked()
		{
			UIManager instance = UnitySingleton<UIManager>.instance;
			string viewName = "NewUI/MyAxies";
			MyAxiesView.ViewData viewData = new MyAxiesView.ViewData();
			viewData.onSelectAxie = new Action<MyAxiesView, AxieData>(this.OnAxieSelected);
			instance.ShowPanel(viewName, viewData, delegate(IBaseUIView _)
			{
				SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_home", "lobby_axie"));
			}, null);
			SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_axie", "lobby_home"));
		}

		// Token: 0x06006E31 RID: 28209 RVA: 0x000EA897 File Offset: 0x000E8A97
		private void OnAxieSelected(MyAxiesView _, AxieData axieData)
		{
			UnitySingleton<UIManager>.instance.ShowPanel("NewUI/AxieProfile", new AxieProfileView.ViewData
			{
				axieData = axieData
			}, null, null);
		}

		// Token: 0x06006E32 RID: 28210 RVA: 0x000EA8B8 File Offset: 0x000E8AB8
		[UsedImplicitly]
		public void OnMyTeamsButtonClicked()
		{
			UnitySingleton<UIManager>.instance.ShowPanel("NewUI/MyTeam", null, delegate(IBaseUIView view)
			{
				SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_home", "lobby_team"));
			}, null);
			SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_team", "lobby_home"));
			SignalHub.Emit<HomeButtonAxieClick>(new HomeButtonAxieClick());
		}

		// Token: 0x06006E33 RID: 28211 RVA: 0x000EA914 File Offset: 0x000E8B14
		public void OnSettingButtonClicked()
		{
			UIManager instance = UnitySingleton<UIManager>.instance;
			string viewName = "Home/HomeSetting";
			HomeSettingView.ViewData viewData = new HomeSettingView.ViewData();
			viewData.isInBattle = false;
			instance.ShowPanel(viewName, viewData, delegate(IBaseUIView _)
			{
				SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_home", "lobby_settings"));
			}, null);
			SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_settings", "lobby_home"));
		}

		// Token: 0x06006E34 RID: 28212 RVA: 0x000EA970 File Offset: 0x000E8B70
		public void OnMailBoxClicked()
		{
			UnitySingleton<UIManager>.instance.Show("Home/MailBox", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
			SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_mail", "lobby_home"));
		}

		// Token: 0x06006E35 RID: 28213 RVA: 0x000EA9B1 File Offset: 0x000E8BB1
		public void OnExitButtonClicked()
		{
			this.ShowExitPopup();
		}

		// Token: 0x06006E36 RID: 28214 RVA: 0x000EA9B9 File Offset: 0x000E8BB9
		[UsedImplicitly]
		public void OnCraftClicked()
		{
			HomeCentreUtils.OpenCrafting();
		}

		// Token: 0x06006E37 RID: 28215 RVA: 0x000EA9C0 File Offset: 0x000E8BC0
		private void ShowExitPopup()
		{
			string exit = I2L.exit;
			string confirm_exit_app = I2L.confirm_exit_app;
			UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.warning, confirm_exit_app, false, exit, delegate(bool b)
			{
				if (b)
				{
					Main.Quit();
				}
			}, false);
		}

		// Token: 0x06006E38 RID: 28216 RVA: 0x000EAA0C File Offset: 0x000E8C0C
		public void OnClickAvatar()
		{
			UnitySingleton<UIManager>.instance.Show("Home/UserProfilePopup", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, delegate(IBaseUIView view)
			{
				SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_home", "avatar"));
			});
			SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("avatar", "lobby_home"));
		}

		// Token: 0x06006E39 RID: 28217 RVA: 0x000EAA6B File Offset: 0x000E8C6B
		private IEnumerator CheckExpiredAvatar()
		{
			yield return null;
			UserItemsData userItems = GameServerAPI.UserItems;
			AvatarInfo avatarInfo = GameServerAPI.ProfileState.avatarInfo;
			BorderInfo borderInfo = GameServerAPI.ProfileState.borderInfo;
			bool flag = false;
			if (avatarInfo == null || (avatarInfo.Item() != null && avatarInfo.Item().IsExpired()))
			{
				List<AvatarInfo> list = (from item in Locator<DataSystem>.Instance.Get<AvatarInfos>(null)
				where item.unlocked || userItems.SafeFind(item.itemId).quantity > 0
				select item).ToList<AvatarInfo>();
				list = (from item in list
				where !item.Item().IsExpired()
				select item).ToList<AvatarInfo>();
				if (list.Count > 0)
				{
					avatarInfo = list[0];
					flag = true;
				}
			}
			if (borderInfo == null || (borderInfo.Item() != null && borderInfo.Item().IsExpired()))
			{
				List<BorderInfo> list2 = (from item in Locator<DataSystem>.Instance.Get<BorderInfos>(null)
				where item.unlocked || userItems.SafeFind(item.itemId).quantity > 0
				select item).ToList<BorderInfo>();
				list2 = (from item in list2
				where !item.Item().IsExpired()
				select item).ToList<BorderInfo>();
				if (list2.Count > 0)
				{
					borderInfo = list2[0];
					flag = true;
				}
			}
			if (flag)
			{
				GameServerAPI.Dispatch(FluxActions.UpdateAvatar(avatarInfo.itemId + ";" + borderInfo.itemId));
			}
			yield break;
		}

		// Token: 0x06006E3A RID: 28218 RVA: 0x000EAA73 File Offset: 0x000E8C73
		private void RequestRoguelikeLevel()
		{
			GameServerAPI.Dispatch(FluxActions.GetPvEProgression(), delegate(FluxAction fluxAction)
			{
				if (fluxAction.IsSucceed)
				{
					PvEProgression pvEProgression = JsonConvert.DeserializeObject<PvEProgression>(fluxAction.response);
					if (pvEProgression != null)
					{
						Locators.RoguelikeData.UnlockedLevel = pvEProgression.acensionLevel;
					}
				}
			});
		}

		// Token: 0x06006E3B RID: 28219 RVA: 0x000EAA9E File Offset: 0x000E8C9E
		public static void CleanFetchTimes()
		{
			HomeCentreView.lastTimeLoadFriends = float.MinValue;
			HomeCentreView.lastTimeLoadMails = float.MinValue;
		}

		// Token: 0x06006E3C RID: 28220 RVA: 0x000EAAB4 File Offset: 0x000E8CB4
		private void SetupEsport()
		{
			this.btnPlay.SafeActive(!ClientData.CommonData.IsEsportMode);
			this.btnCrafting.SafeActive(!ClientData.CommonData.IsEsportMode);
			this.btnInventory.SafeActive(!ClientData.CommonData.IsEsportMode);
			this.esportStuffs.ForEach(delegate(GameObject x)
			{
				x.SafeActive(ClientData.CommonData.IsEsportMode);
			});
		}

		// Token: 0x06006E3D RID: 28221 RVA: 0x000EAB34 File Offset: 0x000E8D34
		private void OnFriendsChanged(FriendsData arg1, FriendsData data)
		{
			if (data == null)
			{
				return;
			}
			this.UpdateFriendTab();
		}

		// Token: 0x06006E3E RID: 28222 RVA: 0x000EAB34 File Offset: 0x000E8D34
		private void OnFriendOnlinesChanged(FriendOnlinesData arg1, FriendOnlinesData data)
		{
			if (data == null)
			{
				return;
			}
			this.UpdateFriendTab();
		}

		// Token: 0x06006E3F RID: 28223 RVA: 0x000072EE File Offset: 0x000054EE
		private void UpdateFriendTab()
		{
		}

		// Token: 0x06006E40 RID: 28224 RVA: 0x000EAB40 File Offset: 0x000E8D40
		private void UpdateFriends()
		{
			if (Time.realtimeSinceStartup - HomeCentreView.lastTimeLoadFriends >= (float)HttpConstants.Current.common.loadFriendsInterval)
			{
				HomeCentreView.lastTimeLoadFriends = Time.realtimeSinceStartup;
				HomeCentreView.RequestReloadFriendData();
			}
		}

		// Token: 0x06006E41 RID: 28225 RVA: 0x000EAB6E File Offset: 0x000E8D6E
		public static void RequestReloadFriendData()
		{
			HomeCentreView.lastTimeLoadFriends = Time.realtimeSinceStartup;
			GameServerAPI.Dispatch(FluxActions.GetFriends(0, 100));
			GameServerAPI.Dispatch(FluxActions.GetFriendsWithState(0, 100));
		}

		// Token: 0x06006E42 RID: 28226 RVA: 0x000EAB94 File Offset: 0x000E8D94
		public void OnFriendsButtonClicked()
		{
			UnitySingleton<UIManager>.instance.Show("Home/Friends", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0f, false, delegate(IBaseUIView view)
			{
				SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_home", "lobby_friends"));
			});
			SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_friends", "lobby_home"));
		}

		// Token: 0x06006E43 RID: 28227 RVA: 0x000EABF3 File Offset: 0x000E8DF3
		private void UpdateMails()
		{
			if (Time.realtimeSinceStartup - HomeCentreView.lastTimeLoadMails >= (float)HttpConstants.Current.common.loadMailsInterval)
			{
				HomeCentreView.lastTimeLoadMails = Time.realtimeSinceStartup;
				this.RequestReloadMailsData();
			}
		}

		// Token: 0x06006E44 RID: 28228 RVA: 0x000EAC22 File Offset: 0x000E8E22
		private void RequestReloadMailsData()
		{
			HomeCentreView.lastTimeLoadMails = Time.realtimeSinceStartup;
			GameServerAPI.Dispatch(FluxActions.GetMails(0, 100));
		}

		// Token: 0x06006E45 RID: 28229 RVA: 0x000EAC3B File Offset: 0x000E8E3B
		private void CheckAlertNews()
		{
			this.buttonNews.SafeActive(UnitySingleton<NewsService>.instance.newsData.items.Count > 0);
		}

		// Token: 0x06006E46 RID: 28230 RVA: 0x000EAC5F File Offset: 0x000E8E5F
		private void CheckNews()
		{
			this.CheckAlertNews();
			if (UnitySingleton<NewsService>.instance.FeatureAvailable())
			{
				UnitySingleton<NewsService>.instance.Fetch(delegate(NewsData data)
				{
					this.CheckAlertNews();
					if (UnitySingleton<NewsService>.instance.HasUnread())
					{
						UnitySingleton<UIManager>.instance.Show("Home/NewsPopup", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, delegate(IBaseUIView baseUiView)
						{
							this.CheckAlertNews();
						});
					}
				});
			}
		}

		// Token: 0x06006E47 RID: 28231 RVA: 0x000EAC8C File Offset: 0x000E8E8C
		public void OnNewsClicked()
		{
			UnitySingleton<UIManager>.instance.Show("Home/NewsPopup", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, delegate(IBaseUIView baseUiView)
			{
				this.CheckAlertNews();
			});
		}

		// Token: 0x06006E48 RID: 28232 RVA: 0x000EACC4 File Offset: 0x000E8EC4
		private static void UpdateShops()
		{
			if (!HomeCentreView._sFirstLoadAsset)
			{
				HomeCentreView._sFirstLoadAsset = true;
				HomeCentreView.PreloadAsset();
			}
		}

		// Token: 0x06006E49 RID: 28233 RVA: 0x000EACD8 File Offset: 0x000E8ED8
		private static void PreloadAsset()
		{
			ShopsData shopsData = UnitySingleton<ShopService>.instance.shopsData;
			if (shopsData == null)
			{
				return;
			}
			if (shopsData != null)
			{
				foreach (Shop shop in shopsData.Items)
				{
					List<ShopTab> tabs = shop.tabs;
					if (tabs.Count > 0)
					{
						foreach (Product product in tabs[0].products)
						{
							if (product.image.IsOk())
							{
								string text = product.image;
								string extension = Path.GetExtension(text);
								if (extension.IsOk())
								{
									text = text.Replace(extension, string.Empty);
								}
								Locator<AssetDB>.Instance.PreDownloadAsset(text);
							}
						}
					}
				}
			}
		}

		// Token: 0x06006E4A RID: 28234 RVA: 0x000EADD0 File Offset: 0x000E8FD0
		[Button]
		private void RequestShowMainTeam()
		{
			if (this.homeBGPositions == null || this.homeBGPositions.positions.Count == 0)
			{
				return;
			}
			if (this._axieViews.Count == 0)
			{
				for (int i = 0; i < 3; i++)
				{
					AxieView axieView = UnityEngine.Object.Instantiate<AxieView>(this.prefabAxieView, this.homeBGPositions.positions[i]);
					this._axieViews.Add(axieView);
					axieView.gameObject.SafeActive(true);
					axieView.transform.localPosition = Vector3.zero;
				}
				this.homeBGPositions.gameObject.AddComponent<UpgradeAxieBubbleController>();
			}
			TeamData teamData = GameServerAPI.TeamsState.Find(ClientData.CommonData.CurrentTeam);
			if (teamData == null)
			{
				teamData = GameServerAPI.TeamsState.Items.FirstOrDefault<TeamData>();
				if (teamData != null)
				{
					ClientData.CommonData.CurrentTeam = teamData.id;
					ClientData.CheckSave();
				}
			}
			this.InitMainTeamData(teamData);
			if (this.axieTeamFiguresDetail != null)
			{
				this.axieTeamFiguresDetail.Setup((from view in this._axieViews
				select view.SpineRenderer).ToList<SpineRenderer>(), teamData);
			}
		}

		// Token: 0x06006E4B RID: 28235 RVA: 0x000EAF00 File Offset: 0x000E9100
		private void InitMainTeamData(TeamData teamData)
		{
			Dictionary<TeamMemberData, int> axies = new Dictionary<TeamMemberData, int>();
			List<string> axieIds = new List<string>();
			int teamId = 0;
			if (teamData != null)
			{
				teamData.SortMembers();
				for (int i = 0; i < teamData.fighters.Count; i++)
				{
					TeamMemberData teamMemberData = teamData.fighters[i];
					axies.Add(teamMemberData, i);
					teamMemberData.ownership = DelegationUtils.GetMyAxieOwnership(teamMemberData.PackedId);
				}
				teamId = teamData.id;
				axieIds = (from e in axies
				select e.Key.PackedId).ToList<string>();
			}
			this._axieViews.ForEach(delegate(AxieView view)
			{
				view.SafeActive(axies.Count > 0);
			});
			foreach (KeyValuePair<TeamMemberData, int> keyValuePair in axies)
			{
				TeamMemberData key = keyValuePair.Key;
				int value = keyValuePair.Value;
				this._axieViews[value].Setup(key);
			}
			this._noticeButtonAxie.SetData(teamId, axieIds);
			AxiesShownEvent axiesShownEvent = this.onTeamShown;
			if (axiesShownEvent == null)
			{
				return;
			}
			axiesShownEvent.Invoke((from view in this._axieViews
			select view.SpineRenderer.Spine).ToList<SkeletonGraphic>());
		}

		// Token: 0x04002CEE RID: 11502
		private static float lastTimeLoadBlessings = -1f;

		// Token: 0x04002CEF RID: 11503
		public GameObject panelPlay;

		// Token: 0x04002CF0 RID: 11504
		public Transform backgroundParent;

		// Token: 0x04002CF1 RID: 11505
		public Button buttonAppDotAxie;

		// Token: 0x04002CF2 RID: 11506
		public GameObject btnLevelProgression;

		// Token: 0x04002CF3 RID: 11507
		private HomeBGPositions homeBGPositions;

		// Token: 0x04002CF4 RID: 11508
		public static string collectionView = "NewUI/RuneCollection";

		// Token: 0x04002CF5 RID: 11509
		public AxiesShownEvent onTeamShown;

		// Token: 0x04002CF6 RID: 11510
		public Button btnPlay;

		// Token: 0x04002CF7 RID: 11511
		public Button btnCrafting;

		// Token: 0x04002CF8 RID: 11512
		public Button btnInventory;

		// Token: 0x04002CF9 RID: 11513
		public GameObject[] esportStuffs;

		// Token: 0x04002CFA RID: 11514
		private static float lastTimeLoadFriends = -2.1474836E+09f;

		// Token: 0x04002CFB RID: 11515
		public GameObject friendSideTab;

		// Token: 0x04002CFC RID: 11516
		public FriendEntryView friendEntryTemplate;

		// Token: 0x04002CFD RID: 11517
		public RectTransform friendsViewport;

		// Token: 0x04002CFE RID: 11518
		private readonly List<FriendEntryView> friendViews = new List<FriendEntryView>();

		// Token: 0x04002CFF RID: 11519
		private static float lastTimeLoadMails = -2.1474836E+09f;

		// Token: 0x04002D00 RID: 11520
		public GameObject buttonNews;

		// Token: 0x04002D01 RID: 11521
		private static float lastTimeLoadShops = -1f;

		// Token: 0x04002D02 RID: 11522
		private static bool _sFirstLoadAsset = false;

		// Token: 0x04002D03 RID: 11523
		[SerializeField]
		private AxieTeamFiguresDetail axieTeamFiguresDetail;

		// Token: 0x04002D04 RID: 11524
		[SerializeField]
		private AxieView prefabAxieView;

		// Token: 0x04002D05 RID: 11525
		[SerializeField]
		private NoticeBubble_ButtonAxie _noticeButtonAxie;

		// Token: 0x04002D06 RID: 11526
		private List<AxieView> _axieViews = new List<AxieView>();
	}
}
