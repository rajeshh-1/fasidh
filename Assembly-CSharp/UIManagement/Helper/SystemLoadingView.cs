using System;
using UnityEngine;
using UnityEngine.Events;

namespace UIManagement.Helper
{
	// Token: 0x020001E5 RID: 485
	public class SystemLoadingView : BaseUIView
	{
		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000C17 RID: 3095 RVA: 0x000229D3 File Offset: 0x00020BD3
		public float RotateAngle
		{
			get
			{
				return this.rotateAngle;
			}
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x000229DB File Offset: 0x00020BDB
		public void Init(float timeout, UnityAction<BaseUIView> onLoadingCompleted = null)
		{
			this.timeOutDuration = timeout;
			this.onComplete = onLoadingCompleted;
			if (timeout > 0f)
			{
				this.beginTime = Time.realtimeSinceStartup;
				return;
			}
			if (onLoadingCompleted != null)
			{
				onLoadingCompleted(this);
			}
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x00022A09 File Offset: 0x00020C09
		public void SetRotateAngle(float rotate)
		{
			this.rotateAngle = rotate;
			this.iconTF.eulerAngles = new Vector3(0f, 0f, -this.rotateAngle);
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x00022A34 File Offset: 0x00020C34
		private void Update()
		{
			if (this.timeOutDuration > 0f)
			{
				float num = Time.realtimeSinceStartup - this.beginTime;
				if (this.timeOutDuration - num <= 0f)
				{
					this.Hide();
					if (this.onComplete != null)
					{
						this.onComplete(this);
					}
				}
			}
			this.rotateAngle = (this.rotateAngle + Time.deltaTime * 360f) % 360f;
			this.iconTF.eulerAngles = new Vector3(0f, 0f, -this.rotateAngle);
		}

		// Token: 0x04000752 RID: 1874
		public Transform iconTF;

		// Token: 0x04000753 RID: 1875
		private float rotateAngle;

		// Token: 0x04000754 RID: 1876
		private float beginTime;

		// Token: 0x04000755 RID: 1877
		private float timeOutDuration;

		// Token: 0x04000756 RID: 1878
		private UnityAction<BaseUIView> onComplete;
	}
}
