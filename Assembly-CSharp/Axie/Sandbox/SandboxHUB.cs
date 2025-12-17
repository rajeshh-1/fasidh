using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;
using Origin.State;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;

namespace Axie.Sandbox
{
	// Token: 0x02001349 RID: 4937
	public class SandboxHUB : BaseUIView
	{
		// Token: 0x06008F86 RID: 36742 RVA: 0x00156A63 File Offset: 0x00154C63
		protected override void OnBeforeShow(object initData)
		{
			this.statusBigTemplate.SafeActive(false);
			this.FillUnactiveStatuses();
		}

		// Token: 0x06008F87 RID: 36743 RVA: 0x00156A78 File Offset: 0x00154C78
		private void FillUnactiveStatuses()
		{
			List<StatusState> list = (from x in UnityEngine.Object.FindObjectOfType<BattleController>().battleState.GetAllStatuses()
			where !x.IsActive
			select x).ToList<StatusState>();
			list = list.Where(delegate(StatusState x)
			{
				StatusInfo statusInfo = Locator<DataSystem>.Instance.Get<StatusInfos>(null).Get(x.Info.statusCode);
				return statusInfo != null && statusInfo.image.IsOk();
			}).ToList<StatusState>();
			for (int i = 0; i < list.Count; i++)
			{
				StatusState theState = list[i];
				if (this.poolBig.Count <= i)
				{
					StatusView item = UnityEngine.Object.Instantiate<StatusView>(this.statusBigTemplate, Vector3.zero, Quaternion.Euler(0f, 0f, 0f), this.parentBigStatuses);
					this.poolBig.Add(item);
				}
				this.poolBig[i].Setup(theState);
				this.poolBig[i].SetTooltipVisible(true);
				this.poolBig[i].SetupStackAndNameFighterInfo(999, 3);
			}
			for (int j = 0; j < this.poolBig.Count; j++)
			{
				this.poolBig[j].gameObject.SetActive(j < list.Count);
			}
		}

		// Token: 0x06008F88 RID: 36744 RVA: 0x00156BC4 File Offset: 0x00154DC4
		public void OnSkipToTurn()
		{
			int value;
			if (!int.TryParse(this.skipToTurn.text, out value))
			{
				return;
			}
			UpdateBattleState state = new UpdateBattleState
			{
				turn_number = new int?(value)
			};
			UnityEngine.Object.FindObjectOfType<BattleController>().connection.Request(RequestJsons.UpdateBattleState(state));
			this.Hide();
		}

		// Token: 0x06008F89 RID: 36745 RVA: 0x00156C14 File Offset: 0x00154E14
		public void OnSkipBotTurn()
		{
			UpdateBattleState state = new UpdateBattleState
			{
				skip_bot_action = new bool?(true)
			};
			UnityEngine.Object.FindObjectOfType<BattleController>().connection.Request(RequestJsons.UpdateBattleState(state));
			this.Hide();
		}

		// Token: 0x06008F8A RID: 36746 RVA: 0x00156C4E File Offset: 0x00154E4E
		public void OnAddCards()
		{
			SandboxUtils.OpenAddCards(null);
			this.Hide();
		}

		// Token: 0x06008F8B RID: 36747 RVA: 0x00156C5C File Offset: 0x00154E5C
		public void OnSummonFighter()
		{
			SandboxHUB.<>c__DisplayClass9_0 CS$<>8__locals1 = new SandboxHUB.<>c__DisplayClass9_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.battleController = UnityEngine.Object.FindObjectOfType<BattleController>();
			DataSystem instance = Locator<DataSystem>.Instance;
			UIManager instance2 = UnitySingleton<UIManager>.instance;
			string viewName = "MultipleFieldDialog";
			LayerType layerType = LayerType.Popup;
			ViewTransitionType transitionType = ViewTransitionType.Active;
			UnityAction<BaseUIView> onShownCompleted = null;
			MultipleFieldDialog.ViewData viewData = new MultipleFieldDialog.ViewData();
			viewData.title = "Summon Fighter";
			viewData.onSubmit = new Action<Dictionary<string, object>>(CS$<>8__locals1.<OnSummonFighter>g__callback|0);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			string key = "fighter_code";
			MassSelectionDialog.ViewData viewData2 = new MassSelectionDialog.ViewData();
			viewData2.multiple = false;
			viewData2.options = (from x in instance.Get<SummonerInfos>(null)
			select x.tag).ToList<string>();
			viewData2.selectedOptions = new List<string>
			{
				"Clover"
			};
			dictionary.Add(key, viewData2);
			dictionary.Add("character_class", new MassSelectionDialog.ViewData
			{
				multiple = false,
				options = GameDefines.AxieClassNames.ToList<string>(),
				selectedOptions = new List<string>
				{
					"Plant"
				}
			});
			dictionary.Add("player_index", new MassSelectionDialog.ViewData
			{
				multiple = false,
				options = SandboxDefine.players,
				selectedOptions = new List<string>
				{
					"you"
				}
			});
			dictionary.Add("position", new MassSelectionDialog.ViewData
			{
				multiple = false,
				options = SandboxDefine.positions,
				selectedOptions = new List<string>
				{
					SandboxDefine.positions.First<string>()
				}
			});
			dictionary.Add("max_hp", "100");
			dictionary.Add("hp", "100");
			dictionary.Add("shield", "0");
			viewData.values = dictionary;
			instance2.Show(viewName, layerType, transitionType, onShownCompleted, viewData, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x04004581 RID: 17793
		public TMP_InputField skipToTurn;

		// Token: 0x04004582 RID: 17794
		public StatusView statusBigTemplate;

		// Token: 0x04004583 RID: 17795
		public RectTransform parentBigStatuses;

		// Token: 0x04004584 RID: 17796
		protected readonly List<StatusView> poolBig = new List<StatusView>();
	}
}
