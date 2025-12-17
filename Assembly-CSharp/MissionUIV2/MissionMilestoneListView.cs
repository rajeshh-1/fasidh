using System;
using System.Collections;
using System.Collections.Generic;
using Axie;
using MissionUI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MissionUIV2
{
	// Token: 0x020000CA RID: 202
	public class MissionMilestoneListView : MonoBehaviour
	{
		// Token: 0x06000634 RID: 1588 RVA: 0x0001158C File Offset: 0x0000F78C
		public void SetData(Mission mission, Sprite sprPoint, Action<Mission.Milestone> onClick)
		{
			this.onMilestoneClick = onClick;
			this.sprPoint = sprPoint;
			this.mission = mission;
			Mission mission2 = this.mission;
			if (mission2.milestones == null)
			{
				mission2.milestones = new List<Mission.Milestone>();
			}
			Utils.ShowCachedViews<Mission.Milestone, MilestoneItemView>(this.prefabMilestoneItem, mission.milestones, this.cachedMilestoneItemViews, delegate(MilestoneItemView cell, Mission.Milestone data)
			{
				cell.SetId(data.index.ToString());
				cell.SetPointIcon(sprPoint);
				cell.SetRequirement(data.point);
				cell.SetSelectAction(new Action<MilestoneItemView>(this.OnMilestoneClicked));
				ItemView_Mission.IconType iconType = ItemView_Mission.IconType.Lock;
				Mission.State state = mission.GetState(data);
				if (state == Mission.State.Claimed)
				{
					iconType = ItemView_Mission.IconType.Check;
					cell.SetState(MilestoneItemView.State.Claimed);
				}
				else if (state == Mission.State.Completed)
				{
					iconType = ItemView_Mission.IconType.None;
					cell.SetState(MilestoneItemView.State.Claimable);
				}
				else
				{
					cell.SetState(MilestoneItemView.State.Normal);
				}
				cell.SetChest(data.boxImage, iconType);
			});
			base.StopAllCoroutines();
			base.StartCoroutine(this.UpdateTime());
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)this.prefabMilestoneItem.transform.parent);
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00011644 File Offset: 0x0000F844
		private void OnMilestoneClicked(MilestoneItemView clickedItem)
		{
			Mission.Milestone obj = this.mission.milestones.Find((Mission.Milestone m) => m.index.ToString() == clickedItem.Id);
			Action<Mission.Milestone> action = this.onMilestoneClick;
			if (action == null)
			{
				return;
			}
			action(obj);
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0001168C File Offset: 0x0000F88C
		public void SelectMilestone(int milestoneId)
		{
			this.selectingId = milestoneId.ToString();
			this.cachedMilestoneItemViews.ForEach(delegate(MilestoneItemView itemView)
			{
				itemView.SetSelected(itemView.Id == this.selectingId);
			});
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x000116B4 File Offset: 0x0000F8B4
		public void FocusOnSelectingCell()
		{
			MilestoneItemView milestoneItemView = this.cachedMilestoneItemViews.Find((MilestoneItemView itemView) => itemView.Id == this.selectingId);
			if (milestoneItemView == null)
			{
				return;
			}
			Vector2 snapToPositionToBringChildIntoView = this.scrollRect.GetSnapToPositionToBringChildIntoView(milestoneItemView.GetComponent<RectTransform>());
			snapToPositionToBringChildIntoView.x = Mathf.Min(snapToPositionToBringChildIntoView.x, 0f);
			this.scrollRect.content.localPosition = snapToPositionToBringChildIntoView;
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00011722 File Offset: 0x0000F922
		private IEnumerator UpdateTime()
		{
			WaitForSeconds waitTime = new WaitForSeconds(1f);
			for (;;)
			{
				this.UpdateInfoText();
				yield return waitTime;
			}
			yield break;
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x00011734 File Offset: 0x0000F934
		private void UpdateInfoText()
		{
			long seconds = (long)(this.mission.endTime - DateTime.UtcNow).TotalSeconds;
			this.textInfo.text = I2L.mission_hub_milestone_reset.Replace("{day}", seconds.GetDayHourFormat(false));
			this.textInfo.SafeActive(false);
		}

		// Token: 0x04000379 RID: 889
		[SerializeField]
		private TMP_Text textInfo;

		// Token: 0x0400037A RID: 890
		[SerializeField]
		private MilestoneItemView prefabMilestoneItem;

		// Token: 0x0400037B RID: 891
		[SerializeField]
		private ScrollRect scrollRect;

		// Token: 0x0400037C RID: 892
		private List<MilestoneItemView> cachedMilestoneItemViews = new List<MilestoneItemView>();

		// Token: 0x0400037D RID: 893
		private string selectingId;

		// Token: 0x0400037E RID: 894
		private Mission mission;

		// Token: 0x0400037F RID: 895
		private Sprite sprPoint;

		// Token: 0x04000380 RID: 896
		private Action<Mission.Milestone> onMilestoneClick;
	}
}
