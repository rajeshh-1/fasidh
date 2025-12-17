using System;
using Spine.Unity;
using UnityEngine;

namespace SkyMavis.AxieMixer.Unity
{
	// Token: 0x02000667 RID: 1639
	public class MysticIdController : MonoBehaviour
	{
		// Token: 0x0600540E RID: 21518 RVA: 0x000886C3 File Offset: 0x000868C3
		private void Awake()
		{
			this.skeletonAnimation = base.gameObject.GetComponent<SkeletonAnimation>();
		}

		// Token: 0x0600540F RID: 21519 RVA: 0x000886D6 File Offset: 0x000868D6
		public void Init(string bodyClass, string bodyId)
		{
			this.bodyClass = bodyClass;
			this.bodyId = bodyId;
			this.isStarted = false;
		}

		// Token: 0x06005410 RID: 21520 RVA: 0x000886F0 File Offset: 0x000868F0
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

		// Token: 0x06005411 RID: 21521 RVA: 0x00088758 File Offset: 0x00086958
		private void SyncId(bool flipped)
		{
			this.isFlipped = flipped;
			if (this.skeletonAnimation.skeleton.FindSlotIndex("body-class") != -1)
			{
				this.skeletonAnimation.skeleton.SetAttachment("body-class", "body-class-" + this.bodyClass);
			}
			for (int i = 0; i < 6; i++)
			{
				char c = (char)(102 - i);
				if (flipped)
				{
					c = (char)(97 + i);
				}
				string slotName = string.Format("body-id-{0}", c);
				if (this.skeletonAnimation.skeleton.FindSlotIndex(slotName) == -1)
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
					this.skeletonAnimation.skeleton.SetAttachment(slotName, text);
				}
				else
				{
					this.skeletonAnimation.skeleton.FindSlot(slotName).Attachment = null;
				}
			}
		}

		// Token: 0x0400173D RID: 5949
		private SkeletonAnimation skeletonAnimation;

		// Token: 0x0400173E RID: 5950
		private string bodyId;

		// Token: 0x0400173F RID: 5951
		private string bodyClass;

		// Token: 0x04001740 RID: 5952
		private bool isStarted;

		// Token: 0x04001741 RID: 5953
		private bool isFlipped;
	}
}
