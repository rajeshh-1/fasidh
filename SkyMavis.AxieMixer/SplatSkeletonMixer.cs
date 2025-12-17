using System;
using System.Collections.Generic;
using System.Linq;

namespace SkyMavis.AxieMixer
{
	// Token: 0x02000029 RID: 41
	public class SplatSkeletonMixer
	{
		// Token: 0x06000076 RID: 118 RVA: 0x00004248 File Offset: 0x00002448
		private static bool CustomStartsWith(string a, string b)
		{
			int length = a.Length;
			int length2 = b.Length;
			int num = 0;
			int num2 = 0;
			while (num < length && num2 < length2 && a[num] == b[num2])
			{
				num++;
				num2++;
			}
			return num2 == length2;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00004290 File Offset: 0x00002490
		public string GetSampleName(string name, string[] boneCombo)
		{
			BoneComboType sampleBoneType = this.GetSampleBoneType(name);
			return boneCombo[(int)sampleBoneType];
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000042A8 File Offset: 0x000024A8
		public BoneComboType GetSampleBoneType(string name)
		{
			if (name.Length > 0 && name[0] == '@')
			{
				return BoneComboType.body;
			}
			for (int i = 0; i < 7; i++)
			{
				BoneComboType boneComboType = (BoneComboType)i;
				string b = boneComboType.ToString();
				if (SplatSkeletonMixer.CustomStartsWith(name, b))
				{
					return (BoneComboType)i;
				}
			}
			return BoneComboType.body;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x000042F4 File Offset: 0x000024F4
		private bool IsBodySample(string name)
		{
			for (int i = 1; i < 7; i++)
			{
				if (name.StartsWith(SplatSkeletonMixer.BONE_NAMES[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00004320 File Offset: 0x00002520
		private static void Visit(string name, Dictionary<string, bool> visited, Dictionary<string, List<string>> edges, List<string> sortedNames)
		{
			if (!visited.ContainsKey(name))
			{
				visited.Add(name, true);
				if (edges.ContainsKey(name))
				{
					foreach (string name2 in edges[name])
					{
						SplatSkeletonMixer.Visit(name2, visited, edges, sortedNames);
					}
				}
				sortedNames.Add(name);
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00004398 File Offset: 0x00002598
		private void AddCustomBoneRule(Dictionary<string, List<string>> edges, Dictionary<string, List<string>> sortingRules)
		{
			if (sortingRules == null)
			{
				return;
			}
			foreach (KeyValuePair<string, List<string>> keyValuePair in sortingRules)
			{
				foreach (string text in keyValuePair.Value)
				{
					if (edges.ContainsKey(keyValuePair.Key) && edges.ContainsKey(text))
					{
						edges[keyValuePair.Key].Add(text);
					}
				}
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000444C File Offset: 0x0000264C
		private List<ISampleEntryData> GetEntries(SampleSkeletonData sample, string entryName)
		{
			if (entryName == "bones")
			{
				return (from x in sample.bones
				select x).ToList<ISampleEntryData>();
			}
			if (entryName == "slots")
			{
				return (from x in sample.slots
				select x).ToList<ISampleEntryData>();
			}
			if (entryName == "ik")
			{
				return (from x in sample.ik
				select x).ToList<ISampleEntryData>();
			}
			if (!(entryName == "skins"))
			{
				return null;
			}
			return (from x in sample.skins
			select x).ToList<ISampleEntryData>();
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004558 File Offset: 0x00002758
		private List<ISampleEntryData> MixEntry(string entryName, string[] boneCombo, Dictionary<string, SampleSkeletonData> samples, Dictionary<string, List<string>> sortingRules, string skinPrefix)
		{
			Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
			List<ISampleEntryData> entries = this.GetEntries(samples[boneCombo[0]], entryName);
			string name = entries[0].name;
			for (int i = 1; i < entries.Count; i++)
			{
				ISampleEntryData sampleEntryData = entries[i];
				if (this.IsBodySample(sampleEntryData.name))
				{
					if (dictionary.ContainsKey(sampleEntryData.name))
					{
						List<string> list = dictionary[sampleEntryData.name];
						if (!list.Contains(name))
						{
							list.Add(name);
						}
					}
					else
					{
						List<string> value = new List<string>
						{
							name
						};
						dictionary.Add(sampleEntryData.name, value);
					}
					name = sampleEntryData.name;
				}
			}
			for (int j = 1; j < 7; j++)
			{
				if (!string.IsNullOrEmpty(boneCombo[j]))
				{
					BoneComboType boneComboType = (BoneComboType)j;
					string value2 = boneComboType.ToString();
					List<ISampleEntryData> entries2 = this.GetEntries(samples[boneCombo[j]], entryName);
					name = entries2[0].name;
					int k = 1;
					while (k < entries2.Count)
					{
						ISampleEntryData sampleEntryData2 = entries2[k];
						if (!this.IsBodySample(sampleEntryData2.name))
						{
							if (sampleEntryData2.name.StartsWith(value2))
							{
								goto IL_14D;
							}
						}
						else if (sampleEntryData2.name.StartsWith("body") || sampleEntryData2.name.StartsWith("shadow"))
						{
							goto IL_14D;
						}
						IL_1A4:
						k++;
						continue;
						IL_14D:
						if (dictionary.ContainsKey(sampleEntryData2.name))
						{
							List<string> list2 = dictionary[sampleEntryData2.name];
							if (!list2.Contains(name))
							{
								list2.Add(name);
							}
						}
						else
						{
							List<string> value3 = new List<string>
							{
								name
							};
							dictionary.Add(sampleEntryData2.name, value3);
						}
						name = sampleEntryData2.name;
						goto IL_1A4;
					}
				}
			}
			this.AddCustomBoneRule(dictionary, sortingRules);
			Dictionary<string, bool> visited = new Dictionary<string, bool>();
			List<string> list3 = new List<string>();
			foreach (SampleSkeletonData sample in samples.Values)
			{
				List<ISampleEntryData> entries3 = this.GetEntries(sample, entryName);
				if (entries3 != null)
				{
					for (int l = entries3.Count - 1; l >= 0; l--)
					{
						SplatSkeletonMixer.Visit(entries3[l].name, visited, dictionary, list3);
					}
				}
			}
			List<ISampleEntryData> list4 = new List<ISampleEntryData>();
			foreach (string text in list3)
			{
				bool flag = false;
				for (int m = 0; m < 2; m++)
				{
					string name2 = (m == 0) ? text : text.Substring(1);
					string sampleName = this.GetSampleName(name2, boneCombo);
					if (sampleName != null)
					{
						if (!string.IsNullOrEmpty(sampleName))
						{
							if (!samples.ContainsKey(sampleName))
							{
								goto IL_310;
							}
							SampleSkeletonData sample2 = samples[sampleName];
							List<ISampleEntryData> entries4 = this.GetEntries(sample2, entryName);
							if (entries4 == null)
							{
								goto IL_310;
							}
							foreach (ISampleEntryData sampleEntryData3 in entries4)
							{
								if (sampleEntryData3.name == text)
								{
									list4.Add(sampleEntryData3);
									flag = true;
									break;
								}
							}
						}
						if (flag)
						{
							break;
						}
					}
					IL_310:;
				}
			}
			return list4;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000048CC File Offset: 0x00002ACC
		private Dictionary<string, SampleSkinAttachmentData> GetSlotInSampleSkins(Dictionary<string, SampleSkeletonData> samples, string skinName, string slotName, string sampleName)
		{
			SampleSkinData sampleSkinData = samples[sampleName].skins.FirstOrDefault((SampleSkinData x) => x.name == skinName);
			if (sampleSkinData != null)
			{
				Dictionary<string, SampleSkinAttachmentData> result;
				sampleSkinData.attachments.TryGetValue(slotName, out result);
				return result;
			}
			return null;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000491C File Offset: 0x00002B1C
		private List<SampleSkinData> MixSkins(string[] boneCombo, Dictionary<string, SampleSkeletonData> samples, List<string> boneNames, List<string> skinNames, List<string> slotNames, string skinPrefix)
		{
			List<SampleSkinData> list = new List<SampleSkinData>();
			Func<Dictionary<string, SampleSkinAttachmentData>, string, Dictionary<string, SampleSkinAttachmentData>> func = delegate(Dictionary<string, SampleSkinAttachmentData> slot, string sampleName)
			{
				List<SampleBoneData> bones = samples[sampleName].bones;
				Dictionary<string, SampleSkinAttachmentData> dictionary2 = new Dictionary<string, SampleSkinAttachmentData>();
				foreach (KeyValuePair<string, SampleSkinAttachmentData> keyValuePair in slot)
				{
					string key = keyValuePair.Key;
					SampleSkinAttachmentData sampleSkinAttachmentData = keyValuePair.Value.CloneLite();
					if (sampleSkinAttachmentData.type == "mesh")
					{
						List<float> vertices = sampleSkinAttachmentData.vertices;
						List<float> uvs = sampleSkinAttachmentData.uvs;
						if (vertices.Count > uvs.Count)
						{
							List<float> list2 = new List<float>(vertices);
							int i = 0;
							while (i < vertices.Count)
							{
								int num = (int)vertices[i];
								i++;
								for (int j = 0; j < num; j++)
								{
									int index = (int)vertices[i];
									string name = bones[index].name;
									int num2 = boneNames.IndexOf(name);
									list2[i] = (float)num2;
									i += 4;
								}
							}
							sampleSkinAttachmentData.vertices = list2;
						}
					}
					dictionary2.Add(key, sampleSkinAttachmentData);
				}
				return dictionary2;
			};
			foreach (string text in skinNames)
			{
				SampleSkinData sampleSkinData = new SampleSkinData();
				sampleSkinData.name = text;
				string text2 = boneCombo[0];
				Dictionary<string, Dictionary<string, SampleSkinAttachmentData>> dictionary = new Dictionary<string, Dictionary<string, SampleSkinAttachmentData>>();
				foreach (string text3 in slotNames)
				{
					string sampleName2 = this.GetSampleName(text3, boneCombo);
					if (!string.IsNullOrEmpty(sampleName2))
					{
						Dictionary<string, SampleSkinAttachmentData> slotInSampleSkins = this.GetSlotInSampleSkins(samples, text, text3, sampleName2);
						if (slotInSampleSkins != null)
						{
							Dictionary<string, SampleSkinAttachmentData> value = func(slotInSampleSkins, sampleName2);
							dictionary.Add(text3, value);
							continue;
						}
					}
					Dictionary<string, SampleSkinAttachmentData> slotInSampleSkins2 = this.GetSlotInSampleSkins(samples, text, text3, text2);
					if (slotInSampleSkins2 != null)
					{
						Dictionary<string, SampleSkinAttachmentData> value2 = func(slotInSampleSkins2, text2);
						dictionary.Add(text3, value2);
					}
				}
				sampleSkinData.attachments = dictionary;
				list.Add(sampleSkinData);
			}
			return list;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00004A70 File Offset: 0x00002C70
		private List<SampleBoneData> CorrectBones(List<SampleBoneData> mixingBones)
		{
			List<SampleBoneData> list = new List<SampleBoneData>();
			List<SampleBoneData> list2 = new List<SampleBoneData>();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (SampleBoneData sampleBoneData in mixingBones)
			{
				if (!string.IsNullOrEmpty(sampleBoneData.parent))
				{
					if (!dictionary.ContainsKey(sampleBoneData.parent))
					{
						list2.Add(sampleBoneData);
					}
					else
					{
						dictionary.Add(sampleBoneData.name, sampleBoneData.parent);
						list.Add(sampleBoneData);
					}
				}
				else
				{
					dictionary.Add(sampleBoneData.name, null);
					list.Add(sampleBoneData);
				}
			}
			list.AddRange(list2);
			return list;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00004B30 File Offset: 0x00002D30
		public MixedSkeletonData Mix(string[] boneCombo, List<ValueTuple<BoneComboType, byte, byte>> colorVariants, Dictionary<string, SampleSkeletonData> samples, Dictionary<string, List<string>> sortingRules, string skinPrefix)
		{
			List<SampleBoneData> list = (from x in this.MixEntry("bones", boneCombo, samples, sortingRules, skinPrefix)
			select (SampleBoneData)x).ToList<SampleBoneData>();
			list = this.CorrectBones(list);
			List<string> boneNames = (from x in list
			select x.name).ToList<string>();
			List<SampleSlotData> list2 = (from x in this.MixEntry("slots", boneCombo, samples, sortingRules, skinPrefix)
			select (SampleSlotData)x).ToList<SampleSlotData>();
			List<string> slotNames = (from x in list2
			select x.name).ToList<string>();
			List<MixedSlotData> list3 = new List<MixedSlotData>();
			foreach (SampleSlotData sampleSlotData in list2)
			{
				MixedSlotData mixedSlotData = MixedSlotData.FromSample(sampleSlotData);
				BoneComboType sampleBoneType = this.GetSampleBoneType(sampleSlotData.name);
				foreach (ValueTuple<BoneComboType, byte, byte> valueTuple in colorVariants)
				{
					if (valueTuple.Item1 == sampleBoneType)
					{
						mixedSlotData.colorVariant = valueTuple.Item2;
						mixedSlotData.colorShift = valueTuple.Item3;
						break;
					}
					if (valueTuple.Item1 == BoneComboType.body)
					{
						mixedSlotData.colorVariant = valueTuple.Item2;
						mixedSlotData.colorShift = valueTuple.Item3;
					}
				}
				list3.Add(mixedSlotData);
			}
			List<SampleIkData> ik = (from x in this.MixEntry("ik", boneCombo, samples, null, skinPrefix)
			select (SampleIkData)x).ToList<SampleIkData>();
			List<SampleSkinData> skins = this.MixSkins(boneCombo, samples, boneNames, new List<string>
			{
				"default"
			}, slotNames, skinPrefix);
			Dictionary<string, Dictionary<string, SampleEventValueData>> dictionary = new Dictionary<string, Dictionary<string, SampleEventValueData>>();
			foreach (KeyValuePair<string, SampleSkeletonData> keyValuePair in samples)
			{
				if (keyValuePair.Value.events != null)
				{
					foreach (KeyValuePair<string, Dictionary<string, SampleEventValueData>> keyValuePair2 in keyValuePair.Value.events)
					{
						dictionary[keyValuePair2.Key] = new Dictionary<string, SampleEventValueData>();
					}
				}
			}
			return new MixedSkeletonData
			{
				bones = list,
				slots = list3,
				ik = ik,
				skins = skins,
				events = dictionary
			};
		}

		// Token: 0x040000B0 RID: 176
		private static readonly string[] BONE_NAMES = new string[]
		{
			"body",
			"back",
			"ear",
			"eyes",
			"horn",
			"tail",
			"mouth"
		};
	}
}
