using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using Home.RoguelikePVE;

namespace Axie
{
	// Token: 0x02000F93 RID: 3987
	public class InitRoguelikeJob : Job
	{
		// Token: 0x17001655 RID: 5717
		// (get) Token: 0x06007E64 RID: 32356 RVA: 0x0011901E File Offset: 0x0011721E
		public override float Weight
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x06007E65 RID: 32357 RVA: 0x0011B6E4 File Offset: 0x001198E4
		protected override void Execute()
		{
			RoguelikeData roguelikeData = new RoguelikeData();
			Locator<RoguelikeData>.Set(roguelikeData);
			foreach (IGrouping<int, ChimeraNodeInfo> grouping in from e in Locators.DataSystem.Get<ChimeraNodeInfos>(null)
			group e by e.level)
			{
				int key = grouping.Key;
				List<ChimeraNodeInfo> list = grouping.ToList<ChimeraNodeInfo>();
				list.SortAscBy((ChimeraNodeInfo e) => e.nodeId);
				roguelikeData.Set(key, list);
			}
		}
	}
}
