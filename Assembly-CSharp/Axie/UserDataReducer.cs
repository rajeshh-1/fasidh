using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Axie.Toast.Core;
using Axie.Toast.Origin;
using Axie.Tutorial;
using AxieCore.Singleton;
using Core;
using JetBrains.Annotations;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200105D RID: 4189
	public class UserDataReducer : TheReducer<PlayerStats>
	{
		// Token: 0x0600819D RID: 33181 RVA: 0x00127A28 File Offset: 0x00125C28
		protected override PlayerStats Reduce(PlayerStats state, FluxAction action)
		{
			PlayerStats result = state;
			FluxActions.Type actionType = action.GetActionType();
			if (actionType != FluxActions.Type.GetPlayerStats)
			{
				if (actionType == FluxActions.Type.ClaimAfkReward && action.response.IsOk())
				{
					PlayerStats playerStats = JObject.FromObject(state).ToObject<PlayerStats>();
					if (playerStats != null)
					{
						long @long = JsonHelper.GetLong(JObject.Parse(action.response), "lastClaimed", -1L);
						if (@long != -1L)
						{
							playerStats.lastClaimedAfk = @long;
							result = playerStats;
						}
					}
				}
			}
			else if (action.response.IsOk())
			{
				result = JsonConvert.DeserializeObject<PlayerStats>(action.response);
			}
			UserDataReducer.ProcessUserDataChanges(action);
			return result;
		}

		// Token: 0x0600819E RID: 33182 RVA: 0x00127AAC File Offset: 0x00125CAC
		public static void ProcessUserDataChanges(FluxAction action)
		{
			ProfileData profileState = GameServerAPI.ProfileState;
			if (profileState == null)
			{
				return;
			}
			int level = CraftingService.GetLevel();
			UserDBMonitor userDBMonitor = new UserDBMonitor();
			userDBMonitor.StartMonitor();
			UserDataReducer.ProcessUserDatas(action);
			List<UserItem> list = userDBMonitor.EndMonitorUserItems();
			UserDataReducer.ProcessChangeUserItems(action, profileState.level, level, list, action.GetActionType());
			SignalHub.Emit<RewardItemAddSignal>(new RewardItemAddSignal
			{
				items = list
			});
		}

		// Token: 0x0600819F RID: 33183 RVA: 0x00127B08 File Offset: 0x00125D08
		public static void ProcessChangeUserItems([CanBeNull] FluxAction action, int oldLevel, int oldCraftingLevel, List<UserItem> rewardItems, FluxActions.Type actionType)
		{
			ProfileData profileState = GameServerAPI.ProfileState;
			profileState.ReloadLevel();
			if (oldLevel < profileState.level)
			{
				GameServerAPI.Store.SetState(ProfileStateReducer.StateName, profileState, true);
			}
			if (rewardItems.Count > 0)
			{
				UserItem userItem = rewardItems.FirstOrDefault((UserItem x) => x.itemID == "exp");
				if (userItem != null)
				{
					ProfileService.SetExp(userItem.quantity);
				}
				List<UserItem> list = null;
				List<UserItem> rewards = null;
				if (action != null)
				{
					UserDataChanges userDataChanges = JsonConvert.DeserializeObject<UserDataChanges>(action.response);
					if (userDataChanges != null)
					{
						if (userDataChanges.deltaCraftingItems != null && userDataChanges.deltaCraftingItems.Count > 0)
						{
							list = userDataChanges.deltaCraftingItems;
						}
						if (userDataChanges.deltaCraftingLevelUpItems != null && userDataChanges.deltaCraftingLevelUpItems.Count > 0)
						{
							rewards = userDataChanges.deltaCraftingLevelUpItems;
						}
					}
				}
				if (action != null && action.showRewards)
				{
					HomeJobSystem.AddJob(UserDataReducer.ShowRewards(list ?? rewardItems, actionType), HomeJobPriority.ShowRewards, false);
				}
				if (oldCraftingLevel < CraftingService.GetLevel())
				{
					HomeJobSystem.AddJob(UserDataReducer.ShowLevelUpCrafting(oldCraftingLevel, CraftingService.GetLevel(), rewards), HomeJobPriority.ShowLevelUp, false);
				}
				if (oldLevel < profileState.level)
				{
					HomeJobSystem.AddJob(UserDataReducer.ShowLevelUp(oldLevel, profileState.level, null), HomeJobPriority.ShowLevelUp, false);
				}
				HomeJobSystem.AddJob(UserDataReducer.ShowFeatureUnlock(rewardItems), HomeJobPriority.ShowFeatureUnlock, false);
				HomeJobSystem.AddJob(TutorialTrigger.JobCheckAndShow(0f), HomeJobPriority.ShowTutorial, false);
				ItemInfos itemInfos = Locator<DataSystem>.Instance.Get<ItemInfos>(null);
				foreach (UserItem userItem2 in rewardItems)
				{
					ItemInfo itemInfo = itemInfos.Get(userItem2.itemID);
					if (itemInfo != null && itemInfo.category == ItemCategory.Axie)
					{
						AxiesLoader.LoadStarterAxies();
					}
				}
			}
		}

		// Token: 0x060081A0 RID: 33184 RVA: 0x00127CBC File Offset: 0x00125EBC
		public static IEnumerator ShowRewards(List<UserItem> rewardItems, FluxActions.Type actionType)
		{
			FeatureInfos featureInfos = Locator<DataSystem>.Instance.Get<FeatureInfos>(null);
			List<UserItem> list = (from x in rewardItems
			where featureInfos.All((FeatureInfo y) => y.itemId != x.itemID)
			select x).ToList<UserItem>();
			if (list.Count <= 0)
			{
				yield break;
			}
			bool finished = false;
			if (actionType == FluxActions.Type.CraftRuneCharm && HttpConstants.Current.common.enableCraftingAnim)
			{
				UnitySingleton<UIManager>.instance.Show("Home/CraftingRewardVFX", LayerType.Panel, ViewTransitionType.Active, null, new CraftingRewardsView.ViewData
				{
					items = list,
					onHide = delegate()
					{
						finished = true;
						ToastManager.Unlock();
					}
				}, LayerQueueType.Normal, "", 0f, false, null);
			}
			else if (actionType == FluxActions.Type.ClaimAllRankReward)
			{
				finished = true;
			}
			else if (actionType == FluxActions.Type.BuyProduct)
			{
				finished = true;
			}
			else
			{
				UnitySingleton<UIManager>.instance.Show("Home/Rewards", LayerType.Popup, ViewTransitionType.Active, null, new RewardsView.ViewData
				{
					items = list,
					onHide = delegate()
					{
						finished = true;
					}
				}, LayerQueueType.Normal, "", 0.8f, false, null);
			}
			yield return new WaitUntil(() => finished);
			yield break;
		}

		// Token: 0x060081A1 RID: 33185 RVA: 0x00127CD2 File Offset: 0x00125ED2
		private static IEnumerator ShowLevelUpCrafting(int oldLevel, int newLevel, List<UserItem> rewards)
		{
			if (oldLevel >= newLevel)
			{
				yield break;
			}
			if (rewards == null || rewards.Count == 0)
			{
				rewards = new List<UserItem>();
				ItemPackInfos itemPackInfos = Locator<DataSystem>.Instance.Get<ItemPackInfos>(null);
				CraftingExpLevelInfos craftingExpLevelInfos = Locator<DataSystem>.Instance.Get<CraftingExpLevelInfos>(null);
				for (int i = oldLevel + 1; i <= newLevel; i++)
				{
					CraftingExpLevelInfo craftingExpLevelInfo = craftingExpLevelInfos.Get(i);
					if (!string.IsNullOrEmpty((craftingExpLevelInfo != null) ? craftingExpLevelInfo.reward : null))
					{
						ItemPackInfo itemPackInfo = itemPackInfos.Get(craftingExpLevelInfo.reward);
						if (itemPackInfo != null)
						{
							rewards.AddRange(itemPackInfo.GetDisplayableEntries().ToUserItems());
						}
					}
				}
				rewards = (from x in rewards
				group x by x.itemID).Select(delegate(IGrouping<string, UserItem> x)
				{
					UserItem userItem = new UserItem();
					userItem.itemID = x.Key;
					userItem.quantity = x.Sum((UserItem y) => y.quantity);
					return userItem;
				}).ToList<UserItem>();
			}
			BaseUIView view = null;
			UnitySingleton<UIManager>.instance.Show("Home/CraftingLevelUp", LayerType.Popup, ViewTransitionType.Active, delegate(BaseUIView arg0)
			{
				view = arg0;
			}, new CraftingLevelUpView.ViewData
			{
				oldLevel = oldLevel,
				newLevel = newLevel,
				preshow = false,
				rewards = rewards
			}, LayerQueueType.Normal, "", 0.8f, false, null);
			SignalHub.Emit<CraftingLevelUpSignal>(new CraftingLevelUpSignal
			{
				oldLevel = oldLevel,
				newLevel = newLevel
			});
			yield return new WaitUntil(() => view != null);
			yield return new WaitUntil(() => view != null && !view.gameObject.activeSelf);
			yield return null;
			yield break;
		}

		// Token: 0x060081A2 RID: 33186 RVA: 0x00127CEF File Offset: 0x00125EEF
		public static IEnumerator ShowLevelUp(int oldLevel, int newLevel, List<UserItem> rewards)
		{
			if (oldLevel >= newLevel)
			{
				yield break;
			}
			ToastManager.Queue(new NotificationToast(I2L.level_up_title.Replace("{x}", newLevel.ToString()).Replace("{w}", oldLevel.ToString()), 4f));
			SignalHub.Emit<UserLevelUpSignal>(new UserLevelUpSignal
			{
				oldLevel = oldLevel,
				newLevel = newLevel
			});
			yield return null;
			yield break;
		}

		// Token: 0x060081A3 RID: 33187 RVA: 0x00127D05 File Offset: 0x00125F05
		private static IEnumerator ShowFeatureUnlock(List<UserItem> rewardItems)
		{
			FeatureInfos featureInfos = Locator<DataSystem>.Instance.Get<FeatureInfos>(null);
			List<FeatureInfo> list = new List<FeatureInfo>();
			foreach (UserItem userItem in rewardItems)
			{
				FeatureInfo featureInfo = featureInfos.Get(userItem.itemID);
				if (featureInfo != null && featureInfo.unlockNotify)
				{
					list.Add(featureInfo);
				}
			}
			bool finished = false;
			UserDataReducer.LoopShowFeatureUnlock(new Queue<FeatureInfo>(list), delegate
			{
				finished = true;
			});
			yield return new WaitUntil(() => finished);
			yield break;
		}

		// Token: 0x060081A4 RID: 33188 RVA: 0x00127D14 File Offset: 0x00125F14
		private static void LoopShowFeatureUnlock(Queue<FeatureInfo> pendings, Action callback = null)
		{
			if (pendings.Count == 0)
			{
				if (callback != null)
				{
					callback();
				}
				return;
			}
			FeatureInfo featureInfo = pendings.Dequeue();
			if (HttpConstants.Current.common.skipTutorial)
			{
				featureInfo.itemId == "feature_pve";
				return;
			}
		}

		// Token: 0x060081A5 RID: 33189 RVA: 0x00127D5D File Offset: 0x00125F5D
		public static void ProcessUserDatas(FluxAction action)
		{
			if (!action.response.IsOk())
			{
				return;
			}
			UserDataReducer.ProcessUserDatas(JsonConvert.DeserializeObject<UserDataChanges>(action.response), null);
		}

		// Token: 0x060081A6 RID: 33190 RVA: 0x00127D80 File Offset: 0x00125F80
		public static void ProcessUserDatas(UserDataChanges changes, [ValueProvider("Axie.DataChangeContext")] string context = null)
		{
			if (changes.pities.Count <= 0)
			{
				UserDataChanges userData = changes.userData;
				bool flag;
				if (userData == null)
				{
					flag = false;
				}
				else
				{
					List<UserPity> pities = userData.pities;
					int? num = (pities != null) ? new int?(pities.Count) : null;
					int num2 = 0;
					flag = (num.GetValueOrDefault() > num2 & num != null);
				}
				if (!flag)
				{
					goto IL_AE;
				}
			}
			CraftingStats craftingStats = new CraftingStats();
			craftingStats.pities.AddRange(changes.pities);
			UserDataChanges userData2 = changes.userData;
			if (((userData2 != null) ? userData2.pities : null) != null)
			{
				craftingStats.pities.AddRange(changes.userData.pities);
			}
			craftingStats.MergeOldPities(GameServerAPI.CraftingStats);
			GameServerAPI.Store.SetState(TheReducer<CraftingStats>.StateName, craftingStats, true);
			IL_AE:
			if (changes.userItems.Count <= 0)
			{
				UserDataChanges userData3 = changes.userData;
				bool flag2;
				if (userData3 == null)
				{
					flag2 = false;
				}
				else
				{
					List<UserItem> userItems = userData3.userItems;
					int? num = (userItems != null) ? new int?(userItems.Count) : null;
					int num2 = 0;
					flag2 = (num.GetValueOrDefault() > num2 & num != null);
				}
				if (!flag2)
				{
					goto IL_159;
				}
			}
			UserItemsData userItemsData = new UserItemsData();
			userItemsData.AddRange(changes.userItems);
			UserDataChanges userData4 = changes.userData;
			if (((userData4 != null) ? userData4.userItems : null) != null)
			{
				userItemsData.AddRange(changes.userData.userItems);
			}
			userItemsData.MergeOld(GameServerAPI.UserItems);
			GameServerAPI.Store.SetState(TheReducer<UserItemsData>.StateName, userItemsData, true);
			IL_159:
			if (changes.userMails.Count <= 0)
			{
				UserDataChanges userData5 = changes.userData;
				bool flag3;
				if (userData5 == null)
				{
					flag3 = false;
				}
				else
				{
					List<UserMail> userMails = userData5.userMails;
					int? num = (userMails != null) ? new int?(userMails.Count) : null;
					int num2 = 0;
					flag3 = (num.GetValueOrDefault() > num2 & num != null);
				}
				if (!flag3)
				{
					goto IL_224;
				}
			}
			UserMailsData userMailsData = new UserMailsData();
			userMailsData.AddRange(changes.userMails);
			UserDataChanges userData6 = changes.userData;
			if (((userData6 != null) ? userData6.userMails : null) != null)
			{
				userMailsData.AddRange(changes.userData.userMails);
			}
			userMailsData.MergeOld(GameServerAPI.UserMails);
			GameServerAPI.Store.SetState(TheReducer<UserMailsData>.StateName, userMailsData, true);
			if (!string.IsNullOrEmpty(I2L.noti_new_mail))
			{
				ToastManager.Queue(new NotificationToast(I2L.noti_new_mail, 4f));
			}
			IL_224:
			if (changes.claimedLevels.Count <= 0)
			{
				UserDataChanges userData7 = changes.userData;
				bool flag4;
				if (userData7 == null)
				{
					flag4 = false;
				}
				else
				{
					List<UserLevelReward> claimedLevels = userData7.claimedLevels;
					int? num = (claimedLevels != null) ? new int?(claimedLevels.Count) : null;
					int num2 = 0;
					flag4 = (num.GetValueOrDefault() > num2 & num != null);
				}
				if (!flag4)
				{
					return;
				}
			}
			UserLevelRewardsData userLevelRewardsData = new UserLevelRewardsData();
			userLevelRewardsData.AddRange(changes.claimedLevels);
			UserDataChanges userData8 = changes.userData;
			if (((userData8 != null) ? userData8.claimedLevels : null) != null)
			{
				userLevelRewardsData.AddRange(changes.userData.claimedLevels);
			}
			userLevelRewardsData.MergeOld(GameServerAPI.UserLevelRewards);
			GameServerAPI.Store.SetState(TheReducer<UserLevelRewardsData>.StateName, userLevelRewardsData, true);
		}

		// Token: 0x060081A7 RID: 33191 RVA: 0x0012805C File Offset: 0x0012625C
		public static void FetchAndMonitor(FluxAction fluxAction, Action<List<UserItem>> onChanged = null)
		{
			ProfileData oldProfile = GameServerAPI.ProfileState;
			int oldCraftingLevel = CraftingService.GetLevel();
			UserDBMonitor monitor = new UserDBMonitor();
			monitor.StartMonitor();
			GameServerAPI.Dispatch(fluxAction, delegate(FluxAction action)
			{
				UserDataReducer.<FetchAndMonitor>g__fetchAxies|10_1();
				List<UserItem> list = monitor.EndMonitorUserItems();
				UserDataReducer.ProcessChangeUserItems(fluxAction, oldProfile.level, oldCraftingLevel, list, fluxAction.GetActionType());
				Action<List<UserItem>> onChanged2 = onChanged;
				if (onChanged2 == null)
				{
					return;
				}
				onChanged2(list);
			});
		}

		// Token: 0x060081A9 RID: 33193 RVA: 0x001280C8 File Offset: 0x001262C8
		[CompilerGenerated]
		internal static void <FetchAndMonitor>g__fetchAxies|10_1()
		{
			int num = GameServerAPI.UserItems.Items.Count((UserItem x) => x.itemID.StartsWith("axie"));
			int num2 = GameServerAPI.AxiesData.Items.Count((AxieData x) => x.PackedId.IsStarterAxieId());
			if (num != num2)
			{
				AxiesLoader.LoadStarterAxies();
			}
		}
	}
}
