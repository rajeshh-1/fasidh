using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Core
{
	// Token: 0x020013D9 RID: 5081
	public class L10NSystem
	{
		// Token: 0x170018BC RID: 6332
		// (get) Token: 0x060091DD RID: 37341 RVA: 0x0015D845 File Offset: 0x0015BA45
		// (set) Token: 0x060091DE RID: 37342 RVA: 0x0015D84D File Offset: 0x0015BA4D
		public bool Debug { get; set; }

		// Token: 0x170018BD RID: 6333
		// (get) Token: 0x060091DF RID: 37343 RVA: 0x0015D856 File Offset: 0x0015BA56
		public L10NData Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x170018BE RID: 6334
		// (get) Token: 0x060091E0 RID: 37344 RVA: 0x0015D860 File Offset: 0x0015BA60
		// (set) Token: 0x060091E1 RID: 37345 RVA: 0x0015D899 File Offset: 0x0015BA99
		public LanguageCode CurrentLanguageCode
		{
			get
			{
				if (this._currentCode == LanguageCode.none)
				{
					LanguageCode currentCode;
					Enum.TryParse<LanguageCode>(PlayerPrefs.GetString("L10N_LanguageCode", string.Empty), out currentCode);
					this._currentCode = currentCode;
				}
				return this._currentCode;
			}
			set
			{
				this._currentCode = value;
				PlayerPrefs.SetString("L10N_LanguageCode", this._currentCode.ToString());
				PlayerPrefs.Save();
			}
		}

		// Token: 0x170018BF RID: 6335
		// (get) Token: 0x060091E2 RID: 37346 RVA: 0x0015D8C2 File Offset: 0x0015BAC2
		public List<LanguageInfo> LanguageInfos
		{
			get
			{
				return this._data.languageInfos;
			}
		}

		// Token: 0x060091E3 RID: 37347 RVA: 0x0015D8CF File Offset: 0x0015BACF
		public void Init(L10NData data)
		{
			this._data = data;
			this.InitRuntimeData();
			if (!this.IsLanguageSupported(this.CurrentLanguageCode))
			{
				this.CurrentLanguageCode = this.AutoDetectLanguage();
			}
			SignalHub.Emit<LocalizationUpdateSignal>(new LocalizationUpdateSignal());
		}

		// Token: 0x060091E4 RID: 37348 RVA: 0x0015D904 File Offset: 0x0015BB04
		private void InitRuntimeData()
		{
			for (int i = 0; i < this._data.keys.Count; i++)
			{
				this._keysToIndice[this._data.keys[i]] = i;
			}
			foreach (LanguageInfo languageInfo in this._data.languageInfos)
			{
				this._texts[languageInfo.code] = languageInfo.texts;
			}
		}

		// Token: 0x060091E5 RID: 37349 RVA: 0x0015D9A4 File Offset: 0x0015BBA4
		public void ChangeLanguage(LanguageCode code)
		{
			if (this._currentCode == code)
			{
				return;
			}
			if (!this.IsLanguageSupported(code))
			{
				Log.Error(string.Format("[L10N] Language code [{0}] is not supported!", code), null);
				return;
			}
			this.CurrentLanguageCode = code;
			SignalHub.Emit<LocalizationUpdateSignal>(new LocalizationUpdateSignal());
		}

		// Token: 0x060091E6 RID: 37350 RVA: 0x0015D9E1 File Offset: 0x0015BBE1
		public bool HasKey(string key)
		{
			return this._keysToIndice.ContainsKey(key);
		}

		// Token: 0x060091E7 RID: 37351 RVA: 0x0015D9EF File Offset: 0x0015BBEF
		public string GetKey(int index)
		{
			if (index < 0 || index >= this._data.keys.Count)
			{
				return null;
			}
			return this._data.keys[index];
		}

		// Token: 0x060091E8 RID: 37352 RVA: 0x0015DA1C File Offset: 0x0015BC1C
		public string GetText(int index, LanguageCode code = LanguageCode.none)
		{
			if (code == LanguageCode.none)
			{
				code = this._currentCode;
			}
			if (index < 0 || index >= this._texts[code].Count)
			{
				Log.Error(string.Format("[L10N] Index [{0}] is out of bound [{1}]", index, this._texts[code].Count), null);
				return string.Empty;
			}
			return this._texts[code][index];
		}

		// Token: 0x060091E9 RID: 37353 RVA: 0x0015DA90 File Offset: 0x0015BC90
		public string GetText(string key, LanguageCode code = LanguageCode.none)
		{
			int index;
			if (key != null && this._keysToIndice.TryGetValue(key, out index))
			{
				return this.GetText(index, code);
			}
			if (this.Debug)
			{
				Log.Warning("[L10N] Key [" + key + "] not found!", null);
			}
			if (!this.Debug)
			{
				return string.Empty;
			}
			return "<" + key + ">";
		}

		// Token: 0x060091EA RID: 37354 RVA: 0x0015DAF8 File Offset: 0x0015BCF8
		public bool TryGetText(string key, out string text)
		{
			int index;
			if (this._keysToIndice.TryGetValue(key, out index))
			{
				text = this._texts[this._currentCode][index];
				return true;
			}
			text = string.Empty;
			return false;
		}

		// Token: 0x060091EB RID: 37355 RVA: 0x0015DB38 File Offset: 0x0015BD38
		private LanguageCode AutoDetectLanguage()
		{
			SystemLanguage systemLanguage = Application.systemLanguage;
			LanguageInfo languageInfo = this._data.languageInfos.FirstOrDefault((LanguageInfo info) => info.language == systemLanguage);
			if (languageInfo == null || !this.IsLanguageSupported(languageInfo.code))
			{
				return this._data.languageInfos.First<LanguageInfo>().code;
			}
			return languageInfo.code;
		}

		// Token: 0x060091EC RID: 37356 RVA: 0x0015DBA0 File Offset: 0x0015BDA0
		private bool IsLanguageSupported(LanguageCode code)
		{
			return this._texts.ContainsKey(code);
		}

		// Token: 0x04004705 RID: 18181
		private const string kLanguageKey = "L10N_LanguageCode";

		// Token: 0x04004706 RID: 18182
		private L10NData _data;

		// Token: 0x04004707 RID: 18183
		private Dictionary<string, int> _keysToIndice = new Dictionary<string, int>();

		// Token: 0x04004708 RID: 18184
		private Dictionary<LanguageCode, List<string>> _texts = new Dictionary<LanguageCode, List<string>>();

		// Token: 0x0400470A RID: 18186
		private LanguageCode _currentCode;
	}
}
