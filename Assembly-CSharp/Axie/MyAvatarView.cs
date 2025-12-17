using System;

namespace Axie
{
	// Token: 0x02000A37 RID: 2615
	public class MyAvatarView : UserAvatarView
	{
		// Token: 0x060064A3 RID: 25763 RVA: 0x000CA872 File Offset: 0x000C8A72
		private void Start()
		{
			GameServerAPI.RegisterStateChangeEvent<ProfileData>(new Action<ProfileData, ProfileData>(this.OnProfileChange));
			this.Refresh();
		}

		// Token: 0x060064A4 RID: 25764 RVA: 0x000CA88B File Offset: 0x000C8A8B
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			GameServerAPI.UnregisterStateChangeEvent<ProfileData>(new Action<ProfileData, ProfileData>(this.OnProfileChange));
		}

		// Token: 0x060064A5 RID: 25765 RVA: 0x000CA8A6 File Offset: 0x000C8AA6
		private void OnProfileChange(ProfileData arg1, ProfileData arg2)
		{
			if (((arg2 != null) ? arg2.avatar : null) != ((arg1 != null) ? arg1.avatar : null))
			{
				this.Refresh();
			}
		}

		// Token: 0x060064A6 RID: 25766 RVA: 0x000CA8CD File Offset: 0x000C8ACD
		private void Refresh()
		{
			base.Setup(GameServerAPI.ProfileState);
		}
	}
}
