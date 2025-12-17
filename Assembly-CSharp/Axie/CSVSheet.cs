using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001140 RID: 4416
	public class CSVSheet
	{
		// Token: 0x06008555 RID: 34133 RVA: 0x001343E4 File Offset: 0x001325E4
		public CSVSheet()
		{
			this.fieldDelimiter = ',';
			this.textDelimiter = '"';
		}

		// Token: 0x1700171D RID: 5917
		// (get) Token: 0x06008556 RID: 34134 RVA: 0x00134407 File Offset: 0x00132607
		public int NumberRow
		{
			get
			{
				return this.data.Count;
			}
		}

		// Token: 0x06008557 RID: 34135 RVA: 0x00134414 File Offset: 0x00132614
		public void LoadContent(string[] lines)
		{
			foreach (string text in lines)
			{
				if (!string.IsNullOrWhiteSpace(text))
				{
					List<string> list = new List<string>();
					int num = 0;
					string text2 = "";
					for (int j = 0; j < text.Length; j++)
					{
						if (num == 0)
						{
							if (text[j] == this.textDelimiter)
							{
								num++;
							}
							if (text[j] == this.fieldDelimiter)
							{
								if (text2.Length >= 2 && text2[0] == this.textDelimiter && text2[text2.Length - 1] == this.textDelimiter)
								{
									text2 = text2.Substring(1, text2.Length - 2);
								}
								list.Add(text2.Replace(this.textDelimiter.ToString() + this.textDelimiter.ToString(), this.textDelimiter.ToString()));
								text2 = "";
							}
							else
							{
								text2 += text[j].ToString();
							}
						}
						else
						{
							if (text[j] == this.textDelimiter)
							{
								num--;
							}
							text2 += text[j].ToString();
						}
					}
					if (text2.Length >= 2 && text2[0] == this.textDelimiter && text2[text2.Length - 1] == this.textDelimiter)
					{
						text2 = text2.Substring(1, text2.Length - 2);
					}
					list.Add(text2.Replace(this.textDelimiter.ToString() + this.textDelimiter.ToString(), this.textDelimiter.ToString()));
					this.data.Add(new List<string>(list));
				}
			}
		}

		// Token: 0x06008558 RID: 34136 RVA: 0x00134608 File Offset: 0x00132808
		public void Load(string filename)
		{
			string[] lines = File.ReadAllLines(filename);
			this.LoadContent(lines);
		}

		// Token: 0x06008559 RID: 34137 RVA: 0x00134624 File Offset: 0x00132824
		public void LoadResource(string filename)
		{
			string[] lines = Regex.Split(Resources.Load<TextAsset>(filename).text, "\\r?\\n|\\r");
			this.LoadContent(lines);
		}

		// Token: 0x0600855A RID: 34138 RVA: 0x00134650 File Offset: 0x00132850
		public void Save(string filename)
		{
			List<string> list = new List<string>();
			for (int i = 0; i < this.data.Count; i++)
			{
				string text = "";
				List<string> list2 = this.data[i];
				if (list2.Count > 0)
				{
					for (int j = 0; j < list2.Count; j++)
					{
						string text2 = "";
						if (!string.IsNullOrEmpty(list2[j]))
						{
							text2 = string.Format("{0}{1}{2}", this.textDelimiter, list2[j].Replace(this.textDelimiter.ToString(), this.textDelimiter.ToString() + this.textDelimiter.ToString()), this.textDelimiter);
						}
						if (j < list2.Count - 1)
						{
							text2 += this.fieldDelimiter.ToString();
						}
						text += text2;
					}
					list.Add(text);
				}
			}
			File.WriteAllLines(filename, list.ToArray());
		}

		// Token: 0x0600855B RID: 34139 RVA: 0x00134770 File Offset: 0x00132970
		public void AddRow(params object[] list)
		{
			List<string> list2 = new List<string>();
			for (int i = 0; i < list.Length; i++)
			{
				list2.Add(list[i].ToString());
			}
			this.data.Add(list2);
		}

		// Token: 0x0600855C RID: 34140 RVA: 0x001347AC File Offset: 0x001329AC
		public string GetValue(int row, int col)
		{
			if (row >= 0 && row < this.data.Count && col >= 0 && col < this.data[row].Count)
			{
				return this.data[row][col];
			}
			return "";
		}

		// Token: 0x0600855D RID: 34141 RVA: 0x001347FC File Offset: 0x001329FC
		public string GetValue(int row, string colName)
		{
			if (this.data.Count > 0)
			{
				for (int i = 0; i < this.data[0].Count; i++)
				{
					if (this.data[0][i] == colName)
					{
						return this.GetValue(row, i);
					}
				}
			}
			return "";
		}

		// Token: 0x0600855E RID: 34142 RVA: 0x0013485C File Offset: 0x00132A5C
		public int GetValueInt(int row, string colName, int defaultVal = 0)
		{
			int result = defaultVal;
			string value = this.GetValue(row, colName);
			if (string.IsNullOrEmpty(value))
			{
				return defaultVal;
			}
			if (!int.TryParse(value, out result))
			{
				return defaultVal;
			}
			return result;
		}

		// Token: 0x0600855F RID: 34143 RVA: 0x0013488C File Offset: 0x00132A8C
		public float GetValueFloat(int row, string colName, float defaultVal = 0f)
		{
			string value = this.GetValue(row, colName);
			if (string.IsNullOrEmpty(value))
			{
				return defaultVal;
			}
			float result;
			if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
			{
				return result;
			}
			return defaultVal;
		}

		// Token: 0x04003E9D RID: 16029
		private readonly List<List<string>> data = new List<List<string>>();

		// Token: 0x04003E9E RID: 16030
		private readonly char fieldDelimiter;

		// Token: 0x04003E9F RID: 16031
		private readonly char textDelimiter;
	}
}
