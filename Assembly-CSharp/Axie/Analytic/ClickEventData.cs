using System;
using System.Collections.Generic;
using Analytic;
using Newtonsoft.Json;
using UnityEngine;

namespace Axie.Analytic
{
	// Token: 0x0200135C RID: 4956
	public class ClickEventData : TrackEventData
	{
		// Token: 0x06008FCD RID: 36813 RVA: 0x0015836C File Offset: 0x0015656C
		public ClickEventData(string btn, Vector2Int pos)
		{
			this.action = "click";
			this.action_properties = new Dictionary<string, object>
			{
				{
					"button",
					btn
				},
				{
					"position",
					new int[]
					{
						pos.x,
						pos.y
					}
				},
				{
					"resolution",
					new int[]
					{
						Screen.width,
						Screen.height
					}
				}
			};
		}

		// Token: 0x040045B5 RID: 17845
		[JsonProperty]
		public string button;

		// Token: 0x040045B6 RID: 17846
		[JsonProperty]
		public int[] position;

		// Token: 0x040045B7 RID: 17847
		[JsonProperty]
		public int[] resolution;
	}
}
