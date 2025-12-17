using System;
using System.Collections.Generic;
using Axie;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MissionUI.Common
{
	// Token: 0x020000D4 RID: 212
	public class MissionCellViewV2 : MonoBehaviour
	{
		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x00011D01 File Offset: 0x0000FF01
		public TMP_Text TextProgress
		{
			get
			{
				return this.textProgress;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x00011D09 File Offset: 0x0000FF09
		public Image ImageProgress
		{
			get
			{
				return this.imageProgress;
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x00011D11 File Offset: 0x0000FF11
		public object Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00011D19 File Offset: 0x0000FF19
		private void Awake()
		{
			this.prefabItemView.gameObject.SetActive(false);
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x00011D2C File Offset: 0x0000FF2C
		public void SetId(object id)
		{
			this.id = id;
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x00011D35 File Offset: 0x0000FF35
		public void SetName(string name)
		{
			this.textTitle.text = name;
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x00011D44 File Offset: 0x0000FF44
		public void SetName(string name, string desc, int quantity)
		{
			if (name == desc)
			{
				this.textTitle.text = desc.Replace("{quantity}", quantity.ToString());
				return;
			}
			this.textTitle.text = I2L.mission_hub_name_and_desc.Replace("{name}", name).Replace("{desc}", desc).Replace("{quantity}", quantity.ToString());
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x00011DB0 File Offset: 0x0000FFB0
		public void SetProgress(int current, int max)
		{
			bool flag = max <= 0;
			string arg = flag ? "∞" : max.ToString();
			this.textProgress.text = string.Format("{0}/{1}", current, arg);
			if (flag)
			{
				this.imageProgress.fillAmount = ((current == 0) ? 0f : 1f);
				return;
			}
			this.imageProgress.fillAmount = Mathf.Min((float)current / (float)max, 1f);
			this.imageProgress.sprite = this.spriteDictionary.GetGameObjectById<Sprite>((current >= max) ? "progress_completed" : "progress_normal");
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x00011E4F File Offset: 0x0001004F
		public void SetCellBG(bool isCompleted)
		{
			this.imageCellBG.sprite = this.spriteDictionary.GetGameObjectById<Sprite>(isCompleted ? "cell_bg_completed" : "cell_bg_normal");
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x00011E76 File Offset: 0x00010076
		public void SetBorder(string borderName, Color color)
		{
			this.imageBorderOverlay.color = color;
			this.textBorderOverlay.text = borderName;
			this.imageBorderOverlay.gameObject.SetActive(true);
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x00011EA1 File Offset: 0x000100A1
		public void HideBorder()
		{
			this.imageBorderOverlay.gameObject.SetActive(false);
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x00011EB4 File Offset: 0x000100B4
		public void AddReward(string itemId, int quantity)
		{
			this.listRewardItems.Add(new RewardItem
			{
				itemId = itemId,
				quantity = quantity
			});
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00011ED4 File Offset: 0x000100D4
		public void AddReward(RewardPoint rewardPoint)
		{
			this.listRewardItems.Add(rewardPoint);
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x00011EE2 File Offset: 0x000100E2
		public void AddReward(UserItem packItem)
		{
			this.AddReward(packItem.itemID, packItem.quantity);
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x00011EF6 File Offset: 0x000100F6
		public void ShowCompletedOverlay(bool value)
		{
			this.tfCompletedOverlay.gameObject.SetActive(value);
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00011F0C File Offset: 0x0001010C
		public void BuildRewardsLayout(ItemView_Mission.IconType iconType = ItemView_Mission.IconType.None)
		{
			LayoutElement component = this.scrollRectReward.GetComponent<LayoutElement>();
			if (component == null)
			{
				Debug.LogError("Something must be wrong!");
				return;
			}
			component.minWidth = ((this.listRewardItems.Count == 1) ? this.rewardOneItemSize : this.rewardManyItemsSize);
			this.scrollRectReward.enabled = (this.listRewardItems.Count > this.numItemToEnableScroll);
			Utils.ShowCachedViews<RewardItem, ItemView_Mission>(this.prefabItemView, this.listRewardItems, this.cacheItemViews, delegate(ItemView_Mission cell, RewardItem data)
			{
				cell.ShowIconInfo(iconType);
				RewardPoint rewardPoint = data as RewardPoint;
				if (rewardPoint != null)
				{
					cell.SetItem(rewardPoint);
					return;
				}
				cell.SetItem(data);
			});
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x00011FA9 File Offset: 0x000101A9
		public void ClearRewards()
		{
			this.listRewardItems.Clear();
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x00011FB8 File Offset: 0x000101B8
		public void ShowActionButton(Action<MissionCellViewV2> action, string sprName, bool isCompleted = false, bool playShakingAnim = false)
		{
			this.imageActionBG.sprite = this.spriteDictionary.GetGameObjectById<Sprite>(isCompleted ? "action_bg_completed" : "action_bg_normal");
			this.tfButtonAction.gameObject.SetActive(true);
			this.onActionClick = action;
			this.giftShakingAnimator.enabled = playShakingAnim;
			this.imageAction.LoadSpriteAsync(sprName, null);
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0001201C File Offset: 0x0001021C
		public void SetClickAction(Action<MissionCellViewV2> action)
		{
			this.onClaimClick = action;
			this.mainCursorSource.enabled = true;
			this.actionCursorSource.enabled = false;
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x00012040 File Offset: 0x00010240
		public void ResetAllButtons()
		{
			this.tfButtonAction.gameObject.SetActive(false);
			this.giftShakingAnimator.enabled = false;
			this.onActionClick = null;
			this.onClaimClick = null;
			this.mainCursorSource.enabled = false;
			this.actionCursorSource.enabled = true;
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x00012090 File Offset: 0x00010290
		public void OnActionClicked()
		{
			Action<MissionCellViewV2> action = this.onActionClick;
			if (action == null)
			{
				return;
			}
			action(this);
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x000120A3 File Offset: 0x000102A3
		public void OnClaimClicked()
		{
			Action<MissionCellViewV2> action = this.onClaimClick;
			if (action == null)
			{
				return;
			}
			action(this);
		}

		// Token: 0x040003A8 RID: 936
		[SerializeField]
		[Header("Detail")]
		private TMP_Text textTitle;

		// Token: 0x040003A9 RID: 937
		[SerializeField]
		private TMP_Text textProgress;

		// Token: 0x040003AA RID: 938
		[SerializeField]
		private Image imageCellBG;

		// Token: 0x040003AB RID: 939
		[SerializeField]
		private Image imageProgress;

		// Token: 0x040003AC RID: 940
		[SerializeField]
		[Header("Rewards")]
		private ItemView_Mission prefabItemView;

		// Token: 0x040003AD RID: 941
		[SerializeField]
		private ScrollRect scrollRectReward;

		// Token: 0x040003AE RID: 942
		[SerializeField]
		private float rewardOneItemSize;

		// Token: 0x040003AF RID: 943
		[SerializeField]
		private float rewardManyItemsSize;

		// Token: 0x040003B0 RID: 944
		[SerializeField]
		private int numItemToEnableScroll = 3;

		// Token: 0x040003B1 RID: 945
		[SerializeField]
		private Animator giftShakingAnimator;

		// Token: 0x040003B2 RID: 946
		[Header("Button Group")]
		[SerializeField]
		private Transform tfButtonAction;

		// Token: 0x040003B3 RID: 947
		[SerializeField]
		private Image imageActionBG;

		// Token: 0x040003B4 RID: 948
		[SerializeField]
		private Image imageAction;

		// Token: 0x040003B5 RID: 949
		[SerializeField]
		private CursorSource mainCursorSource;

		// Token: 0x040003B6 RID: 950
		[SerializeField]
		private CursorSource actionCursorSource;

		// Token: 0x040003B7 RID: 951
		[Header("Border Overlay")]
		[SerializeField]
		private Image imageBorderOverlay;

		// Token: 0x040003B8 RID: 952
		[SerializeField]
		private TMP_Text textBorderOverlay;

		// Token: 0x040003B9 RID: 953
		[Header("Completed Overlay")]
		[SerializeField]
		private Transform tfCompletedOverlay;

		// Token: 0x040003BA RID: 954
		[SerializeField]
		private ObjectDictionary spriteDictionary;

		// Token: 0x040003BB RID: 955
		private object id;

		// Token: 0x040003BC RID: 956
		private List<ItemView_Mission> cacheItemViews = new List<ItemView_Mission>();

		// Token: 0x040003BD RID: 957
		private List<RewardItem> listRewardItems = new List<RewardItem>();

		// Token: 0x040003BE RID: 958
		private Action<MissionCellViewV2> onActionClick;

		// Token: 0x040003BF RID: 959
		private Action<MissionCellViewV2> onClaimClick;
	}
}
