using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Core;
using UIManagement;

namespace Axie
{
	// Token: 0x02000BF9 RID: 3065
	public static class HomeCentreUtils
	{
		// Token: 0x06006E12 RID: 28178 RVA: 0x000EA058 File Offset: 0x000E8258
		public static void OpenCrafting()
		{
			UnitySingleton<UIManager>.instance.Show("NewUI/CraftingV2", LayerType.Panel, ViewTransitionType.Active, null, null, LayerQueueType.FreezeAllOthers, "", 0f, false, delegate(IBaseUIView view)
			{
				SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_home", "lobby_craft"));
			});
			SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_craft", "lobby_home"));
		}

		// Token: 0x06006E13 RID: 28179 RVA: 0x000EA0B8 File Offset: 0x000E82B8
		public static void OpenPVPLobby()
		{
			UnitySingleton<UIManager>.instance.Show("PvP/PvPLobby", LayerType.Panel, ViewTransitionType.Active, null, null, LayerQueueType.FreezeAllOthers, "", 0f, false, delegate(IBaseUIView view)
			{
				SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_home", "lobby_arena"));
			});
			SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_arena", "lobby_play"));
		}

		// Token: 0x06006E14 RID: 28180 RVA: 0x000EA118 File Offset: 0x000E8318
		public static bool TryExecuteAction(string action, bool dryRun = false)
		{
			Action action2;
			if (HomeCentreUtils.actionCommands.TryGetValue(action, out action2))
			{
				string featureId;
				if (HomeCentreUtils.actionFeatureRequirements.TryGetValue(action, out featureId))
				{
					ValueTuple<bool, FeatureInfo> valueTuple = HomeCentreUtils.HasUnlockedAction(featureId);
					bool item = valueTuple.Item1;
					FeatureInfo item2 = valueTuple.Item2;
					if (!item && item2 != null)
					{
						UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, item2.unlockGuide2L, true, null, true);
						return false;
					}
				}
				if (!dryRun && action2 != null)
				{
					action2();
				}
			}
			return true;
		}

		// Token: 0x06006E15 RID: 28181 RVA: 0x000EA184 File Offset: 0x000E8384
		public static bool IsActionSupported(string action)
		{
			return action.IsOk() && HomeCentreUtils.actionCommands.ContainsKey(action);
		}

		// Token: 0x06006E16 RID: 28182 RVA: 0x000EA19C File Offset: 0x000E839C
		[return: TupleElementNames(new string[]
		{
			"unlocked",
			"featureInfo"
		})]
		public static ValueTuple<bool, FeatureInfo> HasUnlockedAction(string featureId)
		{
			FeatureInfo featureInfo = Locator<DataSystem>.Instance.Get<FeatureInfos>(null).Get(featureId);
			bool item = featureInfo != null && GameServerAPI.UserItems.Find(featureId) != null;
			if (HttpConstants.Current.common.unlockAllFeatures)
			{
				item = true;
			}
			return new ValueTuple<bool, FeatureInfo>(item, featureInfo);
		}

		// Token: 0x04002CE9 RID: 11497
		private static Dictionary<string, Action> actionCommands = new Dictionary<string, Action>
		{
			{
				"craft",
				new Action(HomeCentreUtils.OpenCrafting)
			},
			{
				"battle",
				new Action(HomeCentreUtils.OpenPVPLobby)
			}
		};

		// Token: 0x04002CEA RID: 11498
		private static Dictionary<string, string> actionFeatureRequirements = new Dictionary<string, string>
		{
			{
				"craft",
				"feature_crafting"
			},
			{
				"battle",
				"feature_pvp_ranked"
			}
		};
	}
}
