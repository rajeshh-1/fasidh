using System;
using System.Collections.Generic;
using System.Numerics;

namespace SkyMavis.AxieMixer
{
	// Token: 0x02000003 RID: 3
	public interface IAxieGenesStuff
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000010 RID: 16
		List<AxieSkinColor> axieSkinColors { get; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000011 RID: 17
		List<AxieBodySample> bodySamples { get; }

		// Token: 0x06000012 RID: 18
		string OverridePartSample(string partType, string sampleName, int stage, int skin, bool fallbackDefault);

		// Token: 0x06000013 RID: 19
		string GetPartSampleCustom(string partType, AxiePartStructure partStructure, int stage, int skin);

		// Token: 0x06000014 RID: 20
		AxieBodyStructure GetAxieBodyStructure512(BigInteger genes);

		// Token: 0x06000015 RID: 21
		Dictionary<string, string> GetAdultCombo(AxieBodyStructure bodyStructure);

		// Token: 0x06000016 RID: 22
		int GetAxieColorVariant(int primaryValue, int bodySkin, string bodyClass);

		// Token: 0x06000017 RID: 23
		int GetAxieColorPartShift(int variantIndex);
	}
}
