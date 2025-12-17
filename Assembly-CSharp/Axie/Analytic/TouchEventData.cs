using System;
using System.Collections.Generic;
using System.Linq;
using Analytic;
using UnityEngine;

namespace Axie.Analytic
{
	// Token: 0x02001357 RID: 4951
	public class TouchEventData : TrackEventData
	{
		// Token: 0x06008FC0 RID: 36800 RVA: 0x00158158 File Offset: 0x00156358
		public TouchEventData(List<Vector2Int> listResolution, List<Vector2Int> listPosition, List<Vector2Int> normalized)
		{
			this.action = "touch";
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("resolution", (from x in listResolution
			select new int[]
			{
				x.x,
				x.y
			}).ToArray<int[]>());
			dictionary.Add("touch", (from x in listPosition
			select new int[]
			{
				x.x,
				x.y
			}).ToArray<int[]>());
			dictionary.Add("normalized_touch", (from x in normalized
			select new int[]
			{
				x.x,
				x.y
			}).ToArray<int[]>());
			this.action_properties = dictionary;
		}
	}
}
