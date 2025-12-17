using System;
using System.Collections.Generic;
using System.Linq;
using Analytic;
using UnityEngine;

namespace Axie.Analytic
{
	// Token: 0x02001359 RID: 4953
	public class MouseEventData : TrackEventData
	{
		// Token: 0x06008FC6 RID: 36806 RVA: 0x00158248 File Offset: 0x00156448
		public MouseEventData(List<Vector2Int> listResolution, List<Vector2Int> listPosition, List<Vector2Int> normalized)
		{
			this.action = "mouse";
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("resolution", (from x in listResolution
			select new int[]
			{
				x.x,
				x.y
			}).ToArray<int[]>());
			dictionary.Add("mouse", (from x in listPosition
			select new int[]
			{
				x.x,
				x.y
			}).ToArray<int[]>());
			dictionary.Add("normalized_mouse", (from x in normalized
			select new int[]
			{
				x.x,
				x.y
			}).ToArray<int[]>());
			this.action_properties = dictionary;
		}
	}
}
