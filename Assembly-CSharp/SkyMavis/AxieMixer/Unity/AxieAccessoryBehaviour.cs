using System;
using System.Collections.Generic;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace SkyMavis.AxieMixer.Unity
{
	// Token: 0x02000663 RID: 1635
	public class AxieAccessoryBehaviour : MonoBehaviour
	{
		// Token: 0x060053FD RID: 21501 RVA: 0x00087E96 File Offset: 0x00086096
		private void Reset()
		{
			if (this.axieSkeleton == null)
			{
				this.axieSkeleton = base.GetComponentInParent<SkeletonAnimation>();
			}
		}

		// Token: 0x060053FE RID: 21502 RVA: 0x00087EB4 File Offset: 0x000860B4
		private void Start()
		{
			this.Reset();
			this.Load(AxieAccessoryType.Cheek, this.cheek, this.bodyLayer + 1);
			this.Load(AxieAccessoryType.Hip, this.hip, this.bodyLayer + 2);
			this.Load(AxieAccessoryType.Neck, this.neck, this.bodyLayer + 3);
			this.Load(AxieAccessoryType.Air, this.air, this.bodyLayer + 4);
			this.Load(AxieAccessoryType.Ground, this.ground, this.bodyLayer + 5);
		}

		// Token: 0x060053FF RID: 21503 RVA: 0x00087F30 File Offset: 0x00086130
		public void Load(AxieAccessoryType accessoryType, string accessoryName, int slotLayer)
		{
			this.Unload(accessoryType);
			if (this.axieSkeleton == null || string.IsNullOrWhiteSpace(accessoryName))
			{
				return;
			}
			Bone bone = this.axieSkeleton.skeleton.FindBone("@body-" + accessoryType.ToString().ToLower());
			if (bone == null)
			{
				return;
			}
			SkeletonDataAsset skeletonDataAsset = Resources.Load<SkeletonDataAsset>(string.Concat(new string[]
			{
				"accessory/",
				accessoryType.ToString().ToLower(),
				"/",
				accessoryName,
				"/",
				accessoryName,
				"_SkeletonData"
			}));
			if (skeletonDataAsset == null)
			{
				return;
			}
			skeletonDataAsset.scale = this.scale;
			SkeletonAnimation skeletonAnimation = SkeletonAnimation.NewSkeletonAnimationGameObject(skeletonDataAsset, false);
			skeletonAnimation.name = string.Format("{0}-{1}", accessoryType, accessoryName);
			skeletonAnimation.transform.parent = base.transform;
			skeletonAnimation.state.SetAnimation(0, skeletonDataAsset.GetSkeletonData(true).Animations.Items[0], true);
			skeletonAnimation.GetComponent<MeshRenderer>().sortingOrder = slotLayer;
			BoneFollower boneFollower = skeletonAnimation.gameObject.AddComponent<BoneFollower>();
			boneFollower.SkeletonRenderer = this.axieSkeleton;
			boneFollower.bone = bone;
			this._accessories[accessoryType] = skeletonAnimation.gameObject;
		}

		// Token: 0x06005400 RID: 21504 RVA: 0x0008807C File Offset: 0x0008627C
		public void Unload(AxieAccessoryType accessoryType)
		{
			GameObject obj;
			if (this._accessories.TryGetValue(accessoryType, out obj))
			{
				UnityEngine.Object.Destroy(obj);
			}
		}

		// Token: 0x04001725 RID: 5925
		private static Material TemplateMaterial;

		// Token: 0x04001726 RID: 5926
		public SkeletonAnimation axieSkeleton;

		// Token: 0x04001727 RID: 5927
		public float scale = 0.001f;

		// Token: 0x04001728 RID: 5928
		public int bodyLayer;

		// Token: 0x04001729 RID: 5929
		public string air;

		// Token: 0x0400172A RID: 5930
		public string cheek;

		// Token: 0x0400172B RID: 5931
		public string ground;

		// Token: 0x0400172C RID: 5932
		public string hip;

		// Token: 0x0400172D RID: 5933
		public string neck;

		// Token: 0x0400172E RID: 5934
		private Dictionary<AxieAccessoryType, GameObject> _accessories = new Dictionary<AxieAccessoryType, GameObject>();
	}
}
