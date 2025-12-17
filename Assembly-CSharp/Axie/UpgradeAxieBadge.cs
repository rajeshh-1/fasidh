using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000D4F RID: 3407
	public class UpgradeAxieBadge : NotificationBadge
	{
		// Token: 0x1700145E RID: 5214
		// (get) Token: 0x060075D6 RID: 30166 RVA: 0x00105973 File Offset: 0x00103B73
		// (set) Token: 0x060075D7 RID: 30167 RVA: 0x0010597B File Offset: 0x00103B7B
		public string AxiePackedId
		{
			private get
			{
				return this._axiePackedId;
			}
			set
			{
				this._axiePackedId = value;
				if (!string.IsNullOrWhiteSpace(this._axiePackedId))
				{
					this._axieData = GameServerAPI.AxiesData.Find(this.AxiePackedId);
					base.CheckNotify();
				}
			}
		}

		// Token: 0x060075D8 RID: 30168 RVA: 0x001059AD File Offset: 0x00103BAD
		protected override void OnEnable()
		{
			base.OnEnable();
			GameServerAPI.RegisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemChanges));
			GameServerAPI.RegisterStateChangeEvent<AxiesData>(new Action<AxiesData, AxiesData>(this.OnAxiesDataChange));
			base.CheckNotify();
		}

		// Token: 0x060075D9 RID: 30169 RVA: 0x001059DD File Offset: 0x00103BDD
		protected override void OnDisable()
		{
			base.OnDisable();
			GameServerAPI.UnregisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemChanges));
			GameServerAPI.UnregisterStateChangeEvent<AxiesData>(new Action<AxiesData, AxiesData>(this.OnAxiesDataChange));
		}

		// Token: 0x060075DA RID: 30170 RVA: 0x000F06A5 File Offset: 0x000EE8A5
		private void OnAxiesDataChange(AxiesData oldData, AxiesData newData)
		{
			base.CheckNotify();
		}

		// Token: 0x060075DB RID: 30171 RVA: 0x000F06A5 File Offset: 0x000EE8A5
		private void OnUserItemChanges(UserItemsData oldData, UserItemsData newData)
		{
			base.CheckNotify();
		}

		// Token: 0x060075DC RID: 30172 RVA: 0x00105A08 File Offset: 0x00103C08
		public override void DoCheckNotify()
		{
			if (this._axieData == null)
			{
				base.Count = 0;
				return;
			}
			if (!AxieTypeUtils.IsStarter(this._axieData.axieType))
			{
				base.Count = 0;
				return;
			}
			bool flag = UpgradeAxieService.CanUpgradePartAxie(this._axieData);
			bool flag2 = UpgradeAxieService.CanAwakenAxie(this._axieData);
			bool flag3;
			switch (this._type)
			{
			case UpgradeAxieBadge.UpgradeType.All:
				flag3 = (flag2 || flag);
				break;
			case UpgradeAxieBadge.UpgradeType.Upgrade:
				flag3 = flag;
				break;
			case UpgradeAxieBadge.UpgradeType.Awaken:
				flag3 = flag2;
				break;
			default:
				flag3 = false;
				break;
			}
			base.Count = (flag3 ? 1 : 0);
		}

		// Token: 0x04003196 RID: 12694
		[SerializeField]
		private UpgradeAxieBadge.UpgradeType _type;

		// Token: 0x04003197 RID: 12695
		private string _axiePackedId;

		// Token: 0x04003198 RID: 12696
		private AxieData _axieData;

		// Token: 0x02000D50 RID: 3408
		public enum UpgradeType
		{
			// Token: 0x0400319A RID: 12698
			All,
			// Token: 0x0400319B RID: 12699
			Upgrade,
			// Token: 0x0400319C RID: 12700
			Awaken
		}
	}
}
