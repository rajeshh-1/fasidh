using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200120A RID: 4618
	public static class UIHelper
	{
		// Token: 0x06008953 RID: 35155 RVA: 0x00140814 File Offset: 0x0013EA14
		public static GameObject New(string path, Transform parentHolder)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("Prefabs/" + path), parentHolder, false);
			string name = gameObject.name;
			int num = name.IndexOf('(');
			if (num != -1)
			{
				gameObject.name = (name.Substring(0, num) ?? "");
			}
			gameObject.SetActive(true);
			gameObject.transform.localScale = Vector3.one;
			RectTransform component = gameObject.GetComponent<RectTransform>();
			if (component != null)
			{
				component.anchoredPosition = Vector3.zero;
			}
			else
			{
				gameObject.transform.localPosition = Vector3.zero;
			}
			return gameObject;
		}

		// Token: 0x06008954 RID: 35156 RVA: 0x001408B0 File Offset: 0x0013EAB0
		public static T New<T>(string path, Transform parentHolder) where T : MonoBehaviour
		{
			GameObject gameObject = UIHelper.New(path, parentHolder);
			if (gameObject == null)
			{
				return default(T);
			}
			return gameObject.GetComponent<T>();
		}

		// Token: 0x06008955 RID: 35157 RVA: 0x001408E0 File Offset: 0x0013EAE0
		public static void ResizeListEntries<T>(List<T> entries, T sample, Transform pr, int size) where T : MonoBehaviour
		{
			int num = size - entries.Count;
			if (num > 0)
			{
				for (int i = 0; i < num; i++)
				{
					T item = UnityEngine.Object.Instantiate<T>(sample, pr);
					entries.Add(item);
				}
			}
			for (int j = size; j < entries.Count; j++)
			{
				entries[j].gameObject.SetActive(false);
			}
			for (int k = 0; k < size; k++)
			{
				entries[k].gameObject.SetActive(true);
			}
		}

		// Token: 0x06008956 RID: 35158 RVA: 0x00140968 File Offset: 0x0013EB68
		public static void ResizeListEntries<T>(List<T> entries, int size) where T : MonoBehaviour
		{
			int num = size - entries.Count;
			if (num > 0)
			{
				T t = entries[0];
				for (int i = 0; i < num; i++)
				{
					T item = UnityEngine.Object.Instantiate<T>(t, t.transform.parent);
					entries.Add(item);
				}
			}
			for (int j = size; j < entries.Count; j++)
			{
				entries[j].gameObject.SetActive(false);
			}
			for (int k = 0; k < size; k++)
			{
				entries[k].gameObject.SetActive(true);
			}
		}

		// Token: 0x06008957 RID: 35159 RVA: 0x00140A0C File Offset: 0x0013EC0C
		public static RectTransform SafeFindRectTransform(Transform root, string childPath)
		{
			Transform transform = root.FindChildByRecursion(childPath);
			if (transform)
			{
				return transform.gameObject.GetComponent<RectTransform>();
			}
			return null;
		}

		// Token: 0x06008958 RID: 35160 RVA: 0x00140A38 File Offset: 0x0013EC38
		public static T SafeFindComponent<T>(Transform root, string childPath) where T : MonoBehaviour
		{
			Transform transform = root.FindChildByRecursion(childPath);
			if (transform)
			{
				return transform.gameObject.GetComponent<T>();
			}
			return default(T);
		}

		// Token: 0x06008959 RID: 35161 RVA: 0x00140A6C File Offset: 0x0013EC6C
		public static void LoadSpriteAsync(this Image image, string spriteName, Action onComplete = null)
		{
			if (string.IsNullOrEmpty(spriteName))
			{
				return;
			}
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(spriteName, delegate(string _, Sprite sprite)
			{
				if (sprite != null)
				{
					image.SafeSprite(sprite);
				}
				Action onComplete2 = onComplete;
				if (onComplete2 == null)
				{
					return;
				}
				onComplete2();
			}, spriteName);
		}
	}
}
