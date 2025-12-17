using System;
using System.Collections.Generic;
using System.Globalization;
using Spine;
using UnityEngine;

namespace SkyMavis.AxieMixer.Unity
{
	// Token: 0x02000669 RID: 1641
	public class SkeletonMixed
	{
		// Token: 0x17000FEF RID: 4079
		// (get) Token: 0x06005418 RID: 21528 RVA: 0x00088A5B File Offset: 0x00086C5B
		// (set) Token: 0x06005419 RID: 21529 RVA: 0x00088A63 File Offset: 0x00086C63
		public float Scale { get; set; }

		// Token: 0x0600541A RID: 21530 RVA: 0x00088A6C File Offset: 0x00086C6C
		public SkeletonMixed(params Atlas[] atlasArray) : this(new AtlasAttachmentLoader(atlasArray))
		{
		}

		// Token: 0x0600541B RID: 21531 RVA: 0x00088A7A File Offset: 0x00086C7A
		public SkeletonMixed(AttachmentLoader attachmentLoader)
		{
			if (attachmentLoader == null)
			{
				throw new ArgumentNullException("attachmentLoader", "attachmentLoader cannot be null.");
			}
			this.attachmentLoader = attachmentLoader;
			this.Scale = 1f;
		}

		// Token: 0x0600541C RID: 21532 RVA: 0x00088AB4 File Offset: 0x00086CB4
		public SkeletonData ReadSkeletonData(MixedSkeletonData jData, bool logError = false)
		{
			if (jData == null)
			{
				throw new ArgumentNullException("reader", "reader cannot be null.");
			}
			float scale = this.Scale;
			SkeletonData skeletonData = new SkeletonData();
			string text = "";
			if (!string.IsNullOrEmpty(jData.name))
			{
				text = jData.name;
			}
			foreach (SampleBoneData sampleBoneData in jData.bones)
			{
				BoneData boneData = null;
				if (!string.IsNullOrEmpty(sampleBoneData.parent))
				{
					boneData = skeletonData.FindBone(sampleBoneData.parent);
					if (boneData == null)
					{
						throw new Exception("Parent bone not found: " + sampleBoneData.parent);
					}
				}
				BoneData boneData2 = new BoneData(skeletonData.Bones.Count, sampleBoneData.name, boneData);
				boneData2.Length = SkeletonMixed.GetFloat(sampleBoneData.length, 0f) * scale;
				boneData2.X = SkeletonMixed.GetFloat(sampleBoneData.x, 0f) * scale;
				boneData2.Y = SkeletonMixed.GetFloat(sampleBoneData.y, 0f) * scale;
				boneData2.Rotation = SkeletonMixed.GetFloat(sampleBoneData.rotation, 0f);
				boneData2.ScaleX = SkeletonMixed.GetFloat(new float?(sampleBoneData.scaleX), 1f);
				boneData2.ScaleY = SkeletonMixed.GetFloat(new float?(sampleBoneData.scaleX), 1f);
				boneData2.ShearX = 0f;
				boneData2.ShearY = 0f;
				string @string = SkeletonMixed.GetString(sampleBoneData.transform, TransformMode.Normal.ToString());
				boneData2.TransformMode = (TransformMode)Enum.Parse(typeof(TransformMode), @string, true);
				boneData2.SkinRequired = SkeletonMixed.GetBoolean(sampleBoneData.skin, false);
				skeletonData.Bones.Add(boneData2);
			}
			foreach (MixedSlotData mixedSlotData in jData.slots)
			{
				string name = mixedSlotData.name;
				string bone = mixedSlotData.bone;
				BoneData boneData3 = skeletonData.FindBone(bone);
				if (boneData3 == null)
				{
					throw new Exception("Slot bone not found: " + bone);
				}
				SlotData slotData = new SlotData(skeletonData.Slots.Count, name, boneData3);
				slotData.R = (float)mixedSlotData.colorVariant / 255f;
				slotData.G = (float)mixedSlotData.colorShift / 255f;
				if (!string.IsNullOrEmpty(mixedSlotData.color))
				{
					slotData.A = SkeletonMixed.ToColor(mixedSlotData.color, 3, 8);
				}
				slotData.AttachmentName = SkeletonMixed.GetString(mixedSlotData.attachment, null);
				if (!string.IsNullOrEmpty(mixedSlotData.blendMode))
				{
					slotData.BlendMode = (BlendMode)Enum.Parse(typeof(BlendMode), mixedSlotData.blendMode, true);
				}
				else
				{
					slotData.BlendMode = BlendMode.Normal;
				}
				skeletonData.Slots.Add(slotData);
			}
			foreach (SampleIkData sampleIkData in jData.ik)
			{
				IkConstraintData ikConstraintData = new IkConstraintData(sampleIkData.name);
				ikConstraintData.Order = SkeletonMixed.GetInt(sampleIkData.order, 0);
				ikConstraintData.SkinRequired = false;
				if (sampleIkData.bones != null)
				{
					foreach (string text2 in sampleIkData.bones)
					{
						BoneData boneData4 = skeletonData.FindBone(text2);
						if (boneData4 == null)
						{
							throw new Exception("IK bone not found: " + text2);
						}
						ikConstraintData.Bones.Add(boneData4);
					}
				}
				string target = sampleIkData.target;
				ikConstraintData.Target = skeletonData.FindBone(target);
				if (ikConstraintData.Target == null)
				{
					throw new Exception("IK target bone not found: " + target);
				}
				ikConstraintData.Mix = 1f;
				ikConstraintData.Softness = 0f;
				ikConstraintData.BendDirection = 1;
				ikConstraintData.Compress = false;
				ikConstraintData.Stretch = false;
				ikConstraintData.Uniform = false;
				skeletonData.IkConstraints.Add(ikConstraintData);
			}
			foreach (SampleSkinData sampleSkinData in jData.skins)
			{
				Skin skin = new Skin(sampleSkinData.name);
				if (sampleSkinData.attachments != null)
				{
					foreach (KeyValuePair<string, Dictionary<string, SampleSkinAttachmentData>> keyValuePair in sampleSkinData.attachments)
					{
						int slotIndex = skeletonData.FindSlotIndex(keyValuePair.Key);
						foreach (KeyValuePair<string, SampleSkinAttachmentData> keyValuePair2 in keyValuePair.Value)
						{
							try
							{
								Attachment attachment = this.ReadAttachment(keyValuePair2.Value, skin, slotIndex, keyValuePair2.Key, skeletonData);
								if (attachment != null)
								{
									skin.SetAttachment(slotIndex, keyValuePair2.Key, attachment);
								}
							}
							catch (Exception)
							{
								if (logError)
								{
									Debug.LogWarning(string.Format("Error reading attachment: {0} {1}, skin: {2}, slotEntry: {3}, spineName: {4}", new object[]
									{
										keyValuePair2.Key,
										keyValuePair2.Value.path,
										skin,
										keyValuePair.Key,
										text
									}));
								}
							}
						}
					}
				}
				skeletonData.Skins.Add(skin);
				if (skin.Name == "default")
				{
					skeletonData.DefaultSkin = skin;
				}
			}
			int i = 0;
			int count = this.linkedMeshes.Count;
			while (i < count)
			{
				SkeletonMixed.LinkedMesh linkedMesh = this.linkedMeshes[i];
				Skin skin2 = (linkedMesh.skin == null) ? skeletonData.DefaultSkin : skeletonData.FindSkin(linkedMesh.skin);
				if (skin2 == null)
				{
					throw new Exception("Slot not found: " + linkedMesh.skin);
				}
				Attachment attachment2 = skin2.GetAttachment(linkedMesh.slotIndex, linkedMesh.parent);
				if (attachment2 == null)
				{
					throw new Exception("Parent mesh not found: " + linkedMesh.parent);
				}
				linkedMesh.mesh.DeformAttachment = (linkedMesh.inheritDeform ? ((VertexAttachment)attachment2) : linkedMesh.mesh);
				linkedMesh.mesh.ParentMesh = (MeshAttachment)attachment2;
				linkedMesh.mesh.UpdateUVs();
				i++;
			}
			this.linkedMeshes.Clear();
			if (jData.events != null)
			{
				foreach (KeyValuePair<string, Dictionary<string, SampleEventValueData>> keyValuePair3 in jData.events)
				{
					EventData item = new EventData(keyValuePair3.Key);
					skeletonData.Events.Add(item);
				}
			}
			foreach (KeyValuePair<string, SampleAnimationData> keyValuePair4 in jData.animations)
			{
				try
				{
					this.ReadAnimation(keyValuePair4.Value, keyValuePair4.Key, skeletonData);
				}
				catch (Exception innerException)
				{
					throw new Exception("Error reading animation: " + keyValuePair4.Key, innerException);
				}
			}
			skeletonData.Bones.TrimExcess();
			skeletonData.Slots.TrimExcess();
			skeletonData.Skins.TrimExcess();
			skeletonData.Events.TrimExcess();
			skeletonData.Animations.TrimExcess();
			skeletonData.IkConstraints.TrimExcess();
			return skeletonData;
		}

