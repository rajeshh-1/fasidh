using System;
using System.Collections.Generic;
using System.Linq;
using Axie.Tutorial;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Axie
{
	// Token: 0x02000A22 RID: 2594
	public class DynamicUI : MonoBehaviour
	{
		// Token: 0x0600644B RID: 25675 RVA: 0x000C9576 File Offset: 0x000C7776
		private void Awake()
		{
			if (DynamicUI.registered)
			{
				return;
			}
			DynamicUI.registered = true;
			DynamicUI.RegisterUIChanges();
		}

		// Token: 0x0600644C RID: 25676 RVA: 0x000C958B File Offset: 0x000C778B
		private static void RegisterUIChanges()
		{
			UIManager.onUIChanged.AddListener(new UnityAction<BaseLayerView, BaseUIView>(DynamicUI.OnUIChanged));
			SceneManager.sceneLoaded += DynamicUI.OnSceneLoaded;
		}

		// Token: 0x0600644D RID: 25677 RVA: 0x000C95B4 File Offset: 0x000C77B4
		private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			GameObject[] rootGameObjects = scene.GetRootGameObjects();
			for (int i = 0; i < rootGameObjects.Length; i++)
			{
				DynamicUI.Process(rootGameObjects[i]);
			}
		}

		// Token: 0x0600644E RID: 25678 RVA: 0x000C95DF File Offset: 0x000C77DF
		private static void OnUIChanged(BaseLayerView layer, BaseUIView view)
		{
			DynamicUI.Process(view.gameObject);
		}

		// Token: 0x0600644F RID: 25679 RVA: 0x000C95EC File Offset: 0x000C77EC
		private static void Process(GameObject root)
		{
			if (!HttpConstants.Current.dynamicUi.enable)
			{
				return;
			}
			string rootName = root.name.Replace("(Clone)", "");
			using (List<Env.DynamicUI.View>.Enumerator enumerator = (from x in HttpConstants.Current.dynamicUi.views
			where x.root == rootName
			select x).ToList<Env.DynamicUI.View>().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Env.DynamicUI.View view = enumerator.Current;
					Runner.RunAfterFrames(view.delayFrames, delegate
					{
						DynamicUI.AfterDelay(view, root);
					}, null);
				}
			}
		}

		// Token: 0x06006450 RID: 25680 RVA: 0x000C96C8 File Offset: 0x000C78C8
		private static void AfterDelay(Env.DynamicUI.View view, GameObject root)
		{
			if (root == null || root.gameObject == null)
			{
				return;
			}
			foreach (string path in view.enables)
			{
				foreach (Transform trans in TutorialView.FindChildAtPath(root.transform, true, path, null))
				{
					trans.SafeActive(true);
				}
			}
			foreach (string path2 in view.disables)
			{
				foreach (Transform trans2 in TutorialView.FindChildAtPath(root.transform, true, path2, null))
				{
					trans2.SafeActive(false);
				}
			}
			foreach (string path3 in view.deletes)
			{
				foreach (Transform transform in TutorialView.FindChildAtPath(root.transform, true, path3, null))
				{
					UnityEngine.Object.Destroy(transform.gameObject);
				}
			}
			foreach (KeyValuePair<string, string> keyValuePair in view.addComponents)
			{
				foreach (Transform transform2 in TutorialView.FindChildAtPath(root.transform, true, keyValuePair.Key, null))
				{
					Type type = Type.GetType(keyValuePair.Value);
					if (type != null)
					{
						transform2.gameObject.AddComponent(type);
					}
				}
			}
			foreach (KeyValuePair<string, string> keyValuePair2 in view.removeComponents)
			{
				foreach (Transform transform3 in TutorialView.FindChildAtPath(root.transform, true, keyValuePair2.Key, null))
				{
					Type type2 = Type.GetType(keyValuePair2.Value);
					if (type2 != null)
					{
						Component component = transform3.gameObject.GetComponent(type2);
						if (component)
						{
							UnityEngine.Object.Destroy(component);
						}
					}
				}
			}
			foreach (KeyValuePair<string, string> keyValuePair3 in view.enableComponents)
			{
				foreach (Transform transform4 in TutorialView.FindChildAtPath(root.transform, true, keyValuePair3.Key, null))
				{
					Type type3 = Type.GetType(keyValuePair3.Value);
					if (type3 != null)
					{
						Behaviour behaviour = transform4.gameObject.GetComponent(type3) as Behaviour;
						if (behaviour)
						{
							behaviour.enabled = true;
						}
					}
				}
			}
			foreach (KeyValuePair<string, string> keyValuePair4 in view.disableComponents)
			{
				foreach (Transform transform5 in TutorialView.FindChildAtPath(root.transform, true, keyValuePair4.Key, null))
				{
					Type type4 = Type.GetType(keyValuePair4.Value);
					if (type4 != null)
					{
						Behaviour behaviour2 = transform5.gameObject.GetComponent(type4) as Behaviour;
						if (behaviour2)
						{
							behaviour2.enabled = false;
						}
					}
				}
			}
		}

		// Token: 0x0400263A RID: 9786
		private static bool registered;
	}
}
