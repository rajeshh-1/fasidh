using System;
using System.Collections.Generic;
using EasyButtons;
using Spine.Unity;
using UnityEngine;

namespace SkyMavis.AxieMixer.Unity
{
	// Token: 0x0200065C RID: 1628
	public class AccessoryGraphicController : MonoBehaviour
	{
		// Token: 0x060053D9 RID: 21465 RVA: 0x000871A4 File Offset: 0x000853A4
		[Button]
		public void DebugAccessories()
		{
			foreach (KeyValuePair<AxieAccessoryType, GameObject> keyValuePair in this._accessories)
			{
				Debug.Log(string.Format("Accessory: {0} - {1}", keyValuePair.Key, keyValuePair.Value.name));
			}
		}

		// Token: 0x060053DA RID: 21466 RVA: 0x00087218 File Offset: 0x00085418
		public AccessoryGraphicController Init(float scale)
		{
			this.Reset();
			this._scale = scale;
			return this;
		}

		// Token: 0x060053DB RID: 21467 RVA: 0x0008722C File Offset: 0x0008542C
		public AccessoryGraphicController Reset()
		{
			this.skeletonGraphic = base.gameObject.GetComponentInParent<SkeletonGraphic>(true);
			foreach (KeyValuePair<AxieAccessoryType, GameObject> keyValuePair in this._accessories)
			{
				UnityEngine.Object.Destroy(keyValuePair.Value);
			}
			this._accessories.Clear();
			return this;
		}

		// Token: 0x060053DC RID: 21468 RVA: 0x000872A4 File Offset: 0x000854A4
		public AccessoryGraphicController Equip(string accessoryName)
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

		// Token: 0x060053DD RID: 21469 RVA: 0x000872F4 File Offset: 0x000854F4
		public AccessoryGraphicController EquipFromCombo(Dictionary<string, string> adultCombo)
		{
			this.Reset();
			foreach (KeyValuePair<string, string> keyValuePair in adultCombo)
			{
			}
			return this;
		}

		// Token: 0x060053DE RID: 21470 RVA: 0x00087344 File Offset: 0x00085544
		private void Load(AxieAccessoryType accessoryType, string accessoryName)
		{
			this.Unload(accessoryType);
			if (this.skeletonGraphic == null || string.IsNullOrWhiteSpace(accessoryName))
			{
				return;
			}
			string text = "@body-" + accessoryType.ToString().ToLower();
			if (this.skeletonGraphic.Skeleton.FindBone(text) == null)
			{
				return;
			}
			base.transform.localScale = this._scale * Vector3.one;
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
			Material material = Resources.Load<Material>(string.Concat(new string[]
			{
				"accessory/",
				accessoryType.ToString().ToLower(),
				"/",
				accessoryName,
				"/",
				accessoryName,
				"_Material"
			}));
			if (skeletonDataAsset == null)
			{
				return;
			}
			SkeletonGraphic skeletonGraphic = SkeletonGraphic.NewSkeletonGraphicGameObject(skeletonDataAsset, this.skeletonGraphic.transform, material);
			skeletonGraphic.name = string.Format("{0}-{1}", accessoryType, accessoryName);
			skeletonGraphic.transform.SetParent(base.transform, false);
			skeletonGraphic.AnimationState.SetAnimation(0, skeletonDataAsset.GetSkeletonData(true).Animations.Items[0], true);
			skeletonGraphic.raycastTarget = false;
			BoneFollowerGraphic boneFollowerGraphic = skeletonGraphic.gameObject.AddComponent<BoneFollowerGraphic>();
			boneFollowerGraphic.skeletonGraphic = this.skeletonGraphic;
			boneFollowerGraphic.SetBone(text);
			this._accessories[accessoryType] = skeletonGraphic.gameObject;
			int num = 0;
			for (int i = 1; i <= 5; i++)
			{
				AxieAccessoryType key = (AxieAccessoryType)i;
				GameObject gameObject;
				if (this._accessories.TryGetValue(key, out gameObject))
				{
					gameObject.transform.SetSiblingIndex(num);
					num++;
				}
			}
		}

		// Token: 0x060053DF RID: 21471 RVA: 0x00087534 File Offset: 0x00085734
		public void Unload(AxieAccessoryType accessoryType)
		{
			GameObject obj;
			if (this._accessories.TryGetValue(accessoryType, out obj))
			{
				UnityEngine.Object.Destroy(obj);
			}
		}

		// Token: 0x04001714 RID: 5908
		private SkeletonGraphic skeletonGraphic;

		// Token: 0x04001715 RID: 5909
		private float _scale = 0.001f;

		// Token: 0x04001716 RID: 5910
		private Dictionary<AxieAccessoryType, GameObject> _accessories = new Dictionary<AxieAccessoryType, GameObject>();
	}
}
