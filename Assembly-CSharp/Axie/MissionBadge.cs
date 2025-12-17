using System;
using System.Collections.Generic;
using System.Linq;
using Core;

namespace Axie
{
	// Token: 0x02000D45 RID: 3397
	public class MissionBadge : NotificationBadge
	{
		// Token: 0x17001459 RID: 5209
		// (get) Token: 0x060075A6 RID: 30118 RVA: 0x000A825B File Offset: 0x000A645B
		private DataSystem DataSystem
		{
			get
			{
				return Locator<DataSystem>.Instance;
			}
		}

		// Token: 0x060075A7 RID: 30119 RVA: 0x00105563 File Offset: 0x00103763
		protected override void OnEnable()
		{
			base.OnEnable();
			SignalHub.BindIndirect<MissionDataUpdated>(new Action<List<MissionDataUpdated>>(this.OnMissionUpdated));
			this.DataSystem.OnChange.Connect<UserMissionData>(new Action<UserMissionData>(this.OnMissionDataChange));
			base.CheckNotify();
		}

		// Token: 0x060075A8 RID: 30120 RVA: 0x0010559E File Offset: 0x0010379E
		protected override void OnDisable()
		{
			base.OnDisable();
			SignalHub.UnBind<MissionDataUpdated>(new Action<List<MissionDataUpdated>>(this.OnMissionUpdated));
			this.DataSystem.OnChange.Disconnect<UserMissionData>(new Action<UserMissionData>(this.OnMissionDataChange));
		}

		// Token: 0x060075A9 RID: 30121 RVA: 0x000F06A5 File Offset: 0x000EE8A5
		private void OnMissionDataChange(UserMissionData _)
		{
			base.CheckNotify();
		}

		// Token: 0x060075AA RID: 30122 RVA: 0x000F06A5 File Offset: 0x000EE8A5
		private void OnMissionUpdated(List<MissionDataUpdated> _)
		{
			base.CheckNotify();
		}

		// Token: 0x060075AB RID: 30123 RVA: 0x001055D4 File Offset: 0x001037D4
		public override void DoCheckNotify()
		{
			UserMissionData source = this.DataSystem.Get<UserMissionData>(null);
			base.Count = source.Count((Mission e) => e.HasAnyClaimableRewards());
		}
	}
}