		// Token: 0x0600541D RID: 21533 RVA: 0x00089368 File Offset: 0x00087568
		private Attachment ReadAttachment(SampleSkinAttachmentData map, Skin skin, int slotIndex, string name, SkeletonData skeletonData)
		{
			float scale = this.Scale;
			string @string = SkeletonMixed.GetString(map.type, "region");
			AttachmentType attachmentType = (AttachmentType)Enum.Parse(typeof(AttachmentType), @string, true);
			string string2 = SkeletonMixed.GetString(map.path, name);
			if (attachmentType != AttachmentType.Region)
			{
				if (attachmentType != AttachmentType.Mesh)
				{
					if (attachmentType != AttachmentType.Clipping)
					{
						return null;
					}
					ClippingAttachment clippingAttachment = this.attachmentLoader.NewClippingAttachment(skin, name);
					if (clippingAttachment == null)
					{
						return null;
					}
					if (!string.IsNullOrEmpty(map.end))
					{
						SlotData slotData = skeletonData.FindSlot(map.end);
						if (slotData == null)
						{
							throw new Exception("Clipping end slot not found: " + map.end);
						}
						clippingAttachment.EndSlot = slotData;
					}
					this.ReadVertices(map.vertices, clippingAttachment, SkeletonMixed.GetInt(map.vertexCount, 0) << 1);
					return clippingAttachment;
				}
				else
				{
					MeshAttachment meshAttachment = this.attachmentLoader.NewMeshAttachment(skin, name, string2);
					if (meshAttachment == null)
					{
						return null;
					}
					meshAttachment.Path = string2;
					meshAttachment.Width = SkeletonMixed.GetFloat(new float?((float)map.width), 0f) * scale;
					meshAttachment.Height = SkeletonMixed.GetFloat(new float?((float)map.height), 0f) * scale;
					float[] floatArray = SkeletonMixed.GetFloatArray(map.uvs, 1f);
					this.ReadVertices(map.vertices, meshAttachment, floatArray.Length);
					meshAttachment.Triangles = map.triangles.ToArray();
					meshAttachment.RegionUVs = floatArray;
					meshAttachment.UpdateUVs();
					if (map.hull != null)
					{
						meshAttachment.HullLength = SkeletonMixed.GetInt(map.hull, 0) * 2;
					}
					if (map.edges != null)
					{
						meshAttachment.Edges = map.edges.ToArray();
					}
					return meshAttachment;
				}
			}
			else
			{
				RegionAttachment regionAttachment = this.attachmentLoader.NewRegionAttachment(skin, name, string2);
				if (regionAttachment == null)
				{
					return null;
				}
				regionAttachment.Path = string2;
				regionAttachment.X = SkeletonMixed.GetFloat(map.x, 0f) * scale;
				regionAttachment.Y = SkeletonMixed.GetFloat(map.y, 0f) * scale;
				regionAttachment.ScaleX = 1f;
				regionAttachment.ScaleY = 1f;
				RegionAttachment regionAttachment2 = regionAttachment;
				int? rotation = map.rotation;
				regionAttachment2.Rotation = SkeletonMixed.GetFloat((rotation != null) ? new float?((float)rotation.GetValueOrDefault()) : null, 0f);
				regionAttachment.Width = SkeletonMixed.GetFloat(new float?((float)map.width), 32f) * scale;
				regionAttachment.Height = SkeletonMixed.GetFloat(new float?((float)map.height), 32f) * scale;
				regionAttachment.UpdateOffset();
				return regionAttachment;
			}
		}

