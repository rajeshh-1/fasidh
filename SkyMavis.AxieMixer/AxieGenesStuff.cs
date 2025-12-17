using System;
using System.Collections.Generic;
using System.Numerics;
using SkyMavis.AxieMixer.Extensions;
using SkyMavis.AxieMixer.SimpleJSON;

namespace SkyMavis.AxieMixer
{
	// Token: 0x02000002 RID: 2
	public class AxieGenesStuff : IAxieGenesStuff
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00000258
		public List<AxieSkinColor> axieSkinColors { get; private set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002061 File Offset: 0x00000261
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002069 File Offset: 0x00000269
		public List<AxieBodySample> bodySamples { get; private set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002072 File Offset: 0x00000272
		// (set) Token: 0x06000006 RID: 6 RVA: 0x0000207A File Offset: 0x0000027A
		public List<AxiePartSample> partSamples { get; private set; }

		// Token: 0x06000007 RID: 7 RVA: 0x00002083 File Offset: 0x00000283
		public AxieBodyStructure GetAxieBodyStructure512(BigInteger genes)
		{
			return this.GetAxieBodyStructure512(genes);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000208C File Offset: 0x0000028C
		public Dictionary<string, string> GetAdultCombo(AxieBodyStructure bodyStructure)
		{
			return this.GetAdultCombo(bodyStructure);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002095 File Offset: 0x00000295
		public int GetAxieColorVariant(int primaryValue, int bodySkin, string bodyClass)
		{
			return this.GetAxieColorsVariant(primaryValue, bodySkin, bodyClass);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000020A0 File Offset: 0x000002A0
		public int GetAxieColorPartShift(int variantIndex)
		{
			return this.GetAxieColorPartShift(variantIndex);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000020AC File Offset: 0x000002AC
		public string OverridePartSample(string partType, string sampleName, int stage, int skin, bool fallbackDefault)
		{
			if (stage == -1 && skin == -1)
			{
				return sampleName;
			}
			for (int i = 0; i < this.partSamples.Count; i++)
			{
				AxiePartSample axiePartSample = this.partSamples[i];
				if (!(axiePartSample.partType.ToString() != partType))
				{
					int num = axiePartSample.skins.IndexOf(sampleName);
					int num2 = axiePartSample.skinsLv2.IndexOf(sampleName);
					if (num != -1 || num2 != -1)
					{
						int num3 = stage;
						if (num3 == -1)
						{
							num3 = ((num == -1) ? 1 : 0);
						}
						int num4 = skin;
						if (num4 == -1)
						{
							num4 = ((num != -1) ? num : num2);
						}
						if (num3 == 0)
						{
							if (!string.IsNullOrEmpty(axiePartSample.skins[num4]))
							{
								return axiePartSample.skins[num4];
							}
							if (!fallbackDefault)
							{
								return null;
							}
							return axiePartSample.skins[0];
						}
						else
						{
							if (!string.IsNullOrEmpty(axiePartSample.skinsLv2[num4]))
							{
								return axiePartSample.skinsLv2[num4];
							}
							if (!fallbackDefault)
							{
								return null;
							}
							return axiePartSample.skinsLv2[0];
						}
					}
				}
			}
			return sampleName;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000021C0 File Offset: 0x000003C0
		public AxiePartSample FindPart(string className, string partType, int partValue)
		{
			if (this.partSamples == null)
			{
				return null;
			}
			foreach (AxiePartSample axiePartSample in this.partSamples)
			{
				if (axiePartSample.@class.ToString() == className && axiePartSample.partType.ToString() == partType && axiePartSample.partValue == partValue)
				{
					return axiePartSample;
				}
			}
			return null;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002258 File Offset: 0x00000458
		public string GetPartSampleCustom(string partType, AxiePartStructure partStructure, int stage, int skin)
		{
			if (partStructure == null)
			{
				return null;
			}
			AxiePartGroupStructure axiePartGroupStructure = partStructure.groups[0];
			AxiePartSample axiePartSample = this.FindPart(axiePartGroupStructure.@class.ToString(), partType, axiePartGroupStructure.value);
			if (axiePartSample == null)
			{
				return null;
			}
			if (stage == 1)
			{
				if (skin >= 0 && skin < axiePartSample.skinsLv2.Count && !string.IsNullOrEmpty(axiePartSample.skinsLv2[skin]))
				{
					return axiePartSample.skinsLv2[skin];
				}
				return axiePartSample.skinsLv2[0];
			}
			else
			{
				if (skin >= 0 && skin < axiePartSample.skins.Count && !string.IsNullOrEmpty(axiePartSample.skins[skin]))
				{
					return axiePartSample.skins[skin];
				}
				return axiePartSample.skins[0];
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002324 File Offset: 0x00000524
		public void Load(string jsonStr)
		{
			JSONNode jsonnode = JSON.Parse(jsonStr);
			if (jsonnode["version"].AsInt != 3)
			{
				return;
			}
			JSONObject jsonobject = jsonnode["items"] as JSONObject;
			JSONArray jsonarray = jsonobject["colors"] as JSONArray;
			JSONArray jsonarray2 = jsonobject["bodies"] as JSONArray;
			JSONArray jsonarray3 = jsonobject["parts"] as JSONArray;
			this.bodySamples = new List<AxieBodySample>();
			for (int i = 0; i < jsonarray2.Count; i++)
			{
				JSONObject asObject = jsonarray2[i].AsObject;
				int asInt = asObject["skin"].AsInt;
				int asInt2 = asObject["bodyValue"].AsInt;
				int asInt3 = asObject["mysticValue"].AsInt;
				string bodyName = asObject["bodyName"];
				AxieBodySample item = new AxieBodySample
				{
					skin = asInt,
					bodyValue = asInt2,
					mysticValue = asInt3,
					bodyName = bodyName
				};
				this.bodySamples.Add(item);
			}
			this.partSamples = new List<AxiePartSample>();
			for (int j = 0; j < jsonarray3.Count; j++)
			{
				JSONObject asObject2 = jsonarray3[j].AsObject;
				CharacterClass @class;
				Enum.TryParse<CharacterClass>(asObject2["class"], out @class);
				AxiePartType partType;
				Enum.TryParse<AxiePartType>(asObject2["partType"], out partType);
				int asInt4 = asObject2["partValue"].AsInt;
				JSONArray asArray = asObject2["skins"].AsArray;
				List<string> list = new List<string>();
				for (int k = 0; k < asArray.Count; k++)
				{
					string item2 = asArray[k];
					list.Add(item2);
				}
				JSONArray asArray2 = asObject2["skinsLv2"].AsArray;
				List<string> list2 = new List<string>();
				for (int l = 0; l < asArray2.Count; l++)
				{
					string item3 = asArray2[l];
					list2.Add(item3);
				}
				AxiePartSample item4 = new AxiePartSample
				{
					@class = @class,
					partType = partType,
					partValue = asInt4,
					skins = list,
					skinsLv2 = list2
				};
				this.partSamples.Add(item4);
			}
			List<AxieSkinColor> list3 = new List<AxieSkinColor>();
			for (int m = 0; m < jsonarray.Count; m++)
			{
				JSONObject jsonobject2 = jsonarray[m] as JSONObject;
				string text = jsonobject2["class"];
				CharacterClass class2 = CharacterClass.none;
				if (text != "any")
				{
					Enum.TryParse<CharacterClass>(text, out class2);
				}
				AxieSkinColor item5 = new AxieSkinColor
				{
					skin = jsonobject2["skin"].AsInt,
					@class = class2,
					colorValue = jsonobject2["color_value"].AsInt,
					primary1 = Convert.ToInt32(jsonobject2["primary1"], 16),
					shaded1 = Convert.ToInt32(jsonobject2["shaded1"], 16),
					primary2 = Convert.ToInt32(jsonobject2["primary2"], 16),
					shaded2 = Convert.ToInt32(jsonobject2["shaded2"], 16),
					line = Convert.ToInt32(jsonobject2["line"], 16),
					partColorShift = Convert.ToInt32(jsonobject2["partColorShift"], 2)
				};
				list3.Add(item5);
			}
			this.axieSkinColors = list3;
		}
	}
}
