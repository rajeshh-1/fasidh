using System;
using System.Collections;
using System.Collections.Generic;
using AxieCore.Singleton;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200086E RID: 2158
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, true, "", false, new string[]
	{

	})]
	public class BattleParticleSystem : UnitySingleton<BattleParticleSystem>
	{
		// Token: 0x06005E11 RID: 24081 RVA: 0x000B293C File Offset: 0x000B0B3C
		private void OnDestroy()
		{
			foreach (KeyValuePair<string, Material> keyValuePair in this.hueMaterialMap)
			{
				UnityEngine.Object.Destroy(keyValuePair.Value);
			}
			this.hueMaterialMap.Clear();
		}

		// Token: 0x06005E12 RID: 24082 RVA: 0x000B29A0 File Offset: 0x000B0BA0
		public void SpawnParticle(string particleIdFull, Vector2 spawnPosition, int sortingIndex, float rootScaleX, float childScaleX, float angle)
		{
			int num = particleIdFull.IndexOf(':');
			string text;
			string classBased;
			if (num == -1)
			{
				text = particleIdFull;
				classBased = null;
			}
			else
			{
				text = particleIdFull.Substring(0, num);
				classBased = particleIdFull.Substring(num + 1);
			}
			BattleParticleSystem.TransformInfo ti = new BattleParticleSystem.TransformInfo
			{
				position = spawnPosition,
				sortingIndex = sortingIndex,
				rootScaleX = rootScaleX,
				childScaleX = childScaleX,
				angle = angle
			};
			if (!this.requestMap.ContainsKey(text))
			{
				this.requestMap.Add(text, new BattleParticleSystem.RequestInfo());
				base.StartCoroutine(this.PrepareParticle(text, classBased, ti));
				return;
			}
			if (this.requestMap[text].singleEntry != null)
			{
				this.SpawnParticleInternal(text, classBased, ti);
				return;
			}
			base.StartCoroutine(this.PrepareParticle(text, classBased, ti));
		}

		// Token: 0x06005E13 RID: 24083 RVA: 0x000B2A64 File Offset: 0x000B0C64
		public void LoadParticle(string particleIdFull)
		{
			int num = particleIdFull.IndexOf(':');
			string text;
			string classBased;
			if (num == -1)
			{
				text = particleIdFull;
				classBased = null;
			}
			else
			{
				text = particleIdFull.Substring(0, num);
				classBased = particleIdFull.Substring(num + 1);
			}
			if (!this.requestMap.ContainsKey(text))
			{
				this.requestMap.Add(text, new BattleParticleSystem.RequestInfo());
				base.StartCoroutine(this.PrepareParticle(text, classBased, null));
			}
		}

		// Token: 0x06005E14 RID: 24084 RVA: 0x000B2AC6 File Offset: 0x000B0CC6
		private Material GetDefaultMaterial()
		{
			if (this.defaultMaterial == null)
			{
				this.defaultMaterial = new Material(Shader.Find("UI/Default"));
				this.defaultMaterial.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.defaultMaterial;
		}

		// Token: 0x06005E15 RID: 24085 RVA: 0x000B2B00 File Offset: 0x000B0D00
		private Material GetHueMaterial(string hueKey)
		{
			if (string.IsNullOrEmpty(hueKey))
			{
				return this.GetDefaultMaterial();
			}
			if (this.hueMaterialMap.ContainsKey(hueKey))
			{
				return this.hueMaterialMap[hueKey];
			}
			string[] array = hueKey.Split(',', StringSplitOptions.None);
			if (array.Length != 4)
			{
				return this.GetDefaultMaterial();
			}
			Material material = new Material(Shader.Find("Unlit/Texture HSBC"));
			material.hideFlags = HideFlags.HideAndDontSave;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int.TryParse(array[0], out num);
			int.TryParse(array[1], out num2);
			int.TryParse(array[2], out num3);
			int.TryParse(array[3], out num4);
			material.SetFloat("_Hue", Mathf.Clamp01((float)num / 100f));
			material.SetFloat("_Saturation", Mathf.Clamp01((float)(num2 + 50) / 100f));
			material.SetFloat("_Brightness", Mathf.Clamp01((float)(num3 + 50) / 100f));
			material.SetFloat("_Contrast", Mathf.Clamp01((float)(num4 + 50) / 100f));
			this.hueMaterialMap.Add(hueKey, material);
			return material;
		}

		// Token: 0x06005E16 RID: 24086 RVA: 0x000B2C18 File Offset: 0x000B0E18
		private IEnumerator PrepareParticle(string particleId, string classBased, BattleParticleSystem.TransformInfo ti)
		{
			BattleParticleSystem.RequestInfo requestInfo = this.requestMap[particleId];
			GameObject gameObject = new GameObject(particleId);
			gameObject.transform.SetParent(base.transform, false);
			GameObject gameObject2 = Resources.Load<GameObject>(particleId);
			if (gameObject2 == null)
			{
				Log.Error("error particle: " + particleId, null);
			}
			GameObjectBattleParticleEffect component = UnityEngine.Object.Instantiate<GameObject>(gameObject2, gameObject.transform, false).GetComponent<GameObjectBattleParticleEffect>();
			if (component == null)
			{
				Log.Error("You must add GameObjectBattleParticleEffect and duration to particle: " + particleId, null);
			}
			GameObjectBattleParticleEffect gameObjectBattleParticleEffect = gameObject.AddComponent<GameObjectBattleParticleEffect>();
			gameObjectBattleParticleEffect.CopyFrom(component);
			UnityEngine.Object.Destroy(component);
			BaseBattleParticleEffect baseBattleParticleEffect = gameObjectBattleParticleEffect;
			if (baseBattleParticleEffect != null)
			{
				if (requestInfo.singleEntry == null)
				{
					requestInfo.singleEntry = baseBattleParticleEffect;
				}
				else
				{
					requestInfo.multiEntries.Add(baseBattleParticleEffect);
				}
				if (ti != null)
				{
					this.SpawnParticleInternal(particleId, classBased, ti);
				}
				else
				{
					baseBattleParticleEffect.SetVisible(false);
				}
			}
			yield break;
		}

		// Token: 0x06005E17 RID: 24087 RVA: 0x000B2C3C File Offset: 0x000B0E3C
		private void SpawnParticleInternal(string particleId, string classBased, BattleParticleSystem.TransformInfo ti)
		{
			BattleParticleSystem.RequestInfo requestInfo = this.requestMap[particleId];
			BaseBattleParticleEffect baseBattleParticleEffect = null;
			if (requestInfo.singleEntry.IsFinish())
			{
				baseBattleParticleEffect = requestInfo.singleEntry;
			}
			else
			{
				for (int i = 0; i < requestInfo.multiEntries.Count; i++)
				{
					if (requestInfo.multiEntries[i].IsFinish())
					{
						baseBattleParticleEffect = requestInfo.multiEntries[i];
						break;
					}
				}
				if (baseBattleParticleEffect == null)
				{
					base.StartCoroutine(this.PrepareParticle(particleId, classBased, ti));
					return;
				}
			}
			baseBattleParticleEffect.SetRenderObject(baseBattleParticleEffect.transform.GetChild(0), ti.sortingIndex);
			baseBattleParticleEffect.transform.position = ti.position;
			baseBattleParticleEffect.transform.localScale = new Vector3(ti.rootScaleX, 1f, 1f);
			float num = Mathf.Abs(ti.childScaleX);
			ParticleSystem[] componentsInChildren = baseBattleParticleEffect.renderObject.GetComponentsInChildren<ParticleSystem>();
			if (componentsInChildren.Length != 0)
			{
				if (componentsInChildren[0].main.scalingMode == ParticleSystemScalingMode.Hierarchy)
				{
					baseBattleParticleEffect.renderObject.localScale = new Vector3(ti.childScaleX, num, num);
				}
				else if (componentsInChildren[0].main.scalingMode == ParticleSystemScalingMode.Local)
				{
					baseBattleParticleEffect.renderObject.localScale = new Vector3(num / ti.childScaleX, 1f, 1f);
					componentsInChildren[0].transform.localScale = num * Vector3.one;
				}
			}
			else
			{
				baseBattleParticleEffect.renderObject.localScale = new Vector3(ti.childScaleX, num, num);
			}
			baseBattleParticleEffect.renderObject.localEulerAngles = new Vector3(0f, 0f, ti.angle);
			baseBattleParticleEffect.SyncRenderObject(this.GetHueMaterial(classBased), classBased);
			baseBattleParticleEffect.gameObject.SetActive(true);
		}

		// Token: 0x04001F6C RID: 8044
		private Material defaultMaterial;

		// Token: 0x04001F6D RID: 8045
		private readonly Dictionary<string, Material> hueMaterialMap = new Dictionary<string, Material>();

		// Token: 0x04001F6E RID: 8046
		private readonly Dictionary<string, BattleParticleSystem.RequestInfo> requestMap = new Dictionary<string, BattleParticleSystem.RequestInfo>();

		// Token: 0x0200086F RID: 2159
		private class TransformInfo
		{
			// Token: 0x04001F6F RID: 8047
			public float angle;

			// Token: 0x04001F70 RID: 8048
			public float childScaleX;

			// Token: 0x04001F71 RID: 8049
			public Vector2 position;

			// Token: 0x04001F72 RID: 8050
			public float rootScaleX;

			// Token: 0x04001F73 RID: 8051
			public int sortingIndex;
		}

		// Token: 0x02000870 RID: 2160
		private class RequestInfo
		{
			// Token: 0x04001F74 RID: 8052
			public readonly List<BaseBattleParticleEffect> multiEntries = new List<BaseBattleParticleEffect>();

			// Token: 0x04001F75 RID: 8053
			public BaseBattleParticleEffect singleEntry;
		}
	}
}
