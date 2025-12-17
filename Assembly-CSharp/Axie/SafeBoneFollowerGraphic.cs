using System;
using System.Collections;
using System.Collections.Generic;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace Axie
{
	// Token: 0x020008FA RID: 2298
	[RequireComponent(typeof(BoneFollowerGraphic))]
	public class SafeBoneFollowerGraphic : MonoBehaviour
	{
		// Token: 0x060060F2 RID: 24818 RVA: 0x000BC94E File Offset: 0x000BAB4E
		private void OnValidate()
		{
			if (this.follower == null)
			{
				this.follower = base.GetComponent<BoneFollowerGraphic>();
			}
		}

		// Token: 0x060060F3 RID: 24819 RVA: 0x000BC96A File Offset: 0x000BAB6A
		private void Awake()
		{
			this.follower = base.GetComponent<BoneFollowerGraphic>();
		}

		// Token: 0x060060F4 RID: 24820 RVA: 0x000BC978 File Offset: 0x000BAB78
		private void Start()
		{
			base.StartCoroutine(this.Update20());
		}

		// Token: 0x060060F5 RID: 24821 RVA: 0x000BC987 File Offset: 0x000BAB87
		public void SetBoneOffset(string boneName, float offsetX, float offsetY)
		{
			this.followInfos.Insert(0, new SafeBoneFollowerGraphic.FollowInfo
			{
				bone = boneName,
				offset = new Vector2(offsetX, offsetY)
			});
		}

		// Token: 0x060060F6 RID: 24822 RVA: 0x000BC9AE File Offset: 0x000BABAE
		private IEnumerator Update20()
		{
			float num = 0.05f;
			WaitForSeconds wait = new WaitForSeconds(0.033333335f);
			float countdown = 5f / num;
			while (base.gameObject.activeInHierarchy && !this.found && countdown > 0f)
			{
				this.FindBone();
				float num2 = countdown;
				countdown = num2 - 1f;
				yield return wait;
			}
			yield break;
		}

		// Token: 0x060060F7 RID: 24823 RVA: 0x000BC9C0 File Offset: 0x000BABC0
		private void FindBone()
		{
			if (this.follower != null && this.follower.skeletonGraphic == null)
			{
				Log.Error("SkeletonGraphic is null", this);
			}
			if (this.follower != null && this.follower.skeletonGraphic != null)
			{
				SkeletonGraphic skeletonGraphic = this.follower.skeletonGraphic;
				Bone bone;
				SafeBoneFollowerGraphic.FollowInfo followInfo;
				if (skeletonGraphic.Skeleton != null && this.FindFirstBone(skeletonGraphic, this.followInfos, out bone, out followInfo))
				{
					this.follower.SetBone(followInfo.bone);
					this.follower.enabled = true;
					base.enabled = false;
					if (this.child != null)
					{
						this.child.anchoredPosition = followInfo.offset;
					}
					this.found = true;
				}
			}
		}

		// Token: 0x060060F8 RID: 24824 RVA: 0x000BCA90 File Offset: 0x000BAC90
		private bool FindFirstBone(ISkeletonAnimation spine, List<SafeBoneFollowerGraphic.FollowInfo> infors, out Bone bone, out SafeBoneFollowerGraphic.FollowInfo info)
		{
			bone = null;
			info = null;
			foreach (SafeBoneFollowerGraphic.FollowInfo followInfo in infors)
			{
				Bone bone2 = spine.Skeleton.FindBone(followInfo.bone);
				if (bone2 != null)
				{
					bone = bone2;
					info = followInfo;
					return true;
				}
			}
			return false;
		}

		// Token: 0x040021DB RID: 8667
		public BoneFollowerGraphic follower;

		// Token: 0x040021DC RID: 8668
		public RectTransform child;

		// Token: 0x040021DD RID: 8669
		public List<SafeBoneFollowerGraphic.FollowInfo> followInfos = new List<SafeBoneFollowerGraphic.FollowInfo>();

		// Token: 0x040021DE RID: 8670
		private bool found;

		// Token: 0x020008FB RID: 2299
		[Serializable]
		public class FollowInfo
		{
			// Token: 0x040021DF RID: 8671
			public string bone;

			// Token: 0x040021E0 RID: 8672
			public Vector2 offset;
		}
	}
}
