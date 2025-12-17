using System;
using System.Collections.Generic;
using Analytic;
using Newtonsoft.Json;
using UnityEngine;

namespace Axie.Analytic
{
	// Token: 0x0200135B RID: 4955
	public class ResolutionChangeEventData : TrackEventData
	{
		// Token: 0x06008FCC RID: 36812 RVA: 0x0015831C File Offset: 0x0015651C
		public ResolutionChangeEventData(Vector2Int res)
		{
			this.action = "resolution_change";
			this.action_properties = new Dictionary<string, object>
			{
				{
					"resolution",
					new int[]
					{
						res.x,
						res.y
					}
				}
			};
		}

		// Token: 0x040045B4 RID: 17844
		[JsonProperty]
		public int[] resolution;
	}
}
