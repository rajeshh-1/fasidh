using System;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000BC6 RID: 3014
	public class AsyncUserView : UserView
	{
		// Token: 0x06006D07 RID: 27911 RVA: 0x000E66C5 File Offset: 0x000E48C5
		public void SetInfo(string userId)
		{
			this.userID = userId;
			AddressBookStateCache.GetProfile(userId, new UnityAction<IProfileData>(base.SetInfo));
		}

		// Token: 0x04002C39 RID: 11321
		[HideInInspector]
		public string userID;
	}
}
