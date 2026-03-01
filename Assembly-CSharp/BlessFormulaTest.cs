using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020001AA RID: 426
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BlessFormulaTest : MonoBehaviour
{
	// Token: 0x060022AB RID: 8875 RVA: 0x00119640 File Offset: 0x00117840
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.dtc();
	}

	// Token: 0x060022AC RID: 8876 RVA: 0x00119648 File Offset: 0x00117848
	private void dtc()
	{
		float num = 10f;
		float num2 = 0.1f;
		Debug.Log(a.rqa());
		foreach (int num3 in new int[]
		{
			1, 5, 10, 20, 21, 50, 100, 200, 201, 300,
			500, 501, 600, 1000
		})
		{
			float num4 = 0f;
			for (int j = 0; j < num3; j++)
			{
				num4 += ge.dta(num, num2, j);
			}
			float num5 = ge.dtb(num, num2, num3);
			float num6 = Mathf.Abs(num4 - num5);
			float num7 = ((num5 != 0f) ? (num6 / num5 * 100f) : 0f);
			string text = ((num6 < 0.01f) ? a.rqc() : a.rqb());
			Debug.Log(string.Format(a.rqd(), num3, text) + string.Format(a.rqe(), num4) + string.Format(a.rqf(), num5) + string.Format(a.rqg(), num6, num7));
			if (num6 >= 0.01f)
			{
				Debug.LogError(string.Format(a.rqh(), num3, num6));
			}
		}
		Debug.Log(a.rqi());
	}

	// Token: 0x060022AD RID: 8877 RVA: 0x00119640 File Offset: 0x00117840
	private void gqp()
	{
		this.dtc();
	}

	// Token: 0x060022AF RID: 8879 RVA: 0x00119640 File Offset: 0x00117840
	private void cbz()
	{
		this.dtc();
	}

	// Token: 0x060022B0 RID: 8880 RVA: 0x00119640 File Offset: 0x00117840
	private void ike()
	{
		this.dtc();
	}
}
