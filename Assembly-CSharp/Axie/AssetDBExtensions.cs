using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200117F RID: 4479
	public static class AssetDBExtensions
	{
		// Token: 0x0600864A RID: 34378 RVA: 0x00136FE8 File Offset: 0x001351E8
		public static Task<Sprite> SafeSpriteAsync(this Image image, string address)
		{
			AssetDBExtensions.<SafeSpriteAsync>d__0 <SafeSpriteAsync>d__;
			<SafeSpriteAsync>d__.<>t__builder = AsyncTaskMethodBuilder<Sprite>.Create();
			<SafeSpriteAsync>d__.image = image;
			<SafeSpriteAsync>d__.address = address;
			<SafeSpriteAsync>d__.<>1__state = -1;
			<SafeSpriteAsync>d__.<>t__builder.Start<AssetDBExtensions.<SafeSpriteAsync>d__0>(ref <SafeSpriteAsync>d__);
			return <SafeSpriteAsync>d__.<>t__builder.Task;
		}
	}
}
