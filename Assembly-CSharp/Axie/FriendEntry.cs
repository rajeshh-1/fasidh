using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000F19 RID: 3865
	public class FriendEntry : IUserData, IEquatable<FriendEntry>
	{
		// Token: 0x170015CF RID: 5583
		// (get) Token: 0x06007C43 RID: 31811 RVA: 0x00115A3A File Offset: 0x00113C3A
		public string Id
		{
			get
			{
				return this.getHash();
			}
		}

		// Token: 0x06007C44 RID: 31812 RVA: 0x00115A44 File Offset: 0x00113C44
		public override bool Equals(object obj)
		{
			FriendEntry friendEntry = obj as FriendEntry;
			return friendEntry != null && this.Equals(friendEntry);
		}

		// Token: 0x06007C45 RID: 31813 RVA: 0x00115A64 File Offset: 0x00113C64
		public bool Equals(FriendEntry other)
		{
			return other != null && (this.firstUserID == other.firstUserID && this.secondUserID == other.secondUserID && this.friendStatus == other.friendStatus) && this.fromUserID == other.fromUserID;
		}

		// Token: 0x06007C46 RID: 31814 RVA: 0x00115AC0 File Offset: 0x00113CC0
		public override int GetHashCode()
		{
			return ((((this.firstUserID != null) ? this.firstUserID.GetHashCode() : 0) * 397 ^ ((this.secondUserID != null) ? this.secondUserID.GetHashCode() : 0)) * 397 ^ (int)this.friendStatus) * 397 ^ ((this.fromUserID != null) ? this.fromUserID.GetHashCode() : 0);
		}

		// Token: 0x170015D0 RID: 5584
		// (get) Token: 0x06007C47 RID: 31815 RVA: 0x00115B2A File Offset: 0x00113D2A
		[JsonIgnore]
		public string friendId
		{
			get
			{
				if (!(GameServerAPI.LoginState.userID == this.firstUserID))
				{
					return this.firstUserID;
				}
				return this.secondUserID;
			}
		}

		// Token: 0x170015D1 RID: 5585
		// (get) Token: 0x06007C48 RID: 31816 RVA: 0x00115B50 File Offset: 0x00113D50
		[JsonIgnore]
		public bool isMyRequest
		{
			get
			{
				string userID = GameServerAPI.LoginState.userID;
				return this.fromUserID == userID;
			}
		}

		// Token: 0x06007C49 RID: 31817 RVA: 0x00115B74 File Offset: 0x00113D74
		private string getHash()
		{
			if (string.Compare(this.firstUserID, this.secondUserID, StringComparison.Ordinal) >= 0)
			{
				return this.firstUserID + this.secondUserID;
			}
			return this.secondUserID + this.firstUserID;
		}

		// Token: 0x04003734 RID: 14132
		public string firstUserID;

		// Token: 0x04003735 RID: 14133
		public string secondUserID;

		// Token: 0x04003736 RID: 14134
		public FriendStatus friendStatus;

		// Token: 0x04003737 RID: 14135
		public string fromUserID;

		// Token: 0x04003738 RID: 14136
		public DateTime createdAt;
	}
}
