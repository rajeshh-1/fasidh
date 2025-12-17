using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Core;
using Newtonsoft.Json;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000DC0 RID: 3520
	public static class UpgradeAxieService
	{
		// Token: 0x0600782B RID: 30763 RVA: 0x0010C3F4 File Offset: 0x0010A5F4
		[return: TupleElementNames(new string[]
		{
			"milestone",
			"rewards"
		})]
		public static List<ValueTuple<int, List<UserItem>>> GetListMilestoneRewardByAxieId(int axieId, int bodyStage)
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			StarterAxiesStageInfo starterAxiesStageInfo = instance.Get<StarterAxiesStageInfos>(null).Get(axieId, bodyStage);
			if (starterAxiesStageInfo == null)
			{
				Debug.LogError(string.Format("Dont have data StarterAxiesStageInfo {0}", axieId));
				return null;
			}
			List<ValueTuple<int, string>> list = new List<ValueTuple<int, string>>();
			list.Add(new ValueTuple<int, string>(starterAxiesStageInfo.milestone1, starterAxiesStageInfo.milestone1Reward));
			list.Add(new ValueTuple<int, string>(starterAxiesStageInfo.milestone2, starterAxiesStageInfo.milestone2Reward));
			list.Add(new ValueTuple<int, string>(starterAxiesStageInfo.milestone3, starterAxiesStageInfo.milestone3Reward));
			list.Add(new ValueTuple<int, string>(starterAxiesStageInfo.milestone4, starterAxiesStageInfo.milestone4Reward));
			list.RemoveAll(([TupleElementNames(new string[]
			{
				"milestone",
				"reward"
			})] ValueTuple<int, string> element) => string.IsNullOrEmpty(element.Item2));
			ItemPackInfos itemPackInfos = instance.Get<ItemPackInfos>(null);
			List<ValueTuple<int, List<UserItem>>> list2 = new List<ValueTuple<int, List<UserItem>>>();
			foreach (ValueTuple<int, string> valueTuple in list)
			{
				List<UserItem> item = (from pack in itemPackInfos.Get(valueTuple.Item2).entries
				select new UserItem
				{
					itemID = pack.itemId,
					quantity = pack.minQuantity
				}).ToList<UserItem>();
				list2.Add(new ValueTuple<int, List<UserItem>>(valueTuple.Item1, item));
			}
			return list2;
		}

		// Token: 0x0600782C RID: 30764 RVA: 0x0010C554 File Offset: 0x0010A754
		[return: TupleElementNames(new string[]
		{
			"type",
			"bonusValue"
		})]
		public static List<ValueTuple<StatType, int>> GetBonusStat(int axieId, int bodyStage, PartType partType, int partStage)
		{
			StarterAxiesPartUpgradingEffectInfo starterAxiesPartUpgradingEffectInfo = Locator<DataSystem>.Instance.Get<StarterAxiesPartUpgradingEffectInfos>(null).Find((StarterAxiesPartUpgradingEffectInfo effect) => effect.axieId == axieId && effect.partType == partType && effect.nextPartStage == partStage && effect.currentBodyStage == bodyStage);
			if (starterAxiesPartUpgradingEffectInfo == null)
			{
				Debug.LogError(string.Format("GetBonusStat: {0} {1} {2} {3}  dont contain", new object[]
				{
					axieId,
					bodyStage,
					partType.ToString(),
					partStage
				}));
				return null;
			}
			List<ValueTuple<StatType, int>> list = new List<ValueTuple<StatType, int>>();
			list.Add(new ValueTuple<StatType, int>(StatType.Hp, starterAxiesPartUpgradingEffectInfo.increasedHp));
			list.Add(new ValueTuple<StatType, int>(StatType.Speed, starterAxiesPartUpgradingEffectInfo.increasedSpeed));
			list.Add(new ValueTuple<StatType, int>(StatType.Skill, starterAxiesPartUpgradingEffectInfo.increasedSkill));
			list.Add(new ValueTuple<StatType, int>(StatType.Morale, starterAxiesPartUpgradingEffectInfo.increasedMorale));
			list.Add(new ValueTuple<StatType, int>(StatType.Strength, starterAxiesPartUpgradingEffectInfo.increasedStrength));
			list.Add(new ValueTuple<StatType, int>(StatType.Protection, starterAxiesPartUpgradingEffectInfo.increasedProtection));
			list.Add(new ValueTuple<StatType, int>(StatType.Wisdom, starterAxiesPartUpgradingEffectInfo.increasedWisdom));
			list.RemoveAll(([TupleElementNames(new string[]
			{
				"type",
				"bonusValue"
			})] ValueTuple<StatType, int> element) => element.Item2 == 0);
			return list;
		}

		// Token: 0x0600782D RID: 30765 RVA: 0x0010C6A4 File Offset: 0x0010A8A4
		public static int MaxAwakenAxie(int axieId)
		{
			List<StarterAxiesStageInfo> list = Locator<DataSystem>.Instance.Get<StarterAxiesStageInfos>(null).FindAll((StarterAxiesStageInfo r) => r.axieId == axieId);
			if (!list.IsNullOrEmpty<StarterAxiesStageInfo>())
			{
				return list.Max((StarterAxiesStageInfo r) => r.bodyStage);
			}
			Debug.LogError(string.Format("MaxAwakenAxie {0} cant awaken", axieId));
			return -1;
		}

		// Token: 0x0600782E RID: 30766 RVA: 0x0010C724 File Offset: 0x0010A924
		public static List<UserItem> GetMaterialRequired(AxieClass @class, int currentStage, string upgradeAction)
		{
			StarterAxiesUpgradingMaterialInfo starterAxiesUpgradingMaterialInfo = Locator<DataSystem>.Instance.Get<StarterAxiesUpgradingMaterialInfos>(null).Find((StarterAxiesUpgradingMaterialInfo element) => element.@class == @class && element.currentStage == currentStage && element.upgradeAction == upgradeAction);
			if (starterAxiesUpgradingMaterialInfo == null)
			{
				return null;
			}
			ItemPackInfo itemPackInfo = starterAxiesUpgradingMaterialInfo.ItemPack();
			List<UserItem> list = new List<UserItem>();
			foreach (ItemPackEntry itemPackEntry in itemPackInfo.entries)
			{
				list.Add(new UserItem
				{
					itemID = itemPackEntry.itemId,
					quantity = itemPackEntry.minQuantity
				});
			}
			return list;
		}

		// Token: 0x0600782F RID: 30767 RVA: 0x0010C7E0 File Offset: 0x0010A9E0
		public static List<Part> ListPartAxieCanUpgrade(List<Part> listPart, int bodyStage)
		{
			UserItemsData userItems = GameServerAPI.UserItems;
			List<Part> list = new List<Part>();
			Dictionary<PartType, int> maxStageOfPart = UpgradeAxieService.GetMaxStageOfPart(bodyStage);
			if (maxStageOfPart == null)
			{
				return list;
			}
			Func<UserItem, bool> <>9__0;
			foreach (Part part in listPart)
			{
				if (maxStageOfPart[part.type] != part.stage)
				{
					List<UserItem> materialRequired = UpgradeAxieService.GetMaterialRequired(part.@class, part.stage, "upgrade_part");
					if (materialRequired != null)
					{
						IEnumerable<UserItem> source = materialRequired;
						Func<UserItem, bool> predicate;
						if ((predicate = <>9__0) == null)
						{
							predicate = (<>9__0 = ((UserItem material) => userItems.SafeFind(material.itemID).quantity >= material.quantity));
						}
						if (source.All(predicate))
						{
							list.Add(part);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06007830 RID: 30768 RVA: 0x0010C8B4 File Offset: 0x0010AAB4
		public static bool IsFullyAwaken(int currentBodyStage)
		{
			return Locator<DataSystem>.Instance.Get<StarterAxiesPartStageRequirementInfos>(null).Find((StarterAxiesPartStageRequirementInfo r) => r.bodyStage == currentBodyStage + 1) == null;
		}

		// Token: 0x06007831 RID: 30769 RVA: 0x0010C8F0 File Offset: 0x0010AAF0
		public static bool CanAwakenAxie(AxieClass @class, int currentBodyStage, List<Part> listPart)
		{
			UserItemsData userItems = GameServerAPI.UserItems;
			StarterAxiesPartStageRequirementInfo starterAxiesPartStageRequirementInfo = Locator<DataSystem>.Instance.Get<StarterAxiesPartStageRequirementInfos>(null).Find((StarterAxiesPartStageRequirementInfo r) => r.bodyStage == currentBodyStage + 1);
			if (starterAxiesPartStageRequirementInfo == null)
			{
				return false;
			}
			Dictionary<PartType, int> partStageRequirement = starterAxiesPartStageRequirementInfo.PartStageRequirement();
			if (listPart.Any((Part r) => r.stage < partStageRequirement[r.type]))
			{
				return false;
			}
			List<UserItem> materialRequired = UpgradeAxieService.GetMaterialRequired(@class, currentBodyStage, "awaken");
			return materialRequired != null && materialRequired.All((UserItem material) => userItems.SafeFind(material.itemID).quantity >= material.quantity);
		}

		// Token: 0x06007832 RID: 30770 RVA: 0x0010C982 File Offset: 0x0010AB82
		public static bool CanAwakenAxie(BaseAxieData axieData)
		{
			return AxieTypeUtils.IsStarter(axieData.axieType) && UpgradeAxieService.CanAwakenAxie(axieData.@class, axieData.BodyStage, axieData.parts);
		}

		// Token: 0x06007833 RID: 30771 RVA: 0x0010C9AA File Offset: 0x0010ABAA
		public static bool CanUpgradePartAxie(BaseAxieData axieData)
		{
			return AxieTypeUtils.IsStarter(axieData.axieType) && UpgradeAxieService.ListPartAxieCanUpgrade(axieData.parts, axieData.BodyStage).Count > 0;
		}

		// Token: 0x06007834 RID: 30772 RVA: 0x0010C9D4 File Offset: 0x0010ABD4
		public static Dictionary<PartType, int> GetMaxStageOfPart(int currentBodyStage)
		{
			StarterAxiesPartStageRequirementInfo starterAxiesPartStageRequirementInfo = Locator<DataSystem>.Instance.Get<StarterAxiesPartStageRequirementInfos>(null).Find((StarterAxiesPartStageRequirementInfo r) => r.bodyStage == currentBodyStage + 1);
			if (starterAxiesPartStageRequirementInfo == null)
			{
				return null;
			}
			return starterAxiesPartStageRequirementInfo.PartStageRequirement();
		}

		// Token: 0x06007835 RID: 30773 RVA: 0x0010CA18 File Offset: 0x0010AC18
		public static void UpgradePartAxie(int axieId, PartType partType, Action<MilestoneStarterAxie> onComplete = null)
		{
			UnitySingleton<UIManager>.instance.ShowLoading("UpgradePartAxie", -1f, null);
			GameServerAPI.Dispatch(FluxActions.UpgradePartAxie(axieId, partType), delegate(FluxAction action)
			{
				UnitySingleton<UIManager>.instance.HideLoading("UpgradePartAxie");
				if (!action.response.IsOk())
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					Action<MilestoneStarterAxie> onComplete2 = onComplete;
					if (onComplete2 == null)
					{
						return;
					}
					onComplete2(null);
					return;
				}
				else
				{
					RawUpgradeAxieData rawUpgradeAxieData = JsonConvert.DeserializeObject<RawUpgradeAxieData>(action.response);
					MilestoneStarterAxie obj = new MilestoneStarterAxie
					{
						point = rawUpgradeAxieData.milestonePoint,
						milestones = rawUpgradeAxieData.milestones
					};
					Action<MilestoneStarterAxie> onComplete3 = onComplete;
					if (onComplete3 == null)
					{
						return;
					}
					onComplete3(obj);
					return;
				}
			});
		}

		// Token: 0x06007836 RID: 30774 RVA: 0x0010CA60 File Offset: 0x0010AC60
		public static void AwakenPartAxie(int axieId, Action<MilestoneStarterAxie> onComplete = null)
		{
			UnitySingleton<UIManager>.instance.ShowLoading("AwakenPartAxie", -1f, null);
			GameServerAPI.Dispatch(FluxActions.AwakenAxie(axieId), delegate(FluxAction action)
			{
				UnitySingleton<UIManager>.instance.HideLoading("AwakenPartAxie");
				if (!action.response.IsOk())
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					Action<MilestoneStarterAxie> onComplete2 = onComplete;
					if (onComplete2 == null)
					{
						return;
					}
					onComplete2(null);
					return;
				}
				else
				{
					RawUpgradeAxieData rawUpgradeAxieData = JsonConvert.DeserializeObject<RawUpgradeAxieData>(action.response);
					MilestoneStarterAxie obj = new MilestoneStarterAxie
					{
						point = rawUpgradeAxieData.milestonePoint,
						milestones = rawUpgradeAxieData.milestones
					};
					Action<MilestoneStarterAxie> onComplete3 = onComplete;
					if (onComplete3 == null)
					{
						return;
					}
					onComplete3(obj);
					return;
				}
			});
		}

		// Token: 0x06007837 RID: 30775 RVA: 0x0010CAA7 File Offset: 0x0010ACA7
		public static MilestoneStarterAxie ParseMilestoneStarterAxie(Dictionary<string, string> rawData)
		{
			return new MilestoneStarterAxie
			{
				point = int.Parse(rawData["milestonePoint"]),
				milestones = JsonConvert.DeserializeObject<List<MilestoneItemAxie>>(rawData["milestones"])
			};
		}

		// Token: 0x06007838 RID: 30776 RVA: 0x0010CADC File Offset: 0x0010ACDC
		public static void GetMilestoneAxie(int axieId, Action<MilestoneStarterAxie> onSuccess)
		{
			GameServerAPI.Dispatch(FluxActions.GetMilestoneAxie(axieId), delegate(FluxAction action)
			{
				if (!action.response.IsOk())
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					return;
				}
				MilestoneStarterAxie obj = JsonConvert.DeserializeObject<MilestoneStarterAxie>(action.response);
				Action<MilestoneStarterAxie> onSuccess2 = onSuccess;
				if (onSuccess2 == null)
				{
					return;
				}
				onSuccess2(obj);
			});
		}

		// Token: 0x06007839 RID: 30777 RVA: 0x0010CB10 File Offset: 0x0010AD10
		public static void ClaimMilestoneStarterAxie(int axieId, Action<MilestoneStarterAxie> onComplete)
		{
			GameServerAPI.Dispatch(FluxActions.ClaimMilestoneAxie(axieId), delegate(FluxAction action)
			{
				MilestoneStarterAxie obj = null;
				if (!action.response.IsOk())
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
				}
				else
				{
					obj = JsonConvert.DeserializeObject<MilestoneStarterAxie>(action.response);
				}
				Action<MilestoneStarterAxie> onComplete2 = onComplete;
				if (onComplete2 == null)
				{
					return;
				}
				onComplete2(obj);
			});
		}
	}
}
