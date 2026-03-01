using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using Steamworks;
using UnityEngine;

// Token: 0x020001A5 RID: 421
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class SteamData : MonoBehaviour
{
	// Token: 0x0600223C RID: 8764 RVA: 0x001179CB File Offset: 0x00115BCB
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.dsg();
	}

	// Token: 0x0600223D RID: 8765 RVA: 0x001179D3 File Offset: 0x00115BD3
	[CompilerGenerated]
	public static SteamData fpg()
	{
		return SteamData.<krg>k__BackingField;
	}

	// Token: 0x0600223E RID: 8766 RVA: 0x001179DA File Offset: 0x00115BDA
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		SteamData.krg = this;
	}

	// Token: 0x0600223F RID: 8767 RVA: 0x001179E2 File Offset: 0x00115BE2
	[CompilerGenerated]
	private static void ud(SteamData a)
	{
		SteamData.<krg>k__BackingField = a;
	}

	// Token: 0x06002240 RID: 8768 RVA: 0x001179DA File Offset: 0x00115BDA
	private void lbl()
	{
		SteamData.krg = this;
	}

	// Token: 0x06002242 RID: 8770 RVA: 0x001179E2 File Offset: 0x00115BE2
	[CompilerGenerated]
	private static void oja(SteamData a)
	{
		SteamData.<krg>k__BackingField = a;
	}

	// Token: 0x06002243 RID: 8771 RVA: 0x001179D3 File Offset: 0x00115BD3
	[CompilerGenerated]
	public static SteamData iuo()
	{
		return SteamData.<krg>k__BackingField;
	}

	// Token: 0x06002244 RID: 8772 RVA: 0x001179D3 File Offset: 0x00115BD3
	[CompilerGenerated]
	public static SteamData gqe()
	{
		return SteamData.<krg>k__BackingField;
	}

	// Token: 0x06002245 RID: 8773 RVA: 0x001179DA File Offset: 0x00115BDA
	private void kre()
	{
		SteamData.krg = this;
	}

	// Token: 0x06002246 RID: 8774 RVA: 0x001179E2 File Offset: 0x00115BE2
	[CompilerGenerated]
	private static void jzu(SteamData a)
	{
		SteamData.<krg>k__BackingField = a;
	}

	// Token: 0x06002247 RID: 8775 RVA: 0x001179DA File Offset: 0x00115BDA
	private void fuz()
	{
		SteamData.krg = this;
	}

	// Token: 0x06002248 RID: 8776 RVA: 0x001179E2 File Offset: 0x00115BE2
	[CompilerGenerated]
	private static void nyf(SteamData a)
	{
		SteamData.<krg>k__BackingField = a;
	}

	// Token: 0x170000EF RID: 239
	// (get) Token: 0x0600224A RID: 8778 RVA: 0x001179D3 File Offset: 0x00115BD3
	// (set) Token: 0x06002249 RID: 8777 RVA: 0x001179E2 File Offset: 0x00115BE2
	public static SteamData krg { get; private set; }

	// Token: 0x0600224B RID: 8779 RVA: 0x00117A00 File Offset: 0x00115C00
	private void dsg()
	{
		if (SteamAPI.IsSteamRunning())
		{
			CSteamID steamID = SteamUser.GetSteamID();
			this.user_id = steamID.ToString();
			string text = a.roq();
			CSteamID csteamID = steamID;
			Debug.Log(text + csteamID.ToString());
			return;
		}
		Debug.Log(a.ror());
	}

	// Token: 0x0600224C RID: 8780 RVA: 0x001179D3 File Offset: 0x00115BD3
	[CompilerGenerated]
	public static SteamData oft()
	{
		return SteamData.<krg>k__BackingField;
	}

	// Token: 0x040009A4 RID: 2468
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string user_id = a.s();
}
