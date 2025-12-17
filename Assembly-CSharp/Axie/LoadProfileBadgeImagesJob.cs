using System;
using System.Collections.Generic;
using System.IO;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000FA2 RID: 4002
	public class LoadProfileBadgeImagesJob : Job
	{
		// Token: 0x06007E91 RID: 32401 RVA: 0x0011BE98 File Offset: 0x0011A098
		protected override void Execute()
		{
			UserBadgeData data = Locator<DataSystem>.Instance.Get<UserBadgeData>(null);
			List<BadgeInfo> badgeInfos = data.badgeInfos;
			if (badgeInfos != null && badgeInfos.Count == 0)
			{
				return;
			}
			string text = Path.Combine(Application.persistentDataPath, "badges");
			Directory.CreateDirectory(text);
			using (List<BadgeInfo>.Enumerator enumerator = data.badgeInfos.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					BadgeInfo badgeInfo = enumerator.Current;
					string filePath = Path.Combine(text, badgeInfo.id + ".png");
					if (File.Exists(filePath))
					{
						DownloadImageJob downloadJob = new DownloadImageJob("file://" + filePath);
						downloadJob.OnComplete = delegate(Job _)
						{
							if (downloadJob.result == null)
							{
								return;
							}
							Sprite value = this.CreateSprite(downloadJob.result);
							data.badgeSprites[badgeInfo.id] = value;
						};
						downloadJob.Start();
					}
					else
					{
						DownloadImageJob downloadJob = new DownloadImageJob(badgeInfo.imageUrl);
						downloadJob.OnComplete = delegate(Job _)
						{
							if (downloadJob.result == null)
							{
								return;
							}
							ScaleTextureJob scaleTextureJob = new ScaleTextureJob(downloadJob.result, 0.25f);
							scaleTextureJob.Start();
							UnityEngine.Object.Destroy(downloadJob.result);
							if (scaleTextureJob.result == null)
							{
								return;
							}
							byte[] bytes = scaleTextureJob.result.EncodeToPNG();
							File.WriteAllBytes(filePath, bytes);
							Texture2D result = scaleTextureJob.result;
							Sprite value = this.CreateSprite(result);
							data.badgeSprites[badgeInfo.id] = value;
						};
						downloadJob.Start();
					}
				}
			}
		}

		// Token: 0x06007E92 RID: 32402 RVA: 0x0011C038 File Offset: 0x0011A238
		private Sprite CreateSprite(Texture2D texture)
		{
			return Sprite.Create(texture, new Rect(0f, 0f, (float)texture.width, (float)texture.height), Vector2.zero, 100f, 0U, SpriteMeshType.FullRect);
		}
	}
}
