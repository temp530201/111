using System;
using System.Text;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using AOT;
using OPS.Obfuscator.Attribute;
using Steamworks;
using UnityEngine;

// Token: 0x020001A6 RID: 422
[DisallowMultipleComponent]
[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class SteamManager : MonoBehaviour
{
	// Token: 0x0600224D RID: 8781 RVA: 0x00117A56 File Offset: 0x00115C56
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	private static void InitOnPlayMode()
	{
		SteamManager.krh = false;
		SteamManager.kri = null;
	}

	// Token: 0x170000F1 RID: 241
	// (get) Token: 0x0600224E RID: 8782 RVA: 0x00117A64 File Offset: 0x00115C64
	public static bool nxc
	{
		get
		{
			return SteamManager.nxb.krj;
		}
	}

	// Token: 0x0600224F RID: 8783 RVA: 0x00117A64 File Offset: 0x00115C64
	public static bool dsv()
	{
		return SteamManager.nxb.krj;
	}

	// Token: 0x06002250 RID: 8784 RVA: 0x00117A56 File Offset: 0x00115C56
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void lqs()
	{
		SteamManager.krh = false;
		SteamManager.kri = null;
	}

	// Token: 0x06002251 RID: 8785 RVA: 0x00117A70 File Offset: 0x00115C70
	protected virtual void cjg()
	{
		if (SteamManager.kri == null)
		{
			SteamManager.kri = this;
		}
		if (!this.krj)
		{
			return;
		}
		if (this.krk == null)
		{
			this.krk = new SteamAPIWarningMessageHook_t(SteamManager.dsj);
			SteamClient.SetWarningMessageHook(this.krk);
		}
	}

	// Token: 0x06002252 RID: 8786 RVA: 0x00117ABE File Offset: 0x00115CBE
	protected virtual void jcd()
	{
		if (SteamManager.kri != this)
		{
			return;
		}
		SteamManager.kri = null;
		if (!this.krj)
		{
			return;
		}
		SteamAPI.Shutdown();
	}

	// Token: 0x06002253 RID: 8787 RVA: 0x00117ABE File Offset: 0x00115CBE
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected virtual void OnDestroy()
	{
		if (SteamManager.kri != this)
		{
			return;
		}
		SteamManager.kri = null;
		if (!this.krj)
		{
			return;
		}
		SteamAPI.Shutdown();
	}

	// Token: 0x06002254 RID: 8788 RVA: 0x00117A56 File Offset: 0x00115C56
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void bpo()
	{
		SteamManager.krh = false;
		SteamManager.kri = null;
	}

	// Token: 0x06002255 RID: 8789 RVA: 0x00117AE4 File Offset: 0x00115CE4
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected virtual void Awake()
	{
		if (SteamManager.kri != null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		SteamManager.kri = this;
		if (SteamManager.krh)
		{
			throw new Exception(a.ros());
		}
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		if (!Packsize.Test())
		{
			Debug.LogError(a.rot(), this);
		}
		if (!DllCheck.Test())
		{
			Debug.LogError(a.rou(), this);
		}
		try
		{
			if (SteamAPI.RestartAppIfNecessary(AppId_t.Invalid))
			{
				Debug.Log(a.rov());
				Application.Quit();
				return;
			}
		}
		catch (DllNotFoundException ex)
		{
			string text = a.row();
			DllNotFoundException ex2 = ex;
			Debug.LogError(text + ((ex2 != null) ? ex2.ToString() : null), this);
			Application.Quit();
			return;
		}
		this.krj = SteamAPI.Init();
		if (!this.krj)
		{
			Debug.LogError(a.rox(), this);
			return;
		}
		SteamManager.krh = true;
	}

	// Token: 0x06002256 RID: 8790 RVA: 0x00117BCC File Offset: 0x00115DCC
	protected virtual void bbi()
	{
		if (SteamManager.kri != null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		SteamManager.kri = this;
		if (SteamManager.krh)
		{
			throw new Exception(a.roy());
		}
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		if (!Packsize.Test())
		{
			Debug.LogError(a.roz(), this);
		}
		if (!DllCheck.Test())
		{
			Debug.LogError(a.rpa(), this);
		}
		try
		{
			if (SteamAPI.RestartAppIfNecessary(AppId_t.Invalid))
			{
				Debug.Log(a.rpb());
				Application.Quit();
				return;
			}
		}
		catch (DllNotFoundException ex)
		{
			string text = a.rpc();
			DllNotFoundException ex2 = ex;
			Debug.LogError(text + ((ex2 != null) ? ex2.ToString() : null), this);
			Application.Quit();
			return;
		}
		this.krj = SteamAPI.Init();
		if (!this.krj)
		{
			Debug.LogError(a.rpd(), this);
			return;
		}
		SteamManager.krh = true;
	}

	// Token: 0x06002258 RID: 8792 RVA: 0x00117A56 File Offset: 0x00115C56
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void jd()
	{
		SteamManager.krh = false;
		SteamManager.kri = null;
	}

	// Token: 0x06002259 RID: 8793 RVA: 0x00117CB4 File Offset: 0x00115EB4
	[MonoPInvokeCallback(typeof(SteamAPIWarningMessageHook_t))]
	protected static void cqh(int a, StringBuilder b)
	{
		Debug.LogWarning(b);
	}

	// Token: 0x170000F0 RID: 240
	// (get) Token: 0x0600225A RID: 8794 RVA: 0x00117CBC File Offset: 0x00115EBC
	protected static SteamManager nxb
	{
		get
		{
			if (SteamManager.kri == null)
			{
				return new GameObject(a.rpe()).AddComponent<SteamManager>();
			}
			return SteamManager.kri;
		}
	}

	// Token: 0x0600225B RID: 8795 RVA: 0x00117CE0 File Offset: 0x00115EE0
	protected static SteamManager kdj()
	{
		if (SteamManager.kri == null)
		{
			return new GameObject(a.rpf()).AddComponent<SteamManager>();
		}
		return SteamManager.kri;
	}

	// Token: 0x0600225C RID: 8796 RVA: 0x00117D04 File Offset: 0x00115F04
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected virtual void OnEnable()
	{
		if (SteamManager.kri == null)
		{
			SteamManager.kri = this;
		}
		if (!this.krj)
		{
			return;
		}
		if (this.krk == null)
		{
			this.krk = new SteamAPIWarningMessageHook_t(SteamManager.dsj);
			SteamClient.SetWarningMessageHook(this.krk);
		}
	}

	// Token: 0x0600225D RID: 8797 RVA: 0x00117CB4 File Offset: 0x00115EB4
	[MonoPInvokeCallback(typeof(SteamAPIWarningMessageHook_t))]
	protected static void mxo(int a, StringBuilder b)
	{
		Debug.LogWarning(b);
	}

	// Token: 0x0600225E RID: 8798 RVA: 0x00117A56 File Offset: 0x00115C56
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void gqs()
	{
		SteamManager.krh = false;
		SteamManager.kri = null;
	}

	// Token: 0x0600225F RID: 8799 RVA: 0x00117D52 File Offset: 0x00115F52
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected virtual void Update()
	{
		if (!this.krj)
		{
			return;
		}
		SteamAPI.RunCallbacks();
	}

	// Token: 0x06002260 RID: 8800 RVA: 0x00117D64 File Offset: 0x00115F64
	protected virtual void hyl()
	{
		if (SteamManager.kri == null)
		{
			SteamManager.kri = this;
		}
		if (!this.krj)
		{
			return;
		}
		if (this.krk == null)
		{
			this.krk = new SteamAPIWarningMessageHook_t(SteamManager.dsj);
			SteamClient.SetWarningMessageHook(this.krk);
		}
	}

	// Token: 0x06002261 RID: 8801 RVA: 0x00117DB2 File Offset: 0x00115FB2
	protected static SteamManager chh()
	{
		if (SteamManager.kri == null)
		{
			return new GameObject(a.rpg()).AddComponent<SteamManager>();
		}
		return SteamManager.kri;
	}

	// Token: 0x06002262 RID: 8802 RVA: 0x00117CB4 File Offset: 0x00115EB4
	[MonoPInvokeCallback(typeof(SteamAPIWarningMessageHook_t))]
	protected static void dsj(int a, StringBuilder b)
	{
		Debug.LogWarning(b);
	}

	// Token: 0x06002263 RID: 8803 RVA: 0x00117DD8 File Offset: 0x00115FD8
	protected virtual void lbt()
	{
		if (SteamManager.kri == null)
		{
			SteamManager.kri = this;
		}
		if (!this.krj)
		{
			return;
		}
		if (this.krk == null)
		{
			this.krk = new SteamAPIWarningMessageHook_t(SteamManager.dsj);
			SteamClient.SetWarningMessageHook(this.krk);
		}
	}

	// Token: 0x06002264 RID: 8804 RVA: 0x00117CB4 File Offset: 0x00115EB4
	[MonoPInvokeCallback(typeof(SteamAPIWarningMessageHook_t))]
	protected static void koo(int a, StringBuilder b)
	{
		Debug.LogWarning(b);
	}

	// Token: 0x06002265 RID: 8805 RVA: 0x00117E28 File Offset: 0x00116028
	protected virtual void fyw()
	{
		if (SteamManager.kri == null)
		{
			SteamManager.kri = this;
		}
		if (!this.krj)
		{
			return;
		}
		if (this.krk == null)
		{
			this.krk = new SteamAPIWarningMessageHook_t(SteamManager.dsj);
			SteamClient.SetWarningMessageHook(this.krk);
		}
	}

	// Token: 0x06002266 RID: 8806 RVA: 0x00117D52 File Offset: 0x00115F52
	protected virtual void hna()
	{
		if (!this.krj)
		{
			return;
		}
		SteamAPI.RunCallbacks();
	}

	// Token: 0x06002267 RID: 8807 RVA: 0x00117CB4 File Offset: 0x00115EB4
	[MonoPInvokeCallback(typeof(SteamAPIWarningMessageHook_t))]
	protected static void jrq(int a, StringBuilder b)
	{
		Debug.LogWarning(b);
	}

	// Token: 0x040009A5 RID: 2469
	protected static bool krh;

	// Token: 0x040009A6 RID: 2470
	protected static SteamManager kri;

	// Token: 0x040009A7 RID: 2471
	protected bool krj;

	// Token: 0x040009A8 RID: 2472
	protected SteamAPIWarningMessageHook_t krk;
}
