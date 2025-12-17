using System;
using EasyButtons;
using UnityEngine;

namespace Axie
{
	// Token: 0x020011C7 RID: 4551
	[RequireComponent(typeof(RectTransform))]
	public class NodeLocator : MonoBehaviour
	{
		// Token: 0x06008771 RID: 34673 RVA: 0x0013B240 File Offset: 0x00139440
		[Button]
		public void Run()
		{
			Vector2 vector = new Vector2(1280f, 720f);
			string str = "";
			for (int i = 0; i < base.transform.childCount; i++)
			{
				Vector2 anchoredPosition = base.transform.GetChild(i).GetComponent<RectTransform>().anchoredPosition;
				str += string.Format("{0:F3}, {1:F3}\n", anchoredPosition.x * 2f / vector.x, anchoredPosition.y * 2f / vector.y);
			}
		}
	}
}
