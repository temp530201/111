using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000139 RID: 313
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class SpecialSkillManager : MonoBehaviour
{
	// Token: 0x0600182E RID: 6190 RVA: 0x000CC570 File Offset: 0x000CA770
	public void csm()
	{
		this.nur = false;
	}

	// Token: 0x0600182F RID: 6191 RVA: 0x000CC579 File Offset: 0x000CA779
	public void csn()
	{
		this.nur = !this.nur;
	}

	// Token: 0x170000A9 RID: 169
	// (get) Token: 0x06001830 RID: 6192 RVA: 0x000CC58A File Offset: 0x000CA78A
	// (set) Token: 0x06001831 RID: 6193 RVA: 0x000CC592 File Offset: 0x000CA792
	public bool nur
	{
		get
		{
			return this.kio;
		}
		private set
		{
			if (this.kio != value)
			{
				this.kio = value;
				Action<bool> onSpecialSkillStateChanged = this.OnSpecialSkillStateChanged;
				if (onSpecialSkillStateChanged != null)
				{
					onSpecialSkillStateChanged(value);
				}
				Debug.Log(string.Format(a.ktn(), value));
			}
		}
	}

	// Token: 0x06001832 RID: 6194 RVA: 0x000CC5CB File Offset: 0x000CA7CB
	public void dka()
	{
		this.nur = true;
	}

	// Token: 0x06001833 RID: 6195 RVA: 0x000CC5D4 File Offset: 0x000CA7D4
	public void cso(bool a)
	{
		this.nur = a;
	}

	// Token: 0x06001834 RID: 6196 RVA: 0x000CC5D4 File Offset: 0x000CA7D4
	public void jtz(bool a)
	{
		this.nur = a;
	}

	// Token: 0x06001835 RID: 6197 RVA: 0x000CC5CB File Offset: 0x000CA7CB
	public void hpo()
	{
		this.nur = true;
	}

	// Token: 0x06001836 RID: 6198 RVA: 0x000CC5CB File Offset: 0x000CA7CB
	public void csl()
	{
		this.nur = true;
	}

	// Token: 0x06001837 RID: 6199 RVA: 0x000CC58A File Offset: 0x000CA78A
	public bool pj()
	{
		return this.kio;
	}

	// Token: 0x06001838 RID: 6200 RVA: 0x000CC5DD File Offset: 0x000CA7DD
	private void hxh(bool a)
	{
		if (this.kio != a)
		{
			this.kio = a;
			Action<bool> onSpecialSkillStateChanged = this.OnSpecialSkillStateChanged;
			if (onSpecialSkillStateChanged != null)
			{
				onSpecialSkillStateChanged(a);
			}
			Debug.Log(string.Format(a.kto(), a));
		}
	}

	// Token: 0x0600183A RID: 6202 RVA: 0x000CC5CB File Offset: 0x000CA7CB
	public void mhw()
	{
		this.nur = true;
	}

	// Token: 0x0600183B RID: 6203 RVA: 0x000CC616 File Offset: 0x000CA816
	private void fkh(bool a)
	{
		if (this.kio != a)
		{
			this.kio = a;
			Action<bool> onSpecialSkillStateChanged = this.OnSpecialSkillStateChanged;
			if (onSpecialSkillStateChanged != null)
			{
				onSpecialSkillStateChanged(a);
			}
			Debug.Log(string.Format(a.ktp(), a));
		}
	}

	// Token: 0x0600183C RID: 6204 RVA: 0x000CC64F File Offset: 0x000CA84F
	private void ooc(bool a)
	{
		if (this.kio != a)
		{
			this.kio = a;
			Action<bool> onSpecialSkillStateChanged = this.OnSpecialSkillStateChanged;
			if (onSpecialSkillStateChanged != null)
			{
				onSpecialSkillStateChanged(a);
			}
			Debug.Log(string.Format(a.ktq(), a));
		}
	}

	// Token: 0x0600183D RID: 6205 RVA: 0x000CC579 File Offset: 0x000CA779
	public void moe()
	{
		this.nur = !this.nur;
	}

	// Token: 0x0600183E RID: 6206 RVA: 0x000CC58A File Offset: 0x000CA78A
	public bool kwv()
	{
		return this.kio;
	}

	// Token: 0x0400073E RID: 1854
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Action<bool> OnSpecialSkillStateChanged;

	// Token: 0x0400073F RID: 1855
	private bool kio;
}
