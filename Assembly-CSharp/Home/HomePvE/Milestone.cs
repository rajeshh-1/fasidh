using System;
using System.Collections.Generic;
using Axie;
using DG.Tweening;
using EasyButtons;
using Home.UpgradeAxie;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Home.HomePvE
{
	// Token: 0x0200017D RID: 381
	public class Milestone : MonoBehaviour
	{
		// Token: 0x060009EB RID: 2539 RVA: 0x0001C364 File Offset: 0x0001A564
		public void Reset(int currentBodyStage)
		{
			for (int i = 0; i < this.items.Count; i++)
			{
				MilestoneItem milestoneItem = this.items[i];
				milestoneItem.Sprite = this.spriteChest;
				milestoneItem.Lock();
			}
			this.SetStar(0, false);
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x0001C3AC File Offset: 0x0001A5AC
		public void SetData(int currentBodyStage, int totalStar, List<Milestone.Data> data)
		{
			this.itemDatas.Clear();
			this.itemDatas.AddRange(data);
			this.Init(currentBodyStage);
			this.LockAll();
			this.Refresh();
			this.SetStar(totalStar, true);
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x0001C3E0 File Offset: 0x0001A5E0
		[Button]
		public void Init(int currentBodyStage)
		{
			this.items.DestroyChildren<MilestoneItem>();
			for (int i = 0; i < this.itemDatas.Count; i++)
			{
				Milestone.Data data = this.itemDatas[i];
				if (data.bodyStage == currentBodyStage)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.refItem, this.itemGroup);
					MilestoneItem component = gameObject.GetComponent<MilestoneItem>();
					gameObject.SetActive(true);
					this.items.Add(component);
					component.Rewards = data.rewards.ToArray();
					component.Star = data.star;
					component.Claimed = data.claimed;
					component.Sprite = (data.claimed ? this.spriteReceived : this.spriteChest);
					component.OnClicked.AddListener(new UnityAction<MilestoneItem>(this.OnItemClicked));
					component.OnClickOutside.AddListener(new UnityAction<MilestoneItem>(this.OnItemClick_Outside));
					component.OnShowTooltip.AddListener(new UnityAction<MilestoneItem>(this.OnShowTooltip));
					component.OnHideTooltip.AddListener(new UnityAction<MilestoneItem>(this.OnHideTooltip));
					component.Lock();
					component.gameObject.name = this.refItem.name + "_" + component.Star.ToString();
				}
			}
			this.Refresh();
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x0001C534 File Offset: 0x0001A734
		private void LockAll()
		{
			for (int i = 0; i < this.items.Count; i++)
			{
				this.items[i].Lock();
			}
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x0001C568 File Offset: 0x0001A768
		private void Refresh()
		{
			float width = (this.refItem.transform.parent as RectTransform).rect.width;
			float num = -width / 2f;
			for (int i = 0; i < this.items.Count; i++)
			{
				MilestoneItem milestoneItem = this.items[i];
				int star = this.itemDatas[i].star;
				milestoneItem.Star = star;
				if (this.maxStar < star)
				{
					this.maxStar = star;
				}
			}
			for (int j = 0; j < this.items.Count; j++)
			{
				MilestoneItem milestoneItem2 = this.items[j];
				int star2 = milestoneItem2.Star;
				float num2 = width / (float)this.maxStar;
				RectTransform rectTransform = milestoneItem2.transform as RectTransform;
				Vector3 anchoredPosition3D = rectTransform.anchoredPosition3D;
				anchoredPosition3D.x = (float)star2 * num2 + num;
				rectTransform.anchoredPosition3D = anchoredPosition3D;
			}
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x0001C654 File Offset: 0x0001A854
		[Button]
		public void SetStar(int star, bool animation = false)
		{
			this.percent = (float)star / (float)this.maxStar;
			this.percent = Mathf.Clamp01(this.percent);
			this.totalStar = star;
			this.txtTotalStar.SafeText(star);
			if (animation)
			{
				this.slider.DOValue(this.percent, 0.5f, false);
			}
			else
			{
				this.slider.value = this.percent;
			}
			for (int i = 0; i < this.items.Count; i++)
			{
				MilestoneItem milestoneItem = this.items[i];
				if (star >= milestoneItem.Star)
				{
					milestoneItem.Unlock();
				}
			}
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x0001C6FC File Offset: 0x0001A8FC
		public bool IsAllClaimedItem()
		{
			foreach (Milestone.Data data in this.itemDatas)
			{
				if (this.totalStar >= data.star && !data.claimed)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x0001C768 File Offset: 0x0001A968
		private void OnItemClicked(MilestoneItem item)
		{
			this.OnShowTooltip(item);
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x0001C771 File Offset: 0x0001A971
		private void OnItemClick_Outside(MilestoneItem item)
		{
			this.OnHideTooltip(item);
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x0001C77C File Offset: 0x0001A97C
		private void OnShowTooltip(MilestoneItem item)
		{
			this.tooltip.gameObject.SetActive(true);
			this.tooltip.Show(item.Star, item.Rewards, item.IsClaimable, item.Claimed);
			this.tooltip.transform.position = item.transform.position;
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x0001C7D8 File Offset: 0x0001A9D8
		private void OnHideTooltip(MilestoneItem item)
		{
			this.tooltip.gameObject.SetActive(false);
		}

		// Token: 0x040005EB RID: 1515
		[SerializeField]
		private List<Milestone.Data> itemDatas = new List<Milestone.Data>();

		// Token: 0x040005EC RID: 1516
		[SerializeField]
		private Transform itemGroup;

		// Token: 0x040005ED RID: 1517
		[SerializeField]
		private GameObject refItem;

		// Token: 0x040005EE RID: 1518
		[SerializeField]
		private Sprite spriteReceived;

		// Token: 0x040005EF RID: 1519
		[SerializeField]
		private Sprite spriteChest;

		// Token: 0x040005F0 RID: 1520
		[SerializeField]
		private Slider slider;

		// Token: 0x040005F1 RID: 1521
		[SerializeField]
		private TextMeshProUGUI txtTotalStar;

		// Token: 0x040005F2 RID: 1522
		[SerializeField]
		private List<MilestoneItem> items = new List<MilestoneItem>();

		// Token: 0x040005F3 RID: 1523
		[SerializeField]
		private RewardTooltip tooltip;

		// Token: 0x040005F4 RID: 1524
		private int maxStar = 1;

		// Token: 0x040005F5 RID: 1525
		private float percent;

		// Token: 0x040005F6 RID: 1526
		private int totalStar;

		// Token: 0x0200017E RID: 382
		[Serializable]
		public class Data
		{
			// Token: 0x040005F7 RID: 1527
			public int bodyStage;

			// Token: 0x040005F8 RID: 1528
			public int star;

			// Token: 0x040005F9 RID: 1529
			public List<UserItem> rewards = new List<UserItem>();

			// Token: 0x040005FA RID: 1530
			public bool claimed;
		}
	}
}
