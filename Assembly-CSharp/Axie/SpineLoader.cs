using System;
using AxieCore.Singleton;
using EasyButtons;
using Spine.Unity;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001203 RID: 4611
	public class SpineLoader : MonoBehaviour
	{
		// Token: 0x06008921 RID: 35105 RVA: 0x0013FF5D File Offset: 0x0013E15D
		private void OnValidate()
		{
			if (this.spine == null)
			{
				this.spine = base.GetComponentInChildren<SkeletonGraphic>();
			}
		}

		// Token: 0x06008922 RID: 35106 RVA: 0x0013FF79 File Offset: 0x0013E179
		private void Awake()
		{
			this.Load();
		}

		// Token: 0x06008923 RID: 35107 RVA: 0x0013FF81 File Offset: 0x0013E181
		[Button]
		private void Load()
		{
			this.spine.SafeActive(false);
			if (this.spinePath.IsNullOrEmpty())
			{
				return;
			}
			UnitySingleton<MasterAssetDB>.instance.LoadAsync<SkeletonDataAsset>(this.spinePath, delegate(string s, SkeletonDataAsset dataAsset)
			{
				SkeletonAsset skeletonAsset = new SkeletonAsset(dataAsset, null, new MaterialPropertyBlock());
				this.spine.SafeActive(true);
				this.spine.Clear();
				this.spine.skeletonDataAsset = skeletonAsset.skeletonData;
				this.spine.material = skeletonAsset.material;
				this.spine.initialFlipX = this.initialFlipX;
				this.spine.startingLoop = this.startingLoop;
				this.spine.Initialize(true);
				this.spine.Skeleton.SetSkin(this.initialSkinName);
				this.spine.Skeleton.SetSlotsToSetupPose();
				this.spine.AnimationState.SetAnimation(0, this.startingAnimation, this.startingLoop);
			}, null);
		}

		// Token: 0x040040FD RID: 16637
		public string spinePath;

		// Token: 0x040040FE RID: 16638
		public SkeletonGraphic spine;

		// Token: 0x040040FF RID: 16639
		public string initialSkinName;

		// Token: 0x04004100 RID: 16640
		public string startingAnimation;

		// Token: 0x04004101 RID: 16641
		public bool startingLoop;

		// Token: 0x04004102 RID: 16642
		public bool initialFlipX;
	}
}
