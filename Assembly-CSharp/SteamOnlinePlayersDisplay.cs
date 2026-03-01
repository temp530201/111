using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using Steamworks;
using UnityEngine;

// Token: 0x0200025E RID: 606
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class SteamOnlinePlayersDisplay : MonoBehaviour
{
	// Token: 0x06003347 RID: 13127 RVA: 0x0018ED09 File Offset: 0x0018CF09
	private void ndr()
	{
		if (!SteamManager.nxc)
		{
			Debug.LogError(a.xby());
			base.enabled = false;
			return;
		}
		this.lle = CallResult<NumberOfCurrentPlayers_t>.Create(new CallResult<NumberOfCurrentPlayers_t>.APIDispatchDelegate(this.fgf));
		this.fge();
	}

	// Token: 0x06003348 RID: 13128 RVA: 0x0018ED41 File Offset: 0x0018CF41
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.llc += Time.deltaTime;
		if (this.llc >= 30f)
		{
			this.fge();
			this.llc = 0f;
		}
	}

	// Token: 0x06003349 RID: 13129 RVA: 0x0018ED74 File Offset: 0x0018CF74
	private void fvq()
	{
		SteamAPICall_t numberOfCurrentPlayers = SteamUserStats.GetNumberOfCurrentPlayers();
		this.lle.Set(numberOfCurrentPlayers, null);
	}

	// Token: 0x0600334A RID: 13130 RVA: 0x0018ED94 File Offset: 0x0018CF94
	private void hlu()
	{
		this.llc += Time.deltaTime;
		if (this.llc >= -1930f)
		{
			this.fge();
			this.llc = -4450f;
		}
	}

	// Token: 0x0600334B RID: 13131 RVA: 0x0018EDC6 File Offset: 0x0018CFC6
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnGUI()
	{
		GUI.Label(new Rect(10f, 10f, 300f, 20f), a.xbz() + this.llb.ToString());
	}

	// Token: 0x0600334C RID: 13132 RVA: 0x0018EDFB File Offset: 0x0018CFFB
	private void ifh()
	{
		this.llc += Time.deltaTime;
		if (this.llc >= 9475f)
		{
			this.fge();
			this.llc = 4008f;
		}
	}

	// Token: 0x0600334D RID: 13133 RVA: 0x0018EE2D File Offset: 0x0018D02D
	private void dmp()
	{
		if (!SteamManager.nxc)
		{
			Debug.LogError(a.xca());
			base.enabled = false;
			return;
		}
		this.lle = CallResult<NumberOfCurrentPlayers_t>.Create(new CallResult<NumberOfCurrentPlayers_t>.APIDispatchDelegate(this.fgf));
		this.fge();
	}

	// Token: 0x0600334F RID: 13135 RVA: 0x0018EE65 File Offset: 0x0018D065
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		if (!SteamManager.nxc)
		{
			Debug.LogError(a.xcb());
			base.enabled = false;
			return;
		}
		this.lle = CallResult<NumberOfCurrentPlayers_t>.Create(new CallResult<NumberOfCurrentPlayers_t>.APIDispatchDelegate(this.fgf));
		this.fge();
	}

	// Token: 0x06003350 RID: 13136 RVA: 0x0018EE9D File Offset: 0x0018D09D
	private void iwb()
	{
		this.llc += Time.deltaTime;
		if (this.llc >= -3054f)
		{
			this.fge();
			this.llc = -2411f;
		}
	}

	// Token: 0x06003351 RID: 13137 RVA: 0x0018EED0 File Offset: 0x0018D0D0
	private void fge()
	{
		SteamAPICall_t numberOfCurrentPlayers = SteamUserStats.GetNumberOfCurrentPlayers();
		this.lle.Set(numberOfCurrentPlayers, null);
	}

	// Token: 0x06003352 RID: 13138 RVA: 0x0018EEF0 File Offset: 0x0018D0F0
	private void jxw()
	{
		this.llc += Time.deltaTime;
		if (this.llc >= 3161f)
		{
			this.fge();
			this.llc = -6940f;
		}
	}

	// Token: 0x06003353 RID: 13139 RVA: 0x0018EF22 File Offset: 0x0018D122
	private void cxs()
	{
		if (!SteamManager.nxc)
		{
			Debug.LogError(a.xcc());
			base.enabled = false;
			return;
		}
		this.lle = CallResult<NumberOfCurrentPlayers_t>.Create(new CallResult<NumberOfCurrentPlayers_t>.APIDispatchDelegate(this.fgf));
		this.fge();
	}

	// Token: 0x06003354 RID: 13140 RVA: 0x0018EF5A File Offset: 0x0018D15A
	private void fsz()
	{
		GUI.Label(new Rect(-5629f, -285f, -672f, 7307f), a.xcd() + this.llb.ToString());
	}

	// Token: 0x06003355 RID: 13141 RVA: 0x0018EF8F File Offset: 0x0018D18F
	private void fgf(NumberOfCurrentPlayers_t a, bool b)
	{
		if (b)
		{
			Debug.LogError(a.xce());
			return;
		}
		this.llb = a.m_cPlayers;
		Debug.Log(a.xbz() + this.llb.ToString());
	}

	// Token: 0x04000EEC RID: 3820
	private int llb;

	// Token: 0x04000EED RID: 3821
	private float llc;

	// Token: 0x04000EEE RID: 3822
	private const float lld = 30f;

	// Token: 0x04000EEF RID: 3823
	private CallResult<NumberOfCurrentPlayers_t> lle;
}
