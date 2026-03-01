using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x020001E3 RID: 483
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BarInventoryItem : MonoBehaviour
{
	// Token: 0x06002737 RID: 10039 RVA: 0x0013B190 File Offset: 0x00139390
	public void efk()
	{
		BarInventoryItemHelper component = this.btn_sell.GetComponent<BarInventoryItemHelper>();
		if (component != null && component.originalParent != null)
		{
			this.btn_sell.transform.SetParent(component.originalParent, true);
		}
		this.selected_outline.SetActive(false);
		this.btn_sell.SetActive(false);
		this.kyd = false;
	}

	// Token: 0x06002738 RID: 10040 RVA: 0x0013B1F8 File Offset: 0x001393F8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.kye)
		{
			float num = Time.time - this.kyf;
			if (num >= this.kyh)
			{
				int num2 = this.efr(num);
				if (Time.time - this.kyg >= this.kyi)
				{
					this.kyg = Time.time;
					this.efo(num2);
				}
			}
		}
		if (this.kyd)
		{
			this.efq();
			if (Input.GetMouseButtonDown(0))
			{
				if (!this.efp())
				{
					this.efk();
					return;
				}
			}
			else if (Input.GetMouseButtonDown(1) && !this.kye)
			{
				this.efk();
			}
		}
	}

	// Token: 0x06002739 RID: 10041 RVA: 0x0013B28C File Offset: 0x0013948C
	public void efh()
	{
		base.gameObject.GetComponent<Button>().onClick.AddListener(new UnityAction(this.efj));
		this.btn_sell.GetComponent<Button>().onClick.AddListener(new UnityAction(this.efl));
		InfoMouseEvent infoMouseEvent = this.btn_sell.GetComponent<InfoMouseEvent>();
		if (infoMouseEvent == null)
		{
			infoMouseEvent = this.btn_sell.AddComponent<InfoMouseEvent>();
		}
		infoMouseEvent.OnPointerDownChanged += this.efm;
		infoMouseEvent.OnPointerUpChanged += this.efn;
		infoMouseEvent.OnExitChanged += this.efn;
		InfoMouseEvent infoMouseEvent2 = base.gameObject.GetComponent<InfoMouseEvent>();
		if (infoMouseEvent2 == null)
		{
			infoMouseEvent2 = base.gameObject.AddComponent<InfoMouseEvent>();
		}
		infoMouseEvent2.OnEnterChanged += this.efs;
		infoMouseEvent2.OnExitChanged += this.eft;
		this.kyj = this.btn_sell.transform.localPosition;
		this.selected_outline.SetActive(false);
		this.btn_sell.SetActive(false);
	}

	// Token: 0x0600273A RID: 10042 RVA: 0x0013B3A8 File Offset: 0x001395A8
	public void efi()
	{
		this.img_item.GetComponent<Image>().sprite = Resources.Load<Sprite>(kt.gju(this.itemID).lzj);
		this.t_quantity.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(this.nya.ToString(), a.sle());
	}

	// Token: 0x0600273B RID: 10043 RVA: 0x0013B404 File Offset: 0x00139604
	private bool ckg()
	{
		if (!this.btn_sell.activeInHierarchy)
		{
			return false;
		}
		InfoMouseEvent component = this.btn_sell.GetComponent<InfoMouseEvent>();
		return component != null && component.nym;
	}

	// Token: 0x0600273C RID: 10044 RVA: 0x0013B43D File Offset: 0x0013963D
	private void exl()
	{
		UIController.oac.pnItemInfo.GetComponent<PnItemInfo>().exn(this.itemID);
	}

	// Token: 0x1700010F RID: 271
	// (get) Token: 0x0600273D RID: 10045 RVA: 0x0013B459 File Offset: 0x00139659
	public int nya
	{
		get
		{
			return MenuDataManager.kfu.inventoryDataDict[this.itemID];
		}
	}

	// Token: 0x0600273E RID: 10046 RVA: 0x0013B470 File Offset: 0x00139670
	private void lsr()
	{
		if (this.btn_sell.activeInHierarchy && base.transform.parent != null && base.transform.parent.parent != null)
		{
			Vector3 position = base.transform.position;
			Vector3 vector = base.transform.parent.parent.InverseTransformPoint(position) + this.kyj;
			this.btn_sell.transform.localPosition = vector;
		}
	}

	// Token: 0x0600273F RID: 10047 RVA: 0x0013B4F4 File Offset: 0x001396F4
	private void kyx()
	{
		this.kye = false;
	}

	// Token: 0x06002740 RID: 10048 RVA: 0x0013B43D File Offset: 0x0013963D
	private void nwo()
	{
		UIController.oac.pnItemInfo.GetComponent<PnItemInfo>().exn(this.itemID);
	}

	// Token: 0x06002741 RID: 10049 RVA: 0x0013B459 File Offset: 0x00139659
	public int lxq()
	{
		return MenuDataManager.kfu.inventoryDataDict[this.itemID];
	}

	// Token: 0x06002742 RID: 10050 RVA: 0x0013B4FD File Offset: 0x001396FD
	private int efr(float a)
	{
		if (a < 1f)
		{
			return 1;
		}
		if (a < 2f)
		{
			return 5;
		}
		if (a < 4f)
		{
			return 20;
		}
		if (a < 6f)
		{
			return 100;
		}
		if (a < 8f)
		{
			return 500;
		}
		return 2000;
	}

	// Token: 0x06002743 RID: 10051 RVA: 0x0013B53C File Offset: 0x0013973C
	private bool cbs()
	{
		if (!this.btn_sell.activeInHierarchy)
		{
			return false;
		}
		InfoMouseEvent component = this.btn_sell.GetComponent<InfoMouseEvent>();
		return component != null && component.nym;
	}

	// Token: 0x06002744 RID: 10052 RVA: 0x0013B4F4 File Offset: 0x001396F4
	private void efn()
	{
		this.kye = false;
	}

	// Token: 0x06002745 RID: 10053 RVA: 0x0013B43D File Offset: 0x0013963D
	private void efs()
	{
		UIController.oac.pnItemInfo.GetComponent<PnItemInfo>().exn(this.itemID);
	}

	// Token: 0x06002746 RID: 10054 RVA: 0x0013B578 File Offset: 0x00139778
	public void mnr()
	{
		base.gameObject.GetComponent<Button>().onClick.AddListener(new UnityAction(this.efj));
		this.btn_sell.GetComponent<Button>().onClick.AddListener(new UnityAction(this.efl));
		InfoMouseEvent infoMouseEvent = this.btn_sell.GetComponent<InfoMouseEvent>();
		if (infoMouseEvent == null)
		{
			infoMouseEvent = this.btn_sell.AddComponent<InfoMouseEvent>();
		}
		infoMouseEvent.OnPointerDownChanged += this.efm;
		infoMouseEvent.OnPointerUpChanged += this.efn;
		infoMouseEvent.OnExitChanged += this.efn;
		InfoMouseEvent infoMouseEvent2 = base.gameObject.GetComponent<InfoMouseEvent>();
		if (infoMouseEvent2 == null)
		{
			infoMouseEvent2 = base.gameObject.AddComponent<InfoMouseEvent>();
		}
		infoMouseEvent2.OnEnterChanged += this.efs;
		infoMouseEvent2.OnExitChanged += this.eft;
		this.kyj = this.btn_sell.transform.localPosition;
		this.selected_outline.SetActive(false);
		this.btn_sell.SetActive(false);
	}

	// Token: 0x06002748 RID: 10056 RVA: 0x0013B6AF File Offset: 0x001398AF
	private void eft()
	{
		UIController.oac.pnItemInfo.GetComponent<PnItemInfo>().ClosePanel();
	}

	// Token: 0x06002749 RID: 10057 RVA: 0x0013B6C8 File Offset: 0x001398C8
	private void eob()
	{
		if (this.btn_sell.activeInHierarchy && base.transform.parent != null && base.transform.parent.parent != null)
		{
			Vector3 position = base.transform.position;
			Vector3 vector = base.transform.parent.parent.InverseTransformPoint(position) + this.kyj;
			this.btn_sell.transform.localPosition = vector;
		}
	}

	// Token: 0x0600274A RID: 10058 RVA: 0x0013B74C File Offset: 0x0013994C
	private void gle()
	{
		Debug.Log(a.tvb() + this.itemID);
		this.parentInventory.ews(this);
		this.selected_outline.SetActive(true);
		this.btn_sell.SetActive(true);
		this.btn_sell.transform.localPosition = this.kyj;
		if (base.transform.parent != null && base.transform.parent.parent != null)
		{
			if (this.btn_sell.GetComponent<BarInventoryItemHelper>() == null)
			{
				this.btn_sell.AddComponent<BarInventoryItemHelper>().originalParent = this.btn_sell.transform.parent;
			}
			this.btn_sell.transform.SetParent(base.transform.parent.parent, true);
			this.btn_sell.transform.SetAsLastSibling();
		}
		this.kyd = true;
	}

	// Token: 0x0600274B RID: 10059 RVA: 0x0013B841 File Offset: 0x00139A41
	private void efm()
	{
		this.kye = true;
		this.kyf = Time.time;
		this.kyg = Time.time;
	}

	// Token: 0x0600274C RID: 10060 RVA: 0x0013B860 File Offset: 0x00139A60
	private void efq()
	{
		if (this.btn_sell.activeInHierarchy && base.transform.parent != null && base.transform.parent.parent != null)
		{
			Vector3 position = base.transform.position;
			Vector3 vector = base.transform.parent.parent.InverseTransformPoint(position) + this.kyj;
			this.btn_sell.transform.localPosition = vector;
		}
	}

	// Token: 0x0600274D RID: 10061 RVA: 0x0013B8E4 File Offset: 0x00139AE4
	private void efj()
	{
		Debug.Log(a.tvc() + this.itemID);
		this.parentInventory.ews(this);
		this.selected_outline.SetActive(true);
		this.btn_sell.SetActive(true);
		this.btn_sell.transform.localPosition = this.kyj;
		if (base.transform.parent != null && base.transform.parent.parent != null)
		{
			if (this.btn_sell.GetComponent<BarInventoryItemHelper>() == null)
			{
				this.btn_sell.AddComponent<BarInventoryItemHelper>().originalParent = this.btn_sell.transform.parent;
			}
			this.btn_sell.transform.SetParent(base.transform.parent.parent, true);
			this.btn_sell.transform.SetAsLastSibling();
		}
		this.kyd = true;
	}

	// Token: 0x0600274E RID: 10062 RVA: 0x0013B9D9 File Offset: 0x00139BD9
	private int jyu(float a)
	{
		if (a < 8737f)
		{
			return 1;
		}
		if (a < 4544f)
		{
			return 5;
		}
		if (a < 2551f)
		{
			return 17;
		}
		if (a < -9053f)
		{
			return -14;
		}
		if (a < 7270f)
		{
			return -45;
		}
		return -4;
	}

	// Token: 0x0600274F RID: 10063 RVA: 0x0013B4F4 File Offset: 0x001396F4
	private void myk()
	{
		this.kye = false;
	}

	// Token: 0x06002750 RID: 10064 RVA: 0x0013BA12 File Offset: 0x00139C12
	private void efl()
	{
		if (!this.kye)
		{
			this.efo(1);
		}
	}

	// Token: 0x17000110 RID: 272
	// (get) Token: 0x06002751 RID: 10065 RVA: 0x0013BA23 File Offset: 0x00139C23
	public int nyb
	{
		get
		{
			return int.Parse(kt.gju(this.itemID).lzl);
		}
	}

	// Token: 0x06002752 RID: 10066 RVA: 0x0013BA3C File Offset: 0x00139C3C
	public void img()
	{
		base.gameObject.GetComponent<Button>().onClick.AddListener(new UnityAction(this.efj));
		this.btn_sell.GetComponent<Button>().onClick.AddListener(new UnityAction(this.efl));
		InfoMouseEvent infoMouseEvent = this.btn_sell.GetComponent<InfoMouseEvent>();
		if (infoMouseEvent == null)
		{
			infoMouseEvent = this.btn_sell.AddComponent<InfoMouseEvent>();
		}
		infoMouseEvent.OnPointerDownChanged += this.efm;
		infoMouseEvent.OnPointerUpChanged += this.efn;
		infoMouseEvent.OnExitChanged += this.efn;
		InfoMouseEvent infoMouseEvent2 = base.gameObject.GetComponent<InfoMouseEvent>();
		if (infoMouseEvent2 == null)
		{
			infoMouseEvent2 = base.gameObject.AddComponent<InfoMouseEvent>();
		}
		infoMouseEvent2.OnEnterChanged += this.efs;
		infoMouseEvent2.OnExitChanged += this.eft;
		this.kyj = this.btn_sell.transform.localPosition;
		this.selected_outline.SetActive(false);
		this.btn_sell.SetActive(false);
	}

	// Token: 0x06002753 RID: 10067 RVA: 0x0013B459 File Offset: 0x00139659
	public int ipe()
	{
		return MenuDataManager.kfu.inventoryDataDict[this.itemID];
	}

	// Token: 0x06002754 RID: 10068 RVA: 0x0013BB58 File Offset: 0x00139D58
	public void lsv()
	{
		BarInventoryItemHelper component = this.btn_sell.GetComponent<BarInventoryItemHelper>();
		if (component != null && component.originalParent != null)
		{
			this.btn_sell.transform.SetParent(component.originalParent, true);
		}
		this.selected_outline.SetActive(false);
		this.btn_sell.SetActive(false);
		this.kyd = false;
	}

	// Token: 0x06002755 RID: 10069 RVA: 0x0013BBC0 File Offset: 0x00139DC0
	public void bqr()
	{
		BarInventoryItemHelper component = this.btn_sell.GetComponent<BarInventoryItemHelper>();
		if (component != null && component.originalParent != null)
		{
			this.btn_sell.transform.SetParent(component.originalParent, true);
		}
		this.selected_outline.SetActive(false);
		this.btn_sell.SetActive(false);
		this.kyd = false;
	}

	// Token: 0x06002756 RID: 10070 RVA: 0x0013BC28 File Offset: 0x00139E28
	private void jub()
	{
		Debug.Log(a.tvd() + this.itemID);
		this.parentInventory.ews(this);
		this.selected_outline.SetActive(true);
		this.btn_sell.SetActive(true);
		this.btn_sell.transform.localPosition = this.kyj;
		if (base.transform.parent != null && base.transform.parent.parent != null)
		{
			if (this.btn_sell.GetComponent<BarInventoryItemHelper>() == null)
			{
				this.btn_sell.AddComponent<BarInventoryItemHelper>().originalParent = this.btn_sell.transform.parent;
			}
			this.btn_sell.transform.SetParent(base.transform.parent.parent, true);
			this.btn_sell.transform.SetAsLastSibling();
		}
		this.kyd = true;
	}

	// Token: 0x06002757 RID: 10071 RVA: 0x0013BD1D File Offset: 0x00139F1D
	private int ntv(float a)
	{
		if (a < -943f)
		{
			return 1;
		}
		if (a < 4423f)
		{
			return 5;
		}
		if (a < 1788f)
		{
			return 79;
		}
		if (a < -6909f)
		{
			return -35;
		}
		if (a < -4723f)
		{
			return -46;
		}
		return -63;
	}

	// Token: 0x06002758 RID: 10072 RVA: 0x0013BD58 File Offset: 0x00139F58
	public void icw()
	{
		base.gameObject.GetComponent<Button>().onClick.AddListener(new UnityAction(this.efj));
		this.btn_sell.GetComponent<Button>().onClick.AddListener(new UnityAction(this.efl));
		InfoMouseEvent infoMouseEvent = this.btn_sell.GetComponent<InfoMouseEvent>();
		if (infoMouseEvent == null)
		{
			infoMouseEvent = this.btn_sell.AddComponent<InfoMouseEvent>();
		}
		infoMouseEvent.OnPointerDownChanged += this.efm;
		infoMouseEvent.OnPointerUpChanged += this.efn;
		infoMouseEvent.OnExitChanged += this.efn;
		InfoMouseEvent infoMouseEvent2 = base.gameObject.GetComponent<InfoMouseEvent>();
		if (infoMouseEvent2 == null)
		{
			infoMouseEvent2 = base.gameObject.AddComponent<InfoMouseEvent>();
		}
		infoMouseEvent2.OnEnterChanged += this.efs;
		infoMouseEvent2.OnExitChanged += this.eft;
		this.kyj = this.btn_sell.transform.localPosition;
		this.selected_outline.SetActive(false);
		this.btn_sell.SetActive(false);
	}

	// Token: 0x06002759 RID: 10073 RVA: 0x0013B6AF File Offset: 0x001398AF
	private void nml()
	{
		UIController.oac.pnItemInfo.GetComponent<PnItemInfo>().ClosePanel();
	}

	// Token: 0x0600275A RID: 10074 RVA: 0x0013BA12 File Offset: 0x00139C12
	private void fcs()
	{
		if (!this.kye)
		{
			this.efo(1);
		}
	}

	// Token: 0x0600275B RID: 10075 RVA: 0x0013BA12 File Offset: 0x00139C12
	private void isa()
	{
		if (!this.kye)
		{
			this.efo(1);
		}
	}

	// Token: 0x0600275C RID: 10076 RVA: 0x0013BE74 File Offset: 0x0013A074
	private bool efp()
	{
		if (!this.btn_sell.activeInHierarchy)
		{
			return false;
		}
		InfoMouseEvent component = this.btn_sell.GetComponent<InfoMouseEvent>();
		return component != null && component.nym;
	}

	// Token: 0x0600275D RID: 10077 RVA: 0x0013BEB0 File Offset: 0x0013A0B0
	private void fjq(int a)
	{
		int num = Mathf.Min(a, MenuDataManager.kfu.inventoryDataDict[this.itemID]);
		if (num <= 0)
		{
			return;
		}
		Debug.Log(string.Format(a.tve(), num, this.itemID));
		Dictionary<string, int> inventoryDataDict = MenuDataManager.kfu.inventoryDataDict;
		string text = this.itemID;
		inventoryDataDict[text] -= num;
		TownMng.kli.dam(a.tvf(), this.nyb * num);
		this.efi();
		if (MenuDataManager.kfu.inventoryDataDict[this.itemID] <= 0)
		{
			this.efk();
			MenuDataManager.kfu.inventoryDataDict.Remove(this.itemID);
			UIController.oac.pnItemInfo.GetComponent<PnItemInfo>().ClosePanel();
			GameObject pnInventory = UIController.oac.pnInventory;
			if (pnInventory == null)
			{
				return;
			}
			PnInventory component = pnInventory.GetComponent<PnInventory>();
			if (component == null)
			{
				return;
			}
			component.ewv();
		}
	}

	// Token: 0x0600275E RID: 10078 RVA: 0x0013B459 File Offset: 0x00139659
	public int gtk()
	{
		return MenuDataManager.kfu.inventoryDataDict[this.itemID];
	}

	// Token: 0x0600275F RID: 10079 RVA: 0x0013BFA0 File Offset: 0x0013A1A0
	private void fta()
	{
		Debug.Log(a.tvg() + this.itemID);
		this.parentInventory.ews(this);
		this.selected_outline.SetActive(true);
		this.btn_sell.SetActive(true);
		this.btn_sell.transform.localPosition = this.kyj;
		if (base.transform.parent != null && base.transform.parent.parent != null)
		{
			if (this.btn_sell.GetComponent<BarInventoryItemHelper>() == null)
			{
				this.btn_sell.AddComponent<BarInventoryItemHelper>().originalParent = this.btn_sell.transform.parent;
			}
			this.btn_sell.transform.SetParent(base.transform.parent.parent, true);
			this.btn_sell.transform.SetAsLastSibling();
		}
		this.kyd = true;
	}

	// Token: 0x06002760 RID: 10080 RVA: 0x0013C098 File Offset: 0x0013A298
	private bool jxu()
	{
		if (!this.btn_sell.activeInHierarchy)
		{
			return false;
		}
		InfoMouseEvent component = this.btn_sell.GetComponent<InfoMouseEvent>();
		return component != null && component.nym;
	}

	// Token: 0x06002761 RID: 10081 RVA: 0x0013C0D4 File Offset: 0x0013A2D4
	private void klq()
	{
		Debug.Log(a.tvh() + this.itemID);
		this.parentInventory.ews(this);
		this.selected_outline.SetActive(true);
		this.btn_sell.SetActive(true);
		this.btn_sell.transform.localPosition = this.kyj;
		if (base.transform.parent != null && base.transform.parent.parent != null)
		{
			if (this.btn_sell.GetComponent<BarInventoryItemHelper>() == null)
			{
				this.btn_sell.AddComponent<BarInventoryItemHelper>().originalParent = this.btn_sell.transform.parent;
			}
			this.btn_sell.transform.SetParent(base.transform.parent.parent, true);
			this.btn_sell.transform.SetAsLastSibling();
		}
		this.kyd = true;
	}

	// Token: 0x06002762 RID: 10082 RVA: 0x0013C1C9 File Offset: 0x0013A3C9
	private int fyj(float a)
	{
		if (a < 6601f)
		{
			return 1;
		}
		if (a < 2555f)
		{
			return 5;
		}
		if (a < 4103f)
		{
			return 72;
		}
		if (a < 3177f)
		{
			return -56;
		}
		if (a < 8374f)
		{
			return 76;
		}
		return 30;
	}

	// Token: 0x06002763 RID: 10083 RVA: 0x0013C204 File Offset: 0x0013A404
	private void efo(int a)
	{
		int num = Mathf.Min(a, MenuDataManager.kfu.inventoryDataDict[this.itemID]);
		if (num <= 0)
		{
			return;
		}
		Debug.Log(string.Format(a.tvi(), num, this.itemID));
		Dictionary<string, int> inventoryDataDict = MenuDataManager.kfu.inventoryDataDict;
		string text = this.itemID;
		inventoryDataDict[text] -= num;
		TownMng.kli.dam(a.ku(), this.nyb * num);
		this.efi();
		if (MenuDataManager.kfu.inventoryDataDict[this.itemID] <= 0)
		{
			this.efk();
			MenuDataManager.kfu.inventoryDataDict.Remove(this.itemID);
			UIController.oac.pnItemInfo.GetComponent<PnItemInfo>().ClosePanel();
			GameObject pnInventory = UIController.oac.pnInventory;
			if (pnInventory == null)
			{
				return;
			}
			PnInventory component = pnInventory.GetComponent<PnInventory>();
			if (component == null)
			{
				return;
			}
			component.ewv();
		}
	}

	// Token: 0x06002764 RID: 10084 RVA: 0x0013BA12 File Offset: 0x00139C12
	private void nsd()
	{
		if (!this.kye)
		{
			this.efo(1);
		}
	}

	// Token: 0x06002765 RID: 10085 RVA: 0x0013C2F4 File Offset: 0x0013A4F4
	public void jyc()
	{
		BarInventoryItemHelper component = this.btn_sell.GetComponent<BarInventoryItemHelper>();
		if (component != null && component.originalParent != null)
		{
			this.btn_sell.transform.SetParent(component.originalParent, true);
		}
		this.selected_outline.SetActive(false);
		this.btn_sell.SetActive(false);
		this.kyd = false;
	}

	// Token: 0x06002766 RID: 10086 RVA: 0x0013C35A File Offset: 0x0013A55A
	private int gds(float a)
	{
		if (a < 8915f)
		{
			return 1;
		}
		if (a < -1095f)
		{
			return 5;
		}
		if (a < -3690f)
		{
			return -96;
		}
		if (a < 6965f)
		{
			return -3;
		}
		if (a < 3527f)
		{
			return -14;
		}
		return -77;
	}

	// Token: 0x06002767 RID: 10087 RVA: 0x0013C394 File Offset: 0x0013A594
	private void oks()
	{
		if (this.btn_sell.activeInHierarchy && base.transform.parent != null && base.transform.parent.parent != null)
		{
			Vector3 position = base.transform.position;
			Vector3 vector = base.transform.parent.parent.InverseTransformPoint(position) + this.kyj;
			this.btn_sell.transform.localPosition = vector;
		}
	}

	// Token: 0x06002768 RID: 10088 RVA: 0x0013C418 File Offset: 0x0013A618
	public void fva()
	{
		BarInventoryItemHelper component = this.btn_sell.GetComponent<BarInventoryItemHelper>();
		if (component != null && component.originalParent != null)
		{
			this.btn_sell.transform.SetParent(component.originalParent, true);
		}
		this.selected_outline.SetActive(false);
		this.btn_sell.SetActive(false);
		this.kyd = false;
	}

	// Token: 0x06002769 RID: 10089 RVA: 0x0013C480 File Offset: 0x0013A680
	private void eqg()
	{
		if (this.kye)
		{
			float num = Time.time - this.kyf;
			if (num >= this.kyh)
			{
				int num2 = this.efr(num);
				if (Time.time - this.kyg >= this.kyi)
				{
					this.kyg = Time.time;
					this.efo(num2);
				}
			}
		}
		if (this.kyd)
		{
			this.efq();
			if (Input.GetMouseButtonDown(0))
			{
				if (!this.efp())
				{
					this.efk();
					return;
				}
			}
			else if (Input.GetMouseButtonDown(1) && !this.kye)
			{
				this.efk();
			}
		}
	}

	// Token: 0x0600276A RID: 10090 RVA: 0x0013B4F4 File Offset: 0x001396F4
	private void cxz()
	{
		this.kye = false;
	}

	// Token: 0x0600276B RID: 10091 RVA: 0x0013B841 File Offset: 0x00139A41
	private void gqn()
	{
		this.kye = true;
		this.kyf = Time.time;
		this.kyg = Time.time;
	}

	// Token: 0x0600276C RID: 10092 RVA: 0x0013C514 File Offset: 0x0013A714
	private void hhy()
	{
		if (this.btn_sell.activeInHierarchy && base.transform.parent != null && base.transform.parent.parent != null)
		{
			Vector3 position = base.transform.position;
			Vector3 vector = base.transform.parent.parent.InverseTransformPoint(position) + this.kyj;
			this.btn_sell.transform.localPosition = vector;
		}
	}

	// Token: 0x04000B0F RID: 2831
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string itemID;

	// Token: 0x04000B10 RID: 2832
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject selected_outline;

	// Token: 0x04000B11 RID: 2833
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_quantity;

	// Token: 0x04000B12 RID: 2834
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject img_item;

	// Token: 0x04000B13 RID: 2835
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_sell;

	// Token: 0x04000B14 RID: 2836
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public PnInventory parentInventory;

	// Token: 0x04000B15 RID: 2837
	private bool kyd;

	// Token: 0x04000B16 RID: 2838
	private bool kye;

	// Token: 0x04000B17 RID: 2839
	private float kyf;

	// Token: 0x04000B18 RID: 2840
	private float kyg;

	// Token: 0x04000B19 RID: 2841
	private float kyh = 0.2f;

	// Token: 0x04000B1A RID: 2842
	private float kyi = 0.2f;

	// Token: 0x04000B1B RID: 2843
	private Vector3 kyj;
}
