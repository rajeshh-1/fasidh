using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000812 RID: 2066
	[RequireComponent(typeof(Canvas))]
	public class AdaptCameraScaler : MonoBehaviour
	{
		// Token: 0x1700106E RID: 4206
		// (get) Token: 0x06005C56 RID: 23638 RVA: 0x000AD074 File Offset: 0x000AB274
		// (set) Token: 0x06005C57 RID: 23639 RVA: 0x000AD07C File Offset: 0x000AB27C
		public RectTransform rectTransform { get; private set; }

		// Token: 0x06005C58 RID: 23640 RVA: 0x000AD085 File Offset: 0x000AB285
		private void Awake()
		{
			this.rectTransform = base.gameObject.GetComponent<RectTransform>();
		}

		// Token: 0x06005C59 RID: 23641 RVA: 0x000AD098 File Offset: 0x000AB298
		private void Update()
		{
			if (Camera.allCamerasCount == 0)
			{
				return;
			}
			int num = (int)(this.rectTransform.sizeDelta.y / 2f);
			if (num != this.lastCameraSize)
			{
				this.lastCameraSize = num;
				foreach (Camera camera in Camera.allCameras)
				{
					if (camera != null)
					{
						camera.orthographicSize = (float)this.lastCameraSize;
					}
				}
			}
		}

		// Token: 0x04001D52 RID: 7506
		private int lastCameraSize;
	}
}
