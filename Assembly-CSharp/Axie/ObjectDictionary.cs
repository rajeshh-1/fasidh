using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001143 RID: 4419
	[CreateAssetMenu(menuName = "Game/Assets Dictionary")]
	public class ObjectDictionary : ScriptableObject
	{
		// Token: 0x06008567 RID: 34151 RVA: 0x00134977 File Offset: 0x00132B77
		public ObjectDictionary()
		{
			this.gameObjects = new List<ObjectInfo>();
		}

		// Token: 0x06008568 RID: 34152 RVA: 0x0013498C File Offset: 0x00132B8C
		public T GetGameObjectById<T>(string id) where T : UnityEngine.Object
		{
			T result;
			try
			{
				result = (T)((object)this.gameObjects.First((ObjectInfo x) => x.id == id).gameObject);
			}
			catch (Exception ex)
			{
				Debug.LogError("No gameobject found for id: " + id + ".");
				throw ex;
			}
			return result;
		}

		// Token: 0x04003EA6 RID: 16038
		public List<ObjectInfo> gameObjects;
	}
}
