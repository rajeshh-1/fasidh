using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;
using EasyButtons;
using Origin.State;
using UIManagement;
using UnityEngine;

namespace Axie.Sandbox
{
	// Token: 0x0200134C RID: 4940
	public class SandboxUtils : MonoBehaviour
	{
		// Token: 0x06008F94 RID: 36756 RVA: 0x00157020 File Offset: 0x00155220
		[Button]
		public void OpenSandboxHUB()
		{
			UnitySingleton<UIManager>.instance.Show("SandboxHUB", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06008F95 RID: 36757 RVA: 0x00157050 File Offset: 0x00155250
		[Button]
		public void OpenAddStatusDialog(InGameFighterInfoDialog dialog)
		{
			UnitySingleton<UIManager>.instance.Show("UpsertStatusDialog", LayerType.Popup, ViewTransitionType.Active, null, new UpsertStatusDialog.ViewData
			{
				fighterIndex = new int?(dialog.fighter.FighterIndex),
				onHidden = delegate()
				{
					if (dialog)
					{
						dialog.Hide();
					}
				}
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06008F96 RID: 36758 RVA: 0x001570BC File Offset: 0x001552BC
		public void OpenEditStatusDialog(StatusView statusView)
		{
			InGameFighterInfoDialog dialog = statusView.GetComponentsInParent<InGameFighterInfoDialog>().FirstOrDefault<InGameFighterInfoDialog>();
			UnitySingleton<UIManager>.instance.Show("UpsertStatusDialog", LayerType.Popup, ViewTransitionType.Active, null, new UpsertStatusDialog.ViewData
			{
				status = statusView.state,
				onHidden = delegate()
				{
					if (dialog)
					{
						dialog.Hide();
					}
				}
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06008F97 RID: 36759 RVA: 0x00157124 File Offset: 0x00155324
		public static void OpenAddCards(InGameFighterInfoDialog view)
		{
			SandboxUtils.<>c__DisplayClass3_0 CS$<>8__locals1 = new SandboxUtils.<>c__DisplayClass3_0();
			CS$<>8__locals1.view = view;
			CS$<>8__locals1.battleController = UnityEngine.Object.FindObjectOfType<BattleController>();
			BattleState battleState = CS$<>8__locals1.battleController.battleState;
			List<string> options = (from x in Locator<DataSystem>.Instance.Get<ToolCardInfos>(null)
			select x.code).ToList<string>();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("tool_code", new MassSelectionDialog.ViewData
			{
				multiple = true,
				options = options
			});
			string key = "player_index";
			MassSelectionDialog.ViewData viewData = new MassSelectionDialog.ViewData();
			viewData.multiple = false;
			viewData.options = SandboxDefine.players;
			List<string> selectedOptions;
			if (!(CS$<>8__locals1.view == null))
			{
				(selectedOptions = new List<string>()).Add(SandboxUtils.PlayerIndexToString(CS$<>8__locals1.view.fighter.PlayerIndex));
			}
			else
			{
				selectedOptions = new List<string>();
			}
			viewData.selectedOptions = selectedOptions;
			dictionary.Add(key, viewData);
			string key2 = "fighter_index";
			MassSelectionDialog.ViewData viewData2 = new MassSelectionDialog.ViewData();
			viewData2.multiple = false;
			viewData2.options = (from x in battleState.Fighters
			where x.IsAlive
			select x.FighterIndex.ToString()).ToList<string>();
			List<string> selectedOptions2;
			if (!(CS$<>8__locals1.view == null))
			{
				(selectedOptions2 = new List<string>()).Add(CS$<>8__locals1.view.fighter.FighterIndex.ToString());
			}
			else
			{
				selectedOptions2 = new List<string>();
			}
			viewData2.selectedOptions = selectedOptions2;
			dictionary.Add(key2, viewData2);
			Dictionary<string, object> values = dictionary;
			UnitySingleton<UIManager>.instance.Show("MultipleFieldDialog", LayerType.Popup, ViewTransitionType.Active, null, new MultipleFieldDialog.ViewData
			{
				title = "Add Cards",
				onSubmit = new Action<Dictionary<string, object>>(CS$<>8__locals1.<OpenAddCards>g__callback|1),
				values = values
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06008F98 RID: 36760 RVA: 0x00157304 File Offset: 0x00155504
		public void OpenFighterDialog(InGameFighterInfoDialog view)
		{
			SandboxUtils.<>c__DisplayClass4_0 CS$<>8__locals1 = new SandboxUtils.<>c__DisplayClass4_0();
			CS$<>8__locals1.view = view;
			UnitySingleton<UIManager>.instance.Show("MultipleFieldDialog", LayerType.Popup, ViewTransitionType.Active, null, new MultipleFieldDialog.ViewData
			{
				title = "Update Fighter",
				onSubmit = new Action<Dictionary<string, object>>(CS$<>8__locals1.<OpenFighterDialog>g__callback|0),
				values = new Dictionary<string, object>
				{
					{
						"max_hp",
						CS$<>8__locals1.view.fighter.MaxHp
					},
					{
						"hp",
						CS$<>8__locals1.view.fighter.Hp
					},
					{
						"shield",
						CS$<>8__locals1.view.fighter.Shield
					}
				}
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06008F99 RID: 36761 RVA: 0x001573CC File Offset: 0x001555CC
		public void OpenEditEnergyDialog(EnergyView view)
		{
			SandboxUtils.<>c__DisplayClass5_0 CS$<>8__locals1 = new SandboxUtils.<>c__DisplayClass5_0();
			CS$<>8__locals1.view = view;
			UnitySingleton<UIManager>.instance.Show("MultipleFieldDialog", LayerType.Popup, ViewTransitionType.Active, null, new MultipleFieldDialog.ViewData
			{
				title = "Update Energy",
				onSubmit = new Action<Dictionary<string, object>>(CS$<>8__locals1.<OpenEditEnergyDialog>g__callback|0),
				values = new Dictionary<string, object>
				{
					{
						"energy",
						CS$<>8__locals1.view.playerState.Energy
					},
					{
						"energy_per_turn",
						CS$<>8__locals1.view.playerState.EnergyPerTurn
					},
					{
						"remnants",
						CS$<>8__locals1.view.playerState.Remnants
					},
					{
						"max_remnants",
						CS$<>8__locals1.view.playerState.MaxRemnants
					}
				}
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06008F9A RID: 36762 RVA: 0x001574B4 File Offset: 0x001556B4
		public static string PlayerIndexToString(uint index)
		{
			BattleController battleController = UnityEngine.Object.FindObjectOfType<BattleController>();
			if ((ulong)index != (ulong)((long)battleController.mainViewTeam))
			{
				return "opponent";
			}
			return "you";
		}

		// Token: 0x06008F9B RID: 36763 RVA: 0x001574E0 File Offset: 0x001556E0
		public static int PlayerIndexToInt(string index)
		{
			BattleController battleController = UnityEngine.Object.FindObjectOfType<BattleController>();
			if (!(index == "you"))
			{
				return 1 - battleController.mainViewTeam;
			}
			return battleController.mainViewTeam;
		}
	}
}
