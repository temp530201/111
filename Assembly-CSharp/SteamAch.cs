using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using Steamworks;
using UnityEngine;

// Token: 0x0200019A RID: 410
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class SteamAch : MonoBehaviour
{
	// Token: 0x0600201A RID: 8218 RVA: 0x00109E4C File Offset: 0x0010804C
	private void dmh(UserStatsReceived_t a)
	{
		if (a.m_eResult == EResult.k_EResultOK)
		{
			this.kqm = true;
			Debug.Log(a.otj());
		}
	}

	// Token: 0x0600201B RID: 8219 RVA: 0x00109E68 File Offset: 0x00108068
	private void td()
	{
		SteamAch.Instance = this;
	}

	// Token: 0x0600201C RID: 8220 RVA: 0x00109E70 File Offset: 0x00108070
	public void dmi(string a)
	{
		if (!SteamManager.nxc)
		{
			return;
		}
		bool flag = false;
		SteamUserStats.GetAchievement(a, out flag);
		if (flag)
		{
			Debug.Log(a.otk() + a + a.otl());
			return;
		}
		if (SteamUserStats.SetAchievement(a))
		{
			Debug.Log(a.otk() + a + a.otm());
			if (SteamUserStats.StoreStats())
			{
				Debug.Log(a.otk() + a + a.otn());
			}
		}
	}

	// Token: 0x0600201E RID: 8222 RVA: 0x00109EE2 File Offset: 0x001080E2
	public void gzb(string a)
	{
		if (!SteamManager.nxc)
		{
			return;
		}
		if (SteamUserStats.ClearAchievement(a))
		{
			Debug.Log(a.oto() + a + a.otp());
		}
	}

	// Token: 0x0600201F RID: 8223 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void jls()
	{
	}

	// Token: 0x06002020 RID: 8224 RVA: 0x00109F09 File Offset: 0x00108109
	private void izf(UserStatsReceived_t a)
	{
		if (a.m_eResult == EResult.k_EResultOK)
		{
			this.kqm = true;
			Debug.Log(a.otq());
		}
	}

	// Token: 0x06002021 RID: 8225 RVA: 0x00109F28 File Offset: 0x00108128
	public void bgy(string a)
	{
		if (!SteamManager.nxc)
		{
			return;
		}
		bool flag = false;
		SteamUserStats.GetAchievement(a, out flag);
		if (flag)
		{
			Debug.Log(a.otr() + a + a.ots());
			return;
		}
		if (SteamUserStats.SetAchievement(a))
		{
			Debug.Log(a.ott() + a + a.otu());
			if (SteamUserStats.StoreStats())
			{
				Debug.Log(a.otv() + a + a.otw());
			}
		}
	}

	// Token: 0x06002022 RID: 8226 RVA: 0x00109F9A File Offset: 0x0010819A
	private IEnumerator dmg()
	{
		yield return null;
		yield return new WaitForSeconds(0.5f);
		Debug.Log(string.Format(a.ote(), SteamManager.nxc));
		if (!SteamManager.nxc)
		{
			Debug.LogError(a.otf());
			base.enabled = false;
			yield break;
		}
		Debug.Log(a.otg());
		try
		{
			CSteamID steamID = SteamUser.GetSteamID();
			Debug.Log(string.Format(a.oth(), steamID));
			if (steamID == CSteamID.Nil || steamID.m_SteamID == 0UL)
			{
				base.enabled = false;
				yield break;
			}
			yield break;
		}
		catch (Exception ex)
		{
			Debug.LogError(a.oti() + ex.GetType().Name);
			base.enabled = false;
			yield break;
		}
		yield break;
	}

	// Token: 0x06002023 RID: 8227 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	// Token: 0x06002024 RID: 8228 RVA: 0x00109FA9 File Offset: 0x001081A9
	private void osk(UserStatsReceived_t a)
	{
		if (a.m_eResult == EResult.k_EResultOK)
		{
			this.kqm = true;
			Debug.Log(a.otx());
		}
	}

	// Token: 0x06002025 RID: 8229 RVA: 0x00109FC5 File Offset: 0x001081C5
	private void ntk(UserStatsReceived_t a)
	{
		if (a.m_eResult == EResult.k_EResultOK)
		{
			this.kqm = true;
			Debug.Log(a.oty());
		}
	}

	// Token: 0x06002026 RID: 8230 RVA: 0x00109FE4 File Offset: 0x001081E4
	public void hpp(string a)
	{
		if (!SteamManager.nxc)
		{
			return;
		}
		bool flag = false;
		SteamUserStats.GetAchievement(a, out flag);
		if (flag)
		{
			Debug.Log(a.otz() + a + a.oua());
			return;
		}
		if (SteamUserStats.SetAchievement(a))
		{
			Debug.Log(a.oub() + a + a.ouc());
			if (SteamUserStats.StoreStats())
			{
				Debug.Log(a.oud() + a + a.oue());
			}
		}
	}

	// Token: 0x06002027 RID: 8231 RVA: 0x0010A056 File Offset: 0x00108256
	public void odv(string a)
	{
		if (!SteamManager.nxc)
		{
			return;
		}
		if (SteamUserStats.ClearAchievement(a))
		{
			Debug.Log(a.ouf() + a + a.oug());
		}
	}

	// Token: 0x06002028 RID: 8232 RVA: 0x0010A07D File Offset: 0x0010827D
	public void dmj(string a)
	{
		if (!SteamManager.nxc)
		{
			return;
		}
		if (SteamUserStats.ClearAchievement(a))
		{
			Debug.Log(a.otk() + a + a.ouh());
		}
	}

	// Token: 0x06002029 RID: 8233 RVA: 0x00109E68 File Offset: 0x00108068
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		SteamAch.Instance = this;
	}

	// Token: 0x0600202A RID: 8234 RVA: 0x0010A0A4 File Offset: 0x001082A4
	public void fin(string a)
	{
		if (!SteamManager.nxc)
		{
			return;
		}
		bool flag = false;
		SteamUserStats.GetAchievement(a, out flag);
		if (flag)
		{
			Debug.Log(a.oui() + a + a.ouj());
			return;
		}
		if (SteamUserStats.SetAchievement(a))
		{
			Debug.Log(a.ouk() + a + a.oul());
			if (SteamUserStats.StoreStats())
			{
				Debug.Log(a.oum() + a + a.oun());
			}
		}
	}

	// Token: 0x0600202B RID: 8235 RVA: 0x00109E68 File Offset: 0x00108068
	private void ind()
	{
		SteamAch.Instance = this;
	}

	// Token: 0x0600202C RID: 8236 RVA: 0x0010A116 File Offset: 0x00108316
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		base.StartCoroutine(this.dmg());
	}

	// Token: 0x0600202D RID: 8237 RVA: 0x0010A125 File Offset: 0x00108325
	public void ecb(string a)
	{
		if (!SteamManager.nxc)
		{
			return;
		}
		if (SteamUserStats.ClearAchievement(a))
		{
			Debug.Log(a.ouo() + a + a.oup());
		}
	}

	// Token: 0x0600202E RID: 8238 RVA: 0x0010A14C File Offset: 0x0010834C
	private void bix(UserStatsReceived_t a)
	{
		if (a.m_eResult == EResult.k_EResultOK)
		{
			this.kqm = true;
			Debug.Log(a.ouq());
		}
	}

	// Token: 0x0600202F RID: 8239 RVA: 0x0010A168 File Offset: 0x00108368
	public void iwb(string a)
	{
		if (!SteamManager.nxc)
		{
			return;
		}
		if (SteamUserStats.ClearAchievement(a))
		{
			Debug.Log(a.our() + a + a.ous());
		}
	}

	// Token: 0x04000982 RID: 2434
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static SteamAch Instance;

	// Token: 0x04000983 RID: 2435
	private bool kqm;

	// Token: 0x04000984 RID: 2436
	private Callback<UserStatsReceived_t> kqn;
}
