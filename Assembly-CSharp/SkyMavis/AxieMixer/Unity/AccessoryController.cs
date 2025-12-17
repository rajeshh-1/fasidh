using System;
using System.Collections.Generic;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace SkyMavis.AxieMixer.Unity
{
	// Token: 0x0200065B RID: 1627
	public class AccessoryController : MonoBehaviour
	{
		// Token: 0x060053D1 RID: 21457 RVA: 0x00086E55 File Offset: 0x00085055
		public AccessoryController Init(float scale)
		{
			this.Reset();
			this._scale = scale;
			return this;
		}

		// Token: 0x060053D2 RID: 21458 RVA: 0x00086E68 File Offset: 0x00085068
		public AccessoryController Reset()
		{
			this.skeletonAnimation = base.gameObject.GetComponentInParent<SkeletonAnimation>();
			this._graphic = base.GetComponentInParent<SkeletonGraphic>();
			foreach (KeyValuePair<AxieAccessoryType, GameObject> keyValuePair in this._accessories)
			{
				UnityEngine.Object.Destroy(keyValuePair.Value);
			}
			this._accessories.Clear();
			return this;
		}

		// Token: 0x060053D3 RID: 21459 RVA: 0x00086EEC File Offset: 0x000850EC
		public AccessoryController Equip(string accessoryName)
		{
			int num = 0;
			while (num < accessoryName.Length && !char.IsDigit(accessoryName[num]))
			{
				num++;
			}
			AxieAccessoryType accessoryType;
			if (num < accessoryName.Length && Enum.TryParse<AxieAccessoryType>(accessoryName.Substring(0, num), true, out accessoryType))
			{
				this.Load(accessoryType, accessoryName);
			}
			return this;
		}

		// Token: 0x060053D4 RID: 21460 RVA: 0x00086F3C File Offset: 0x0008513C
		private void Load(AxieAccessoryType accessoryType, string accessoryName)
		{
			this.Unload(accessoryType);
			if (this.skeletonAnimation == null || string.IsNullOrWhiteSpace(accessoryName))
			{
				return;
			}
			Bone bone = this.skeletonAnimation.skeleton.FindBone("@body-" + accessoryType.ToString().ToLower());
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
			skeletonDataAsset.scale = this._scale;
			SkeletonAnimation skeletonAnimation = SkeletonAnimation.NewSkeletonAnimationGameObject(skeletonDataAsset, false);
			skeletonAnimation.name = string.Format("{0}-{1}", accessoryType, accessoryName);
			skeletonAnimation.transform.parent = base.transform;
			skeletonAnimation.state.SetAnimation(0, skeletonDataAsset.GetSkeletonData(true).Animations.Items[0], true);
			BoneFollower boneFollower = skeletonAnimation.gameObject.AddComponent<BoneFollower>();
			boneFollower.SkeletonRenderer = this.skeletonAnimation;
			boneFollower.bone = bone;
			this._accessories[accessoryType] = skeletonAnimation.gameObject;
		}

		// Token: 0x060053D5 RID: 21461 RVA: 0x0008707C File Offset: 0x0008527C
		public void Unload(AxieAccessoryType accessoryType)
		{
			GameObject obj;
			if (this._accessories.TryGetValue(accessoryType, out obj))
			{
				UnityEngine.Object.Destroy(obj);
			}
		}

		// Token: 0x060053D6 RID: 21462 RVA: 0x0008709F File Offset: 0x0008529F
		public void Update()
		{
			if (this.skeletonAnimation == null)
			{
				return;
			}
			this.SyncSortingOrder();
		}

		// Token: 0x060053D7 RID: 21463 RVA: 0x000870B8 File Offset: 0x000852B8
		private void SyncSortingOrder()
		{
			MeshRenderer component = this.skeletonAnimation.GetComponent<MeshRenderer>();
			if (component.sortingLayerName == this._rootSortingLayerName && component.sortingOrder == this._rootSortingOrder)
			{
				return;
			}
			this._rootSortingLayerName = component.sortingLayerName;
			this._rootSortingOrder = component.sortingOrder;
			foreach (KeyValuePair<AxieAccessoryType, GameObject> keyValuePair in this._accessories)
			{
				MeshRenderer component2 = keyValuePair.Value.GetComponent<MeshRenderer>();
				component2.sortingLayerName = this._rootSortingLayerName;
				component2.sortingOrder = (int)(this._rootSortingOrder + keyValuePair.Key);
			}
		}

		// Token: 0x0400170E RID: 5902
		private SkeletonAnimation skeletonAnimation;

		// Token: 0x0400170F RID: 5903
		private SkeletonGraphic _graphic;

		// Token: 0x04001710 RID: 5904
		private float _scale = 0.001f;

		// Token: 0x04001711 RID: 5905
		private string _rootSortingLayerName = "";

		// Token: 0x04001712 RID: 5906
		private int _rootSortingOrder;

		// Token: 0x04001713 RID: 5907
		private Dictionary<AxieAccessoryType, GameObject> _accessories = new Dictionary<AxieAccessoryType, GameObject>();
	}
}
