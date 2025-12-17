using System;
using System.Linq;

namespace Axie
{
	// Token: 0x02000D43 RID: 3395
	public class MailBoxBadge : NotificationBadge
	{
		// Token: 0x0600759D RID: 30109 RVA: 0x00105480 File Offset: 0x00103680
		protected override void OnEnable()
		{
			base.OnEnable();
			GameServerAPI.RegisterStateChangeEvent<UserMailsData>(new Action<UserMailsData, UserMailsData>(this.OnUserMailsChange));
			GameServerAPI.RegisterStateChangeEvent<RemoteConfigData>(new Action<RemoteConfigData, RemoteConfigData>(this.OnRemoteConfigChange));
			base.CheckNotify();
		}

		// Token: 0x0600759E RID: 30110 RVA: 0x001054B0 File Offset: 0x001036B0
		protected override void OnDisable()
		{
			base.OnDisable();
			GameServerAPI.UnregisterStateChangeEvent<UserMailsData>(new Action<UserMailsData, UserMailsData>(this.OnUserMailsChange));
			GameServerAPI.UnregisterStateChangeEvent<RemoteConfigData>(new Action<RemoteConfigData, RemoteConfigData>(this.OnRemoteConfigChange));
		}

		// Token: 0x0600759F RID: 30111 RVA: 0x000F06A5 File Offset: 0x000EE8A5
		private void OnUserMailsChange(UserMailsData arg1, UserMailsData arg2)
		{
			base.CheckNotify();
		}

		// Token: 0x060075A0 RID: 30112 RVA: 0x001054DC File Offset: 0x001036DC
		private void OnRemoteConfigChange(RemoteConfigData arg1, RemoteConfigData arg2)
		{
			UserMailsData userMails = GameServerAPI.UserMails;
			if (!MailService.InjectMails(userMails))
			{
				return;
			}
			GameServerAPI.Store.SetState(TheReducer<UserMailsData>.StateName, userMails, true);
			base.CheckNotify();
		}

		// Token: 0x060075A1 RID: 30113 RVA: 0x0010550F File Offset: 0x0010370F
		public override void DoCheckNotify()
		{
			base.Count = GameServerAPI.UserMails.Items.Count((UserMail x) => !x.isRead || x.claimable);
		}
	}
}
