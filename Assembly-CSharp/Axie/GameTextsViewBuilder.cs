using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using MobileConsole;
using MobileConsole.UI;
using UnityEngine;

namespace Axie
{
	// Token: 0x020008AB RID: 2219
	public class GameTextsViewBuilder : ViewBuilder
	{
		// Token: 0x06005F6D RID: 24429 RVA: 0x000B7820 File Offset: 0x000B5A20
		public GameTextsViewBuilder([TupleElementNames(new string[]
		{
			"filepath",
			"asset"
		})] List<ValueTuple<string, TextAsset>> configs, string folderName)
		{
			this.configs = configs;
			this.foldferName = folderName;
			this.actionButtonIcon = "share";
			this.actionButtonCallback = new ViewBuilder.Callback(this.Share);
			this.closeAllSubViewOnAction = false;
			foreach (ValueTuple<string, TextAsset> valueTuple in configs)
			{
				string fileName = Path.GetFileName(valueTuple.Item1);
				CategoryNodeView categoryNodeView = base.CreateCategory(TextColors.GetUniqueColorWithTag(fileName));
				TextAsset item = valueTuple.Item2;
				base.AddResizableText((item != null) ? item.text : null, categoryNodeView);
				categoryNodeView.ToggleExpand();
			}
		}

		// Token: 0x06005F6E RID: 24430 RVA: 0x000B78D8 File Offset: 0x000B5AD8
		public override void OnPrepareToShow()
		{
			base.OnPrepareToShow();
			base.Rebuild();
		}

		// Token: 0x06005F6F RID: 24431 RVA: 0x000B78E8 File Offset: 0x000B5AE8
		private void Share()
		{
			if (Application.isMobilePlatform)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (ValueTuple<string, TextAsset> valueTuple in this.configs)
				{
					stringBuilder.AppendLine("[" + valueTuple.Item1 + "]");
					StringBuilder stringBuilder2 = stringBuilder;
					TextAsset item = valueTuple.Item2;
					stringBuilder2.AppendLine((item != null) ? item.text : null);
					stringBuilder.AppendLine("------------------------------------------------------------");
				}
				NativeShare.Share(stringBuilder.ToString(), null, null, "", "text/plain", true, "Select Sharing App");
				return;
			}
			string text = Path.Combine(Application.persistentDataPath, this.foldferName);
			Directory.CreateDirectory(text);
			foreach (ValueTuple<string, TextAsset> valueTuple2 in this.configs)
			{
				string fileName = Path.GetFileName(valueTuple2.Item1);
				string path = Path.Combine(text, fileName);
				TextAsset item2 = valueTuple2.Item2;
				File.WriteAllText(path, (item2 != null) ? item2.text : null);
			}
			Process.Start(text);
		}

		// Token: 0x04002082 RID: 8322
		[TupleElementNames(new string[]
		{
			"filepath",
			"asset"
		})]
		private List<ValueTuple<string, TextAsset>> configs;

		// Token: 0x04002083 RID: 8323
		private string foldferName;
	}
}
