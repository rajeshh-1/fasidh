using System;
using System.Collections.Generic;
using System.Linq;

namespace Axie
{
	// Token: 0x02000D3C RID: 3388
	public class FriendBadge : NotificationBadgeCount
	{
		// Token: 0x06007582 RID: 30082 RVA: 0x00105215 File Offset: 0x00103415
		protected override void OnEnable()
		{
			base.OnEnable();
			GameServerAPI.RegisterStateChangeEvent<FriendsData>(new Action<FriendsData, FriendsData>(this.OnFriendsChanged));
			base.CheckNotify();
		}

		// Token: 0x06007583 RID: 30083 RVA: 0x00105234 File Offset: 0x00103434
		protected override void OnDisable()
		{
			base.OnDisable();
			GameServerAPI.UnregisterStateChangeEvent<FriendsData>(new Action<FriendsData, FriendsData>(this.OnFriendsChanged));
		}

		// Token: 0x06007584 RID: 30084 RVA: 0x000F06A5 File Offset: 0x000EE8A5
		private void OnFriendsChanged(FriendsData arg1, FriendsData data)
		{
			base.CheckNotify();
		}

		// Token: 0x06007585 RID: 30085 RVA: 0x00105250 File Offset: 0x00103450
		public override void DoCheckNotify()
		{
			List<FriendEntry> list = (from info in GameServerAPI.FriendsState.Items
			where info.friendStatus == FriendStatus.Pending && !info.isMyRequest
			select info).ToList<FriendEntry>();
			base.Count = list.Count;
		}
	}
}
