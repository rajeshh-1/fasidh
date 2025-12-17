using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020011E8 RID: 4584
	public class MyHorizontalLayoutGroup : HorizontalLayoutGroup
	{
		// Token: 0x06008830 RID: 34864 RVA: 0x0013CDC0 File Offset: 0x0013AFC0
		public override void CalculateLayoutInputHorizontal()
		{
			base.rectChildren.Clear();
			List<Component> list = ListPool<Component>.Get();
			for (int i = 0; i < base.rectTransform.childCount; i++)
			{
				RectTransform rectTransform = base.rectTransform.GetChild(i) as RectTransform;
				if (!(rectTransform == null) && rectTransform.gameObject.activeInHierarchy)
				{
					rectTransform.GetComponents(typeof(ILayoutIgnorer), list);
					if (list.Count == 0)
					{
						base.rectChildren.Add(rectTransform);
					}
					else
					{
						for (int j = 0; j < list.Count; j++)
						{
							if (!((ILayoutIgnorer)list[j]).ignoreLayout)
							{
								base.rectChildren.Add(rectTransform);
								break;
							}
						}
					}
				}
			}
			ListPool<Component>.Release(list);
			this.m_Tracker.Clear();
			base.rectChildren.Reverse();
		}
	}
}