		// Token: 0x0600541E RID: 21534 RVA: 0x0008960C File Offset: 0x0008780C
		private void ReadVertices(List<float> vertices, VertexAttachment attachment, int verticesLength)
		{
			attachment.WorldVerticesLength = verticesLength;
			float scale = this.Scale;
			if (verticesLength == vertices.Count)
			{
				float[] array = vertices.ToArray();
				if (scale != 1f)
				{
					for (int i = 0; i < vertices.Count; i++)
					{
						array[i] *= scale;
					}
				}
				attachment.Vertices = array;
				return;
			}
			ExposedList<float> exposedList = new ExposedList<float>(verticesLength * 3 * 3);
			ExposedList<int> exposedList2 = new ExposedList<int>(verticesLength * 3);
			int j = 0;
			int count = vertices.Count;
			while (j < count)
			{
				int num = (int)vertices[j++];
				exposedList2.Add(num);
				int num2 = j + num * 4;
				while (j < num2)
				{
					exposedList2.Add((int)vertices[j]);
					exposedList.Add(vertices[j + 1] * this.Scale);
					exposedList.Add(vertices[j + 2] * this.Scale);
					exposedList.Add(vertices[j + 3]);
					j += 4;
				}
			}
			attachment.Bones = exposedList2.ToArray();
			attachment.Vertices = exposedList.ToArray();
		}

