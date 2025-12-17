using System;
using System.IO;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001181 RID: 4481
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{

	})]
	public class MasterAssetDB : UnitySingleton<MasterAssetDB>
	{
		// Token: 0x1700173D RID: 5949
		// (get) Token: 0x0600864D RID: 34381 RVA: 0x000B55A0 File Offset: 0x000B37A0
		public AssetDB AssetDB
		{
			get
			{
				return Locator<AssetDB>.Instance;
			}
		}

		// Token: 0x0600864E RID: 34382 RVA: 0x0013711C File Offset: 0x0013531C
		public static string FormatAddress(string address)
		{
			if (!address.IsOk())
			{
				return null;
			}
			string extension = Path.GetExtension(address);
			if (extension.IsOk())
			{
				address = address.Replace(extension, string.Empty);
			}
			address = address.Replace("common_banner/", "banner/");
			address = address.Replace("card-base/", "card/");
			address = address.Replace("guide/team/", "guide/");
			address = address.Replace("thumbnail/", "guide/");
			address = address.Replace("story1/", "tutorial/");
			return address;
		}

		// Token: 0x0600864F RID: 34383 RVA: 0x001371AB File Offset: 0x001353AB
		public T Get<T>(string address) where T : UnityEngine.Object
		{
			return this.AssetDB.Get<T>(MasterAssetDB.FormatAddress(address));
		}

		// Token: 0x06008650 RID: 34384 RVA: 0x001371C0 File Offset: 0x001353C0
		public void LoadAsync<T>(string address, Action<string, T> callback, string cacheKey = null) where T : UnityEngine.Object
		{
			MasterAssetDB.<LoadAsync>d__4<T> <LoadAsync>d__;
			<LoadAsync>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<LoadAsync>d__.<>4__this = this;
			<LoadAsync>d__.address = address;
			<LoadAsync>d__.callback = callback;
			<LoadAsync>d__.<>1__state = -1;
			<LoadAsync>d__.<>t__builder.Start<MasterAssetDB.<LoadAsync>d__4<T>>(ref <LoadAsync>d__);
		}

		// Token: 0x06008651 RID: 34385 RVA: 0x00137207 File Offset: 0x00135407
		public Sprite GetSprite(string address)
		{
			return this.AssetDB.Get<Sprite>(MasterAssetDB.FormatAddress(address));
		}

		// Token: 0x06008652 RID: 34386 RVA: 0x0013721C File Offset: 0x0013541C
		public void LoadSpriteAsync(string address, Action<string, Sprite> callback, string cacheKey = null)
		{
			MasterAssetDB.<LoadSpriteAsync>d__6 <LoadSpriteAsync>d__;
			<LoadSpriteAsync>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<LoadSpriteAsync>d__.<>4__this = this;
			<LoadSpriteAsync>d__.address = address;
			<LoadSpriteAsync>d__.callback = callback;
			<LoadSpriteAsync>d__.<>1__state = -1;
			<LoadSpriteAsync>d__.<>t__builder.Start<MasterAssetDB.<LoadSpriteAsync>d__6>(ref <LoadSpriteAsync>d__);
		}
	}
}
