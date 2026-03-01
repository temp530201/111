using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x02000241 RID: 577
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnPopupComfirm : MonoBehaviour
{
	// Token: 0x0600302B RID: 12331 RVA: 0x0017BBD5 File Offset: 0x00179DD5
	public void gfc()
	{
		this.b_confirm.onClick.RemoveAllListeners();
		this.b_cancel.onClick.RemoveAllListeners();
		base.gameObject.SetActive(false);
	}

	// Token: 0x0600302C RID: 12332 RVA: 0x0017BC04 File Offset: 0x00179E04
	public void eyy(string a, string b, Action c, Action d, float e = 510f)
	{
		PnPopupComfirm.ii ii = new PnPopupComfirm.ii();
		ii.ljk = c;
		ii.ljl = this;
		ii.ljm = d;
		this.t_msg.text = a;
		base.GetComponent<RectTransform>();
		this.b_confirm.onClick.RemoveAllListeners();
		this.b_cancel.onClick.RemoveAllListeners();
		if (!(b == a.jcz()))
		{
			if (b == a.hva())
			{
				this.b_confirm.gameObject.SetActive(false);
				this.b_cancel.gameObject.SetActive(false);
				this.icon.GetComponent<Image>().sprite = this.hint;
			}
		}
		else
		{
			this.b_confirm.gameObject.SetActive(true);
			this.b_cancel.gameObject.SetActive(true);
			this.icon.GetComponent<Image>().sprite = this.confirm;
			this.b_confirm.onClick.AddListener(new UnityAction(ii.eyw));
			this.b_cancel.onClick.AddListener(new UnityAction(ii.eyx));
		}
		base.gameObject.SetActive(true);
	}

	// Token: 0x0600302D RID: 12333 RVA: 0x0017BD38 File Offset: 0x00179F38
	public void ndk(string a, string b, Action c, Action d, float e = 510f)
	{
		PnPopupComfirm.ii ii = new PnPopupComfirm.ii();
		ii.ljk = c;
		ii.ljl = this;
		ii.ljm = d;
		this.t_msg.text = a;
		base.GetComponent<RectTransform>();
		this.b_confirm.onClick.RemoveAllListeners();
		this.b_cancel.onClick.RemoveAllListeners();
		if (!(b == a.wid()))
		{
			if (b == a.wie())
			{
				this.b_confirm.gameObject.SetActive(false);
				this.b_cancel.gameObject.SetActive(false);
				this.icon.GetComponent<Image>().sprite = this.hint;
			}
		}
		else
		{
			this.b_confirm.gameObject.SetActive(true);
			this.b_cancel.gameObject.SetActive(true);
			this.icon.GetComponent<Image>().sprite = this.confirm;
			this.b_confirm.onClick.AddListener(new UnityAction(ii.eyw));
			this.b_cancel.onClick.AddListener(new UnityAction(ii.eyx));
		}
		base.gameObject.SetActive(true);
	}

	// Token: 0x0600302E RID: 12334 RVA: 0x0017BE6C File Offset: 0x0017A06C
	public void cvy(string a, string b, Action c, Action d, float e = 510f)
	{
		PnPopupComfirm.ii ii = new PnPopupComfirm.ii();
		ii.ljk = c;
		ii.ljl = this;
		ii.ljm = d;
		this.t_msg.text = a;
		base.GetComponent<RectTransform>();
		this.b_confirm.onClick.RemoveAllListeners();
		this.b_cancel.onClick.RemoveAllListeners();
		if (!(b == a.wif()))
		{
			if (b == a.wig())
			{
				this.b_confirm.gameObject.SetActive(false);
				this.b_cancel.gameObject.SetActive(false);
				this.icon.GetComponent<Image>().sprite = this.hint;
			}
		}
		else
		{
			this.b_confirm.gameObject.SetActive(true);
			this.b_cancel.gameObject.SetActive(true);
			this.icon.GetComponent<Image>().sprite = this.confirm;
			this.b_confirm.onClick.AddListener(new UnityAction(ii.eyw));
			this.b_cancel.onClick.AddListener(new UnityAction(ii.eyx));
		}
		base.gameObject.SetActive(true);
	}

	// Token: 0x06003030 RID: 12336 RVA: 0x0017BFA0 File Offset: 0x0017A1A0
	public void gqp(string a, string b, Action c, Action d, float e = 510f)
	{
		PnPopupComfirm.ii ii = new PnPopupComfirm.ii();
		ii.ljk = c;
		ii.ljl = this;
		ii.ljm = d;
		this.t_msg.text = a;
		base.GetComponent<RectTransform>();
		this.b_confirm.onClick.RemoveAllListeners();
		this.b_cancel.onClick.RemoveAllListeners();
		if (!(b == a.wih()))
		{
			if (b == a.wii())
			{
				this.b_confirm.gameObject.SetActive(false);
				this.b_cancel.gameObject.SetActive(false);
				this.icon.GetComponent<Image>().sprite = this.hint;
			}
		}
		else
		{
			this.b_confirm.gameObject.SetActive(true);
			this.b_cancel.gameObject.SetActive(true);
			this.icon.GetComponent<Image>().sprite = this.confirm;
			this.b_confirm.onClick.AddListener(new UnityAction(ii.eyw));
			this.b_cancel.onClick.AddListener(new UnityAction(ii.eyx));
		}
		base.gameObject.SetActive(true);
	}

	// Token: 0x06003031 RID: 12337 RVA: 0x0017BBD5 File Offset: 0x00179DD5
	public void eyz()
	{
		this.b_confirm.onClick.RemoveAllListeners();
		this.b_cancel.onClick.RemoveAllListeners();
		base.gameObject.SetActive(false);
	}

	// Token: 0x04000DC9 RID: 3529
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI t_msg;

	// Token: 0x04000DCA RID: 3530
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button b_confirm;

	// Token: 0x04000DCB RID: 3531
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button b_cancel;

	// Token: 0x04000DCC RID: 3532
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite hint;

	// Token: 0x04000DCD RID: 3533
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite confirm;

	// Token: 0x04000DCE RID: 3534
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject icon;

	// Token: 0x04000DCF RID: 3535
	private float ljn;

	// Token: 0x02000242 RID: 578
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ii
	{
		// Token: 0x06003032 RID: 12338 RVA: 0x0017C0D1 File Offset: 0x0017A2D1
		internal void lle()
		{
			Action action = this.ljm;
			if (action != null)
			{
				action();
			}
			this.ljl.eyz();
		}

		// Token: 0x06003033 RID: 12339 RVA: 0x0017C0D1 File Offset: 0x0017A2D1
		internal void etn()
		{
			Action action = this.ljm;
			if (action != null)
			{
				action();
			}
			this.ljl.eyz();
		}

		// Token: 0x06003035 RID: 12341 RVA: 0x0017C0EF File Offset: 0x0017A2EF
		internal void btx()
		{
			Action action = this.ljk;
			if (action != null)
			{
				action();
			}
			this.ljl.eyz();
		}

		// Token: 0x06003036 RID: 12342 RVA: 0x0017C0EF File Offset: 0x0017A2EF
		internal void edi()
		{
			Action action = this.ljk;
			if (action != null)
			{
				action();
			}
			this.ljl.eyz();
		}

		// Token: 0x06003037 RID: 12343 RVA: 0x0017C0EF File Offset: 0x0017A2EF
		internal void jsh()
		{
			Action action = this.ljk;
			if (action != null)
			{
				action();
			}
			this.ljl.eyz();
		}

		// Token: 0x06003038 RID: 12344 RVA: 0x0017C0D1 File Offset: 0x0017A2D1
		internal void eyx()
		{
			Action action = this.ljm;
			if (action != null)
			{
				action();
			}
			this.ljl.eyz();
		}

		// Token: 0x06003039 RID: 12345 RVA: 0x0017C0EF File Offset: 0x0017A2EF
		internal void eyw()
		{
			Action action = this.ljk;
			if (action != null)
			{
				action();
			}
			this.ljl.eyz();
		}

		// Token: 0x0600303A RID: 12346 RVA: 0x0017C0EF File Offset: 0x0017A2EF
		internal void bje()
		{
			Action action = this.ljk;
			if (action != null)
			{
				action();
			}
			this.ljl.eyz();
		}

		// Token: 0x04000DD0 RID: 3536
		public Action ljk;

		// Token: 0x04000DD1 RID: 3537
		public PnPopupComfirm ljl;

		// Token: 0x04000DD2 RID: 3538
		public Action ljm;
	}
}