		// Token: 0x0600541F RID: 21535 RVA: 0x00089728 File Offset: 0x00087928
		private void ReadAnimation(SampleAnimationData map, string name, SkeletonData skeletonData)
		{
			float scale = this.Scale;
			ExposedList<Timeline> exposedList = new ExposedList<Timeline>();
			float num = 0f;
			if (map.slots != null)
			{
				foreach (KeyValuePair<string, SampleAnimationSlotData> keyValuePair in map.slots)
				{
					string key = keyValuePair.Key;
					int slotIndex = skeletonData.FindSlotIndex(key);
					SampleAnimationSlotData value = keyValuePair.Value;
					if (value.attachment != null)
					{
						List<SampleAnimationSlotAttachmentData> attachment = value.attachment;
						AttachmentTimeline attachmentTimeline = new AttachmentTimeline(attachment.Count);
						attachmentTimeline.SlotIndex = slotIndex;
						int num2 = 0;
						foreach (SampleAnimationSlotAttachmentData sampleAnimationSlotAttachmentData in attachment)
						{
							float @float = SkeletonMixed.GetFloat(sampleAnimationSlotAttachmentData.time, 0f);
							attachmentTimeline.SetFrame(num2++, @float, sampleAnimationSlotAttachmentData.name);
						}
						exposedList.Add(attachmentTimeline);
						num = Math.Max(num, attachmentTimeline.Frames[attachmentTimeline.FrameCount - 1]);
					}
					if (value.color != null)
					{
						List<SampleAnimationSlotColorData> color = value.color;
						ColorTimeline colorTimeline = new ColorTimeline(color.Count);
						colorTimeline.SlotIndex = slotIndex;
						int num3 = 0;
						foreach (SampleAnimationSlotColorData sampleAnimationSlotColorData in color)
						{
							float float2 = SkeletonMixed.GetFloat(sampleAnimationSlotColorData.time, 0f);
							string color2 = sampleAnimationSlotColorData.color;
							colorTimeline.SetFrame(num3, float2, SkeletonMixed.ToColor(color2, 0, 8), SkeletonMixed.ToColor(color2, 1, 8), SkeletonMixed.ToColor(color2, 2, 8), SkeletonMixed.ToColor(color2, 3, 8));
							SkeletonMixed.ReadCurve(sampleAnimationSlotColorData, colorTimeline, num3);
							num3++;
						}
						exposedList.Add(colorTimeline);
						num = Math.Max(num, colorTimeline.Frames[(colorTimeline.FrameCount - 1) * 5]);
					}
				}
			}
			if (map.bones != null)
			{
				foreach (KeyValuePair<string, SampleAnimationBoneData> keyValuePair2 in map.bones)
				{
					string key2 = keyValuePair2.Key;
					int num4 = skeletonData.FindBoneIndex(key2);
					if (num4 == -1)
					{
						throw new Exception("Bone not found: " + key2);
					}
					SampleAnimationBoneData value2 = keyValuePair2.Value;
					if (value2.rotate != null)
					{
						List<SampleAnimationBoneRotateData> rotate = value2.rotate;
						RotateTimeline rotateTimeline = new RotateTimeline(rotate.Count);
						rotateTimeline.BoneIndex = num4;
						int num5 = 0;
						foreach (SampleAnimationBoneRotateData sampleAnimationBoneRotateData in rotate)
						{
							rotateTimeline.SetFrame(num5, SkeletonMixed.GetFloat(sampleAnimationBoneRotateData.time, 0f), SkeletonMixed.GetFloat(sampleAnimationBoneRotateData.angle, 0f));
							SkeletonMixed.ReadCurve(sampleAnimationBoneRotateData, rotateTimeline, num5);
							num5++;
						}
						exposedList.Add(rotateTimeline);
						num = Math.Max(num, rotateTimeline.Frames[(rotateTimeline.FrameCount - 1) * 2]);
					}
					if (value2.translate != null)
					{
						List<SampleAnimationBoneTransformData> translate = value2.translate;
						TranslateTimeline translateTimeline = new TranslateTimeline(translate.Count);
						float num6 = scale;
						float defaultValue = 0f;
						translateTimeline.BoneIndex = num4;
						int num7 = 0;
						foreach (SampleAnimationBoneTransformData sampleAnimationBoneTransformData in translate)
						{
							float float3 = SkeletonMixed.GetFloat(sampleAnimationBoneTransformData.time, 0f);
							float float4 = SkeletonMixed.GetFloat(sampleAnimationBoneTransformData.x, defaultValue);
							float float5 = SkeletonMixed.GetFloat(sampleAnimationBoneTransformData.y, defaultValue);
							translateTimeline.SetFrame(num7, float3, float4 * num6, float5 * num6);
							SkeletonMixed.ReadCurve(sampleAnimationBoneTransformData, translateTimeline, num7);
							num7++;
						}
						exposedList.Add(translateTimeline);
						num = Math.Max(num, translateTimeline.Frames[(translateTimeline.FrameCount - 1) * 3]);
					}
					if (value2.scale != null)
					{
						List<SampleAnimationBoneTransformData> scale2 = value2.scale;
						TranslateTimeline translateTimeline2 = new ScaleTimeline(scale2.Count);
						float num8 = 1f;
						float defaultValue2 = 1f;
						translateTimeline2.BoneIndex = num4;
						int num9 = 0;
						foreach (SampleAnimationBoneTransformData sampleAnimationBoneTransformData2 in scale2)
						{
							float float6 = SkeletonMixed.GetFloat(sampleAnimationBoneTransformData2.time, 0f);
							float float7 = SkeletonMixed.GetFloat(sampleAnimationBoneTransformData2.x, defaultValue2);
							float float8 = SkeletonMixed.GetFloat(sampleAnimationBoneTransformData2.y, defaultValue2);
							translateTimeline2.SetFrame(num9, float6, float7 * num8, float8 * num8);
							SkeletonMixed.ReadCurve(sampleAnimationBoneTransformData2, translateTimeline2, num9);
							num9++;
						}
						exposedList.Add(translateTimeline2);
						num = Math.Max(num, translateTimeline2.Frames[(translateTimeline2.FrameCount - 1) * 3]);
					}
					if (value2.shear != null)
					{
						List<SampleAnimationBoneTransformData> shear = value2.shear;
						TranslateTimeline translateTimeline3 = new ShearTimeline(shear.Count);
						float num10 = 1f;
						float defaultValue3 = 0f;
						translateTimeline3.BoneIndex = num4;
						int num11 = 0;
						foreach (SampleAnimationBoneTransformData sampleAnimationBoneTransformData3 in shear)
						{
							float float9 = SkeletonMixed.GetFloat(sampleAnimationBoneTransformData3.time, 0f);
							float float10 = SkeletonMixed.GetFloat(sampleAnimationBoneTransformData3.x, defaultValue3);
							float float11 = SkeletonMixed.GetFloat(sampleAnimationBoneTransformData3.y, defaultValue3);
							translateTimeline3.SetFrame(num11, float9, float10 * num10, float11 * num10);
							SkeletonMixed.ReadCurve(sampleAnimationBoneTransformData3, translateTimeline3, num11);
							num11++;
						}
						exposedList.Add(translateTimeline3);
						num = Math.Max(num, translateTimeline3.Frames[(translateTimeline3.FrameCount - 1) * 3]);
					}
				}
			}
			if (map.drawOrder != null)
			{
				List<SampleAnimationDrawOrderData> drawOrder = map.drawOrder;
				DrawOrderTimeline drawOrderTimeline = new DrawOrderTimeline(drawOrder.Count);
				int count = skeletonData.Slots.Count;
				int num12 = 0;
				foreach (SampleAnimationDrawOrderData sampleAnimationDrawOrderData in drawOrder)
				{
					int[] array = null;
					if (sampleAnimationDrawOrderData.offsets != null)
					{
						array = new int[count];
						for (int i = count - 1; i >= 0; i--)
						{
							array[i] = -1;
						}
						List<SampleAnimationdrawOrderOffsetData> offsets = sampleAnimationDrawOrderData.offsets;
						int[] array2 = new int[count - offsets.Count];
						int num13 = 0;
						int num14 = 0;
						using (List<SampleAnimationdrawOrderOffsetData>.Enumerator enumerator8 = offsets.GetEnumerator())
						{
							while (enumerator8.MoveNext())
							{
								SampleAnimationdrawOrderOffsetData sampleAnimationdrawOrderOffsetData = enumerator8.Current;
								int num15 = skeletonData.FindSlotIndex(sampleAnimationdrawOrderOffsetData.slot);
								if (num15 == -1)
								{
									throw new Exception("Slot not found: " + sampleAnimationdrawOrderOffsetData.slot);
								}
								while (num13 != num15)
								{
									array2[num14++] = num13++;
								}
								int num16 = num13 + sampleAnimationdrawOrderOffsetData.offset;
								while (array[num16] != -1)
								{
									num16++;
								}
								array[num16] = num13++;
							}
							goto IL_6CD;
						}
						goto IL_6BC;
						IL_6CD:
						if (num13 >= count)
						{
							for (int j = count - 1; j >= 0; j--)
							{
								if (num14 == 0)
								{
								}
								if (array[j] == -1)
								{
									array[j] = array2[--num14];
								}
							}
							goto IL_703;
						}
						IL_6BC:
						array2[num14++] = num13++;
						goto IL_6CD;
					}
					IL_703:
					drawOrderTimeline.SetFrame(num12++, SkeletonMixed.GetFloat(new float?(sampleAnimationDrawOrderData.time), 0f), array);
				}
				exposedList.Add(drawOrderTimeline);
				num = Math.Max(num, drawOrderTimeline.Frames[drawOrderTimeline.FrameCount - 1]);
			}
			if (map.events != null)
			{
				List<SampleAnimationEventData> events = map.events;
				EventTimeline eventTimeline = new EventTimeline(events.Count);
				int num17 = 0;
				foreach (SampleAnimationEventData sampleAnimationEventData in events)
				{
					EventData eventData = skeletonData.FindEvent(sampleAnimationEventData.name);
					if (eventData == null)
					{
						throw new Exception("Event not found: " + sampleAnimationEventData.name);
					}
					Spine.Event e = new Spine.Event(SkeletonMixed.GetFloat(new float?(sampleAnimationEventData.time), 0f), eventData);
					eventTimeline.SetFrame(num17++, e);
				}
				exposedList.Add(eventTimeline);
				num = Math.Max(num, eventTimeline.Frames[eventTimeline.FrameCount - 1]);
			}
			exposedList.TrimExcess();
			skeletonData.Animations.Add(new Spine.Animation(name, exposedList, num));
		}

