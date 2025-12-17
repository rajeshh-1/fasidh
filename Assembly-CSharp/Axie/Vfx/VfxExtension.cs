using System;
using UnityEngine;

namespace Axie.Vfx
{
	// Token: 0x02001372 RID: 4978
	public static class VfxExtension
	{
		// Token: 0x06008FFE RID: 36862 RVA: 0x00158D34 File Offset: 0x00156F34
		public static void SetOrderInLayer(GameObject go, int order)
		{
			Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].sortingOrder = order;
			}
		}

		// Token: 0x06008FFF RID: 36863 RVA: 0x00158D60 File Offset: 0x00156F60
		public static void SetSortingLayer(GameObject go, string layer)
		{
			foreach (Renderer renderer in go.GetComponentsInChildren<Renderer>(true))
			{
				if (renderer.sortingLayerName == "Default")
				{
					renderer.sortingLayerName = layer;
				}
			}
		}
	}
}
