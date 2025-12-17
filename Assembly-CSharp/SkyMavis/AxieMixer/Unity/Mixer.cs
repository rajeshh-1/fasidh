using System;
using System.Collections.Generic;
using System.Linq;
using Spine.Unity;
using UnityEngine;

namespace SkyMavis.AxieMixer.Unity
{
	// Token: 0x02000665 RID: 1637
	public static class Mixer
	{
		// Token: 0x17000FEE RID: 4078
		// (get) Token: 0x06005402 RID: 21506 RVA: 0x000880BD File Offset: 0x000862BD
		public static Axie2dBuilder Builder
		{
			get
			{
				if (!Mixer.initialized)
				{
					Debug.LogWarning("Mixer is not initialzed. Please call Mixer.Init() first!");
					return null;
				}
				return Mixer.builder;
			}
		}

		// Token: 0x06005403 RID: 21507 RVA: 0x000880D7 File Offset: 0x000862D7
		public static void Init()
		{
			if (Mixer.initialized)
			{
				return;
			}
			Mixer.initialized = true;
			Mixer.LoadMixer();
		}

		// Token: 0x06005404 RID: 21508 RVA: 0x000880EC File Offset: 0x000862EC
		public static void SpawnSkeletonAnimation(SkeletonAnimation skeletonAnimation, string axieId, string genesStr, float scale = 0.0016f)
		{
			Axie2dBuilderResult axie2dBuilderResult = Mixer.Builder.BuildSpineFromGene(axieId, genesStr, scale, false);
			skeletonAnimation.skeletonDataAsset = axie2dBuilderResult.skeletonDataAsset;
			skeletonAnimation.Initialize(true, false);
			string bodyClass;
			string bodyId;
			if (axie2dBuilderResult.adultCombo.ContainsKey("body") && axie2dBuilderResult.adultCombo["body"].Contains("mystic") && axie2dBuilderResult.adultCombo.TryGetValue("body-class", out bodyClass) && axie2dBuilderResult.adultCombo.TryGetValue("body-id", out bodyId))
			{
				skeletonAnimation.gameObject.AddComponent<MysticIdController>().Init(bodyClass, bodyId);
			}
		}

		// Token: 0x06005405 RID: 21509 RVA: 0x00088184 File Offset: 0x00086384
		public static void SpawnSkeletonAnimation(SkeletonGraphic skeletonGraphic, string axieId, string genesStr, float scale = 0.0016f)
		{
			Axie2dBuilderResult axie2dBuilderResult = Mixer.Builder.BuildSpineFromGene(axieId, genesStr, scale, false);
			skeletonGraphic.skeletonDataAsset = axie2dBuilderResult.skeletonDataAsset;
			skeletonGraphic.Initialize(true);
			skeletonGraphic.Skeleton.SetSkin("default");
			skeletonGraphic.Skeleton.SetSlotsToSetupPose();
			skeletonGraphic.gameObject.AddComponent<AutoBlendAnimGraphicController>();
			skeletonGraphic.material = Mixer.Builder.axieMixerMaterials.GetSampleGraphicMaterial(AxieFormType.Normal);
			skeletonGraphic.SetMaterialDirty();
			string bodyClass;
			string bodyId;
			if (axie2dBuilderResult.adultCombo.ContainsKey("body") && axie2dBuilderResult.adultCombo["body"].Contains("mystic") && axie2dBuilderResult.adultCombo.TryGetValue("body-class", out bodyClass) && axie2dBuilderResult.adultCombo.TryGetValue("body-id", out bodyId))
			{
				skeletonGraphic.gameObject.AddComponent<MysticIdGraphicController>().Init(bodyClass, bodyId);
			}
		}

		// Token: 0x06005406 RID: 21510 RVA: 0x00088260 File Offset: 0x00086460
		private static void LoadMixer()
		{
			string text = Resources.Load<TextAsset>("axie-2d-v3-stuff/axie-2d-v3-stuff-genes").text;
			string text2 = Resources.Load<TextAsset>("axie-2d-v3-stuff/axie-2d-v3-stuff-samples").text;
			string text3 = Resources.Load<TextAsset>("axie-2d-v3-stuff/axie-2d-v3-stuff-animations").text;
			Dictionary<string, Material> baseMaterials = Mixer.LoadAxieMaterials();
			SplatAtlasStuff atlasStuffSingle;
			Mixer.LoadAxieAtlasStuff().TryGetValue("atlas-single", out atlasStuffSingle);
			AxieGenesStuff axieGenesStuff = new AxieGenesStuff();
			axieGenesStuff.Load(text);
			AxieMixerStuff axieMixerStuff = new AxieMixerStuff();
			axieMixerStuff.Load(text2, text3);
			AxieMixerMaterials axieMixerMaterials = new AxieMixerMaterials();
			axieMixerMaterials.InstallStuff(AxieFormType.Normal, atlasStuffSingle, null, axieGenesStuff, axieMixerStuff, baseMaterials);
			Mixer.builder = new Axie2dBuilder();
			Mixer.builder.Init(axieMixerMaterials);
		}