		// Token: 0x06005420 RID: 21536 RVA: 0x0008A084 File Offset: 0x00088284
		private static void ReadCurve(SampleBaseAnimationTimeData valueMap, CurveTimeline timeline, int frameIndex)
		{
			if (string.IsNullOrEmpty(valueMap.curve))
			{
				return;
			}
			float cx;
			if (float.TryParse(valueMap.curve, NumberStyles.Float, CultureInfo.InvariantCulture, out cx))
			{
				timeline.SetCurve(frameIndex, cx, SkeletonMixed.GetFloat(valueMap.c2, 0f), SkeletonMixed.GetFloat(valueMap.c3, 1f), SkeletonMixed.GetFloat(valueMap.c4, 1f));
				return;
			}
			timeline.SetStepped(frameIndex);
		}

		// Token: 0x06005421 RID: 21537 RVA: 0x0008A0F8 File Offset: 0x000882F8
		private static float[] GetFloatArray(List<float> list, float scale)
		{
			float[] array = new float[list.Count];
			if (scale == 1f)
			{
				int i = 0;
				int count = list.Count;
				while (i < count)
				{
					array[i] = list[i];
					i++;
				}
			}
			else
			{
				int j = 0;
				int count2 = list.Count;
				while (j < count2)
				{
					array[j] = list[j] * scale;
					j++;
				}
			}
			return array;
		}

