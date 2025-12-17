using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using SkyMavis.AxieMixer;
using SkyMavis.AxieMixer.Unity;

namespace AxieMixerHelper
{
	// Token: 0x02000671 RID: 1649
	public static class MixerCache
	{
		// Token: 0x0600543F RID: 21567 RVA: 0x0008A5D4 File Offset: 0x000887D4
		public static AxieBodyStructure GetBodyStructure(string gene)
		{
			AxieBodyStructure axieBodyStructure;
			if (!MixerCache._cacheStructures.TryGetValue(gene, out axieBodyStructure))
			{
				BigInteger genesBigInt = MixerCache.GetGenesBigInt(gene);
				axieBodyStructure = MixerCache.axieMixerMaterials.GetGenesStuff(AxieFormType.Normal).GetAxieBodyStructure512(genesBigInt);
				MixerCache._cacheStructures[gene] = axieBodyStructure;
			}
			return axieBodyStructure;
		}

		// Token: 0x06005440 RID: 21568 RVA: 0x0008A618 File Offset: 0x00088818
		public static BigInteger GetGenesBigInt(string genes)
		{
			if (string.IsNullOrEmpty(genes))
			{
				return default(BigInteger);
			}
			BigInteger bigInteger;
			if (!MixerCache._cacheGenes.TryGetValue(genes, out bigInteger))
			{
				if (genes.StartsWith("0x"))
				{
					string text = genes;
					genes = text.Substring(2, text.Length - 2);
				}
				if (genes.Length < 128)
				{
					genes = genes.PadLeft(128, '0');
				}
				if (BigInteger.TryParse(genes, NumberStyles.HexNumber, null, out bigInteger))
				{
					MixerCache._cacheGenes[genes] = bigInteger;
				}
			}
			return bigInteger;
		}

		// Token: 0x04001762 RID: 5986
		public static Axie2dBuilder axie2dBuilderV3;

		// Token: 0x04001763 RID: 5987
		public static IAxieMixerMaterials axieMixerMaterials;

		// Token: 0x04001764 RID: 5988
		private static Dictionary<string, AxieBodyStructure> _cacheStructures = new Dictionary<string, AxieBodyStructure>();

		// Token: 0x04001765 RID: 5989
		private static Dictionary<string, BigInteger> _cacheGenes = new Dictionary<string, BigInteger>();
	}
}
