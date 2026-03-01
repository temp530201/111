using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000104 RID: 260
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class GameDataMng : MonoBehaviour
{
	// Token: 0x06001387 RID: 4999 RVA: 0x000B0ED8 File Offset: 0x000AF0D8
	[CompilerGenerated]
	private static void hhg(GameDataMng a)
	{
		GameDataMng.<kei>k__BackingField = a;
	}

	// Token: 0x17000088 RID: 136
	// (get) Token: 0x06001388 RID: 5000 RVA: 0x000B0EE0 File Offset: 0x000AF0E0
	// (set) Token: 0x06001390 RID: 5008 RVA: 0x000B0ED8 File Offset: 0x000AF0D8
	public static GameDataMng kei { get; private set; }

	// Token: 0x06001389 RID: 5001 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void fzj()
	{
	}

	// Token: 0x0600138A RID: 5002 RVA: 0x000B0ED8 File Offset: 0x000AF0D8
	[CompilerGenerated]
	private static void kfe(GameDataMng a)
	{
		GameDataMng.<kei>k__BackingField = a;
	}

	// Token: 0x0600138C RID: 5004 RVA: 0x000B0EE0 File Offset: 0x000AF0E0
	[CompilerGenerated]
	public static GameDataMng nzh()
	{
		return GameDataMng.<kei>k__BackingField;
	}

	// Token: 0x0600138D RID: 5005 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	// Token: 0x0600138E RID: 5006 RVA: 0x000B0ED8 File Offset: 0x000AF0D8
	[CompilerGenerated]
	private static void gou(GameDataMng a)
	{
		GameDataMng.<kei>k__BackingField = a;
	}

	// Token: 0x0600138F RID: 5007 RVA: 0x000B0EE8 File Offset: 0x000AF0E8
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void init()
	{
		if (MainController.kfg.saveManager.dlm())
		{
			TownMng.kli.AddCoin(300);
			TownMng.kli.AddHonor(10);
			TownMng.kli.czd(a.bbz(), a.bbz(), a.biu());
			TownMng.kli.nvq[a.glc()] = new List<bool> { false, false };
			TownMng.kli.dbm(true);
			return;
		}
		Debug.Log(a.isw());
		TownMng.kli.dbm(false);
		TownMng.kli.nvq[a.glc()] = new List<bool> { false, false };
	}
}
