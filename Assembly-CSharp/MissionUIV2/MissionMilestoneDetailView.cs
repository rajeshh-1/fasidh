using System;
using System.Collections.Generic;
using Axie;
using MissionUI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MissionUIV2
{
	// Token: 0x020000C7 RID: 199
	public class MissionMilestoneDetailView : MonoBehaviour
	{
		// Token: 0x06000627 RID: 1575 RVA: 0x00011232 File Offset: 0x0000F432
		private void Awake()
		{
			this.buttonClaim.onClick.AddListener(delegate
			{
				Action<Mission.Milestone> action = this.onMilestoneClaimClick;
				if (action == null)
				{
					return;
				}
				action(this.milestone);
			});
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00011250 File Offset: 0x0000F450
		public void SetData(Mission mission, Sprite sprPoint)
		{
			this.mission = mission;
			this.sprPoint = sprPoint;
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00011260 File Offset: 0x0000F460
		public void SelectMilestone(int index)
		{
			if (this.mission.milestones.Count == 0)
			{
				return;
			}
			this.milestoneIndex = this.mission.milestones.FindIndex((Mission.Milestone milestone) => milestone.index == index);
			this.milestoneIndex = Mathf.Clamp(this.milestoneIndex, 0, this.mission.milestones.Count - 1);
			this.milestone = this.mission.milestones[this.milestoneIndex];
			this.UpdateTitleInfo();
			this.UpdateRewardItems();
			this.UpdateMilestoneState();
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)this.prefabRewardItem.transform.parent);
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)base.transform);
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x0001132C File Offset: 0x0000F52C
		private void UpdateTitleInfo()
		{
			this.prefabRewardItem.gameObject.SetActive(false);
			this.textTitle.text = I2L.mission_hub_milestone_title.Replace("{num}", (this.milestoneIndex + 1).ToString());
			this.textInfo.text = I2L.mission_hub_milestone_info.Replace("{num}", this.milestone.point.ToString()).Replace("{type}", this.mission.id.Capitalize());
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x000113B8 File Offset: 0x0000F5B8
		private void UpdateRewardItems()
		{
			Mission.State milestoneState = this.mission.GetState(this.milestone);
			Utils.ShowCachedViews<ItemPackEntry, ItemView_Mission>(this.prefabRewardItem, this.milestone.ItemPack().entries, this.cachedItemViews, delegate(ItemView_Mission cell, ItemPackEntry data)
			{
				cell.SetItem(data.itemId, data.minQuantity);
				if (milestoneState == Mission.State.Claimed)
				{
					cell.ShowIconInfo(ItemView_Mission.IconType.Check);
					return;
				}
				cell.ShowIconInfo(ItemView_Mission.IconType.Lock);
			});
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00011410 File Offset: 0x0000F610
		private void UpdateMilestoneState()
		{
			this.textCompleted.gameObject.SetActive(false);
			this.tfButtonGroup.gameObject.SetActive(false);
			this.tfProgressGroup.gameObject.SetActive(false);
			if (this.mission.GetState(this.milestone) == Mission.State.Claimed)
			{
				this.textCompleted.gameObject.SetActive(true);
				return;
			}
			if (this.mission.point >= this.milestone.point)
			{
				this.tfButtonGroup.gameObject.SetActive(true);
				return;
			}
			this.tfProgressGroup.gameObject.SetActive(true);
			this.textProgress.text = string.Format("{0}/{1}", this.mission.point, this.milestone.point);
			this.imageProgress.fillAmount = (float)this.mission.point / (float)this.milestone.point;
			this.imageProgressIcon.SafeSprite(this.sprPoint);
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0001151B File Offset: 0x0000F71B
		public void SetClaimAction(Action<Mission.Milestone> action)
		{
			this.onMilestoneClaimClick = action;
		}

		// Token: 0x04000367 RID: 871
		[SerializeField]
		private TMP_Text textTitle;

		// Token: 0x04000368 RID: 872
		[SerializeField]
		private TMP_Text textInfo;

		// Token: 0x04000369 RID: 873
		[SerializeField]
		private ItemView_Mission prefabRewardItem;

		// Token: 0x0400036A RID: 874
		[SerializeField]
		private Image imageProgress;

		// Token: 0x0400036B RID: 875
		[SerializeField]
		private Image imageProgressIcon;

		// Token: 0x0400036C RID: 876
		[SerializeField]
		private TMP_Text textProgress;

		// Token: 0x0400036D RID: 877
		[SerializeField]
		private Button buttonClaim;

		// Token: 0x0400036E RID: 878
		[SerializeField]
		private Transform tfButtonGroup;

		// Token: 0x0400036F RID: 879
		[SerializeField]
		private Transform tfProgressGroup;

		// Token: 0x04000370 RID: 880
		[SerializeField]
		private TMP_Text textCompleted;

		// Token: 0x04000371 RID: 881
		private List<ItemView_Mission> cachedItemViews = new List<ItemView_Mission>();

		// Token: 0x04000372 RID: 882
		private int milestoneIndex;

		// Token: 0x04000373 RID: 883
		private Mission mission;

		// Token: 0x04000374 RID: 884
		private Mission.Milestone milestone;

		// Token: 0x04000375 RID: 885
		private Sprite sprPoint;

		// Token: 0x04000376 RID: 886
		private Action<Mission.Milestone> onMilestoneClaimClick;
	}
}
