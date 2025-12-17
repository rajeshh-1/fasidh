using System;
using Spine.Unity;
using UnityEngine;

namespace SkyMavis.AxieMixer.Unity
{
	// Token: 0x02000668 RID: 1640
	public class MysticIdGraphicController : MonoBehaviour
	{
		// Token: 0x06005413 RID: 21523 RVA: 0x0008888F File Offset: 0x00086A8F
		private void Awake()
		{
			this.skeletonGraphic = base.gameObject.GetComponent<SkeletonGraphic>();
		}

		// Token: 0x06005414 RID: 21524 RVA: 0x000888A2 File Offset: 0x00086AA2
		public void Init(string bodyClass, string bodyId)
		{
			this.bodyClass = bodyClass;
			this.bodyId = bodyId;
			this.isStarted = false;
		}

		// Token: 0x06005415 RID: 21525 RVA: 0x000888BC File Offset: 0x00086ABC
		private void Update()
		{
			if (string.IsNullOrEmpty(this.bodyClass) || string.IsNullOrEmpty(this.bodyId))
			{
				return;
			}
			if ((!this.isStarted || base.transform.lossyScale.x < 0f) != this.isFlipped)
			{
				this.isStarted = true;
				this.SyncId(!this.isFlipped);
			}
		}

		// Token: 0x06005416 RID: 21526 RVA: 0x00088924 File Offset: 0x00086B24
		private void SyncId(bool flipped)
		{
			this.isFlipped = flipped;
			if (this.skeletonGraphic.Skeleton.FindSlotIndex("body-class") != -1)
			{
				this.skeletonGraphic.Skeleton.SetAttachment("body-class", "body-class-" + this.bodyClass);
			}
			for (int i = 0; i < 6; i++)
			{
				char c = (char)(102 - i);
				if (flipped)
				{
					c = (char)(97 + i);
				}
				string slotName = string.Format("body-id-{0}", c);
				if (this.skeletonGraphic.Skeleton.FindSlotIndex(slotName) == -1)
				{
					break;
				}
				int num = -1;
				if (i >= 0 && i < this.bodyId.Length && this.bodyId[i] >= '0' && this.bodyId[i] <= '9')
				{
					num = (int)(this.bodyId[i] - '0');
				}
				if (num != -1)
				{
					string text = string.Format("body-id-{0:00}-{1}", num, this.bodyClass);
					if (flipped)
					{
						text += "-flipx";
					}
					this.skeletonGraphic.Skeleton.SetAttachment(slotName, text);
				}
				else
				{
					this.skeletonGraphic.Skeleton.FindSlot(slotName).Attachment = null;
				}
			}
		}

		// Token: 0x04001742 RID: 5954
		private SkeletonGraphic skeletonGraphic;

		// Token: 0x04001743 RID: 5955
		private string bodyId;

		// Token: 0x04001744 RID: 5956
		private string bodyClass;

		// Token: 0x04001745 RID: 5957
		private bool isStarted;

		// Token: 0x04001746 RID: 5958
		private bool isFlipped;
	}
}
