using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200012E RID: 302
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class RedDotSystemInitializer : MonoBehaviour
{
	// Token: 0x0600177F RID: 6015 RVA: 0x000C6C28 File Offset: 0x000C4E28
	private void cqr()
	{
		if (RedDotManager.khg != null)
		{
			RedDotManager.khg.cpf(a.jzn(), a.gy());
			RedDotManager.khg.TriggerRedDot(a.jzn());
			RedDotManager.khg.cpf(a.jzo(), a.hle());
			RedDotManager.khg.TriggerRedDot(a.jzo());
			Debug.Log(a.jzp());
		}
	}

	// Token: 0x06001780 RID: 6016 RVA: 0x000C6C94 File Offset: 0x000C4E94
	private void epe()
	{
		UIController uicontroller = UIController.oac;
		if (((uicontroller != null) ? uicontroller.uIMainMenu : null) != null)
		{
			UIMainMenu component = UIController.oac.uIMainMenu.GetComponent<UIMainMenu>();
			if (component != null)
			{
				if (component.monster_red_point == null)
				{
					Debug.LogWarning(a.jzq());
				}
				if (component.decorate_red_point == null)
				{
					Debug.LogWarning(a.jzr());
				}
				Debug.Log(a.jzs());
			}
		}
	}

	// Token: 0x06001781 RID: 6017 RVA: 0x000C6D0D File Offset: 0x000C4F0D
	private void hzt()
	{
		base.StartCoroutine(this.cqp());
	}

	// Token: 0x06001782 RID: 6018 RVA: 0x000C6D1C File Offset: 0x000C4F1C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (!this.enableTestButtons)
		{
			return;
		}
		if (Input.GetKeyDown(this.triggerTestKey))
		{
			this.cqr();
		}
		if (Input.GetKeyDown(this.clearAllKey))
		{
			this.cqs();
		}
	}

	// Token: 0x06001783 RID: 6019 RVA: 0x000C6D50 File Offset: 0x000C4F50
	private void gns()
	{
		if (RedDotManager.khg != null)
		{
			RedDotManager.khg.cpf(a.jzt(), a.jzu());
			RedDotManager.khg.TriggerRedDot(a.jzv());
			RedDotManager.khg.cpf(a.jzw(), a.jzx());
			RedDotManager.khg.TriggerRedDot(a.jzy());
			Debug.Log(a.jzz());
		}
	}

	// Token: 0x06001784 RID: 6020 RVA: 0x000C6DBA File Offset: 0x000C4FBA
	private void cqs()
	{
		if (RedDotManager.khg != null)
		{
			RedDotManager.khg.cqe();
			Debug.Log(a.kaa());
		}
	}

	// Token: 0x06001785 RID: 6021 RVA: 0x000C6DDD File Offset: 0x000C4FDD
	private IEnumerator gkg()
	{
		yield return null;
		if (RedDotManager.khg == null)
		{
			Debug.LogWarning(a.jzf());
			new GameObject(a.jzg()).AddComponent<RedDotManager>();
			Debug.Log(a.jzh());
		}
		else
		{
			Debug.Log(a.jzi());
		}
		yield return new WaitForSeconds(0.1f);
		this.cqq();
		yield break;
	}

	// Token: 0x06001786 RID: 6022 RVA: 0x000C6DEC File Offset: 0x000C4FEC
	private void baq()
	{
		UIController uicontroller = UIController.oac;
		if (((uicontroller != null) ? uicontroller.uIMainMenu : null) != null)
		{
			UIMainMenu component = UIController.oac.uIMainMenu.GetComponent<UIMainMenu>();
			if (component != null)
			{
				if (component.monster_red_point == null)
				{
					Debug.LogWarning(a.kab());
				}
				if (component.decorate_red_point == null)
				{
					Debug.LogWarning(a.kac());
				}
				Debug.Log(a.kad());
			}
		}
	}

	// Token: 0x06001787 RID: 6023 RVA: 0x000C6D0D File Offset: 0x000C4F0D
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		base.StartCoroutine(this.cqp());
	}

	// Token: 0x06001788 RID: 6024 RVA: 0x000C6E68 File Offset: 0x000C5068
	[ContextMenu("显示系统状态")]
	public void chu()
	{
		if (RedDotManager.khg != null)
		{
			int num = RedDotManager.khg.cpj(a.kae());
			int num2 = RedDotManager.khg.cpj(a.kaf());
			Debug.Log(string.Format(a.kag(), num, num2));
			return;
		}
		Debug.LogWarning(a.kah());
	}

	// Token: 0x06001789 RID: 6025 RVA: 0x000C6D0D File Offset: 0x000C4F0D
	[ContextMenu("手动初始化小红点系统")]
	public void cqt()
	{
		base.StartCoroutine(this.cqp());
	}

	// Token: 0x0600178A RID: 6026 RVA: 0x000C6EC8 File Offset: 0x000C50C8
	private void cqq()
	{
		UIController uicontroller = UIController.oac;
		if (((uicontroller != null) ? uicontroller.uIMainMenu : null) != null)
		{
			UIMainMenu component = UIController.oac.uIMainMenu.GetComponent<UIMainMenu>();
			if (component != null)
			{
				if (component.monster_red_point == null)
				{
					Debug.LogWarning(a.kai());
				}
				if (component.decorate_red_point == null)
				{
					Debug.LogWarning(a.kaj());
				}
				Debug.Log(a.kak());
			}
		}
	}

	// Token: 0x0600178B RID: 6027 RVA: 0x000C6D0D File Offset: 0x000C4F0D
	private void nyu()
	{
		base.StartCoroutine(this.cqp());
	}

	// Token: 0x0600178C RID: 6028 RVA: 0x000C6F44 File Offset: 0x000C5144
	private void iyk()
	{
		if (RedDotManager.khg != null)
		{
			RedDotManager.khg.cpf(a.kal(), a.kam());
			RedDotManager.khg.TriggerRedDot(a.kan());
			RedDotManager.khg.cpf(a.kao(), a.kap());
			RedDotManager.khg.TriggerRedDot(a.kaq());
			Debug.Log(a.kar());
		}
	}

	// Token: 0x0600178D RID: 6029 RVA: 0x000C6D0D File Offset: 0x000C4F0D
	private void fhw()
	{
		base.StartCoroutine(this.cqp());
	}

	// Token: 0x0600178E RID: 6030 RVA: 0x000C6DDD File Offset: 0x000C4FDD
	private IEnumerator eyn()
	{
		yield return null;
		if (RedDotManager.khg == null)
		{
			Debug.LogWarning(a.jzf());
			new GameObject(a.jzg()).AddComponent<RedDotManager>();
			Debug.Log(a.jzh());
		}
		else
		{
			Debug.Log(a.jzi());
		}
		yield return new WaitForSeconds(0.1f);
		this.cqq();
		yield break;
	}

	// Token: 0x0600178F RID: 6031 RVA: 0x000C6DDD File Offset: 0x000C4FDD
	private IEnumerator ggv()
	{
		yield return null;
		if (RedDotManager.khg == null)
		{
			Debug.LogWarning(a.jzf());
			new GameObject(a.jzg()).AddComponent<RedDotManager>();
			Debug.Log(a.jzh());
		}
		else
		{
			Debug.Log(a.jzi());
		}
		yield return new WaitForSeconds(0.1f);
		this.cqq();
		yield break;
	}

	// Token: 0x06001790 RID: 6032 RVA: 0x000C6DDD File Offset: 0x000C4FDD
	private IEnumerator cqp()
	{
		yield return null;
		if (RedDotManager.khg == null)
		{
			Debug.LogWarning(a.jzf());
			new GameObject(a.jzg()).AddComponent<RedDotManager>();
			Debug.Log(a.jzh());
		}
		else
		{
			Debug.Log(a.jzi());
		}
		yield return new WaitForSeconds(0.1f);
		this.cqq();
		yield break;
	}

	// Token: 0x06001791 RID: 6033 RVA: 0x000C6DDD File Offset: 0x000C4FDD
	private IEnumerator gv()
	{
		yield return null;
		if (RedDotManager.khg == null)
		{
			Debug.LogWarning(a.jzf());
			new GameObject(a.jzg()).AddComponent<RedDotManager>();
			Debug.Log(a.jzh());
		}
		else
		{
			Debug.Log(a.jzi());
		}
		yield return new WaitForSeconds(0.1f);
		this.cqq();
		yield break;
	}

	// Token: 0x06001792 RID: 6034 RVA: 0x000C6FB0 File Offset: 0x000C51B0
	[ContextMenu("显示系统状态")]
	public void ocs()
	{
		if (RedDotManager.khg != null)
		{
			int num = RedDotManager.khg.cpj(a.kas());
			int num2 = RedDotManager.khg.cpj(a.kat());
			Debug.Log(string.Format(a.kau(), num, num2));
			return;
		}
		Debug.LogWarning(a.kav());
	}

	// Token: 0x06001794 RID: 6036 RVA: 0x000C7028 File Offset: 0x000C5228
	private void dxf()
	{
		if (RedDotManager.khg != null)
		{
			RedDotManager.khg.cpf(a.kaw(), a.kax());
			RedDotManager.khg.TriggerRedDot(a.kay());
			RedDotManager.khg.cpf(a.kaz(), a.kba());
			RedDotManager.khg.TriggerRedDot(a.kbb());
			Debug.Log(a.kbc());
		}
	}

	// Token: 0x06001795 RID: 6037 RVA: 0x000C7094 File Offset: 0x000C5294
	private void mrw()
	{
		if (RedDotManager.khg != null)
		{
			RedDotManager.khg.cpf(a.kbd(), a.kbe());
			RedDotManager.khg.TriggerRedDot(a.kbf());
			RedDotManager.khg.cpf(a.kbg(), a.kbh());
			RedDotManager.khg.TriggerRedDot(a.kbi());
			Debug.Log(a.kbj());
		}
	}

	// Token: 0x06001796 RID: 6038 RVA: 0x000C7100 File Offset: 0x000C5300
	private void grv()
	{
		UIController uicontroller = UIController.oac;
		if (((uicontroller != null) ? uicontroller.uIMainMenu : null) != null)
		{
			UIMainMenu component = UIController.oac.uIMainMenu.GetComponent<UIMainMenu>();
			if (component != null)
			{
				if (component.monster_red_point == null)
				{
					Debug.LogWarning(a.kbk());
				}
				if (component.decorate_red_point == null)
				{
					Debug.LogWarning(a.kbl());
				}
				Debug.Log(a.kbm());
			}
		}
	}

	// Token: 0x06001797 RID: 6039 RVA: 0x000C7179 File Offset: 0x000C5379
	private void mso()
	{
		if (RedDotManager.khg != null)
		{
			RedDotManager.khg.cqe();
			Debug.Log(a.kbn());
		}
	}

	// Token: 0x06001798 RID: 6040 RVA: 0x000C719C File Offset: 0x000C539C
	[ContextMenu("显示系统状态")]
	public void cqu()
	{
		if (RedDotManager.khg != null)
		{
			int num = RedDotManager.khg.cpj(a.gy());
			int num2 = RedDotManager.khg.cpj(a.hle());
			Debug.Log(string.Format(a.kbo(), num, num2));
			return;
		}
		Debug.LogWarning(a.kbp());
	}

	// Token: 0x06001799 RID: 6041 RVA: 0x000C71FC File Offset: 0x000C53FC
	[ContextMenu("显示系统状态")]
	public void gvz()
	{
		if (RedDotManager.khg != null)
		{
			int num = RedDotManager.khg.cpj(a.kbq());
			int num2 = RedDotManager.khg.cpj(a.kbr());
			Debug.Log(string.Format(a.kbs(), num, num2));
			return;
		}
		Debug.LogWarning(a.kbt());
	}

	// Token: 0x0600179A RID: 6042 RVA: 0x000C725C File Offset: 0x000C545C
	private void dwx()
	{
		UIController uicontroller = UIController.oac;
		if (((uicontroller != null) ? uicontroller.uIMainMenu : null) != null)
		{
			UIMainMenu component = UIController.oac.uIMainMenu.GetComponent<UIMainMenu>();
			if (component != null)
			{
				if (component.monster_red_point == null)
				{
					Debug.LogWarning(a.kbu());
				}
				if (component.decorate_red_point == null)
				{
					Debug.LogWarning(a.kbv());
				}
				Debug.Log(a.kbw());
			}
		}
	}

	// Token: 0x04000717 RID: 1815
	[Header("测试功能")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool enableTestButtons;

	// Token: 0x04000718 RID: 1816
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public KeyCode triggerTestKey = KeyCode.T;

	// Token: 0x04000719 RID: 1817
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public KeyCode clearAllKey = KeyCode.C;
}
