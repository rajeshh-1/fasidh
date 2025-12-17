using System;

namespace Axie
{
	// Token: 0x02000C82 RID: 3202
	public class SignInBadge : NotificationBadge
	{
		// Token: 0x0600710D RID: 28941 RVA: 0x000F5314 File Offset: 0x000F3514
		protected override void OnEnable()
		{
			base.OnEnable();
			GameServerAPI.RegisterStateChangeEvent<LoginData>(new Action<LoginData, LoginData>(this.OnLoginDataChanged));
			base.CheckNotify();
		}

		// Token: 0x0600710E RID: 28942 RVA: 0x000F5333 File Offset: 0x000F3533
		protected override void OnDisable()
		{
			base.OnDisable();
			GameServerAPI.UnregisterStateChangeEvent<LoginData>(new Action<LoginData, LoginData>(this.OnLoginDataChanged));
		}

		// Token: 0x0600710F RID: 28943 RVA: 0x000F06A5 File Offset: 0x000EE8A5
		private void OnLoginDataChanged(LoginData arg1, LoginData arg2)
		{
			base.CheckNotify();
		}

		// Token: 0x06007110 RID: 28944 RVA: 0x000F534C File Offset: 0x000F354C
		public override void DoCheckNotify()
		{
			base.Count = (GameServerAPI.LoginState.payload.isGuest ? 1 : 0);
		}
	}
}
