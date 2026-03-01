using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000BA RID: 186
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DecorateEggKing : DecorateController
{
	// Token: 0x06000E01 RID: 3585 RVA: 0x0008DAFD File Offset: 0x0008BCFD
	public override void bve()
	{
		TownMng.kli.isThirdTierUnlock = false;
		Debug.Log(a.gfr());
	}

	// Token: 0x06000E02 RID: 3586 RVA: 0x0008DB14 File Offset: 0x0008BD14
	public override void bux(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		Debug.Log(a.gfs());
	}

	// Token: 0x06000E03 RID: 3587 RVA: 0x00089A50 File Offset: 0x00087C50
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public override void Update()
	{
		base.Update();
	}

	// Token: 0x06000E04 RID: 3588 RVA: 0x0008DB28 File Offset: 0x0008BD28
	public virtual void kpj()
	{
		TownMng.kli.isThirdTierUnlock = false;
		Debug.Log(a.gft());
	}

	// Token: 0x06000E05 RID: 3589 RVA: 0x0008DB3F File Offset: 0x0008BD3F
	public virtual void lhp()
	{
		base.bvo();
		SteamAchievementMng.Instance.dnn();
	}

	// Token: 0x06000E06 RID: 3590 RVA: 0x0008DB3F File Offset: 0x0008BD3F
	public virtual void nzf()
	{
		base.bvo();
		SteamAchievementMng.Instance.dnn();
	}

	// Token: 0x06000E07 RID: 3591 RVA: 0x0008DB3F File Offset: 0x0008BD3F
	public override void bvo()
	{
		base.bvo();
		SteamAchievementMng.Instance.dnn();
	}

	// Token: 0x06000E08 RID: 3592 RVA: 0x0008DB51 File Offset: 0x0008BD51
	public override void bvd()
	{
		TownMng.kli.isThirdTierUnlock = true;
		Debug.Log(a.gfu());
	}

	// Token: 0x06000E09 RID: 3593 RVA: 0x0008DB68 File Offset: 0x0008BD68
	public virtual void gjf(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		Debug.Log(a.gfv());
	}

	// Token: 0x06000E0A RID: 3594 RVA: 0x0008DB7C File Offset: 0x0008BD7C
	public virtual void kkh()
	{
		TownMng.kli.isThirdTierUnlock = false;
		Debug.Log(a.gfw());
	}

	// Token: 0x06000E0B RID: 3595 RVA: 0x00089A50 File Offset: 0x00087C50
	public virtual void cri()
	{
		base.Update();
	}

	// Token: 0x06000E0C RID: 3596 RVA: 0x00089A50 File Offset: 0x00087C50
	public virtual void py()
	{
		base.Update();
	}

	// Token: 0x06000E0D RID: 3597 RVA: 0x0008DB93 File Offset: 0x0008BD93
	public virtual void dlk()
	{
		TownMng.kli.isThirdTierUnlock = true;
		Debug.Log(a.gfx());
	}

	// Token: 0x1700005A RID: 90
	// (get) Token: 0x06000E0F RID: 3599 RVA: 0x0008DBAC File Offset: 0x0008BDAC
	public float nsc
	{
		get
		{
			string text = this.data.clw()[1];
			if (string.IsNullOrEmpty(text))
			{
				Debug.LogError(a.gfy());
				return 1f;
			}
			return 1f + float.Parse(text) / 100f;
		}
	}

	// Token: 0x06000E10 RID: 3600 RVA: 0x00089A50 File Offset: 0x00087C50
	public virtual void mbh()
	{
		base.Update();
	}

	// Token: 0x06000E11 RID: 3601 RVA: 0x0008DBF1 File Offset: 0x0008BDF1
	public virtual void gmz()
	{
		TownMng.kli.isThirdTierUnlock = true;
		Debug.Log(a.gfz());
	}

	// Token: 0x06000E12 RID: 3602 RVA: 0x00089EBB File Offset: 0x000880BB
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public override void RecycleBuilding()
	{
		this.bve();
		base.RecycleBuilding();
	}
}
