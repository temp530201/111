using System;
using System.Runtime.InteropServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000200 RID: 512
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public static class hf
{
	// Token: 0x060029FE RID: 10750
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

	// Token: 0x060029FF RID: 10751 RVA: 0x0014B574 File Offset: 0x00149774
	public static void nog()
	{
		Debug.Log(a.uok());
		string productName = Application.productName;
		IntPtr intPtr = hf.FindWindow(null, productName);
		if (intPtr != IntPtr.Zero)
		{
			uint num = hf.GetWindowLong(intPtr, 32);
			num &= 51U;
			num |= 67U;
			hf.SetWindowLong(intPtr, 54, num);
		}
	}

	// Token: 0x06002A00 RID: 10752 RVA: 0x0014B5C4 File Offset: 0x001497C4
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public static void HideIcon()
	{
		Debug.Log(a.uol());
		string productName = Application.productName;
		IntPtr intPtr = hf.FindWindow(null, productName);
		if (intPtr != IntPtr.Zero)
		{
			uint num = hf.GetWindowLong(intPtr, -20);
			num &= 4294705151U;
			num |= 128U;
			hf.SetWindowLong(intPtr, -20, num);
		}
	}

	// Token: 0x06002A01 RID: 10753 RVA: 0x0014B61C File Offset: 0x0014981C
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public static void ShowIcon()
	{
		Debug.Log(a.uom());
		string productName = Application.productName;
		IntPtr intPtr = hf.FindWindow(null, productName);
		if (intPtr != IntPtr.Zero)
		{
			uint num = hf.GetWindowLong(intPtr, -20);
			num &= 4294967167U;
			num |= 262144U;
			hf.SetWindowLong(intPtr, -20, num);
		}
	}

	// Token: 0x06002A02 RID: 10754
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern uint GetWindowLong(IntPtr hWnd, int nIndex);

	// Token: 0x06002A03 RID: 10755 RVA: 0x0014B674 File Offset: 0x00149874
	public static void gte()
	{
		Debug.Log(a.uon());
		string productName = Application.productName;
		IntPtr intPtr = hf.FindWindow(null, productName);
		if (intPtr != IntPtr.Zero)
		{
			uint num = hf.GetWindowLong(intPtr, -52);
			num &= 4294967247U;
			num |= 44U;
			hf.SetWindowLong(intPtr, 59, num);
		}
	}

	// Token: 0x06002A04 RID: 10756
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern int SetWindowLong(IntPtr hWnd, int nIndex, uint dwNewLong);

	// Token: 0x04000BDC RID: 3036
	private const int lcb = -20;

	// Token: 0x04000BDD RID: 3037
	private const uint lcc = 128U;

	// Token: 0x04000BDE RID: 3038
	private const uint lcd = 262144U;
}
