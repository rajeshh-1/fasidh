using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000D51 RID: 3409
	public class UpgradeAxiesBadge : NotificationBadge
	{
		// Token: 0x060075DE RID: 30174 RVA: 0x00105A93 File Offset: 0x00103C93
		protected override void OnEnable()
		{
			base.OnEnable();
			GameServerAPI.RegisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemChanges));
			GameServerAPI.RegisterStateChangeEvent<AxiesData>(new Action<AxiesData, AxiesData>(this.OnAxiesDataChange));
			base.CheckNotify();
		}

		// Token: 0x060075DF RID: 30175 RVA: 0x00105AC3 File Offset: 0x00103CC3
		protected override void OnDisable()
		{
			base.OnDisable();
			GameServerAPI.UnregisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemChanges));
			GameServerAPI.UnregisterStateChangeEvent<AxiesData>(new Action<AxiesData, AxiesData>(this.OnAxiesDataChange));
		}

		// Token: 0x060075E0 RID: 30176 RVA: 0x000F06A5 File Offset: 0x000EE8A5
		private void OnAxiesDataChange(AxiesData oldData, AxiesData newData)
		{
			base.CheckNotify();
		}

		// Token: 0x060075E1 RID: 30177 RVA: 0x000F06A5 File Offset: 0x000EE8A5
		private void OnUserItemChanges(UserItemsData oldData, UserItemsData newData)
		{
			base.CheckNotify();
		}

		// Token: 0x060075E2 RID: 30178 RVA: 0x00105AF0 File Offset: 0x00103CF0
		public override void DoCheckNotify()
		{
			List<AxieData> list = GameServerAPI.AxiesData.FindAll((AxieData axieData) => AxieTypeUtils.IsStarter(axieData.axieType));
			int num = 0;
			foreach (AxieData axieData2 in list)
			{
				bool flag = UpgradeAxieService.CanUpgradePartAxie(axieData2);
				bool flag2 = UpgradeAxieService.CanAwakenAxie(axieData2);
				if (flag || flag2)
				{
					num++;
				}
			}
			base.Count = num;
		}
	}
}
