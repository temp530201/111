using System;
using System.Runtime.InteropServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200025F RID: 607
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class WindowMod : MonoBehaviour
{
	// Token: 0x06003356 RID: 13142
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern int GetWindowLong(IntPtr hwnd, int _nIndex);

	// Token: 0x06003357 RID: 13143
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern bool SetWindowPos(IntPtr hWnd, int hWndInsertAfter, int X, int Y, int cx, int cy, int uFlags);

	// Token: 0x06003358 RID: 13144 RVA: 0x0018EFC8 File Offset: 0x0018D1C8
	private void bxd()
	{
		this.lll = WindowMod.GetForegroundWindow();
		WindowMod.SetWindowLong(this.lll, 81, -54);
		WindowMod.SetWindowLong(this.lll, -78, WindowMod.GetWindowLong(this.lll, 68) & -11 & -85);
		WindowMod.SetWindowPos(this.lll, -1, (int)this.screenPosition.x, (int)this.screenPosition.y, (int)this.screenPosition.width, (int)this.screenPosition.height, 81);
		WindowMod.SetLayeredWindowAttributes(this.lll, 0U, (byte)(-77), 1);
	}

	// Token: 0x06003359 RID: 13145
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint crKey, byte bAlpha, int dwFlags);

	// Token: 0x0600335A RID: 13146
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern IntPtr SetWindowLong(IntPtr hwnd, int _nIndex, int dwNewLong);

	// Token: 0x0600335B RID: 13147 RVA: 0x0018F060 File Offset: 0x0018D260
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.lll = WindowMod.GetForegroundWindow();
		WindowMod.SetWindowLong(this.lll, -20, 524288);
		WindowMod.SetWindowLong(this.lll, -16, WindowMod.GetWindowLong(this.lll, -16) & -8388609 & -12582913);
		WindowMod.SetWindowPos(this.lll, -1, (int)this.screenPosition.x, (int)this.screenPosition.y, (int)this.screenPosition.width, (int)this.screenPosition.height, 64);
		WindowMod.SetLayeredWindowAttributes(this.lll, 0U, 100, 1);
	}

	// Token: 0x0600335C RID: 13148
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	// Token: 0x0600335D RID: 13149 RVA: 0x0018F104 File Offset: 0x0018D304
	private void eya()
	{
		this.lll = WindowMod.GetForegroundWindow();
		WindowMod.SetWindowLong(this.lll, -48, 86);
		WindowMod.SetWindowLong(this.lll, 30, WindowMod.GetWindowLong(this.lll, 12) & 53 & 51);
		WindowMod.SetWindowPos(this.lll, -1, (int)this.screenPosition.x, (int)this.screenPosition.y, (int)this.screenPosition.width, (int)this.screenPosition.height, 49);
		WindowMod.SetLayeredWindowAttributes(this.lll, 0U, (byte)(-13), 1);
	}

	// Token: 0x0600335F RID: 13151 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void ccw()
	{
	}

	// Token: 0x06003360 RID: 13152 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
	}

	// Token: 0x06003361 RID: 13153 RVA: 0x0018F19C File Offset: 0x0018D39C
	private void ojh()
	{
		this.lll = WindowMod.GetForegroundWindow();
		WindowMod.SetWindowLong(this.lll, -56, -5);
		WindowMod.SetWindowLong(this.lll, -83, WindowMod.GetWindowLong(this.lll, 12) & 51 & 92);
		WindowMod.SetWindowPos(this.lll, -1, (int)this.screenPosition.x, (int)this.screenPosition.y, (int)this.screenPosition.width, (int)this.screenPosition.height, 78);
		WindowMod.SetLayeredWindowAttributes(this.lll, 0U, 70, 1);
	}

	// Token: 0x06003362 RID: 13154 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void ify()
	{
	}

	// Token: 0x06003363 RID: 13155 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void eps()
	{
	}

	// Token: 0x04000EF0 RID: 3824
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Rect screenPosition;

	// Token: 0x04000EF1 RID: 3825
	private const int llf = 64;

	// Token: 0x04000EF2 RID: 3826
	private const int llg = -20;

	// Token: 0x04000EF3 RID: 3827
	private const int llh = -16;

	// Token: 0x04000EF4 RID: 3828
	private const int lli = 12582912;

	// Token: 0x04000EF5 RID: 3829
	private const int llj = 8388608;

	// Token: 0x04000EF6 RID: 3830
	private const int llk = 524288;

	// Token: 0x04000EF7 RID: 3831
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public const int LWA_ALPHA = 2;

	// Token: 0x04000EF8 RID: 3832
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public const int LWA_COLORKEY = 1;

	// Token: 0x04000EF9 RID: 3833
	private IntPtr lll;
}
