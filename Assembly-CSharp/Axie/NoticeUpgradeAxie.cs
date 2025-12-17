using System;
using DG.Tweening;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000DB9 RID: 3513
	public class NoticeUpgradeAxie : MonoBehaviour
	{
		// Token: 0x170014FB RID: 5371
		// (get) Token: 0x06007809 RID: 30729 RVA: 0x0010C033 File Offset: 0x0010A233
		// (set) Token: 0x0600780A RID: 30730 RVA: 0x0010C03B File Offset: 0x0010A23B
		public string AxiePackedId
		{
			get
			{
				return this.axiePackedId;
			}
			set
			{
				this.axiePackedId = value;
				this.CheckUpgradeOrAwakenAxie();
			}
		}

		// Token: 0x170014FC RID: 5372
		// (get) Token: 0x0600780B RID: 30731 RVA: 0x0010C04A File Offset: 0x0010A24A
		// (set) Token: 0x0600780C RID: 30732 RVA: 0x0010C052 File Offset: 0x0010A252
		public bool CanUpgradeOrAwaken { get; private set; }

		// Token: 0x0600780D RID: 30733 RVA: 0x0010C05B File Offset: 0x0010A25B
		private void Awake()
		{
			if (this.animate && this.tfBubble != null)
			{
				this.tfBubble.anchoredPosition = Vector2.zero;
			}
		}

		// Token: 0x0600780E RID: 30734 RVA: 0x0010C084 File Offset: 0x0010A284
		private void Start()
		{
			if (this.animate && this.tfBubble != null)
			{
				this.tfBubble.anchoredPosition = Vector2.zero;
				this.tfBubble.DOBlendableLocalMoveBy(new Vector3(0f, 10f, 0f), 0.5f, false).SetLoops(-1, LoopType.Yoyo).SetDelay(UnityEngine.Random.Range(0.1f, 1f));
			}
		}

		// Token: 0x0600780F RID: 30735 RVA: 0x0010C0F8 File Offset: 0x0010A2F8
		private void OnEnable()
		{
			GameServerAPI.RegisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemChanges));
			GameServerAPI.RegisterStateChangeEvent<AxiesData>(new Action<AxiesData, AxiesData>(this.OnAxiesDataChange));
		}

		// Token: 0x06007810 RID: 30736 RVA: 0x0010C11C File Offset: 0x0010A31C
		private void OnDisable()
		{
			GameServerAPI.UnregisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemChanges));
			GameServerAPI.UnregisterStateChangeEvent<AxiesData>(new Action<AxiesData, AxiesData>(this.OnAxiesDataChange));
		}

		// Token: 0x06007811 RID: 30737 RVA: 0x0010C140 File Offset: 0x0010A340
		private void OnAxiesDataChange(AxiesData oldData, AxiesData newData)
		{
			this.CheckUpgradeOrAwakenAxie();
		}

		// Token: 0x06007812 RID: 30738 RVA: 0x0010C140 File Offset: 0x0010A340
		private void OnUserItemChanges(UserItemsData oldData, UserItemsData newData)
		{
			this.CheckUpgradeOrAwakenAxie();
		}

		// Token: 0x06007813 RID: 30739 RVA: 0x0010C148 File Offset: 0x0010A348
		private void CheckUpgradeOrAwakenAxie()
		{
			this.CanUpgradeOrAwaken = false;
			if (this.axiePackedId.IsNullOrEmpty())
			{
				return;
			}
			AxieData axieData = GameServerAPI.AxiesData.Find(this.AxiePackedId);
			if (axieData == null || !axieData.IsStarter())
			{
				this.root.SafeActive(false);
				return;
			}
			bool flag = UpgradeAxieService.CanUpgradePartAxie(axieData);
			bool flag2 = UpgradeAxieService.CanAwakenAxie(axieData);
			switch (this.type)
			{
			case NoticeUpgradeAxie.NoticeUpgradeAxieType.All:
				this.CanUpgradeOrAwaken = (flag2 || flag);
				break;
			case NoticeUpgradeAxie.NoticeUpgradeAxieType.Upgrade:
				this.CanUpgradeOrAwaken = flag;
				break;
			case NoticeUpgradeAxie.NoticeUpgradeAxieType.Awaken:
				this.CanUpgradeOrAwaken = flag2;
				break;
			}
			this.root.SafeActive(this.CanUpgradeOrAwaken);
		}

		// Token: 0x06007814 RID: 30740 RVA: 0x0010C1E8 File Offset: 0x0010A3E8
		public void OnClickBubble()
		{
			AxieData axieData = GameServerAPI.AxiesData.Find(this.axiePackedId);
			if (axieData == null)
			{
				return;
			}
			Utils.ShowAxieEvolution(axieData, null);
		}

		// Token: 0x040032D3 RID: 13011
		[SerializeField]
		public bool animate = true;

		// Token: 0x040032D4 RID: 13012
		[SerializeField]
		private RectTransform root;

		// Token: 0x040032D5 RID: 13013
		[SerializeField]
		private RectTransform tfBubble;

		// Token: 0x040032D6 RID: 13014
		[SerializeField]
		private NoticeUpgradeAxie.NoticeUpgradeAxieType type;

		// Token: 0x040032D7 RID: 13015
		private string axiePackedId;

		// Token: 0x02000DBA RID: 3514
		public enum NoticeUpgradeAxieType
		{
			// Token: 0x040032DA RID: 13018
			All,
			// Token: 0x040032DB RID: 13019
			Upgrade,
			// Token: 0x040032DC RID: 13020
			Awaken
		}
	}
}
