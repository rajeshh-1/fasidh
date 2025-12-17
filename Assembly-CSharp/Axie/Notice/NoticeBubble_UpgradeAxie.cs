using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie.Notice
{
	// Token: 0x020012FF RID: 4863
	public class NoticeBubble_UpgradeAxie : NoticeBubble
	{
		// Token: 0x1700184D RID: 6221
		// (get) Token: 0x06008E17 RID: 36375 RVA: 0x001519E8 File Offset: 0x0014FBE8
		// (set) Token: 0x06008E18 RID: 36376 RVA: 0x001519F0 File Offset: 0x0014FBF0
		public string AxiePackedId
		{
			get
			{
				return this._axiePackedId;
			}
			set
			{
				this._axiePackedId = value;
				base.IsDirty = true;
			}
		}

		// Token: 0x06008E19 RID: 36377 RVA: 0x00151A00 File Offset: 0x0014FC00
		protected override void Awake()
		{
			base.Awake();
			this._button = base.GetComponentInChildren<Button>(true);
			if (this._button != null)
			{
				this._button.SetClickListener(new UnityAction(this.OnClicked_Bubble));
			}
		}

		// Token: 0x06008E1A RID: 36378 RVA: 0x00151A3A File Offset: 0x0014FC3A
		private void OnEnable()
		{
			GameServerAPI.RegisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemChanges));
			GameServerAPI.RegisterStateChangeEvent<AxiesData>(new Action<AxiesData, AxiesData>(this.OnAxiesDataChange));
		}

		// Token: 0x06008E1B RID: 36379 RVA: 0x00151A5E File Offset: 0x0014FC5E
		private void OnDisable()
		{
			GameServerAPI.UnregisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemChanges));
			GameServerAPI.UnregisterStateChangeEvent<AxiesData>(new Action<AxiesData, AxiesData>(this.OnAxiesDataChange));
		}

		// Token: 0x06008E1C RID: 36380 RVA: 0x00151674 File Offset: 0x0014F874
		private void OnAxiesDataChange(AxiesData oldData, AxiesData newData)
		{
			base.IsDirty = true;
		}

		// Token: 0x06008E1D RID: 36381 RVA: 0x00151674 File Offset: 0x0014F874
		private void OnUserItemChanges(UserItemsData oldData, UserItemsData newData)
		{
			base.IsDirty = true;
		}

		// Token: 0x06008E1E RID: 36382 RVA: 0x00151A84 File Offset: 0x0014FC84
		protected override void Execute()
		{
			base.CanShow = false;
			if (this._axiePackedId.IsNotOk())
			{
				return;
			}
			AxieData axieData = GameServerAPI.AxiesData.Find(this._axiePackedId);
			if (axieData == null || !axieData.IsStarter())
			{
				return;
			}
			bool flag = UpgradeAxieService.CanUpgradePartAxie(axieData);
			bool flag2 = UpgradeAxieService.CanAwakenAxie(axieData);
			switch (this._upgradeType)
			{
			case NoticeUpgradeAxie.NoticeUpgradeAxieType.All:
				base.CanShow = (flag2 || flag);
				return;
			case NoticeUpgradeAxie.NoticeUpgradeAxieType.Upgrade:
				base.CanShow = flag;
				return;
			case NoticeUpgradeAxie.NoticeUpgradeAxieType.Awaken:
				base.CanShow = flag2;
				return;
			default:
				return;
			}
		}

		// Token: 0x06008E1F RID: 36383 RVA: 0x00151B04 File Offset: 0x0014FD04
		private void OnClicked_Bubble()
		{
			AxieData axieData = GameServerAPI.AxiesData.Find(this._axiePackedId);
			if (axieData == null)
			{
				return;
			}
			Utils.ShowAxieEvolution(axieData, null);
		}

		// Token: 0x04004436 RID: 17462
		[SerializeField]
		private NoticeUpgradeAxie.NoticeUpgradeAxieType _upgradeType;

		// Token: 0x04004437 RID: 17463
		private Button _button;

		// Token: 0x04004438 RID: 17464
		private string _axiePackedId;
	}
}
