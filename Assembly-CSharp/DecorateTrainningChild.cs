using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000CA RID: 202
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DecorateTrainningChild : DecorateController
{
	// Token: 0x06000F87 RID: 3975 RVA: 0x000957DC File Offset: 0x000939DC
	public override void bux(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		Debug.Log(a.gqq());
	}

	// Token: 0x06000F88 RID: 3976 RVA: 0x000957F0 File Offset: 0x000939F0
	public virtual void nmx()
	{
		TownMng.kli.isTrainningChild = true;
		Debug.Log(a.gqr());
	}

	// Token: 0x06000F89 RID: 3977 RVA: 0x00095807 File Offset: 0x00093A07
	public override void bvd()
	{
		TownMng.kli.isTrainningChild = true;
		Debug.Log(a.gqs());
	}

	// Token: 0x06000F8A RID: 3978 RVA: 0x00095820 File Offset: 0x00093A20
	public float kxd()
	{
		string text = this.data.clw()[1];
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError(a.gqt());
			return -491f;
		}
		return float.Parse(text);
	}

	// Token: 0x06000F8B RID: 3979 RVA: 0x00089EBB File Offset: 0x000880BB
	public virtual void nby()
	{
		this.bve();
		base.RecycleBuilding();
	}

	// Token: 0x06000F8C RID: 3980 RVA: 0x00089EBB File Offset: 0x000880BB
	public virtual void hbk()
	{
		this.bve();
		base.RecycleBuilding();
	}

	// Token: 0x06000F8D RID: 3981 RVA: 0x00089A50 File Offset: 0x00087C50
	public virtual void mdm()
	{
		base.Update();
	}

	// Token: 0x06000F8E RID: 3982 RVA: 0x00095859 File Offset: 0x00093A59
	public override void bve()
	{
		TownMng.kli.isTrainningChild = false;
		Debug.Log(a.gqu());
	}

	// Token: 0x1700006F RID: 111
	// (get) Token: 0x06000F8F RID: 3983 RVA: 0x00095870 File Offset: 0x00093A70
	public float nsx
	{
		get
		{
			string text = this.data.clw()[1];
			if (string.IsNullOrEmpty(text))
			{
				Debug.LogError(a.gqv());
				return 1f;
			}
			return float.Parse(text);
		}
	}

	// Token: 0x06000F90 RID: 3984 RVA: 0x00089EBB File Offset: 0x000880BB
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public override void RecycleBuilding()
	{
		this.bve();
		base.RecycleBuilding();
	}

	// Token: 0x06000F91 RID: 3985 RVA: 0x000958A9 File Offset: 0x00093AA9
	public virtual void iyo()
	{
		TownMng.kli.isTrainningChild = true;
		Debug.Log(a.gqw());
	}

	// Token: 0x06000F92 RID: 3986 RVA: 0x000958C0 File Offset: 0x00093AC0
	public virtual void hmu()
	{
		TownMng.kli.isTrainningChild = true;
		Debug.Log(a.gqx());
	}

	// Token: 0x06000F93 RID: 3987 RVA: 0x000958D8 File Offset: 0x00093AD8
	public float ktq()
	{
		string text = this.data.clw()[1];
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError(a.gqy());
			return 998f;
		}
		return float.Parse(text);
	}

	// Token: 0x06000F94 RID: 3988 RVA: 0x00095911 File Offset: 0x00093B11
	public virtual void hkx()
	{
		TownMng.kli.isTrainningChild = true;
		Debug.Log(a.gqz());
	}

	// Token: 0x06000F95 RID: 3989 RVA: 0x00095928 File Offset: 0x00093B28
	public virtual void ifl()
	{
		TownMng.kli.isTrainningChild = false;
		Debug.Log(a.gra());
	}

	// Token: 0x06000F96 RID: 3990 RVA: 0x00089A50 File Offset: 0x00087C50
	public virtual void bnp()
	{
		base.Update();
	}

	// Token: 0x06000F98 RID: 3992 RVA: 0x00089A50 File Offset: 0x00087C50
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public override void Update()
	{
		base.Update();
	}
}
