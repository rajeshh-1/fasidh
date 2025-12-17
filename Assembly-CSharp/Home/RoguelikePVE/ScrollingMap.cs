using System;
using System.Collections.Generic;
using Axie;
using UnityEngine;

namespace Home.RoguelikePVE
{
	// Token: 0x0200012F RID: 303
	public class ScrollingMap : MonoBehaviour
	{
		// Token: 0x06000867 RID: 2151 RVA: 0x00017258 File Offset: 0x00015458
		private void Awake()
		{
			foreach (ScrollingMapPage mono in this._pageTemplates)
			{
				mono.SafeActive(false);
			}
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x000172AC File Offset: 0x000154AC
		public List<RectTransform> CreateAchors(List<ChimeraNodeInfo> nodes)
		{
			List<RectTransform> list = new List<RectTransform>();
			int num = nodes.Count;
			this._pages.DestroyChildren<ScrollingMapPage>();
			for (int i = 0; i < 20; i++)
			{
				int index = i % this._pageTemplates.Count;
				ScrollingMapPage scrollingMapPage = this._pageTemplates[index];
				ScrollingMapPage scrollingMapPage2 = scrollingMapPage.CreateInstance(scrollingMapPage.transform.parent, false, true);
				int count = scrollingMapPage2._points.Count;
				num -= count;
				list.AddRange(scrollingMapPage2._points);
				this._pages.Add(scrollingMapPage2);
				if (num <= 0)
				{
					break;
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				list[j].name = string.Format("Point_{0}", j + 1);
			}
			return list;
		}

		// Token: 0x040004D8 RID: 1240
		[SerializeField]
		private List<ScrollingMapPage> _pageTemplates = new List<ScrollingMapPage>();

		// Token: 0x040004D9 RID: 1241
		private List<ScrollingMapPage> _pages = new List<ScrollingMapPage>();
	}
}
