using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000101 RID: 257
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class FriendshipMng : MonoBehaviour
{
	// Token: 0x0600133F RID: 4927 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void mrh()
	{
	}

	// Token: 0x06001340 RID: 4928 RVA: 0x000AEB31 File Offset: 0x000ACD31
	private string cxd(string a, string b)
	{
		return new string(new HashSet<char>(a + b).ToArray<char>());
	}

	// Token: 0x06001341 RID: 4929 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void hjj()
	{
	}

	// Token: 0x06001342 RID: 4930 RVA: 0x000AEB49 File Offset: 0x000ACD49
	[CompilerGenerated]
	public static FriendshipMng mrw()
	{
		return FriendshipMng.<kdz>k__BackingField;
	}

	// Token: 0x06001343 RID: 4931 RVA: 0x000AEB50 File Offset: 0x000ACD50
	public GameObject cgw(EggUnit a, Vector3 b)
	{
		string egg_gene = a.egg_gene;
		Debug.Log(a.igv() + egg_gene);
		string text = a.s();
		if (egg_gene.Contains(a.cvr()) || egg_gene.Contains(a.dsg()))
		{
			text = a.igw();
		}
		else if (egg_gene.Length == 1)
		{
			text = a.gwo();
		}
		else if (egg_gene.Length > 1 && egg_gene.Length < 4)
		{
			text = a.igx();
		}
		else if (egg_gene.Length >= 4)
		{
			text = a.igy();
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(ju.fxh(text).ltq));
		gameObject.GetComponent<EggManager>().init(text, a.parent1_gene, a.parent2_gene, a.egg_gene, a.parent1_quality, a.parent2_quality, a.parent1_age, a.parent2_age, a.is_parent1_rare, a.is_parent2_rare);
		gameObject.transform.SetParent(MainController.kfg.GameScene.transform.Find(a.tj()));
		gameObject.transform.position = b;
		TownMng.kli.eggs.Add(gameObject);
		TownMng.kli.daj(gameObject);
		return gameObject;
	}

	// Token: 0x06001344 RID: 4932 RVA: 0x000AEB31 File Offset: 0x000ACD31
	private string bjr(string a, string b)
	{
		return new string(new HashSet<char>(a + b).ToArray<char>());
	}

	// Token: 0x06001345 RID: 4933 RVA: 0x000AEC7C File Offset: 0x000ACE7C
	[CompilerGenerated]
	private static void hdl(FriendshipMng a)
	{
		FriendshipMng.<kdz>k__BackingField = a;
	}

	// Token: 0x06001346 RID: 4934 RVA: 0x000AEC84 File Offset: 0x000ACE84
	public GameObject cgv(string a, string b, string c, string d, Vector3 e, float f, float g, bool h, bool i)
	{
		string text = this.cgu(a, b);
		Debug.Log(a.igv() + text);
		string text2 = a.s();
		if (text.Contains(a.cvr()) || text.Contains(a.dsg()))
		{
			text2 = a.igw();
		}
		else if (text.Length == 1)
		{
			text2 = a.gwo();
		}
		else if (text.Length > 1 && text.Length < 4)
		{
			text2 = a.igx();
		}
		else if (text.Length >= 4)
		{
			text2 = a.igy();
		}
		Debug.Log(a.igz() + text2);
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(ju.fxh(text2).ltq));
		gameObject.GetComponent<EggManager>().init(text2, a, b, text, c, d, f, g, h, i);
		gameObject.transform.SetParent(MainController.kfg.GameScene.transform.Find(a.tj()));
		gameObject.transform.position = e;
		TownMng.kli.eggs.Add(gameObject);
		TownMng.kli.daj(gameObject);
		return gameObject;
	}

	// Token: 0x06001347 RID: 4935 RVA: 0x000AEDA8 File Offset: 0x000ACFA8
	public GameObject gdb(string a, string b, string c, string d, Vector3 e, float f, float g, bool h, bool i)
	{
		string text = this.cgu(a, b);
		Debug.Log(a.iha() + text);
		string text2 = a.ihb();
		if (text.Contains(a.ihc()) || text.Contains(a.ihd()))
		{
			text2 = a.ihe();
		}
		else if (text.Length == 1)
		{
			text2 = a.ihf();
		}
		else if (text.Length > 1 && text.Length < 4)
		{
			text2 = a.ihg();
		}
		else if (text.Length >= 4)
		{
			text2 = a.ihh();
		}
		Debug.Log(a.ihi() + text2);
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(ju.fxh(text2).ltq));
		gameObject.GetComponent<EggManager>().init(text2, a, b, text, c, d, f, g, h, i);
		gameObject.transform.SetParent(MainController.kfg.GameScene.transform.Find(a.ihj()));
		gameObject.transform.position = e;
		TownMng.kli.eggs.Add(gameObject);
		TownMng.kli.daj(gameObject);
		return gameObject;
	}

	// Token: 0x06001348 RID: 4936 RVA: 0x000AEECB File Offset: 0x000AD0CB
	public void cgs()
	{
		this.friendships.Clear();
	}

	// Token: 0x0600134A RID: 4938 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void cdg()
	{
	}

	// Token: 0x0600134B RID: 4939 RVA: 0x000AEB49 File Offset: 0x000ACD49
	[CompilerGenerated]
	public static FriendshipMng dmq()
	{
		return FriendshipMng.<kdz>k__BackingField;
	}

	// Token: 0x0600134C RID: 4940 RVA: 0x000AEEEB File Offset: 0x000AD0EB
	private bool cgt(string a, string b)
	{
		return MainController.kfg.teamManager.ctn(a, b);
	}

	// Token: 0x0600134D RID: 4941 RVA: 0x000AEB49 File Offset: 0x000ACD49
	[CompilerGenerated]
	public static FriendshipMng nme()
	{
		return FriendshipMng.<kdz>k__BackingField;
	}

	// Token: 0x0600134E RID: 4942 RVA: 0x000AEB31 File Offset: 0x000ACD31
	private string cgu(string a, string b)
	{
		return new string(new HashSet<char>(a + b).ToArray<char>());
	}

	// Token: 0x0600134F RID: 4943 RVA: 0x000AEF00 File Offset: 0x000AD100
	public GameObject eas(EggUnit a, Vector3 b)
	{
		string egg_gene = a.egg_gene;
		Debug.Log(a.ihk() + egg_gene);
		string text = a.ihl();
		if (egg_gene.Contains(a.ihm()) || egg_gene.Contains(a.ihn()))
		{
			text = a.iho();
		}
		else if (egg_gene.Length == 1)
		{
			text = a.ihp();
		}
		else if (egg_gene.Length > 1 && egg_gene.Length < 4)
		{
			text = a.ihq();
		}
		else if (egg_gene.Length >= 4)
		{
			text = a.ihr();
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(ju.fxh(text).ltq));
		gameObject.GetComponent<EggManager>().init(text, a.parent1_gene, a.parent2_gene, a.egg_gene, a.parent1_quality, a.parent2_quality, a.parent1_age, a.parent2_age, a.is_parent1_rare, a.is_parent2_rare);
		gameObject.transform.SetParent(MainController.kfg.GameScene.transform.Find(a.ihs()));
		gameObject.transform.position = b;
		TownMng.kli.eggs.Add(gameObject);
		TownMng.kli.daj(gameObject);
		return gameObject;
	}

	// Token: 0x06001350 RID: 4944 RVA: 0x000AF02C File Offset: 0x000AD22C
	public GameObject mri(string a, string b, string c, string d, Vector3 e, float f, float g, bool h, bool i)
	{
		string text = this.cgu(a, b);
		Debug.Log(a.iht() + text);
		string text2 = a.ihu();
		if (text.Contains(a.ihv()) || text.Contains(a.ihw()))
		{
			text2 = a.ihx();
		}
		else if (text.Length == 1)
		{
			text2 = a.ihy();
		}
		else if (text.Length > 1 && text.Length < 4)
		{
			text2 = a.ihz();
		}
		else if (text.Length >= 4)
		{
			text2 = a.iia();
		}
		Debug.Log(a.iib() + text2);
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(ju.fxh(text2).ltq));
		gameObject.GetComponent<EggManager>().init(text2, a, b, text, c, d, f, g, h, i);
		gameObject.transform.SetParent(MainController.kfg.GameScene.transform.Find(a.iic()));
		gameObject.transform.position = e;
		TownMng.kli.eggs.Add(gameObject);
		TownMng.kli.daj(gameObject);
		return gameObject;
	}

	// Token: 0x06001351 RID: 4945 RVA: 0x000AEEEB File Offset: 0x000AD0EB
	private bool yy(string a, string b)
	{
		return MainController.kfg.teamManager.ctn(a, b);
	}

	// Token: 0x17000086 RID: 134
	// (get) Token: 0x06001352 RID: 4946 RVA: 0x000AEB49 File Offset: 0x000ACD49
	// (set) Token: 0x06001359 RID: 4953 RVA: 0x000AEC7C File Offset: 0x000ACE7C
	public static FriendshipMng kdz { get; private set; }

	// Token: 0x06001353 RID: 4947 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	// Token: 0x06001354 RID: 4948 RVA: 0x000AEB49 File Offset: 0x000ACD49
	[CompilerGenerated]
	public static FriendshipMng kzc()
	{
		return FriendshipMng.<kdz>k__BackingField;
	}

	// Token: 0x06001355 RID: 4949 RVA: 0x000AEC7C File Offset: 0x000ACE7C
	[CompilerGenerated]
	private static void ojk(FriendshipMng a)
	{
		FriendshipMng.<kdz>k__BackingField = a;
	}

	// Token: 0x06001356 RID: 4950 RVA: 0x000AF150 File Offset: 0x000AD350
	public GameObject osk(EggUnit a, Vector3 b)
	{
		string egg_gene = a.egg_gene;
		Debug.Log(a.iid() + egg_gene);
		string text = a.iie();
		if (egg_gene.Contains(a.iif()) || egg_gene.Contains(a.iig()))
		{
			text = a.iih();
		}
		else if (egg_gene.Length == 1)
		{
			text = a.iii();
		}
		else if (egg_gene.Length > 1 && egg_gene.Length < 4)
		{
			text = a.iij();
		}
		else if (egg_gene.Length >= 4)
		{
			text = a.iik();
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(ju.fxh(text).ltq));
		gameObject.GetComponent<EggManager>().init(text, a.parent1_gene, a.parent2_gene, a.egg_gene, a.parent1_quality, a.parent2_quality, a.parent1_age, a.parent2_age, a.is_parent1_rare, a.is_parent2_rare);
		gameObject.transform.SetParent(MainController.kfg.GameScene.transform.Find(a.iil()));
		gameObject.transform.position = b;
		TownMng.kli.eggs.Add(gameObject);
		TownMng.kli.daj(gameObject);
		return gameObject;
	}

	// Token: 0x06001357 RID: 4951 RVA: 0x000AF27C File Offset: 0x000AD47C
	public GameObject fpx(EggUnit a, Vector3 b)
	{
		string egg_gene = a.egg_gene;
		Debug.Log(a.iim() + egg_gene);
		string text = a.iin();
		if (egg_gene.Contains(a.iio()) || egg_gene.Contains(a.iip()))
		{
			text = a.iiq();
		}
		else if (egg_gene.Length == 1)
		{
			text = a.iir();
		}
		else if (egg_gene.Length > 1 && egg_gene.Length < 4)
		{
			text = a.iis();
		}
		else if (egg_gene.Length >= 4)
		{
			text = a.iit();
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(ju.fxh(text).ltq));
		gameObject.GetComponent<EggManager>().init(text, a.parent1_gene, a.parent2_gene, a.egg_gene, a.parent1_quality, a.parent2_quality, a.parent1_age, a.parent2_age, a.is_parent1_rare, a.is_parent2_rare);
		gameObject.transform.SetParent(MainController.kfg.GameScene.transform.Find(a.iiu()));
		gameObject.transform.position = b;
		TownMng.kli.eggs.Add(gameObject);
		TownMng.kli.daj(gameObject);
		return gameObject;
	}

	// Token: 0x06001358 RID: 4952 RVA: 0x000AF3A8 File Offset: 0x000AD5A8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (FriendshipMng.kdz == null)
		{
			FriendshipMng.kdz = this;
			return;
		}
		Debug.Log(a.iiv());
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x040005C9 RID: 1481
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<FriendshipMng.FriendshipData> friendships = new List<FriendshipMng.FriendshipData>();

	// Token: 0x040005CA RID: 1482
	private const float kea = 1f;

	// Token: 0x040005CB RID: 1483
	private const float keb = 0.5f;

	// Token: 0x040005CC RID: 1484
	private const float kec = 100f;

	// Token: 0x040005CD RID: 1485
	private const float ked = 0f;

	// Token: 0x02000102 RID: 258
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[Serializable]
	public class FriendshipData
	{
		// Token: 0x0600135A RID: 4954 RVA: 0x000AF3D3 File Offset: 0x000AD5D3
		public FriendshipData(string h1, string h2, float value = 0f)
		{
			this.hero1Guid = h1;
			this.hero2Guid = h2;
			this.friendshipValue = value;
		}

		// Token: 0x040005CE RID: 1486
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string hero1Guid;

		// Token: 0x040005CF RID: 1487
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string hero2Guid;

		// Token: 0x040005D0 RID: 1488
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public float friendshipValue;
	}
}
