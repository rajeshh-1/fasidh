using System;
using System.Linq;

namespace Axie
{
	// Token: 0x02000F35 RID: 3893
	public class FriendsData : UserResponseData<FriendEntry>
	{
		// Token: 0x06007CE2 RID: 31970 RVA: 0x001167B8 File Offset: 0x001149B8
		public override FriendEntry Find(string idString)
		{
			return base.Items.FirstOrDefault((FriendEntry x) => x.friendId == idString);
		}
	}
}