		// Token: 0x06005422 RID: 21538 RVA: 0x0008A15C File Offset: 0x0008835C
		private static float GetFloat(float? val, float defaultValue)
		{
			if (val == null)
			{
				return defaultValue;
			}
			return val.Value;
		}

		// Token: 0x06005423 RID: 21539 RVA: 0x0008A171 File Offset: 0x00088371
		private static int GetInt(int? val, int defaultValue)
		{
			if (val == null)
			{
				return defaultValue;
			}
			return val.Value;
		}

		// Token: 0x06005424 RID: 21540 RVA: 0x0008A185 File Offset: 0x00088385
		private static bool GetBoolean(bool? val, bool defaultValue)
		{
			if (val == null)
			{
				return defaultValue;
			}
			return val.Value;
		}

		// Token: 0x06005425 RID: 21541 RVA: 0x0008A199 File Offset: 0x00088399
		private static string GetString(string val, string defaultValue)
		{
			if (string.IsNullOrEmpty(val))
			{
				return defaultValue;
			}
			return val;
		}

		// Token: 0x06005426 RID: 21542 RVA: 0x0008A1A8 File Offset: 0x000883A8
		private static float ToColor(string hexString, int colorIndex, int expectedLength = 8)
		{
			if (hexString.Length != expectedLength)
			{
				throw new ArgumentException("Color hexidecimal length must be " + expectedLength.ToString() + ", recieved: " + hexString, "hexString");
			}
			return (float)Convert.ToInt32(hexString.Substring(colorIndex * 2, 2), 16) / 255f;
		}

		// Token: 0x04001748 RID: 5960
		private AttachmentLoader attachmentLoader;

		// Token: 0x04001749 RID: 5961
		private List<SkeletonMixed.LinkedMesh> linkedMeshes = new List<SkeletonMixed.LinkedMesh>();

		// Token: 0x0200066A RID: 1642
		internal class LinkedMesh
		{
			// Token: 0x06005427 RID: 21543 RVA: 0x0008A1F8 File Offset: 0x000883F8
			public LinkedMesh(MeshAttachment mesh, string skin, int slotIndex, string parent, bool inheritDeform)
			{
				this.mesh = mesh;
				this.skin = skin;
				this.slotIndex = slotIndex;
				this.parent = parent;
				this.inheritDeform = inheritDeform;
			}

			// Token: 0x0400174A RID: 5962
			internal string parent;

			// Token: 0x0400174B RID: 5963
			internal string skin;

			// Token: 0x0400174C RID: 5964
			internal int slotIndex;

			// Token: 0x0400174D RID: 5965
			internal MeshAttachment mesh;

			// Token: 0x0400174E RID: 5966
			internal bool inheritDeform;
		}
	}
}
