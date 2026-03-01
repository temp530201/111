using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000010 RID: 16
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class SizeHelper2 : MonoBehaviour, tr
{
	// Token: 0x06000061 RID: 97 RVA: 0x00005AD9 File Offset: 0x00003CD9
	private void bnx()
	{
		base.GetComponent<LoopScrollRect>().sizeHelper = this;
	}

	// Token: 0x06000062 RID: 98 RVA: 0x00005AE8 File Offset: 0x00003CE8
	public Vector2 uw(int a)
	{
		if (a <= 0)
		{
			return default(Vector2);
		}
		int num = ScrollIndexCallback2.randomWidths.Length;
		Vector2 vector = default(Vector2);
		int num2 = 0;
		while (num2 < num && a > num2)
		{
			int num3 = (a - 1 - num2) / num + 1;
			vector.x += (float)num3 * ScrollIndexCallback2.randomWidths[num2];
			num2++;
		}
		return vector;
	}

	// Token: 0x06000063 RID: 99 RVA: 0x00005AD9 File Offset: 0x00003CD9
	private void hxg()
	{
		base.GetComponent<LoopScrollRect>().sizeHelper = this;
	}

	// Token: 0x06000064 RID: 100 RVA: 0x00005AD9 File Offset: 0x00003CD9
	private void ggl()
	{
		base.GetComponent<LoopScrollRect>().sizeHelper = this;
	}

	// Token: 0x06000065 RID: 101 RVA: 0x00005AD9 File Offset: 0x00003CD9
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		base.GetComponent<LoopScrollRect>().sizeHelper = this;
	}
}
