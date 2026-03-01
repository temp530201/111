using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000259 RID: 601
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class UIRaycastOptimizer : MonoBehaviour
{
	// Token: 0x060032B8 RID: 12984 RVA: 0x0018C110 File Offset: 0x0018A310
	private void kgt()
	{
		if (UIRaycastOptimizer.lkr == null)
		{
			UIRaycastOptimizer.lkr = this;
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060032B9 RID: 12985 RVA: 0x0018C131 File Offset: 0x0018A331
	public void eeh()
	{
		this.ffb();
	}

	// Token: 0x060032BA RID: 12986 RVA: 0x0018C139 File Offset: 0x0018A339
	private void frf()
	{
		this.ffa();
		this.ffb();
	}

	// Token: 0x060032BB RID: 12987 RVA: 0x0018C148 File Offset: 0x0018A348
	[ContextMenu("显示所有Raycaster状态")]
	public void bte()
	{
		Debug.Log(a.wvb());
		foreach (GraphicRaycaster graphicRaycaster in this.lks)
		{
			if (graphicRaycaster != null)
			{
				Canvas component = graphicRaycaster.GetComponent<Canvas>();
				string text = ((component != null) ? component.gameObject.name : a.wvc());
				string text2 = (graphicRaycaster.enabled ? a.wve() : a.wvd());
				string text3 = ((component != null && component.gameObject.activeInHierarchy) ? a.wvg() : a.wvf());
				Debug.Log(string.Concat(new string[]
				{
					a.wvh(),
					text,
					a.wvi(),
					text2,
					a.wvj(),
					text3
				}));
			}
		}
	}

	// Token: 0x060032BC RID: 12988 RVA: 0x0018C244 File Offset: 0x0018A444
	public void eoo(Canvas a)
	{
		if (a == null)
		{
			return;
		}
		GraphicRaycaster component = a.GetComponent<GraphicRaycaster>();
		if (component != null)
		{
			component.enabled = false;
		}
	}

	// Token: 0x060032BD RID: 12989 RVA: 0x0018C274 File Offset: 0x0018A474
	public void jpq(Canvas a)
	{
		if (a == null)
		{
			return;
		}
		GraphicRaycaster component = a.GetComponent<GraphicRaycaster>();
		if (component != null)
		{
			component.enabled = false;
		}
	}

	// Token: 0x060032BE RID: 12990 RVA: 0x0018C2A4 File Offset: 0x0018A4A4
	private void ffb()
	{
		int num = 0;
		foreach (GraphicRaycaster graphicRaycaster in this.lks)
		{
			if (!(graphicRaycaster == null))
			{
				Canvas component = graphicRaycaster.GetComponent<Canvas>();
				if (!(component == null))
				{
					bool flag = component.enabled && component.gameObject.activeInHierarchy;
					CanvasGroup component2 = component.GetComponent<CanvasGroup>();
					if (component2 != null && component2.alpha == 0f)
					{
						flag = false;
					}
					if (graphicRaycaster.enabled != flag)
					{
						graphicRaycaster.enabled = flag;
						if (!flag)
						{
							num++;
						}
					}
				}
			}
		}
	}

	// Token: 0x060032BF RID: 12991 RVA: 0x0018C131 File Offset: 0x0018A331
	public void ffc()
	{
		this.ffb();
	}

	// Token: 0x060032C0 RID: 12992 RVA: 0x0018C368 File Offset: 0x0018A568
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (!this.enableOptimization)
		{
			return;
		}
		if (Time.time - this.lku >= this.checkInterval)
		{
			this.lku = Time.time;
			this.ffb();
		}
	}

	// Token: 0x060032C1 RID: 12993 RVA: 0x0018C131 File Offset: 0x0018A331
	public void etu()
	{
		this.ffb();
	}

	// Token: 0x060032C2 RID: 12994 RVA: 0x0018C139 File Offset: 0x0018A339
	private void kmb()
	{
		this.ffa();
		this.ffb();
	}

	// Token: 0x060032C3 RID: 12995 RVA: 0x0018C398 File Offset: 0x0018A598
	public void nrn(Canvas a)
	{
		if (a == null)
		{
			return;
		}
		GraphicRaycaster component = a.GetComponent<GraphicRaycaster>();
		if (component != null)
		{
			component.enabled = false;
		}
	}

	// Token: 0x060032C5 RID: 12997 RVA: 0x0018C139 File Offset: 0x0018A339
	private void jog()
	{
		this.ffa();
		this.ffb();
	}

	// Token: 0x060032C6 RID: 12998 RVA: 0x0018C139 File Offset: 0x0018A339
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.ffa();
		this.ffb();
	}

	// Token: 0x17000148 RID: 328
	// (get) Token: 0x060032CE RID: 13006 RVA: 0x0018C3FE File Offset: 0x0018A5FE
	// (set) Token: 0x060032C7 RID: 12999 RVA: 0x0018C3F6 File Offset: 0x0018A5F6
	public static UIRaycastOptimizer lkr { get; private set; }

	// Token: 0x060032C8 RID: 13000 RVA: 0x0018C368 File Offset: 0x0018A568
	private void dri()
	{
		if (!this.enableOptimization)
		{
			return;
		}
		if (Time.time - this.lku >= this.checkInterval)
		{
			this.lku = Time.time;
			this.ffb();
		}
	}

	// Token: 0x060032C9 RID: 13001 RVA: 0x0018C3FE File Offset: 0x0018A5FE
	[CompilerGenerated]
	public static UIRaycastOptimizer cnb()
	{
		return UIRaycastOptimizer.<lkr>k__BackingField;
	}

	// Token: 0x060032CA RID: 13002 RVA: 0x0018C408 File Offset: 0x0018A608
	public void ffa()
	{
		this.lks.Clear();
		this.lkt.Clear();
		Canvas[] array = global::UnityEngine.Object.FindObjectsOfType<Canvas>(true);
		for (int i = 0; i < array.Length; i++)
		{
			GraphicRaycaster component = array[i].GetComponent<GraphicRaycaster>();
			if (component != null)
			{
				this.lks.Add(component);
				this.lkt[component] = component.enabled;
			}
		}
		Debug.Log(string.Format(a.wvk(), this.lks.Count));
	}

	// Token: 0x060032CB RID: 13003 RVA: 0x0018C139 File Offset: 0x0018A339
	private void lgb()
	{
		this.ffa();
		this.ffb();
	}

	// Token: 0x060032CC RID: 13004 RVA: 0x0018C368 File Offset: 0x0018A568
	private void hck()
	{
		if (!this.enableOptimization)
		{
			return;
		}
		if (Time.time - this.lku >= this.checkInterval)
		{
			this.lku = Time.time;
			this.ffb();
		}
	}

	// Token: 0x060032CD RID: 13005 RVA: 0x0018C490 File Offset: 0x0018A690
	[ContextMenu("显示所有Raycaster状态")]
	public void jeq()
	{
		Debug.Log(a.wvl());
		foreach (GraphicRaycaster graphicRaycaster in this.lks)
		{
			if (graphicRaycaster != null)
			{
				Canvas component = graphicRaycaster.GetComponent<Canvas>();
				string text = ((component != null) ? component.gameObject.name : a.wvm());
				string text2 = (graphicRaycaster.enabled ? a.wvo() : a.wvn());
				string text3 = ((component != null && component.gameObject.activeInHierarchy) ? a.wvq() : a.wvp());
				Debug.Log(string.Concat(new string[]
				{
					a.wvr(),
					text,
					a.wvs(),
					text2,
					a.wvt(),
					text3
				}));
			}
		}
	}

	// Token: 0x060032CF RID: 13007 RVA: 0x0018C110 File Offset: 0x0018A310
	private void evu()
	{
		if (UIRaycastOptimizer.lkr == null)
		{
			UIRaycastOptimizer.lkr = this;
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060032D0 RID: 13008 RVA: 0x0018C58C File Offset: 0x0018A78C
	public void lzu(Canvas a)
	{
		if (a == null)
		{
			return;
		}
		GraphicRaycaster component = a.GetComponent<GraphicRaycaster>();
		if (component != null)
		{
			component.enabled = false;
		}
	}

	// Token: 0x060032D1 RID: 13009 RVA: 0x0018C3FE File Offset: 0x0018A5FE
	[CompilerGenerated]
	public static UIRaycastOptimizer cmn()
	{
		return UIRaycastOptimizer.<lkr>k__BackingField;
	}

	// Token: 0x060032D2 RID: 13010 RVA: 0x0018C368 File Offset: 0x0018A568
	private void nqv()
	{
		if (!this.enableOptimization)
		{
			return;
		}
		if (Time.time - this.lku >= this.checkInterval)
		{
			this.lku = Time.time;
			this.ffb();
		}
	}

	// Token: 0x060032D3 RID: 13011 RVA: 0x0018C3F6 File Offset: 0x0018A5F6
	[CompilerGenerated]
	private static void hxr(UIRaycastOptimizer a)
	{
		UIRaycastOptimizer.<lkr>k__BackingField = a;
	}

	// Token: 0x060032D4 RID: 13012 RVA: 0x0018C5BC File Offset: 0x0018A7BC
	public void ffd(Canvas a)
	{
		if (a == null)
		{
			return;
		}
		GraphicRaycaster component = a.GetComponent<GraphicRaycaster>();
		if (component != null)
		{
			component.enabled = false;
		}
	}

	// Token: 0x060032D5 RID: 13013 RVA: 0x0018C5EC File Offset: 0x0018A7EC
	[ContextMenu("显示所有Raycaster状态")]
	public void nyo()
	{
		Debug.Log(a.wvu());
		foreach (GraphicRaycaster graphicRaycaster in this.lks)
		{
			if (graphicRaycaster != null)
			{
				Canvas component = graphicRaycaster.GetComponent<Canvas>();
				string text = ((component != null) ? component.gameObject.name : a.wvv());
				string text2 = (graphicRaycaster.enabled ? a.wvx() : a.wvw());
				string text3 = ((component != null && component.gameObject.activeInHierarchy) ? a.wvz() : a.wvy());
				Debug.Log(string.Concat(new string[]
				{
					a.wwa(),
					text,
					a.wwb(),
					text2,
					a.wwc(),
					text3
				}));
			}
		}
	}

	// Token: 0x060032D6 RID: 13014 RVA: 0x0018C368 File Offset: 0x0018A568
	private void ipi()
	{
		if (!this.enableOptimization)
		{
			return;
		}
		if (Time.time - this.lku >= this.checkInterval)
		{
			this.lku = Time.time;
			this.ffb();
		}
	}

	// Token: 0x060032D7 RID: 13015 RVA: 0x0018C3F6 File Offset: 0x0018A5F6
	[CompilerGenerated]
	private static void exu(UIRaycastOptimizer a)
	{
		UIRaycastOptimizer.<lkr>k__BackingField = a;
	}

	// Token: 0x060032D8 RID: 13016 RVA: 0x0018C110 File Offset: 0x0018A310
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (UIRaycastOptimizer.lkr == null)
		{
			UIRaycastOptimizer.lkr = this;
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060032D9 RID: 13017 RVA: 0x0018C6E8 File Offset: 0x0018A8E8
	[ContextMenu("强制刷新Raycaster列表")]
	public void ffg()
	{
		this.ffa();
		this.ffb();
		Debug.Log(a.wwd());
	}

	// Token: 0x060032DA RID: 13018 RVA: 0x0018C700 File Offset: 0x0018A900
	public void ffe(Canvas a)
	{
		if (a == null)
		{
			return;
		}
		GraphicRaycaster component = a.GetComponent<GraphicRaycaster>();
		if (component != null)
		{
			component.enabled = true;
		}
	}

	// Token: 0x060032DB RID: 13019 RVA: 0x0018C730 File Offset: 0x0018A930
	[ContextMenu("显示所有Raycaster状态")]
	public void mui()
	{
		Debug.Log(a.wwe());
		foreach (GraphicRaycaster graphicRaycaster in this.lks)
		{
			if (graphicRaycaster != null)
			{
				Canvas component = graphicRaycaster.GetComponent<Canvas>();
				string text = ((component != null) ? component.gameObject.name : a.wwf());
				string text2 = (graphicRaycaster.enabled ? a.wwh() : a.wwg());
				string text3 = ((component != null && component.gameObject.activeInHierarchy) ? a.wwj() : a.wwi());
				Debug.Log(string.Concat(new string[]
				{
					a.wwk(),
					text,
					a.wwl(),
					text2,
					a.wwm(),
					text3
				}));
			}
		}
	}

	// Token: 0x060032DC RID: 13020 RVA: 0x0018C82C File Offset: 0x0018AA2C
	[ContextMenu("显示所有Raycaster状态")]
	public void fff()
	{
		Debug.Log(a.wwn());
		foreach (GraphicRaycaster graphicRaycaster in this.lks)
		{
			if (graphicRaycaster != null)
			{
				Canvas component = graphicRaycaster.GetComponent<Canvas>();
				string text = ((component != null) ? component.gameObject.name : a.fed());
				string text2 = (graphicRaycaster.enabled ? a.wwp() : a.wwo());
				string text3 = ((component != null && component.gameObject.activeInHierarchy) ? a.wwr() : a.wwq());
				Debug.Log(string.Concat(new string[]
				{
					a.wws(),
					text,
					a.wwt(),
					text2,
					a.wwu(),
					text3
				}));
			}
		}
	}

	// Token: 0x060032DD RID: 13021 RVA: 0x0018C131 File Offset: 0x0018A331
	public void uc()
	{
		this.ffb();
	}

	// Token: 0x04000ECC RID: 3788
	[Header("优化设置")]
	[Tooltip("检查间隔（秒），不需要每帧检查")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float checkInterval = 0.5f;

	// Token: 0x04000ECD RID: 3789
	[Tooltip("是否启用优化")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool enableOptimization = true;

	// Token: 0x04000ECE RID: 3790
	[ReadOnly]
	private List<GraphicRaycaster> lks = new List<GraphicRaycaster>();

	// Token: 0x04000ECF RID: 3791
	[ReadOnly]
	private Dictionary<GraphicRaycaster, bool> lkt = new Dictionary<GraphicRaycaster, bool>();

	// Token: 0x04000ED0 RID: 3792
	private float lku;
}
