using System;
using System.IO;
using AxieCore.Singleton;
using Newtonsoft.Json;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001113 RID: 4371
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{
		"Splash"
	})]
	public class BaseUserData<T, D> : UnitySingleton<T> where T : MonoBehaviour where D : new()
	{
		// Token: 0x0600847A RID: 33914 RVA: 0x00131D04 File Offset: 0x0012FF04
		protected virtual string SaveTag()
		{
			return base.GetType().Name.ToLower() + ".json";
		}

		// Token: 0x0600847B RID: 33915 RVA: 0x00131D20 File Offset: 0x0012FF20
		public void Changed(string fieldName)
		{
			this.changed = true;
			Action<string> action = BaseUserData<T, D>.onChanged;
			if (action == null)
			{
				return;
			}
			action(fieldName);
		}

		// Token: 0x170016EC RID: 5868
		// (get) Token: 0x0600847C RID: 33916 RVA: 0x00131D39 File Offset: 0x0012FF39
		// (set) Token: 0x0600847D RID: 33917 RVA: 0x00131D41 File Offset: 0x0012FF41
		protected D data { get; set; }

		// Token: 0x0600847E RID: 33918 RVA: 0x00131D4C File Offset: 0x0012FF4C
		protected override void InitManager()
		{
			string path = Path.Combine(Application.persistentDataPath, this.SaveTag());
			if (File.Exists(path))
			{
				string value = File.ReadAllText(path);
				this.data = JsonConvert.DeserializeObject<D>(value);
				return;
			}
			this.data = Activator.CreateInstance<D>();
		}

		// Token: 0x0600847F RID: 33919 RVA: 0x00131D94 File Offset: 0x0012FF94
		private void Start()
		{
			BaseUserData<T, D>.<>c__DisplayClass9_0 CS$<>8__locals1 = new BaseUserData<T, D>.<>c__DisplayClass9_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.wait = new WaitForSeconds(1f);
			base.StartCoroutine(CS$<>8__locals1.<Start>g__schedule|0());
		}

		// Token: 0x06008480 RID: 33920 RVA: 0x00131DCB File Offset: 0x0012FFCB
		public void CheckSave()
		{
			if (!this.changed)
			{
				return;
			}
			File.WriteAllText(Path.Combine(Application.persistentDataPath, this.SaveTag()), JsonConvert.SerializeObject(this.data));
			this.changed = false;
		}

		// Token: 0x06008481 RID: 33921 RVA: 0x00131E02 File Offset: 0x00130002
		public void DeleteAndDestroy()
		{
			File.Delete(Path.Combine(Application.persistentDataPath, this.SaveTag()));
			UnitySingleton<T>.DestroyInstance(true);
		}

		// Token: 0x04003E0E RID: 15886
		private bool changed;

		// Token: 0x04003E10 RID: 15888
		public static Action<string> onChanged;
	}
}
