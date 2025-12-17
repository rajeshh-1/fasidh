using System;
using System.Collections.Generic;
using System.Linq;
using Spine.Unity;
using UnityEngine;

namespace SkyMavis.AxieMixer.Unity
{
	// Token: 0x0200066E RID: 1646
	public class AxieMixerMaterials : IAxieMixerMaterials
	{
		// Token: 0x0600542F RID: 21551 RVA: 0x0008A225 File Offset: 0x00088425
		public SpineAtlasAsset GetFullSplatAtlasAsset(AxieFormType formType)
		{
			if (this.stuffs[(int)formType] == null)
			{
				return null;
			}
			if (this.stuffs[(int)formType].fullSplatAtlasAsset == null)
			{
				return this.stuffs[(int)formType].singleSplatAtlasAsset;
			}
			return this.stuffs[(int)formType].fullSplatAtlasAsset;
		}

		// Token: 0x06005430 RID: 21552 RVA: 0x0008A263 File Offset: 0x00088463
		public SpineAtlasAsset GetSingleSplatAtlasAsset(AxieFormType formType)
		{
			if (this.stuffs[(int)formType] == null)
			{
				return null;
			}
			return this.stuffs[(int)formType].singleSplatAtlasAsset;
		}

		// Token: 0x06005431 RID: 21553 RVA: 0x0008A27E File Offset: 0x0008847E
		public Material GetSampleGraphicMaterial(AxieFormType formType)
		{
			if (this.stuffs[(int)formType] == null)
			{
				return null;
			}
			return this.stuffs[(int)formType].sampleGraphicMaterial;
		}

		// Token: 0x06005432 RID: 21554 RVA: 0x0008A29C File Offset: 0x0008849C
		public Material GetSampleLinearGraphicMaterial(AxieFormType formType, byte colorVariant, byte colorShift)
		{
			if (this.stuffs[(int)formType] == null)
			{
				return null;
			}
			AxieMixerMaterials.SingleStuff singleStuff = this.stuffs[(int)formType];
			string key = string.Format("linear_{0}-{1}", colorVariant, colorShift);
			Material material;
			if (singleStuff.variantMaterials.TryGetValue(key, out material))
			{
				return material;
			}
			material = new Material(this.stuffs[(int)formType].sampleGraphicLinearMaterial);
			material.SetFloat("_ColorVariant", (float)colorVariant);
			material.SetFloat("_ColorShift", (float)colorShift);
			singleStuff.variantMaterials.Add(key, material);
			return material;
		}

		// Token: 0x06005433 RID: 21555 RVA: 0x0008A322 File Offset: 0x00088522
		public IAxieGenesStuff GetGenesStuff(AxieFormType formType)
		{
			if (this.stuffs[(int)formType] == null)
			{
				return null;
			}
			return this.stuffs[(int)formType].axieGenesStuff;
		}

		// Token: 0x06005434 RID: 21556 RVA: 0x0008A33D File Offset: 0x0008853D
		public IAxieMixerStuff GetMixerStuff(AxieFormType formType)
		{
			if (this.stuffs[(int)formType] == null)
			{
				return null;
			}
			return this.stuffs[(int)formType].axieMixerStuff;
		}

		// Token: 0x06005435 RID: 21557 RVA: 0x0008A358 File Offset: 0x00088558
		public Dictionary<string, Material> GetMaterials(AxieFormType formType)
		{
			if (this.stuffs[(int)formType] == null)
			{
				return null;
			}
			return this.stuffs[(int)formType].materials;
		}