		// Token: 0x06005407 RID: 21511 RVA: 0x00088304 File Offset: 0x00086504
		private static Dictionary<string, SplatAtlasStuff> LoadAxieAtlasStuff()
		{
			Dictionary<string, SplatAtlasStuff> dictionary = new Dictionary<string, SplatAtlasStuff>();
			List<string> list = new List<string>();
			list.Add("atlas-single");
			Texture2D value = Resources.Load<Texture2D>("axie-2d-v3-stuff/axie-2d-v3-swap-tex");
			foreach (string text in list)
			{
				Dictionary<string, Texture2D> dictionary2 = new Dictionary<string, Texture2D>();
				TextAsset textAsset = Resources.Load<TextAsset>("axie-2d-v3-stuff/" + text + "/axie-2d-v3-stuff");
				foreach (string text2 in (from x in textAsset.text.Replace("\r", "").Split('\n', StringSplitOptions.None)
				where x.Contains(".png")
				select x.Replace(".png", "")).ToArray<string>())
				{
					Texture2D texture2D = Resources.Load<Texture2D>(string.Concat(new string[]
					{
						"axie-2d-v3-stuff/",
						text,
						"/",
						text2,
						"_color"
					}));
					texture2D.name = text2;
					Texture2D value2 = Resources.Load<Texture2D>(string.Concat(new string[]
					{
						"axie-2d-v3-stuff/",
						text,
						"/",
						text2,
						"_line"
					}));
					Texture2D value3 = Resources.Load<Texture2D>(string.Concat(new string[]
					{
						"axie-2d-v3-stuff/",
						text,
						"/",
						text2,
						"_splat0"
					}));
					Texture2D value4 = Resources.Load<Texture2D>(string.Concat(new string[]
					{
						"axie-2d-v3-stuff/",
						text,
						"/",
						text2,
						"_splat1"
					}));
					dictionary2.Add("[" + text2 + "]_MainTex", texture2D);
					dictionary2.Add("[" + text2 + "]_LineTex", value2);
					dictionary2.Add("[" + text2 + "]_Splat0Tex", value3);
					dictionary2.Add("[" + text2 + "]_Splat1Tex", value4);
					dictionary2.Add("[" + text2 + "]_SwapTex", value);
				}
				SplatAtlasStuff value5 = new SplatAtlasStuff
				{
					tag = text,
					atlasAssetText = textAsset.text,
					textures = dictionary2
				};
				dictionary.Add(text, value5);
			}
			return dictionary;
		}

		// Token: 0x06005408 RID: 21512 RVA: 0x000885AC File Offset: 0x000867AC
		private static Dictionary<string, Material> LoadAxieMaterials()
		{
			Dictionary<string, Material> dictionary = new Dictionary<string, Material>();
			foreach (KeyValuePair<string, string> keyValuePair in Mixer.BASE_SHADERS)
			{
				string key = keyValuePair.Key;
				string value = keyValuePair.Value;
				Shader shader = Shader.Find(value);
				if (shader == null)
				{
					Debug.LogWarning("Shader " + value + " not found");
				}
				else
				{
					dictionary.Add(key, new Material(shader)
					{
						hideFlags = HideFlags.HideAndDontSave,
						renderQueue = 3000,
						enableInstancing = false
					});
				}
			}
			return dictionary;
		}

		// Token: 0x04001736 RID: 5942
		private const string StuffName = "axie-2d-v3-stuff";

		// Token: 0x04001737 RID: 5943
		private static Dictionary<string, string> BASE_SHADERS = new Dictionary<string, string>
		{
			{
				"default",
				"Custom/Texture Splatting Palette"
			},
			{
				"graphic",
				"Custom/Texture Splatting Graphic Palette"
			}
		};

		// Token: 0x04001738 RID: 5944
		private static bool initialized;

		// Token: 0x04001739 RID: 5945
		private static Axie2dBuilder builder;
	}
}
