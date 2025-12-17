using System;
using System.Collections.Generic;
using System.Linq;
using SkyMavis.AxieMixer.SimpleJSON;

namespace SkyMavis.AxieMixer
{
	// Token: 0x0200000D RID: 13
	public class AxieMixerStuff : IAxieMixerStuff
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00002720 File Offset: 0x00000920
		private void LoadSamples(string jsonStr)
		{
			JSONObject jsonobject = JSON.Parse(jsonStr) as JSONObject;
			if (jsonobject["version"] != 1)
			{
				return;
			}
			JSONNode jsonnode = jsonobject["items"] as JSONObject;
			this.sampleSkeletonMap = new Dictionary<string, SampleSkeletonData>();
			foreach (KeyValuePair<string, JSONNode> keyValuePair in jsonnode)
			{
				this.sampleSkeletonMap.Add(keyValuePair.Key, SampleJSONLoader.LoadSampleSkeletonData(keyValuePair.Value.AsObject));
			}
			if (jsonobject.HasKey("sortingRules"))
			{
				JSONNode jsonnode2 = jsonobject["sortingRules"] as JSONObject;
				this.sortingRules = new Dictionary<string, List<string>>();
				foreach (KeyValuePair<string, JSONNode> keyValuePair2 in jsonnode2)
				{
					JSONArray asArray = keyValuePair2.Value.AsArray;
					List<string> list = new List<string>();
					for (int i = 0; i < asArray.Count; i++)
					{
						string item = asArray[i];
						list.Add(item);
					}
					this.sortingRules.Add(keyValuePair2.Key, list);
				}
			}
			if (jsonobject.HasKey("accessoryAnims"))
			{
				JSONNode jsonnode3 = jsonobject["accessoryAnims"] as JSONObject;
				this.accessoryAnims = new Dictionary<string, Dictionary<string, SampleAnimationSlotData>>();
				foreach (KeyValuePair<string, JSONNode> keyValuePair3 in jsonnode3)
				{
					string key = keyValuePair3.Key;
					this.accessoryAnims[key] = new Dictionary<string, SampleAnimationSlotData>();
					foreach (KeyValuePair<string, JSONNode> keyValuePair4 in keyValuePair3.Value)
					{
						string key2 = keyValuePair4.Key;
						SampleAnimationSlotData value = SampleJSONLoader.LoadSampleAnimationSlotData(keyValuePair4.Value.AsObject);
						this.accessoryAnims[key][key2] = value;
					}
				}
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000028F8 File Offset: 0x00000AF8
		private void LoadAnimations(string jsonStr)
		{
			JSONObject jsonobject = JSON.Parse(jsonStr) as JSONObject;
			if (jsonobject["version"] != 1)
			{
				return;
			}
			JSONObject jsonobject2 = jsonobject["items"] as JSONObject;
			JSONArray jsonarray = jsonobject2["header"] as JSONArray;
			JSONNode jsonnode = jsonobject2["animations"] as JSONObject;
			this.animationHeaders = (from x in jsonarray.Children
			select SampleJSONLoader.LoadAnimationHeader(x.AsObject)).ToList<AnimationHeader>();
			this.animationCRCMap = new Dictionary<string, SampleAnimationData>();
			foreach (KeyValuePair<string, JSONNode> keyValuePair in jsonnode)
			{
				this.animationCRCMap.Add(keyValuePair.Key, SampleJSONLoader.LoadSampleAnimationData(keyValuePair.Value.AsObject));
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000029D1 File Offset: 0x00000BD1
		public void Load(string samplesJson, string animationsJson)
		{
			this.LoadSamples(samplesJson);
			this.LoadAnimations(animationsJson);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000029E4 File Offset: 0x00000BE4
		public MixedSkeletonData GenerateAssetLite(Dictionary<string, string> adultCombo, List<ValueTuple<BoneComboType, byte, byte>> colorVariants, string suffix)
		{
			string[] array = new string[7];
			for (int i = 0; i < 7; i++)
			{
				BoneComboType boneComboType = (BoneComboType)i;
				array[i] = adultCombo[boneComboType.ToString()];
			}
			Dictionary<string, SampleSkeletonData> dictionary = new Dictionary<string, SampleSkeletonData>();
			Dictionary<string, Dictionary<string, string>> dictionary2 = new Dictionary<string, Dictionary<string, string>>();
			foreach (string text in array)
			{
				if (!string.IsNullOrEmpty(text) && !dictionary.ContainsKey(text))
				{
					string key = text;
					if (!string.IsNullOrEmpty(suffix))
					{
						key = text + "-" + suffix;
					}
					SampleSkeletonData sampleSkeletonData = null;
					if (this.sampleSkeletonMap.TryGetValue(key, out sampleSkeletonData))
					{
						foreach (KeyValuePair<string, string> keyValuePair in sampleSkeletonData.keyAnimations)
						{
							string key2 = keyValuePair.Key;
							string value = keyValuePair.Value;
							Dictionary<string, string> dictionary3;
							if (!dictionary2.TryGetValue(key2, out dictionary3))
							{
								dictionary3 = new Dictionary<string, string>();
								dictionary2.Add(key2, dictionary3);
							}
							if (!dictionary3.ContainsKey(key))
							{
								dictionary3.Add(key, value);
							}
						}
						dictionary.Add(text, sampleSkeletonData);
					}
				}
			}
			SplatSkeletonMixer splatSkeletonMixer = new SplatSkeletonMixer();
			MixedSkeletonData mixedSkeletonData = splatSkeletonMixer.Mix(array, colorVariants, dictionary, this.sortingRules, suffix);
			foreach (KeyValuePair<string, Dictionary<string, SampleSkinAttachmentData>> keyValuePair2 in mixedSkeletonData.skins[0].attachments)
			{
				string text2;
				if ((keyValuePair2.Key == "body-air" || keyValuePair2.Key == "body-cheek" || keyValuePair2.Key == "body-ground" || keyValuePair2.Key == "body-hip" || keyValuePair2.Key == "body-neck") && adultCombo.TryGetValue(keyValuePair2.Key, out text2))
				{
					SampleSkinAttachmentData value2;
					SampleSkinAttachmentData value3;
					if (keyValuePair2.Value.TryGetValue(text2, out value2))
					{
						keyValuePair2.Value[keyValuePair2.Key] = value2;
					}
					else if (keyValuePair2.Value.TryGetValue(text2 + "_00", out value3))
					{
						keyValuePair2.Value[keyValuePair2.Key] = value3;
					}
				}
			}
			if (this.animationHeaders != null)
			{
				List<SampleBoneData> bones = mixedSkeletonData.bones;
				List<MixedSlotData> slots = mixedSkeletonData.slots;
				Dictionary<string, SampleAnimationData> dictionary4 = new Dictionary<string, SampleAnimationData>();
				foreach (AnimationHeader animationHeader in this.animationHeaders)
				{
					Dictionary<string, string> dictionary5;
					if (!dictionary2.TryGetValue(animationHeader.name, out dictionary5))
					{
						dictionary5 = new Dictionary<string, string>();
					}
					if (dictionary5.Count != 0 || !string.IsNullOrEmpty(animationHeader.defaultKey))
					{
						SampleAnimationData sampleAnimationData = new SampleAnimationData();
						Dictionary<string, SampleAnimationBoneData> dictionary6 = new Dictionary<string, SampleAnimationBoneData>();
						for (int k = 0; k < bones.Count; k++)
						{
							string name = bones[k].name;
							string sampleName = splatSkeletonMixer.GetSampleName(name, array);
							string key3 = animationHeader.defaultKey;
							string text3 = sampleName;
							if (!string.IsNullOrEmpty(suffix))
							{
								text3 = sampleName + "-" + suffix;
							}
							if (!string.IsNullOrEmpty(text3) && dictionary5.ContainsKey(text3))
							{
								key3 = dictionary5[text3];
							}
							SampleAnimationData sampleAnimationData2 = null;
							if (this.animationCRCMap.TryGetValue(key3, out sampleAnimationData2))
							{
								Dictionary<string, SampleAnimationBoneData> bones2 = sampleAnimationData2.bones;
								SampleAnimationBoneData value4;
								if (bones2 != null && bones2.TryGetValue(name, out value4))
								{
									dictionary6.Add(name, value4);
								}
							}
						}
						Dictionary<string, SampleAnimationSlotData> dictionary7 = new Dictionary<string, SampleAnimationSlotData>();
						for (int l = 0; l < slots.Count; l++)
						{
							string name2 = slots[l].name;
							string sampleName2 = splatSkeletonMixer.GetSampleName(name2, array);
							string key4 = animationHeader.defaultKey;
							string text4 = sampleName2;
							if (!string.IsNullOrEmpty(suffix))
							{
								text4 = sampleName2 + "-" + suffix;
							}
							if (!string.IsNullOrEmpty(text4) && dictionary5.ContainsKey(text4))
							{
								key4 = dictionary5[text4];
							}
							SampleAnimationData sampleAnimationData3 = null;
							if (this.animationCRCMap.TryGetValue(key4, out sampleAnimationData3))
							{
								Dictionary<string, SampleAnimationSlotData> slots2 = sampleAnimationData3.slots;
								SampleAnimationSlotData value5;
								if (slots2 != null && slots2.TryGetValue(name2, out value5))
								{
									dictionary7.Add(name2, value5);
								}
							}
						}
						if (animationHeader.name == "action/idle/normal" || animationHeader.name == "action/idle/random-01" || animationHeader.name == "action/idle/random-02" || animationHeader.name == "action/idle/random-03" || animationHeader.name == "action/idle/random-04")
						{
							foreach (KeyValuePair<string, Dictionary<string, SampleAnimationSlotData>> keyValuePair3 in this.accessoryAnims)
							{
								string key5;
								SampleAnimationSlotData value6;
								if (adultCombo.TryGetValue(keyValuePair3.Key, out key5) && keyValuePair3.Value.TryGetValue(key5, out value6))
								{
									dictionary7.Add(keyValuePair3.Key, value6);
								}
							}
						}
						List<SampleAnimationDrawOrderData> list = new List<SampleAnimationDrawOrderData>();
						string text5 = array[0];
						string key6 = animationHeader.defaultKey;
						string text6 = text5;
						if (!string.IsNullOrEmpty(suffix))
						{
							text6 = text5 + "-" + suffix;
						}
						if (!string.IsNullOrEmpty(text6) && dictionary5.ContainsKey(text6))
						{
							key6 = dictionary5[text6];
						}
						SampleAnimationData sampleAnimationData4 = null;
						if (this.animationCRCMap.TryGetValue(key6, out sampleAnimationData4))
						{
							List<SampleAnimationDrawOrderData> drawOrder = sampleAnimationData4.drawOrder;
							if (drawOrder != null)
							{
								foreach (SampleAnimationDrawOrderData sampleAnimationDrawOrderData in drawOrder)
								{
									SampleAnimationDrawOrderData sampleAnimationDrawOrderData2 = new SampleAnimationDrawOrderData();
									sampleAnimationDrawOrderData2.time = sampleAnimationDrawOrderData.time;
									if (sampleAnimationDrawOrderData.offsets != null)
									{
										sampleAnimationDrawOrderData2.offsets = new List<SampleAnimationdrawOrderOffsetData>();
										using (List<SampleAnimationdrawOrderOffsetData>.Enumerator enumerator6 = sampleAnimationDrawOrderData.offsets.GetEnumerator())
										{
											while (enumerator6.MoveNext())
											{
												SampleAnimationdrawOrderOffsetData offsetMap = enumerator6.Current;
												int num = slots.FindIndex((MixedSlotData x) => x.name == offsetMap.slot);
												int num2 = slots.FindIndex((MixedSlotData x) => x.name == "body");
												if (num != -1 && num2 != -1 && num < num2)
												{
													SampleAnimationdrawOrderOffsetData sampleAnimationdrawOrderOffsetData = new SampleAnimationdrawOrderOffsetData();
													sampleAnimationdrawOrderOffsetData.slot = offsetMap.slot;
													sampleAnimationdrawOrderOffsetData.offset = num2 - num;
													sampleAnimationDrawOrderData2.offsets.Add(sampleAnimationdrawOrderOffsetData);
												}
											}
										}
									}
									list.Add(sampleAnimationDrawOrderData2);
								}
							}
						}
						sampleAnimationData.slots = dictionary7;
						sampleAnimationData.bones = dictionary6;
						if (list != null && list.Count > 0)
						{
							sampleAnimationData.drawOrder = list;
						}
						dictionary4.Add(animationHeader.name, sampleAnimationData);
					}
				}
				mixedSkeletonData.animations = dictionary4;
			}
			return mixedSkeletonData;
		}

		// Token: 0x04000037 RID: 55
		private Dictionary<string, SampleSkeletonData> sampleSkeletonMap;

		// Token: 0x04000038 RID: 56
		private List<AnimationHeader> animationHeaders;

		// Token: 0x04000039 RID: 57
		private Dictionary<string, SampleAnimationData> animationCRCMap;

		// Token: 0x0400003A RID: 58
		private Dictionary<string, List<string>> sortingRules;

		// Token: 0x0400003B RID: 59
		private Dictionary<string, Dictionary<string, SampleAnimationSlotData>> accessoryAnims;
	}
}
