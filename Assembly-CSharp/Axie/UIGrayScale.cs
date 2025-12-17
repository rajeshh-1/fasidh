using System;
using System.Collections.Generic;
using System.Linq;
using EasyButtons;
using Spine.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200090C RID: 2316
	public class UIGrayScale : MonoBehaviour
	{
		// Token: 0x06006149 RID: 24905 RVA: 0x000BDEBC File Offset: 0x000BC0BC
		private void OnEnable()
		{
			this.InitGrayscale();
		}

		// Token: 0x0600614A RID: 24906 RVA: 0x000BDEC4 File Offset: 0x000BC0C4
		private void OnDisable()
		{
			this.UpdateMaterials(0f);
		}

		// Token: 0x0600614B RID: 24907 RVA: 0x000BDED4 File Offset: 0x000BC0D4
		private void InitGrayscale()
		{
			if (UIGrayScale.grayScaleShader == null)
			{
				UIGrayScale.grayScaleShader = Shader.Find("Custom/UI/Grayscale");
			}
			if (UIGrayScale.spineGrayScaleShader == null)
			{
				UIGrayScale.spineGrayScaleShader = Shader.Find("Spine/Special/Skeleton Grayscale");
			}
			if (UIGrayScale.spineGraphicShader == null)
			{
				UIGrayScale.spineGraphicShader = Shader.Find("Spine/SkeletonGraphic");
				UIGrayScale.matSpineGraphicShader = new Material(UIGrayScale.spineGraphicShader);
			}
			this.GetAllUIRenderers();
			this.CreateMaterials();
			this.UpdateMaterials(this.amount);
		}

		// Token: 0x0600614C RID: 24908 RVA: 0x000BDF5C File Offset: 0x000BC15C
		[Button]
		public void SetGrayscaleForce(float value)
		{
			this.amount = value;
			this.InitGrayscale();
		}

		// Token: 0x0600614D RID: 24909 RVA: 0x000BDF6B File Offset: 0x000BC16B
		public void SetGrayscaleForce(bool value)
		{
			this.amount = (value ? 1f : 0f);
			this.InitGrayscale();
		}

		// Token: 0x0600614E RID: 24910 RVA: 0x000BDF88 File Offset: 0x000BC188
		private void UpdateMaterials(float value)
		{
			this.allRenderers.RemoveAll((Graphic x) => x == null);
			this.allRenderers.ForEach(delegate(Graphic graphic)
			{
				if (!(graphic is SkeletonGraphic))
				{
					Material material;
					if (!UIGrayScale.grayScaleMaterials.TryGetValue(value, out material))
					{
						material = (UIGrayScale.grayScaleMaterials[value] = new Material(UIGrayScale.grayScaleShader));
						material.SetFloat(UIGrayScale.GrayScaleEffectAmount, value);
						UIGrayScale.CleanName(material);
					}
					graphic.material = material;
					return;
				}
				if (value > 1E-45f)
				{
					Material material2;
					if (!UIGrayScale.spineGrayScaleMaterials.TryGetValue(value, out material2))
					{
						material2 = (UIGrayScale.spineGrayScaleMaterials[value] = new Material(UIGrayScale.grayScaleShader));
						material2.SetFloat(UIGrayScale.GrayScaleEffectAmount, value);
						UIGrayScale.CleanName(material2);
					}
					graphic.material = material2;
					return;
				}
				graphic.material = UIGrayScale.matSpineGraphicShader;
			});
		}

		// Token: 0x0600614F RID: 24911 RVA: 0x000BDFE4 File Offset: 0x000BC1E4
		[Button]
		private void GetAllUIRenderers()
		{
			this.allRenderers.RemoveAll((Graphic x) => x == null);
			if (this.allRenderers.Count > 0)
			{
				return;
			}
			this.allRenderers = base.gameObject.GetComponentsInChildren<Graphic>(this.includeInactiveChildren).ToList<Graphic>();
			this.allRenderers.RemoveAll((Graphic x) => x is TMP_Text);
			this.allRenderers.RemoveAll((Graphic x) => x == null || x.GetComponent<Mask>() != null);
		}

		// Token: 0x06006150 RID: 24912 RVA: 0x000BE0A0 File Offset: 0x000BC2A0
		[Button]
		private void CreateMaterials()
		{
			if (UIGrayScale.grayScaleShader == null)
			{
				return;
			}
			this.allRenderers.RemoveAll((Graphic x) => x == null || x.GetComponent<Mask>() != null);
			this.allRenderers.ForEach(delegate(Graphic graphic)
			{
				if (graphic is SkeletonGraphic)
				{
					return;
				}
				Material material;
				if (!UIGrayScale.grayScaleMaterials.TryGetValue(0f, out material))
				{
					material = (UIGrayScale.grayScaleMaterials[0f] = new Material(UIGrayScale.grayScaleShader));
					material.SetFloat(UIGrayScale.GrayScaleEffectAmount, 0f);
					UIGrayScale.CleanName(material);
				}
				graphic.material = material;
			});
		}

		// Token: 0x06006151 RID: 24913 RVA: 0x000BE110 File Offset: 0x000BC310
		private static void CleanName(UnityEngine.Object o)
		{
			o.name = o.name.Replace("(Clone)", "").Trim();
		}

		// Token: 0x0400221B RID: 8731
		private static readonly int GrayScaleEffectAmount = Shader.PropertyToID("_GrayScaleEffectAmount");

		// Token: 0x0400221C RID: 8732
		private static readonly int SpineGrayScaleEffectAmount = Shader.PropertyToID("_GrayPhase");

		// Token: 0x0400221D RID: 8733
		[SerializeField]
		private float amount;

		// Token: 0x0400221E RID: 8734
		[SerializeField]
		private bool includeInactiveChildren;

		// Token: 0x0400221F RID: 8735
		[SerializeField]
		private List<Graphic> allRenderers = new List<Graphic>();

		// Token: 0x04002220 RID: 8736
		private static Shader grayScaleShader;

		// Token: 0x04002221 RID: 8737
		private static Shader spineGrayScaleShader;

		// Token: 0x04002222 RID: 8738
		private static Shader spineGraphicShader;

		// Token: 0x04002223 RID: 8739
		private static Dictionary<float, Material> grayScaleMaterials = new Dictionary<float, Material>();

		// Token: 0x04002224 RID: 8740
		private static Dictionary<float, Material> spineGrayScaleMaterials = new Dictionary<float, Material>();

		// Token: 0x04002225 RID: 8741
		private static Material matSpineGraphicShader;
	}
}
