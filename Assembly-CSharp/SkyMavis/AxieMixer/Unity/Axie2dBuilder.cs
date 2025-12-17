using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Reflection;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace SkyMavis.AxieMixer.Unity
{
	// Token: 0x02000660 RID: 1632
	public class Axie2dBuilder
	{
		// Token: 0x17000FEC RID: 4076
		// (get) Token: 0x060053EA RID: 21482 RVA: 0x000877F9 File Offset: 0x000859F9
		// (set) Token: 0x060053EB RID: 21483 RVA: 0x00087801 File Offset: 0x00085A01
		public IAxieMixerMaterials axieMixerMaterials { get; private set; }

		// Token: 0x17000FED RID: 4077
		// (get) Token: 0x060053EC RID: 21484 RVA: 0x0008780A File Offset: 0x00085A0A
		// (set) Token: 0x060053ED RID: 21485 RVA: 0x00087812 File Offset: 0x00085A12
		public bool isGraphicLinear { get; private set; }

		// Token: 0x060053EE RID: 21486 RVA: 0x0008781B File Offset: 0x00085A1B
		public void Init(IAxieMixerMaterials axieMixerMaterials)
		{
			this.axieMixerMaterials = axieMixerMaterials;
			this.isGraphicLinear = false;
		}

		// Token: 0x060053EF RID: 21487 RVA: 0x0008782C File Offset: 0x00085A2C
		public int GetSampleColorVariant(CharacterClass characterClass, int colorValue)
		{
			List<AxieSkinColor> list = (from x in this.axieMixerMaterials.GetGenesStuff(AxieFormType.Normal).axieSkinColors
			where x.@class == characterClass && x.skin == 0
			select x).ToList<AxieSkinColor>();
			AxieSkinColor item = list[colorValue % list.Count];
			return this.axieMixerMaterials.GetGenesStuff(AxieFormType.Normal).axieSkinColors.IndexOf(item);
		}

		// Token: 0x060053F0 RID: 21488 RVA: 0x00087894 File Offset: 0x00085A94
		private string OverridePartSample(AxiePartType partType, Dictionary<string, string> combo, IAxieGenesStuff genesStuff)
		{
			string text = partType.ToString().ToLower();
			string text2;
			if (!combo.TryGetValue(text, out text2))
			{
				return text2;
			}
			string key = text + ".stage";
			string key2 = text + ".skin";
			int stage = -1;
			int skin = -1;
			string s;
			int num;
			if (combo.TryGetValue(key, out s) && int.TryParse(s, out num))
			{
				stage = num;
			}
			string s2;
			int num2;
			if (combo.TryGetValue(key2, out s2) && int.TryParse(s2, out num2))
			{
				skin = num2;
			}
			bool fallbackDefault = false;
			if (combo.ContainsKey("fallback-default"))
			{
				fallbackDefault = true;
			}
			return genesStuff.OverridePartSample(text, text2, stage, skin, fallbackDefault);
		}

		// Token: 0x060053F1 RID: 21489 RVA: 0x00087934 File Offset: 0x00085B34
		public Axie2dBuilderResult BuildSpineAdultCombo(Dictionary<string, string> adultCombo, byte colorVariant, float scale, bool isGraphic = false)
		{
			IAxieGenesStuff genesStuff = this.axieMixerMaterials.GetGenesStuff(AxieFormType.Normal);
			string key = "body.skin";
			string s;
			int num;
			if (adultCombo.TryGetValue(key, out s) && int.TryParse(s, out num))
			{
				if (num == 1)
				{
					adultCombo["body"] = "body-frosty";
				}
				else if (num == 2)
				{
					adultCombo["body"] = "body-summer";
				}
				else if (num == 3)
				{
					adultCombo["body"] = "body-nightmare";
				}
				string bodyClass;
				if (num != 0 && adultCombo.TryGetValue("body-class", out bodyClass))
				{
					colorVariant = (byte)genesStuff.GetAxieColorVariant(0, num, bodyClass);
				}
			}
			adultCombo["back"] = this.OverridePartSample(AxiePartType.back, adultCombo, genesStuff);
			adultCombo["ears"] = this.OverridePartSample(AxiePartType.ears, adultCombo, genesStuff);
			adultCombo["ear"] = adultCombo["ears"];
			adultCombo["eyes"] = this.OverridePartSample(AxiePartType.eyes, adultCombo, genesStuff);
			adultCombo["horn"] = this.OverridePartSample(AxiePartType.horn, adultCombo, genesStuff);
			adultCombo["mouth"] = this.OverridePartSample(AxiePartType.mouth, adultCombo, genesStuff);
			adultCombo["tail"] = this.OverridePartSample(AxiePartType.tail, adultCombo, genesStuff);
			if (adultCombo.ContainsKey("accessory-suit-off"))
			{
				adultCombo["body"] = adultCombo["body"].Replace("-mystic-", "-");
			}
			foreach (KeyValuePair<string, string> keyValuePair in (from x in adultCombo
			where x.Key.StartsWith("accessory-")
			select x).ToList<KeyValuePair<string, string>>())
			{
				string key2 = keyValuePair.Key.Replace("accessory-", "body-");
				string value = keyValuePair.Value.Replace("accessory-", "body-");
				adultCombo[key2] = value;
			}
			Axie2dBuilderResult axie2dBuilderResult = new Axie2dBuilderResult();
			axie2dBuilderResult.adultCombo = adultCombo;
			IAxieMixerStuff mixerStuff = this.axieMixerMaterials.GetMixerStuff(AxieFormType.Normal);
			List<ValueTuple<BoneComboType, byte, byte>> list = new List<ValueTuple<BoneComboType, byte, byte>>();
			int axieColorPartShift = genesStuff.GetAxieColorPartShift((int)colorVariant);
			for (int i = 0; i < 7; i++)
			{
				BoneComboType item = (BoneComboType)i;
				byte item2 = 0;
				if ((axieColorPartShift & 1 << 7 - i - 1) != 0)
				{
					item2 = 2;
				}
				list.Add(new ValueTuple<BoneComboType, byte, byte>(item, colorVariant, item2));
			}
			MixedSkeletonData mixed = mixerStuff.GenerateAssetLite(adultCombo, list, "");
			SkeletonDataAsset skeletonDataAsset = this.CreateMixedSkeletonDataAsset(mixed, scale, isGraphic);
			if (skeletonDataAsset == null)
			{
				axie2dBuilderResult.error = "GenerateAsset Failed";
			}
			else
			{
				axie2dBuilderResult.skeletonDataAsset = skeletonDataAsset;
				axie2dBuilderResult.sharedGraphicMaterial = (this.isGraphicLinear ? this.axieMixerMaterials.GetSampleLinearGraphicMaterial(AxieFormType.Normal, colorVariant, 0) : this.axieMixerMaterials.GetSampleGraphicMaterial(AxieFormType.Normal));
			}
			return axie2dBuilderResult;
		}

		// Token: 0x060053F2 RID: 21490 RVA: 0x00087BFC File Offset: 0x00085DFC
		public Axie2dBuilderResult BuildSpineFromGene(string axieId, string genesStr, Dictionary<string, string> meta, float scale, bool isGraphic = false)
		{
			IAxieGenesStuff genesStuff = this.axieMixerMaterials.GetGenesStuff(AxieFormType.Normal);
			if (genesStr.StartsWith("0x"))
			{
				genesStr = genesStr.Substring(2);
			}
			string text = genesStr;
			if (text.Length < 128)
			{
				text = text.PadLeft(128, '0');
			}
			BigInteger genes;
			BigInteger.TryParse(text, NumberStyles.HexNumber, null, out genes);
			AxieBodyStructure axieBodyStructure = genesStuff.GetAxieBodyStructure512(genes);
			return this.BuildSpineFromGene(axieId, axieBodyStructure, meta, scale, isGraphic);
		}

		// Token: 0x060053F3 RID: 21491 RVA: 0x00087C6B File Offset: 0x00085E6B
		public Axie2dBuilderResult BuildSpineFromGene(string axieId, string genesStr, float scale, bool isGraphic = false)
		{
			return this.BuildSpineFromGene(axieId, genesStr, new Dictionary<string, string>(), scale, isGraphic);
		}

		// Token: 0x060053F4 RID: 21492 RVA: 0x00087C80 File Offset: 0x00085E80
		public Axie2dBuilderResult BuildSpineFromGene(string axieId, AxieBodyStructure bodyStructure, Dictionary<string, string> meta, float scale, bool isGraphic = false)
		{
			IAxieGenesStuff genesStuff = this.axieMixerMaterials.GetGenesStuff(AxieFormType.Normal);
			Dictionary<string, string> adultCombo = genesStuff.GetAdultCombo(bodyStructure);
			if (axieId.Length < 6)
			{
				axieId = axieId.PadLeft(axieId.Length + (7 - axieId.Length) / 2);
			}
			adultCombo.Add("body-id", axieId);
			foreach (KeyValuePair<string, string> keyValuePair in meta)
			{
				if (!adultCombo.ContainsKey(keyValuePair.Key))
				{
					adultCombo.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
			byte colorVariant = (byte)genesStuff.GetAxieColorVariant(bodyStructure.primaryColors[0], bodyStructure.bodySkin, bodyStructure.@class.ToString());
			return this.BuildSpineAdultCombo(adultCombo, colorVariant, scale, isGraphic);
		}

		// Token: 0x060053F5 RID: 21493 RVA: 0x00087D68 File Offset: 0x00085F68
		private SkeletonDataAsset CreateMixedSkeletonDataAsset(MixedSkeletonData mixed, float scale, bool isGraphic)
		{
			if (mixed == null)
			{
				return null;
			}
			try
			{
				SpineAtlasAsset spineAtlasAsset = isGraphic ? this.axieMixerMaterials.GetSingleSplatAtlasAsset(AxieFormType.Normal) : this.axieMixerMaterials.GetFullSplatAtlasAsset(AxieFormType.Normal);
				SkeletonDataAsset skeletonDataAsset = ScriptableObject.CreateInstance<SkeletonDataAsset>();
				skeletonDataAsset.Clear();
				SkeletonDataAsset skeletonDataAsset2 = skeletonDataAsset;
				AtlasAssetBase[] atlasAssets = new SpineAtlasAsset[]
				{
					spineAtlasAsset
				};
				skeletonDataAsset2.atlasAssets = atlasAssets;
				skeletonDataAsset.scale = scale;
				SkeletonData skeletonData = new SkeletonMixed((from x in skeletonDataAsset.atlasAssets
				select x.GetAtlas()).ToArray<Atlas>())
				{
					Scale = scale
				}.ReadSkeletonData(mixed, true);
				skeletonDataAsset.skeletonJSON = new TextAsset();
				skeletonDataAsset.GetType().GetMethod("InitializeWithData", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Invoke(skeletonDataAsset, new object[]
				{
					skeletonData
				});
				return skeletonDataAsset;
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.ToString());
			}
			return null;
		}
	}
}
