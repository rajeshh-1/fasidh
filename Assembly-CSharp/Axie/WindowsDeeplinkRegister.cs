using System;
using System.IO;
using Microsoft.Win32;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001229 RID: 4649
	public class WindowsDeeplinkRegister
	{
		// Token: 0x060089FE RID: 35326 RVA: 0x0014356D File Offset: 0x0014176D
		public WindowsDeeplinkRegister(Action<string> callback)
		{
			this._uriScheme = "axie-origin";
			this._callback = callback;
			this.RegisterCustomUriScheme();
			this.HandleDeeplinkOnStart();
		}

		// Token: 0x060089FF RID: 35327 RVA: 0x001435A8 File Offset: 0x001417A8
		private void HandleDeeplinkOnStart()
		{
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			if (commandLineArgs.Length == 2 && commandLineArgs[1].StartsWith(this._uriScheme))
			{
				Action<string> callback = this._callback;
				if (callback == null)
				{
					return;
				}
				callback(commandLineArgs[1]);
			}
		}

		// Token: 0x06008A00 RID: 35328 RVA: 0x001435E4 File Offset: 0x001417E4
		private void RegisterCustomUriScheme()
		{
			using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\Classes\\" + this._uriScheme))
			{
				if (registryKey == null)
				{
					Debug.LogError("Unable to create registry key.");
				}
				else
				{
					string str = Path.Combine(this.AppFolderPath, Application.productName);
					Debug.Log("Deeplink: application location: " + str);
					registryKey.SetValue("URL Protocol", "");
					using (RegistryKey registryKey2 = registryKey.CreateSubKey("shell\\open\\command"))
					{
						if (registryKey2 == null)
						{
							Debug.LogError("Unable to create registry sub key.");
						}
						else
						{
							registryKey2.SetValue("", "\"" + str + "\" \"%1\"");
						}
					}
				}
			}
		}

		// Token: 0x04004147 RID: 16711
		private string _uriScheme;

		// Token: 0x04004148 RID: 16712
		private Action<string> _callback;

		// Token: 0x04004149 RID: 16713
		private const string RegistryValueName = "uri";

		// Token: 0x0400414A RID: 16714
		private string AppFolderPath = Path.GetDirectoryName(Environment.GetCommandLineArgs()[0]);
	}
}