		// Token: 0x06005436 RID: 21558 RVA: 0x0008A374 File Offset: 0x00088574
		public void InstallStuff(AxieFormType formType, SplatAtlasStuff atlasStuffSingle, SplatAtlasStuff atlasStuffHD, IAxieGenesStuff axieGenesStuff, IAxieMixerStuff axieMixerStuff, Dictionary<string, Material> baseMaterials)
		{
			List<SplatAtlasStuff> list = new List<SplatAtlasStuff>();
			list.Add(atlasStuffSingle);
			SpineAtlasAsset spineAtlasAsset = AxieMixerMaterials.LoadAtlas(atlasStuffSingle, baseMaterials["default"]);
			SpineAtlasAsset fullSplatAtlasAsset;
			if (atlasStuffHD != null)
			{
				fullSplatAtlasAsset = AxieMixerMaterials.LoadAtlas(atlasStuffHD, baseMaterials["default"]);
				list.Add(atlasStuffHD);
			}
			else
			{
				fullSplatAtlasAsset = spineAtlasAsset;
			}
			Material sampleGraphicMaterial = null;
			Material baseMaterial;
			if (baseMaterials.TryGetValue("graphic", out baseMaterial))
			{
				sampleGraphicMaterial = AxieMixerMaterials.LoadMaterials(atlasStuffSingle, baseMaterial)[0];
			}
			Material sampleGraphicLinearMaterial = null;
			Material baseMaterial2;
			if (baseMaterials.TryGetValue("graphic-linear", out baseMaterial2))
			{
				sampleGraphicLinearMaterial = AxieMixerMaterials.LoadMaterials(atlasStuffSingle, baseMaterial2)[0];
			}
			this.stuffs[(int)formType] = new AxieMixerMaterials.SingleStuff
			{
				atlasStuffs = list,
				fullSplatAtlasAsset = fullSplatAtlasAsset,
				singleSplatAtlasAsset = spineAtlasAsset,
				axieGenesStuff = axieGenesStuff,
				axieMixerStuff = axieMixerStuff,
				sampleGraphicMaterial = sampleGraphicMaterial,
				sampleGraphicLinearMaterial = sampleGraphicLinearMaterial,
				materials = baseMaterials
			};
		}

		// Token: 0x06005437 RID: 21559 RVA: 0x0008A450 File Offset: 0x00088650
		private static List<Material> LoadMaterials(SplatAtlasStuff atlasStuff, Material baseMaterial)
		{
			List<Material> list = new List<Material>();
			foreach (string str in (from x in atlasStuff.atlasAssetText.Replace("\r", "").Split('\n', StringSplitOptions.None)
			where x.Contains(".png")
			select x.Replace(".png", "")).ToArray<string>())
			{
				Material material = new Material(baseMaterial);
				foreach (KeyValuePair<string, Texture2D> keyValuePair in atlasStuff.textures)
				{
					string name = keyValuePair.Key.Replace("[" + str + "]", "");
					material.SetTexture(name, keyValuePair.Value);
				}
				list.Add(material);
			}
			return list;
		}

		// Token: 0x06005438 RID: 21560 RVA: 0x0008A568 File Offset: 0x00088768
		private static SpineAtlasAsset LoadAtlas(SplatAtlasStuff atlasStuff, Material baseMaterial)
		{
			List<Material> list = AxieMixerMaterials.LoadMaterials(atlasStuff, baseMaterial);
			return SpineAtlasAsset.CreateRuntimeInstance(new TextAsset(atlasStuff.atlasAssetText), list.ToArray(), true);
		}

		// Token: 0x04001755 RID: 5973
		private AxieMixerMaterials.SingleStuff[] stuffs = new AxieMixerMaterials.SingleStuff[1];

		// Token: 0x0200066F RID: 1647
		public class SingleStuff
		{
			// Token: 0x04001756 RID: 5974
			public List<SplatAtlasStuff> atlasStuffs;

			// Token: 0x04001757 RID: 5975
			public SpineAtlasAsset fullSplatAtlasAsset;

			// Token: 0x04001758 RID: 5976
			public SpineAtlasAsset singleSplatAtlasAsset;

			// Token: 0x04001759 RID: 5977
			public IAxieGenesStuff axieGenesStuff;

			// Token: 0x0400175A RID: 5978
			public IAxieMixerStuff axieMixerStuff;

			// Token: 0x0400175B RID: 5979
			public Material sampleGraphicMaterial;

			// Token: 0x0400175C RID: 5980
			public Material sampleGraphicLinearMaterial;

			// Token: 0x0400175D RID: 5981
			public Dictionary<string, Material> materials = new Dictionary<string, Material>();

			// Token: 0x0400175E RID: 5982
			public Dictionary<string, Material> variantMaterials = new Dictionary<string, Material>();
		}
	}
}
