using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020001B2 RID: 434
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public static class gj
{
	// Token: 0x06002329 RID: 9001 RVA: 0x0011C68C File Offset: 0x0011A88C
	public static a dun<a>(this GameObject a) where a : Component
	{
		a a2 = a.GetComponent<a>();
		if (a2 == null)
		{
			a2 = a.AddComponent<a>();
		}
		return a2;
	}
}
