using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;

namespace Axie
{
	// Token: 0x02000F13 RID: 3859
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{
		"Splash"
	})]
	public class CardInfoDictionary : UnitySingleton<CardInfoDictionary>
	{
		// Token: 0x06007C22 RID: 31778 RVA: 0x00115494 File Offset: 0x00113694
		protected override void InitManager()
		{
			if (this.dictionary != null)
			{
				return;
			}
			this.dictionary = new Dictionary<string, CardInfo>();
			foreach (CardInfo cardInfo in Locator<DataSystem>.Instance.Get<CardInfos>(null))
			{
				this.dictionary[cardInfo.abilityId] = cardInfo;
				this.dictionary[string.Format("{0}-{1:D2}", cardInfo.abilityId, cardInfo.stage)] = cardInfo;
			}
			foreach (ToolCardInfo toolCardInfo in Locator<DataSystem>.Instance.Get<ToolCardInfos>(null))
			{
				this.dictionary[toolCardInfo.abilityId] = toolCardInfo;
			}
			this.list = this.dictionary.Values.ToList<CardInfo>();
		}

		// Token: 0x170015C8 RID: 5576
		// (get) Token: 0x06007C23 RID: 31779 RVA: 0x00115590 File Offset: 0x00113790
		public static List<CardInfo> listAll
		{
			get
			{
				return UnitySingleton<CardInfoDictionary>.instance.list;
			}
		}

		// Token: 0x06007C24 RID: 31780 RVA: 0x0011559C File Offset: 0x0011379C
		public static CardInfo Find(string abilityId)
		{
			if (string.IsNullOrEmpty(abilityId))
			{
				return null;
			}
			if (!UnitySingleton<CardInfoDictionary>.instance.dictionary.ContainsKey(abilityId))
			{
				return null;
			}
			return UnitySingleton<CardInfoDictionary>.instance.dictionary[abilityId];
		}

		// Token: 0x06007C25 RID: 31781 RVA: 0x001155CC File Offset: 0x001137CC
		public static CardInfo Find(string abilityId, int stage)
		{
			if (string.IsNullOrEmpty(abilityId))
			{
				return null;
			}
			foreach (string key in new List<string>
			{
				string.Format("{0}-{1:D2}", abilityId, stage),
				abilityId
			})
			{
				if (UnitySingleton<CardInfoDictionary>.instance.dictionary.ContainsKey(key))
				{
					return UnitySingleton<CardInfoDictionary>.instance.dictionary[key];
				}
			}
			Log.Error(string.Format("Cannot found card for abilityId: {0}, stage: {1}", abilityId, stage), null);
			return null;
		}

		// Token: 0x06007C26 RID: 31782 RVA: 0x00115680 File Offset: 0x00113880
		private void Start()
		{
			SignalHub.Bind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(this.ClearCacheRawTexts));
		}

		// Token: 0x06007C27 RID: 31783 RVA: 0x00115693 File Offset: 0x00113893
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			SignalHub.UnBind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(this.ClearCacheRawTexts));
		}

		// Token: 0x06007C28 RID: 31784 RVA: 0x001156AE File Offset: 0x001138AE
		private void ClearCacheRawTexts(LocalizationUpdateSignal _ = null)
		{
			CardInfoDictionary.cacheRawTexts.Clear();
		}

		// Token: 0x06007C29 RID: 31785 RVA: 0x001156BC File Offset: 0x001138BC
		public static bool MatchSearch(string keyword, CardInfo info)
		{
			CardInfoDictionary.CardRawText cardRawText = CardInfoDictionary.cacheRawTexts.FirstOrDefault((CardInfoDictionary.CardRawText cardText) => cardText.info == info);
			if (cardRawText == null)
			{
				CardVisualInfo visualInfo = info.GetVisualInfo(null, 0);
				cardRawText = new CardInfoDictionary.CardRawText
				{
					info = info,
					name = visualInfo.lName.WithoutRichText(),
					description = visualInfo.lDesc.WithoutRichText()
				};
				CardInfoDictionary.cacheRawTexts.Add(cardRawText);
			}
			return (cardRawText.name.IsOk() && cardRawText.name.Contains(keyword, StringComparison.OrdinalIgnoreCase)) || (cardRawText.description.IsOk() && cardRawText.description.Contains(keyword, StringComparison.OrdinalIgnoreCase));
		}

		// Token: 0x06007C2A RID: 31786 RVA: 0x0011577C File Offset: 0x0011397C
		public static bool Compare<T>(string op, T left, T right) where T : IComparable<T>
		{
			bool result;
			if (!(op == "<"))
			{
				if (!(op == ">"))
				{
					if (!(op == "<="))
					{
						if (!(op == ">="))
						{
							if (!(op == "=="))
							{
								if (!(op == "!="))
								{
									result = left.Equals(right);
								}
								else
								{
									result = !left.Equals(right);
								}
							}
							else
							{
								result = left.Equals(right);
							}
						}
						else
						{
							result = (left.CompareTo(right) >= 0);
						}
					}
					else
					{
						result = (left.CompareTo(right) <= 0);
					}
				}
				else
				{
					result = (left.CompareTo(right) > 0);
				}
			}
			else
			{
				result = (left.CompareTo(right) < 0);
			}
			return result;
		}

		// Token: 0x04003716 RID: 14102
		private Dictionary<string, CardInfo> dictionary;

		// Token: 0x04003717 RID: 14103
		private List<CardInfo> list;

		// Token: 0x04003718 RID: 14104
		public static List<CardInfoDictionary.CardRawText> cacheRawTexts = new List<CardInfoDictionary.CardRawText>();

		// Token: 0x02000F14 RID: 3860
		public class CardRawText
		{
			// Token: 0x04003719 RID: 14105
			public CardInfo info;

			// Token: 0x0400371A RID: 14106
			public string name;

			// Token: 0x0400371B RID: 14107
			public string description;
		}
	}
}
