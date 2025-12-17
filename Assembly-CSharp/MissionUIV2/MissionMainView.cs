using System;
using System.Collections;
using System.Collections.Generic;
using Axie;
using AxieCore.Singleton;
using Core;
using Core.UIScrollView;
using MissionUI.Common;
using TMPro;
using UIManagement;
using UnityEngine;

namespace MissionUIV2
{
	// Token: 0x020000C4 RID: 196
	public class MissionMainView : MonoBehaviour
	{
		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x00010D28 File Offset: 0x0000EF28
		private int QuestCount
		{
			get
			{
				Mission mission = this.mission;
				int? num;
				if (mission == null)
				{
					num = null;
				}
				else
				{
					List<Mission.Quest> quests = mission.quests;
					num = ((quests != null) ? new int?(quests.Count) : null);
				}
				int? num2 = num;
				return num2.GetValueOrDefault();
			}
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00010D70 File Offset: 0x0000EF70
		private void Awake()
		{
			this.textNoMission.text = I2L.mission_hub_no_mission;
			this.scrollView.FuncItemType = ((int _) => "item");
			this.scrollView.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplay);
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00010DD0 File Offset: 0x0000EFD0
		public void SetData(Mission mission)
		{
			this.mission = mission;
			this.textNoMission.gameObject.SetActive(this.QuestCount == 0);
			this.scrollView.DataSource = mission.quests;
			this.scrollView.Rebuild(RebuildType.All);
			base.StopAllCoroutines();
			base.StartCoroutine(this.UpdateTime());
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00010E30 File Offset: 0x0000F030
		public void OnItemDisplay(ScrollViewItem viewItem)
		{
			MissionCellViewV2 component = viewItem.GetComponent<MissionCellViewV2>();
			Mission.Quest quest = (Mission.Quest)this.scrollView.DataSource[viewItem.Index];
			component.SetId(viewItem.Index);
			component.SetName(quest.Name, quest.Desc, quest.total);
			component.SetProgress(quest.progress, quest.total);
			component.ClearRewards();
			Env.Mission mission = HttpConstants.Current.mission;
			string spritePointName = mission.GetSpritePointName(this.mission.id);
			component.AddReward(new RewardPoint
			{
				itemId = spritePointName,
				quantity = quest.point,
				tooltipType = TooltipType.MissionPoint,
				missionType = this.mission.id
			});
			foreach (ItemPackEntry itemPackEntry in quest.ItemPack().entries)
			{
				component.AddReward(itemPackEntry.itemId, itemPackEntry.minQuantity);
			}
			ItemView_Mission.IconType iconType = (quest.State == Mission.State.Claimed) ? ItemView_Mission.IconType.Check : ItemView_Mission.IconType.None;
			component.BuildRewardsLayout(iconType);
			if (quest.isBonus)
			{
				component.SetBorder(I2L.mission_hub_mission_bonus, HttpConstants.Current.mission.colorBonusBorder);
			}
			else
			{
				component.HideBorder();
			}
			component.ShowCompletedOverlay(quest.State == Mission.State.Claimed);
			component.ResetAllButtons();
			component.SetCellBG(false);
			if (quest.State == Mission.State.Claimed)
			{
				component.TextProgress.text = I2L.mission_hub_mission_completed;
				component.ShowActionButton(null, mission.actionSprNameCompleted, true, false);
				component.SetCellBG(true);
				return;
			}
			if (quest.State == Mission.State.Completed)
			{
				component.TextProgress.text = I2L.mission_hub_click_to_claim;
				component.ShowActionButton(new Action<MissionCellViewV2>(this.OnMissionClaimClicked), mission.actionSprNameClaim, true, true);
				component.SetClickAction(new Action<MissionCellViewV2>(this.OnMissionClaimClicked));
				component.SetCellBG(true);
				return;
			}
			if (HomeCentreUtils.IsActionSupported(quest.action))
			{
				component.ShowActionButton(new Action<MissionCellViewV2>(this.OnMissionActionClicked), MissionUtils.GetActionSpriteNames(quest.action), false, false);
			}
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00011058 File Offset: 0x0000F258
		private void OnMissionActionClicked(MissionCellViewV2 cellView)
		{
			int index = (int)cellView.Id;
			string action = this.mission.quests[index].action.ToLower();
			if (HomeCentreUtils.IsActionSupported(action) && HomeCentreUtils.TryExecuteAction(action, true))
			{
				UnitySingleton<UIManager>.instance.Hide("Mission/MissionHubV2", LayerType.Panel, ViewTransitionType.None, 0f);
				HomeCentreUtils.TryExecuteAction(action, false);
			}
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x000110BC File Offset: 0x0000F2BC
		private IEnumerator UpdateTime()
		{
			WaitForSeconds waitTime = new WaitForSeconds(1f);
			this.textInfo.gameObject.SetActive(true);
			for (;;)
			{
				long num = (long)(this.mission.endTime - DateTime.UtcNow).TotalSeconds;
				this.textInfo.text = I2L.mission_hub_end_after.Replace("{time}", num.GetDayHourFormat(false));
				string id = this.mission.id;
				this.textTitle.text = I2L.SafeGet("Mission/mission_title_" + id, id.ToLower(), null);
				if (num <= 0L)
				{
					break;
				}
				yield return waitTime;
			}
			this.textInfo.gameObject.SetActive(false);
			yield break;
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x000110CC File Offset: 0x0000F2CC
		private void OnMissionClaimClicked(MissionCellViewV2 cell)
		{
			int index = (int)cell.Id;
			Action<Mission.Quest> action = this.onMissionClaimClick;
			if (action == null)
			{
				return;
			}
			action(this.mission.quests[index]);
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00011106 File Offset: 0x0000F306
		public void SetMissionClaimClick(Action<Mission.Quest> action)
		{
			this.onMissionClaimClick = action;
		}

		// Token: 0x0400035B RID: 859
		[SerializeField]
		private TMP_Text textTitle;

		// Token: 0x0400035C RID: 860
		[SerializeField]
		private TMP_Text textInfo;

		// Token: 0x0400035D RID: 861
		[SerializeField]
		private TMP_Text textNoMission;

		// Token: 0x0400035E RID: 862
		[SerializeField]
		private ScrollView scrollView;

		// Token: 0x0400035F RID: 863
		private Mission mission;

		// Token: 0x04000360 RID: 864
		private Action<Mission.Quest> onMissionClaimClick;
	}
}
