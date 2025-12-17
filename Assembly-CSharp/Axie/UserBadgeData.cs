using System;
using System.Collections.Generic;
using Core;
using Newtonsoft.Json;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000FAA RID: 4010
	public class UserBadgeData : Data
	{
		// Token: 0x040038ED RID: 14573
		public List<BadgeInfo> badgeInfos;

		// Token: 0x040038EE RID: 14574
		[JsonIgnore]
		public Dictionary<string, Sprite> badgeSprites = new Dictionary<string, Sprite>();
	}
}
