using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using DaVikingCode.AssetPacker;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Axie
{
	// Token: 0x020011C2 RID: 4546
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{
		"Splash"
	})]
	public class SpriteAssetManager : UnitySingleton<SpriteAssetManager>
	{
		// Token: 0x06008765 RID: 34661 RVA: 0x0013ADEC File Offset: 0x00138FEC
		protected override void InitManager()
		{
			base.InitManager();
			base.name = base.name + "_" + SceneManager.GetActiveScene().name;
		}

		// Token: 0x06008766 RID: 34662 RVA: 0x0013AE24 File Offset: 0x00139024
		public void GetAsync(string key, Action<TMP_SpriteAsset> callback)
		{
			if (this.caches.ContainsKey(key))
			{
				if (callback != null)
				{
					callback(this.caches[key]);
				}
				return;
			}
			if (this.listeners.ContainsKey(key))
			{
				this.listeners[key].Item2.Add(callback);
				return;
			}
			AssetPacker item = base.gameObject.AddComponent<AssetPacker>();
			this.listeners.Add(key, new ValueTuple<AssetPacker, List<Action<TMP_SpriteAsset>>>(item, new List<Action<TMP_SpriteAsset>>
			{
				callback
			}));
			UnitySingleton<MasterAssetDB>.instance.LoadAsync<TextAsset>("tmp-sprite-asset/json", delegate(string s1, TextAsset json)
			{
				UnitySingleton<MasterAssetDB>.instance.LoadAsync<Texture2D>("tmp-sprite-asset/texture", delegate(string s2, Texture2D png)
				{
					this.OnLoaded(key, png, json);
				}, "sprite-asset");
			}, null);
		}

		// Token: 0x06008767 RID: 34663 RVA: 0x0013AEF0 File Offset: 0x001390F0
		private void OnLoaded(string key, Texture2D texture2D, TextAsset json)
		{
			SpriteAssetManager.<>c__DisplayClass4_0 CS$<>8__locals1 = new SpriteAssetManager.<>c__DisplayClass4_0();
			CS$<>8__locals1.texture2D = texture2D;
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.key = key;
			if (CS$<>8__locals1.texture2D == null || json == null)
			{
				return;
			}
			CS$<>8__locals1.assetPacker = this.listeners[CS$<>8__locals1.key].Item1;
			CS$<>8__locals1.assetPacker.OnProcessCompleted.AddListener(new UnityAction(CS$<>8__locals1.<OnLoaded>g__ProcessComplete|0));
			CS$<>8__locals1.assetPacker.loadPack(CS$<>8__locals1.texture2D, json.text);
		}

		// Token: 0x0400400C RID: 16396
		private readonly Dictionary<string, TMP_SpriteAsset> caches = new Dictionary<string, TMP_SpriteAsset>();

		// Token: 0x0400400D RID: 16397
		[TupleElementNames(new string[]
		{
			"packer",
			"callbacks"
		})]
		private readonly Dictionary<string, ValueTuple<AssetPacker, List<Action<TMP_SpriteAsset>>>> listeners = new Dictionary<string, ValueTuple<AssetPacker, List<Action<TMP_SpriteAsset>>>>();
	}
}
