using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x020010ED RID: 4333
	public static class UserAxieDataExt
	{
		// Token: 0x06008406 RID: 33798 RVA: 0x00131057 File Offset: 0x0012F257
		public static bool IsBanned(this AxieData data)
		{
			AxieBanInfo bannedInfo = data.bannedInfo;
			return bannedInfo != null && bannedInfo.isBanned;
		}

		// Token: 0x06008407 RID: 33799 RVA: 0x0013106A File Offset: 0x0012F26A
		public static StarterAxieInfo GetStarterInfo(this AxieData data)
		{
			if (!data.IsStarter())
			{
				Log.Error("Attempt to get starter axie info on Ronin axie!", null);
				return null;
			}
			return Locator<DataSystem>.Instance.Get<StarterAxieInfos>(null).Get((int)data.id);
		}

		// Token: 0x06008408 RID: 33800 RVA: 0x00131098 File Offset: 0x0012F298
		public static StarterAxiesStageInfo GetStarterStageInfo(this AxieData data)
		{
			if (!data.IsStarter())
			{
				Log.Error("Attempt to get starter axie stage info on Ronin axie!", null);
				return null;
			}
			return Locator<DataSystem>.Instance.Get<StarterAxiesStageInfos>(null).Get((int)data.id, data.BodyStage);
		}

		// Token: 0x06008409 RID: 33801 RVA: 0x001310CC File Offset: 0x0012F2CC
		public static Sprite GetAxieTypeSprite(this AxieData data)
		{
			AssetDB instance = Locator<AssetDB>.Instance;
			if (data.IsBanned())
			{
				return instance.Get<Sprite>("icons/icon_axie_lock");
			}
			if (data.IsStarter())
			{
				return instance.Get<Sprite>("icons/icon_axie_starter");
			}
			return instance.Get<Sprite>("icons/icon_axie_blockchain");
		}

		// Token: 0x0600840A RID: 33802 RVA: 0x00131112 File Offset: 0x0012F312
		public static bool IsStarterUpgradable(this AxieData data)
		{
			return !data.IsRonin() && (UpgradeAxieService.CanAwakenAxie(data) || UpgradeAxieService.CanUpgradePartAxie(data));
		}

		// Token: 0x0600840B RID: 33803 RVA: 0x0013112E File Offset: 0x0012F32E
		public static Sprite GetSprite(this AxieClass @class)
		{
			return Locator<AssetDB>.Instance.Get<Sprite>(string.Format("class/{0}", @class));
		}

		// Token: 0x0600840C RID: 33804 RVA: 0x0013114C File Offset: 0x0012F34C
		public static HashSet<string> GetCollectibleTags(this AxieData data)
		{
			HashSet<string> collectibleTags = new HashSet<string>
			{
				data.BodyContribution,
				data.BodySkin
			};
			data.parts.ForEach(delegate(Part part)
			{
				collectibleTags.Add(part.SkinName);
			});
			collectibleTags.Remove(string.Empty);
			return collectibleTags;
		}

		// Token: 0x0600840D RID: 33805 RVA: 0x001311B4 File Offset: 0x0012F3B4
		public static List<string> GetCollectableTagsOfParts(this AxieData data)
		{
			List<string> list = new List<string>();
			data.parts.ForEach(delegate(Part part)
			{
				list.Add(part.SkinName);
			});
			list.RemoveAll((string e) => e == string.Empty);
			return list;
		}

		// Token: 0x0600840E RID: 33806 RVA: 0x0013121A File Offset: 0x0012F41A
		public static AxieAccessory GetAccessory(this AxieData data)
		{
			if (data.axieType.IsStarter())
			{
				return null;
			}
			return Locator<DataSystem>.Instance.Get<UserAxieAccessoryData>(null).Get(data.id.ToString()) ?? AxieAccessory.kEmpty;
		}

		// Token: 0x0600840F RID: 33807 RVA: 0x0013124F File Offset: 0x0012F44F
		public static bool IsStarter(this AxieData data)
		{
			return data.axieType == AxieType.starter;
		}

		// Token: 0x06008410 RID: 33808 RVA: 0x0013125A File Offset: 0x0012F45A
		public static bool IsRonin(this AxieData data)
		{
			return data.axieType == AxieType.ronin;
		}

		// Token: 0x06008411 RID: 33809 RVA: 0x00131268 File Offset: 0x0012F468
		public static bool CanMorph(this AxieData axieData)
		{
			if (!axieData.HasDelegation())
			{
				return true;
			}
			if (!HttpConstants.Current.common.enableMorphOption)
			{
				return axieData.IsDelegating();
			}
			bool flag = axieData.ownership.delegateeMorphPermission == DelegateeMorphPermission.Allow;
			if (axieData.IsDelegating())
			{
				return !flag;
			}
			return flag;
		}

		// Token: 0x06008412 RID: 33810 RVA: 0x001312B4 File Offset: 0x0012F4B4
		public static bool IsMorphed(this AxieData axieData)
		{
			return !string.IsNullOrEmpty(axieData.genesMetamorph) && axieData.genes != axieData.genesMetamorph;
		}

		// Token: 0x06008413 RID: 33811 RVA: 0x001312D6 File Offset: 0x0012F4D6
		public static bool IsClassMorphed(this AxieData axieData)
		{
			return axieData.morphOrOriginClass != axieData.originClass;
		}

		// Token: 0x06008414 RID: 33812 RVA: 0x001312E9 File Offset: 0x0012F4E9
		public static int GetMaxMorphedPart(this AxieData axieData)
		{
			MetamorphCollectibleInfo morphCollectibleInfo = axieData.GetMorphCollectibleInfo();
			if (morphCollectibleInfo == null)
			{
				return 0;
			}
			return morphCollectibleInfo.maxMagicCard;
		}

		// Token: 0x06008415 RID: 33813 RVA: 0x001312FC File Offset: 0x0012F4FC
		public static int GetTotalMorphedPart(this AxieData axieData)
		{
			if (!axieData.IsMorphed())
			{
				return 0;
			}
			return axieData.GetParts().Count((Part part) => part.isMorphed);
		}

		// Token: 0x06008416 RID: 33814 RVA: 0x00131334 File Offset: 0x0012F534
		public static MetamorphCollectibleInfo GetMorphCollectibleInfo(this AxieData axieData)
		{
			HashSet<string> axieTags = axieData.GetCollectibleTags();
			return (from info in Locators.DataSystem.Get<MetamorphCollectibleInfos>(null)
			where axieTags.Contains(info.axieCollection)
			orderby info.maxMagicCard descending
			select info).FirstOrDefault<MetamorphCollectibleInfo>();
		}

		// Token: 0x06008417 RID: 33815 RVA: 0x00131398 File Offset: 0x0012F598
		public static bool IsOriginalPart(this AxieData axieData, Part comparedPart)
		{
			return !(comparedPart == null) && axieData.parts.Any((Part part) => part.abilityId == comparedPart.abilityId);
		}

		// Token: 0x06008418 RID: 33816 RVA: 0x001313DC File Offset: 0x0012F5DC
		public static bool IsMorphedPart(this AxieData axieData, Part comparedPart)
		{
			return axieData.morphParts != null && axieData.morphParts.Any((Part part) => part.abilityId == comparedPart.abilityId);
		}

		// Token: 0x06008419 RID: 33817 RVA: 0x00131417 File Offset: 0x0012F617
		public static bool IsOriginalClass(this AxieData axieData, AxieClass axieClass)
		{
			return axieData.originClass == axieClass;
		}

		// Token: 0x0600841A RID: 33818 RVA: 0x00131422 File Offset: 0x0012F622
		public static bool ShouldShowRedDot(this AxiesData axiesData)
		{
			return HttpConstants.Current.metamorph.enableRedDot && !ClientData.CommonData.hasViewedMorphedDetail && axiesData.HasAnyCollectibleAxie();
		}

		// Token: 0x0600841B RID: 33819 RVA: 0x0013144C File Offset: 0x0012F64C
		public static string LName(this AxieClass axieClass)
		{
			L10NSystem instance = Locator<L10NSystem>.Instance;
			if (instance == null)
			{
				return axieClass.ToString();
			}
			return instance.GetText("class_" + axieClass.ToString().ToLower(), LanguageCode.none);
		}

		// Token: 0x0600841C RID: 33820 RVA: 0x00131494 File Offset: 0x0012F694
		public static IEnumerable<MetamorphBodyInfo> GetAllBodyInfos(this AxieData axie)
		{
			UserAxieDataExt.<>c__DisplayClass22_0 CS$<>8__locals1 = new UserAxieDataExt.<>c__DisplayClass22_0();
			CS$<>8__locals1.axie = axie;
			IEnumerable<MetamorphBodyInfo> source = Locators.DataSystem.Get<MetamorphBodyInfos>(null);
			UserAxieDataExt.<>c__DisplayClass22_0 CS$<>8__locals2 = CS$<>8__locals1;
			MetamorphCollectibleInfo morphCollectibleInfo = CS$<>8__locals1.axie.GetMorphCollectibleInfo();
			CS$<>8__locals2.collectionId = ((morphCollectibleInfo != null) ? morphCollectibleInfo.collectionId : -1);
			return from info in source
			where info.collectionId == CS$<>8__locals1.collectionId
			where info.fromClasses.Contains(CS$<>8__locals1.axie.originClass)
			select info;
		}

		// Token: 0x0600841D RID: 33821 RVA: 0x001314F8 File Offset: 0x0012F6F8
		public static MetamorphBodyInfo GetMorphBodyInfo(this AxieData axie, AxieClass toClass)
		{
			return axie.GetAllBodyInfos().FirstOrDefault((MetamorphBodyInfo info) => info.toClasses.Contains(toClass));
		}

		// Token: 0x0600841E RID: 33822 RVA: 0x0013152C File Offset: 0x0012F72C
		public static MetamorphBodyInfo GetRevertBodyInfo(this AxieData axie)
		{
			return axie.GetAllBodyInfos().FirstOrDefault((MetamorphBodyInfo info) => info.toClasses.Contains(axie.morphOrOriginClass));
		}

		// Token: 0x0600841F RID: 33823 RVA: 0x00131562 File Offset: 0x0012F762
		public static bool CanMorphBody(this AxieData axie)
		{
			return axie.GetAllBodyInfos().Count<MetamorphBodyInfo>() > 0;
		}

		// Token: 0x06008420 RID: 33824 RVA: 0x00131574 File Offset: 0x0012F774
		public static List<AxieClass> GetAvailableMorphBodyClasses(this AxieData axie)
		{
			Locators.DataSystem.Get<MetamorphBodyInfos>(null);
			IEnumerable<List<AxieClass>> enumerable = from info in axie.GetAllBodyInfos()
			select info.toClasses;
			List<AxieClass> list = new List<AxieClass>();
			foreach (List<AxieClass> collection in enumerable)
			{
				list.AddRange(collection);
			}
			return list;
		}

		// Token: 0x06008421 RID: 33825 RVA: 0x001315F8 File Offset: 0x0012F7F8
		public static bool IsExceedMaxMorph(this AxieData axie)
		{
			return axie.GetTotalMorphedPart() > axie.GetMaxMorphedPart();
		}

		// Token: 0x06008422 RID: 33826 RVA: 0x00131608 File Offset: 0x0012F808
		public static void SetupIfWarning(this MetamorphPetalView petalView, AxieData axie, bool showTooltip = true)
		{
			int totalMorphedPart = axie.GetTotalMorphedPart();
			int maxMorphedPart = axie.GetMaxMorphedPart();
			if (totalMorphedPart <= maxMorphedPart)
			{
				petalView.gameObject.SetActive(false);
				return;
			}
			petalView.gameObject.SetActive(true);
			petalView.Setup(maxMorphedPart, totalMorphedPart);
			petalView.Button.AddClickListener(delegate
			{
				UnitySingleton<UIManager>.instance.ShowPanel("Metamorph/MetamorphDetail", new MetamorphDetailView.ViewData
				{
					axieData = axie
				}, null, null);
			});
			petalView.Tooltip.enabled = showTooltip;
		}
	}
}
