using System;
using System.Collections.Generic;
using System.Linq;
using SkyMavis.AxieMixer.SimpleJSON;

namespace SkyMavis.AxieMixer
{
	// Token: 0x0200001C RID: 28
	internal class SampleJSONLoader
	{
		// Token: 0x06000036 RID: 54 RVA: 0x000031D8 File Offset: 0x000013D8
		public static SampleSkeletonData LoadSampleSkeletonData(JSONObject jData)
		{
			SampleSkeletonData sampleSkeletonData = new SampleSkeletonData
			{
				name = jData["name"]
			};
			sampleSkeletonData.bones = (from x in jData["bones"].Children
			select SampleJSONLoader.LoadSampleBoneData(x.AsObject)).ToList<SampleBoneData>();
			sampleSkeletonData.slots = (from x in jData["slots"].Children
			select SampleJSONLoader.LoadSampleSlotData(x.AsObject)).ToList<SampleSlotData>();
			sampleSkeletonData.skins = (from x in jData["skins"].Children
			select SampleJSONLoader.LoadSampleSkinData(x.AsObject)).ToList<SampleSkinData>();
			JSONNode asObject = jData["events"].AsObject;
			sampleSkeletonData.events = new Dictionary<string, Dictionary<string, SampleEventValueData>>();
			foreach (KeyValuePair<string, JSONNode> keyValuePair in asObject)
			{
				JSONNode asObject2 = keyValuePair.Value.AsObject;
				Dictionary<string, SampleEventValueData> dictionary = new Dictionary<string, SampleEventValueData>();
				foreach (KeyValuePair<string, JSONNode> keyValuePair2 in asObject2)
				{
					dictionary.Add(keyValuePair2.Key, SampleJSONLoader.LoadSampleEventValueData(keyValuePair2.Value.AsObject));
				}
				sampleSkeletonData.events.Add(keyValuePair.Key, dictionary);
			}
			JSONNode asObject3 = jData["keyAnimations"].AsObject;
			sampleSkeletonData.keyAnimations = new Dictionary<string, string>();
			foreach (KeyValuePair<string, JSONNode> keyValuePair3 in asObject3)
			{
				sampleSkeletonData.keyAnimations.Add(keyValuePair3.Key, keyValuePair3.Value);
			}
			sampleSkeletonData.ik = (from x in jData["ik"].Children
			select SampleJSONLoader.LoadSampleIkData(x.AsObject)).ToList<SampleIkData>();
			return sampleSkeletonData;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000033E3 File Offset: 0x000015E3
		public static void GetNullableInt(JSONObject jData, string key, ref int? val)
		{
			if (jData.HasKey(key))
			{
				val = new int?(jData[key].AsInt);
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00003405 File Offset: 0x00001605
		public static void GetNullableFloat(JSONObject jData, string key, ref float? val)
		{
			if (jData.HasKey(key))
			{
				val = new float?(jData[key].AsFloat);
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003427 File Offset: 0x00001627
		public static void GetNullableBool(JSONObject jData, string key, ref bool? val)
		{
			if (jData.HasKey(key))
			{
				val = new bool?(jData[key].AsBool);
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x0000344C File Offset: 0x0000164C
		public static void GetNullableFloatList(JSONObject jData, string key, out List<float> val)
		{
			if (jData.HasKey(key))
			{
				val = (from x in jData[key].Children
				select x.AsFloat).ToList<float>();
				return;
			}
			val = new List<float>();
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000034A4 File Offset: 0x000016A4
		public static void GetNullableIntList(JSONObject jData, string key, out List<int> val)
		{
			if (jData.HasKey(key))
			{
				val = (from x in jData[key].Children
				select x.AsInt).ToList<int>();
				return;
			}
			val = new List<int>();
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000034FC File Offset: 0x000016FC
		public static SampleBoneData LoadSampleBoneData(JSONObject jData)
		{
			SampleBoneData sampleBoneData = new SampleBoneData
			{
				name = jData["name"],
				parent = jData["parent"],
				color = jData["color"],
				transform = jData["transform"]
			};
			SampleJSONLoader.GetNullableFloat(jData, "length", ref sampleBoneData.length);
			SampleJSONLoader.GetNullableFloat(jData, "x", ref sampleBoneData.x);
			SampleJSONLoader.GetNullableFloat(jData, "y", ref sampleBoneData.y);
			if (jData.HasKey("scaleX"))
			{
				sampleBoneData.scaleX = jData["scaleX"].AsFloat;
			}
			else
			{
				sampleBoneData.scaleX = 1f;
			}
			if (jData.HasKey("scaleY"))
			{
				sampleBoneData.scaleY = jData["scaleY"].AsFloat;
			}
			else
			{
				sampleBoneData.scaleY = 1f;
			}
			SampleJSONLoader.GetNullableFloat(jData, "rotation", ref sampleBoneData.rotation);
			SampleJSONLoader.GetNullableBool(jData, "skin", ref sampleBoneData.skin);
			return sampleBoneData;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00003620 File Offset: 0x00001820
		public static SampleSlotData LoadSampleSlotData(JSONObject jData)
		{
			return new SampleSlotData
			{
				name = jData["name"],
				bone = jData["bone"],
				color = jData["color"],
				attachment = jData["attachment"],
				blendMode = jData["blendMode"]
			};
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000036A0 File Offset: 0x000018A0
		public static SampleSkinAttachmentData LoadSampleSkinAttachmentData(JSONObject jData)
		{
			SampleSkinAttachmentData sampleSkinAttachmentData = new SampleSkinAttachmentData
			{
				type = jData["type"],
				path = jData["path"],
				width = jData["width"].AsInt,
				height = jData["height"].AsInt,
				end = jData["end"]
			};
			SampleJSONLoader.GetNullableFloat(jData, "x", ref sampleSkinAttachmentData.x);
			SampleJSONLoader.GetNullableFloat(jData, "y", ref sampleSkinAttachmentData.y);
			SampleJSONLoader.GetNullableInt(jData, "rotation", ref sampleSkinAttachmentData.rotation);
			if (jData.HasKey("uvs"))
			{
				SampleJSONLoader.GetNullableFloatList(jData, "uvs", out sampleSkinAttachmentData.uvs);
			}
			if (jData.HasKey("triangles"))
			{
				SampleJSONLoader.GetNullableIntList(jData, "triangles", out sampleSkinAttachmentData.triangles);
			}
			if (jData.HasKey("vertices"))
			{
				SampleJSONLoader.GetNullableFloatList(jData, "vertices", out sampleSkinAttachmentData.vertices);
			}
			if (jData.HasKey("edges"))
			{
				SampleJSONLoader.GetNullableIntList(jData, "edges", out sampleSkinAttachmentData.edges);
			}
			SampleJSONLoader.GetNullableInt(jData, "hull", ref sampleSkinAttachmentData.hull);
			SampleJSONLoader.GetNullableInt(jData, "vertexCount", ref sampleSkinAttachmentData.vertexCount);
			return sampleSkinAttachmentData;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000037F0 File Offset: 0x000019F0
		public static SampleSkinData LoadSampleSkinData(JSONObject jData)
		{
			SampleSkinData sampleSkinData = new SampleSkinData
			{
				name = jData["name"]
			};
			JSONObject asObject = jData["attachments"].AsObject;
			sampleSkinData.attachments = new Dictionary<string, Dictionary<string, SampleSkinAttachmentData>>();
			foreach (KeyValuePair<string, JSONNode> keyValuePair in asObject)
			{
				JSONNode asObject2 = keyValuePair.Value.AsObject;
				Dictionary<string, SampleSkinAttachmentData> dictionary = new Dictionary<string, SampleSkinAttachmentData>();
				foreach (KeyValuePair<string, JSONNode> keyValuePair2 in asObject2)
				{
					dictionary.Add(keyValuePair2.Key, SampleJSONLoader.LoadSampleSkinAttachmentData(keyValuePair2.Value.AsObject));
				}
				sampleSkinData.attachments.Add(keyValuePair.Key, dictionary);
			}
			return sampleSkinData;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000038B1 File Offset: 0x00001AB1
		public static SampleEventValueData LoadSampleEventValueData(JSONObject jData)
		{
			return new SampleEventValueData
			{
				name = jData["name"]
			};
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000038D0 File Offset: 0x00001AD0
		public static SampleIkData LoadSampleIkData(JSONObject jData)
		{
			SampleIkData sampleIkData = new SampleIkData
			{
				name = jData["name"],
				target = jData["target"]
			};
			JSONArray asArray = jData["bones"].AsArray;
			sampleIkData.bones = new List<string>();
			for (int i = 0; i < asArray.Count; i++)
			{
				string item = asArray[i];
				sampleIkData.bones.Add(item);
			}
			SampleJSONLoader.GetNullableInt(jData, "order", ref sampleIkData.order);
			return sampleIkData;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003968 File Offset: 0x00001B68
		public static AnimationHeader LoadAnimationHeader(JSONObject jData)
		{
			AnimationHeader animationHeader = new AnimationHeader
			{
				name = jData["name"],
				defaultKey = jData["defaultKey"]
			};
			JSONArray asArray = jData["crcKeys"].AsArray;
			animationHeader.crcKeys = new List<string>();
			for (int i = 0; i < asArray.Count; i++)
			{
				string item = asArray[i];
				animationHeader.crcKeys.Add(item);
			}
			return animationHeader;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x000039F0 File Offset: 0x00001BF0
		public static SampleAnimationData LoadSampleAnimationData(JSONObject jData)
		{
			SampleAnimationData sampleAnimationData = new SampleAnimationData();
			if (jData.HasKey("slots"))
			{
				sampleAnimationData.slots = new Dictionary<string, SampleAnimationSlotData>();
				foreach (KeyValuePair<string, JSONNode> keyValuePair in jData["slots"].AsObject)
				{
					sampleAnimationData.slots.Add(keyValuePair.Key, SampleJSONLoader.LoadSampleAnimationSlotData(keyValuePair.Value.AsObject));
				}
			}
			if (jData.HasKey("bones"))
			{
				sampleAnimationData.bones = new Dictionary<string, SampleAnimationBoneData>();
				foreach (KeyValuePair<string, JSONNode> keyValuePair2 in jData["bones"].AsObject)
				{
					sampleAnimationData.bones.Add(keyValuePair2.Key, SampleJSONLoader.LoadSampleAnimationBoneData(keyValuePair2.Value.AsObject));
				}
			}
			if (jData.HasKey("drawOrder"))
			{
				sampleAnimationData.drawOrder = (from x in jData["drawOrder"].Children
				select SampleJSONLoader.LoadSampleAnimationDrawOrderData(x.AsObject)).ToList<SampleAnimationDrawOrderData>();
			}
			if (jData.HasKey("events"))
			{
				sampleAnimationData.events = (from x in jData["events"].Children
				select SampleJSONLoader.LoadSampleAnimationEventData(x.AsObject)).ToList<SampleAnimationEventData>();
			}
			return sampleAnimationData;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003B64 File Offset: 0x00001D64
		public static SampleAnimationSlotData LoadSampleAnimationSlotData(JSONObject jData)
		{
			SampleAnimationSlotData sampleAnimationSlotData = new SampleAnimationSlotData();
			if (jData.HasKey("attachment"))
			{
				sampleAnimationSlotData.attachment = (from x in jData["attachment"].Children
				select SampleJSONLoader.LoadSampleAnimationSlotAttachmentData(x.AsObject)).ToList<SampleAnimationSlotAttachmentData>();
			}
			if (jData.HasKey("color"))
			{
				sampleAnimationSlotData.color = (from x in jData["color"].Children
				select SampleJSONLoader.LoadSampleAnimationSlotColorData(x.AsObject)).ToList<SampleAnimationSlotColorData>();
			}
			return sampleAnimationSlotData;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003C10 File Offset: 0x00001E10
		public static void ReadSampleBaseAnimationTimeData(JSONObject jData, ref SampleBaseAnimationTimeData data)
		{
			data.curve = jData["curve"];
			SampleJSONLoader.GetNullableFloat(jData, "time", ref data.time);
			SampleJSONLoader.GetNullableFloat(jData, "c2", ref data.c2);
			SampleJSONLoader.GetNullableFloat(jData, "c3", ref data.c3);
			SampleJSONLoader.GetNullableFloat(jData, "c4", ref data.c4);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003C7C File Offset: 0x00001E7C
		public static SampleAnimationSlotAttachmentData LoadSampleAnimationSlotAttachmentData(JSONObject jData)
		{
			SampleAnimationSlotAttachmentData sampleAnimationSlotAttachmentData = new SampleAnimationSlotAttachmentData();
			sampleAnimationSlotAttachmentData.name = jData["name"];
			SampleBaseAnimationTimeData sampleBaseAnimationTimeData = sampleAnimationSlotAttachmentData;
			SampleJSONLoader.ReadSampleBaseAnimationTimeData(jData, ref sampleBaseAnimationTimeData);
			return sampleAnimationSlotAttachmentData;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003CB0 File Offset: 0x00001EB0
		public static SampleAnimationSlotColorData LoadSampleAnimationSlotColorData(JSONObject jData)
		{
			SampleAnimationSlotColorData sampleAnimationSlotColorData = new SampleAnimationSlotColorData();
			sampleAnimationSlotColorData.color = jData["color"];
			SampleBaseAnimationTimeData sampleBaseAnimationTimeData = sampleAnimationSlotColorData;
			SampleJSONLoader.ReadSampleBaseAnimationTimeData(jData, ref sampleBaseAnimationTimeData);
			return sampleAnimationSlotColorData;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003CE4 File Offset: 0x00001EE4
		public static SampleAnimationBoneData LoadSampleAnimationBoneData(JSONObject jData)
		{
			SampleAnimationBoneData sampleAnimationBoneData = new SampleAnimationBoneData();
			if (jData.HasKey("rotate"))
			{
				sampleAnimationBoneData.rotate = (from x in jData["rotate"].Children
				select SampleJSONLoader.LoadSampleAnimationBoneRotateData(x.AsObject)).ToList<SampleAnimationBoneRotateData>();
			}
			if (jData.HasKey("translate"))
			{
				sampleAnimationBoneData.translate = (from x in jData["translate"].Children
				select SampleJSONLoader.LoadSampleAnimationBoneTransformData(x.AsObject)).ToList<SampleAnimationBoneTransformData>();
			}
			if (jData.HasKey("scale"))
			{
				sampleAnimationBoneData.scale = (from x in jData["scale"].Children
				select SampleJSONLoader.LoadSampleAnimationBoneTransformData(x.AsObject)).ToList<SampleAnimationBoneTransformData>();
			}
			if (jData.HasKey("shear"))
			{
				sampleAnimationBoneData.shear = (from x in jData["shear"].Children
				select SampleJSONLoader.LoadSampleAnimationBoneTransformData(x.AsObject)).ToList<SampleAnimationBoneTransformData>();
			}
			return sampleAnimationBoneData;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003E28 File Offset: 0x00002028
		public static SampleAnimationBoneRotateData LoadSampleAnimationBoneRotateData(JSONObject jData)
		{
			SampleAnimationBoneRotateData sampleAnimationBoneRotateData = new SampleAnimationBoneRotateData();
			SampleJSONLoader.GetNullableFloat(jData, "angle", ref sampleAnimationBoneRotateData.angle);
			SampleBaseAnimationTimeData sampleBaseAnimationTimeData = sampleAnimationBoneRotateData;
			SampleJSONLoader.ReadSampleBaseAnimationTimeData(jData, ref sampleBaseAnimationTimeData);
			return sampleAnimationBoneRotateData;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003E58 File Offset: 0x00002058
		public static SampleAnimationBoneTransformData LoadSampleAnimationBoneTransformData(JSONObject jData)
		{
			SampleAnimationBoneTransformData sampleAnimationBoneTransformData = new SampleAnimationBoneTransformData();
			SampleJSONLoader.GetNullableFloat(jData, "x", ref sampleAnimationBoneTransformData.x);
			SampleJSONLoader.GetNullableFloat(jData, "y", ref sampleAnimationBoneTransformData.y);
			SampleBaseAnimationTimeData sampleBaseAnimationTimeData = sampleAnimationBoneTransformData;
			SampleJSONLoader.ReadSampleBaseAnimationTimeData(jData, ref sampleBaseAnimationTimeData);
			return sampleAnimationBoneTransformData;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003E98 File Offset: 0x00002098
		public static SampleAnimationDrawOrderData LoadSampleAnimationDrawOrderData(JSONObject jData)
		{
			SampleAnimationDrawOrderData sampleAnimationDrawOrderData = new SampleAnimationDrawOrderData();
			sampleAnimationDrawOrderData.time = jData["time"].AsFloat;
			sampleAnimationDrawOrderData.offsets = (from x in jData["offsets"].Children
			select SampleJSONLoader.LoadSampleAnimationdrawOrderOffsetData(x.AsObject)).ToList<SampleAnimationdrawOrderOffsetData>();
			return sampleAnimationDrawOrderData;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003EFF File Offset: 0x000020FF
		public static SampleAnimationdrawOrderOffsetData LoadSampleAnimationdrawOrderOffsetData(JSONObject jData)
		{
			return new SampleAnimationdrawOrderOffsetData
			{
				slot = jData["slot"],
				offset = jData["offset"].AsInt
			};
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003F32 File Offset: 0x00002132
		public static SampleAnimationEventData LoadSampleAnimationEventData(JSONObject jData)
		{
			return new SampleAnimationEventData
			{
				name = jData["name"],
				time = jData["time"].AsFloat
			};
		}
	}
}
