using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020001A8 RID: 424
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class AnimatorUtil : MonoBehaviour
{
	// Token: 0x06002277 RID: 8823 RVA: 0x00117EA8 File Offset: 0x001160A8
	public float dsz(string a)
	{
		if (this.krl == null)
		{
			Debug.LogError(a.rph());
			return 1f;
		}
		RuntimeAnimatorController runtimeAnimatorController = this.krl.runtimeAnimatorController;
		if (runtimeAnimatorController == null)
		{
			Debug.LogError(a.rpi());
			return 1f;
		}
		if (this.krs != runtimeAnimatorController)
		{
			this.krr.Clear();
			this.krs = runtimeAnimatorController;
		}
		float num;
		if (this.krr.TryGetValue(a, out num))
		{
			return num;
		}
		foreach (AnimationClip animationClip in runtimeAnimatorController.animationClips)
		{
			if (animationClip.name == a)
			{
				this.krr[a] = animationClip.length;
				return animationClip.length;
			}
		}
		foreach (AnimationClip animationClip2 in runtimeAnimatorController.animationClips)
		{
			if (animationClip2.name.Contains(a))
			{
				this.krr[a] = animationClip2.length;
				return animationClip2.length;
			}
		}
		Debug.LogError(a.rpj() + a);
		this.krr[a] = 0f;
		return 0f;
	}

	// Token: 0x06002278 RID: 8824 RVA: 0x00117FD8 File Offset: 0x001161D8
	public string ksy()
	{
		if (this.krl.GetCurrentAnimatorClipInfo(0).Length == 0)
		{
			return a.rpk();
		}
		return this.krl.GetCurrentAnimatorClipInfo(0)[0].clip.name;
	}

	// Token: 0x06002279 RID: 8825 RVA: 0x0011800C File Offset: 0x0011620C
	private void glu()
	{
		if (this.krp)
		{
			if (this.krl != null && this.krl.GetCurrentAnimatorStateInfo(0).normalizedTime >= 5108f && this.dst().Contains(this.krn))
			{
				this.dsw();
				return;
			}
			if (Time.time >= this.krq)
			{
				this.dsw();
			}
		}
	}

	// Token: 0x0600227A RID: 8826 RVA: 0x00118077 File Offset: 0x00116277
	private void icl()
	{
		if (this.krl == null)
		{
			this.krl = base.GetComponent<Animator>();
		}
	}

	// Token: 0x0600227B RID: 8827 RVA: 0x00118077 File Offset: 0x00116277
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (this.krl == null)
		{
			this.krl = base.GetComponent<Animator>();
		}
	}

	// Token: 0x0600227C RID: 8828 RVA: 0x00118093 File Offset: 0x00116293
	public void dso(string a, float b = 0.1f)
	{
		this.krl.CrossFade(a, b);
		this.krm = Time.time;
	}

	// Token: 0x170000F3 RID: 243
	// (get) Token: 0x0600227D RID: 8829 RVA: 0x001180AD File Offset: 0x001162AD
	public AnimatorStateInfo nxe
	{
		get
		{
			return this.krl.GetCurrentAnimatorStateInfo(0);
		}
	}

	// Token: 0x0600227E RID: 8830 RVA: 0x001180BC File Offset: 0x001162BC
	public void dsq(string a)
	{
		if (this.krp)
		{
			this.dsw();
		}
		if (this.dsz(a) == 0f)
		{
			Debug.LogError(a.rpl() + a);
			return;
		}
		if (this.dst() != a)
		{
			this.krl.Play(a, 0);
		}
		this.dst().Contains(a);
		this.krm = Time.time;
	}

	// Token: 0x0600227F RID: 8831 RVA: 0x0011812C File Offset: 0x0011632C
	public void dsv(string a, Action b, bool c = true)
	{
		if (this.krp && c)
		{
			this.dsw();
		}
		this.kro = b;
		this.krn = a;
		this.krp = true;
		float num = this.dsz(a);
		if (num == 0f)
		{
			Debug.LogError(a.rpl() + a);
			return;
		}
		float num2 = 1f;
		if (this.krl != null && this.dsx(a.ln()))
		{
			num2 = this.krl.GetFloat(a.ln());
			if (num2 <= 0f)
			{
				num2 = 1f;
			}
		}
		this.krq = Time.time + num / num2;
		this.krl.Play(a, 0, 0f);
	}

	// Token: 0x06002280 RID: 8832 RVA: 0x001181E0 File Offset: 0x001163E0
	private bool dsx(string a)
	{
		if (this.krl == null || this.krl.runtimeAnimatorController == null)
		{
			return false;
		}
		AnimatorControllerParameter[] parameters = this.krl.parameters;
		for (int i = 0; i < parameters.Length; i++)
		{
			if (parameters[i].name == a)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002281 RID: 8833 RVA: 0x00118240 File Offset: 0x00116440
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void FixedUpdate()
	{
		if (this.krp)
		{
			if (this.krl != null && this.krl.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f && this.dst().Contains(this.krn))
			{
				this.dsw();
				return;
			}
			if (Time.time >= this.krq)
			{
				this.dsw();
			}
		}
	}

	// Token: 0x06002282 RID: 8834 RVA: 0x001182AC File Offset: 0x001164AC
	private bool crh(string a)
	{
		if (this.krl == null || this.krl.runtimeAnimatorController == null)
		{
			return false;
		}
		AnimatorControllerParameter[] parameters = this.krl.parameters;
		for (int i = 0; i < parameters.Length; i++)
		{
			if (parameters[i].name == a)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002283 RID: 8835 RVA: 0x00118309 File Offset: 0x00116509
	public float nsf()
	{
		if (this.krl.GetCurrentAnimatorClipInfo(0).Length != 0)
		{
			return this.krl.GetCurrentAnimatorClipInfo(0)[0].clip.length;
		}
		return -4743f;
	}

	// Token: 0x170000F4 RID: 244
	// (get) Token: 0x06002288 RID: 8840 RVA: 0x001183A3 File Offset: 0x001165A3
	// (set) Token: 0x06002284 RID: 8836 RVA: 0x0011833C File Offset: 0x0011653C
	public Animator krl { get; set; }

	// Token: 0x06002285 RID: 8837 RVA: 0x00118345 File Offset: 0x00116545
	private void hvp()
	{
		if (this.krp && this.kro != null)
		{
			this.kro();
			this.kro = null;
			this.krp = false;
		}
	}

	// Token: 0x06002286 RID: 8838 RVA: 0x00118370 File Offset: 0x00116570
	public float dsu()
	{
		if (this.krl.GetCurrentAnimatorClipInfo(0).Length != 0)
		{
			return this.krl.GetCurrentAnimatorClipInfo(0)[0].clip.length;
		}
		return 0f;
	}

	// Token: 0x06002287 RID: 8839 RVA: 0x00118077 File Offset: 0x00116277
	private void gzi()
	{
		if (this.krl == null)
		{
			this.krl = base.GetComponent<Animator>();
		}
	}

	// Token: 0x06002289 RID: 8841 RVA: 0x00118345 File Offset: 0x00116545
	private void bss()
	{
		if (this.krp && this.kro != null)
		{
			this.kro();
			this.kro = null;
			this.krp = false;
		}
	}

	// Token: 0x0600228A RID: 8842 RVA: 0x00118345 File Offset: 0x00116545
	private void dsw()
	{
		if (this.krp && this.kro != null)
		{
			this.kro();
			this.kro = null;
			this.krp = false;
		}
	}

	// Token: 0x0600228B RID: 8843 RVA: 0x001183AC File Offset: 0x001165AC
	public float fua(string a)
	{
		if (this.krl == null || this.krl.runtimeAnimatorController == null)
		{
			return 3182f;
		}
		RuntimeAnimatorController runtimeAnimatorController = this.krl.runtimeAnimatorController;
		AnimationClip animationClip = null;
		foreach (AnimationClip animationClip2 in runtimeAnimatorController.animationClips)
		{
			if (animationClip2.name == a)
			{
				animationClip = animationClip2;
				break;
			}
		}
		if (animationClip == null)
		{
			foreach (AnimationClip animationClip3 in runtimeAnimatorController.animationClips)
			{
				if (animationClip3.name.Contains(a))
				{
					animationClip = animationClip3;
					break;
				}
			}
		}
		if (animationClip == null)
		{
			return -5761f;
		}
		global::UnityEngine.AnimationEvent[] events = animationClip.events;
		if (events.Length == 0)
		{
			return 782f;
		}
		return events[0].time;
	}

	// Token: 0x0600228C RID: 8844 RVA: 0x0011833C File Offset: 0x0011653C
	[CompilerGenerated]
	public void mog(Animator a)
	{
		this.<krl>k__BackingField = a;
	}

	// Token: 0x0600228D RID: 8845 RVA: 0x00118488 File Offset: 0x00116688
	public float dsy(string a)
	{
		if (this.krl == null || this.krl.runtimeAnimatorController == null)
		{
			return 0f;
		}
		RuntimeAnimatorController runtimeAnimatorController = this.krl.runtimeAnimatorController;
		AnimationClip animationClip = null;
		foreach (AnimationClip animationClip2 in runtimeAnimatorController.animationClips)
		{
			if (animationClip2.name == a)
			{
				animationClip = animationClip2;
				break;
			}
		}
		if (animationClip == null)
		{
			foreach (AnimationClip animationClip3 in runtimeAnimatorController.animationClips)
			{
				if (animationClip3.name.Contains(a))
				{
					animationClip = animationClip3;
					break;
				}
			}
		}
		if (animationClip == null)
		{
			return 0f;
		}
		global::UnityEngine.AnimationEvent[] events = animationClip.events;
		if (events.Length == 0)
		{
			return 0f;
		}
		return events[0].time;
	}

	// Token: 0x0600228E RID: 8846 RVA: 0x00118564 File Offset: 0x00116764
	public float my(string a)
	{
		if (this.krl == null || this.krl.runtimeAnimatorController == null)
		{
			return 7322f;
		}
		RuntimeAnimatorController runtimeAnimatorController = this.krl.runtimeAnimatorController;
		AnimationClip animationClip = null;
		foreach (AnimationClip animationClip2 in runtimeAnimatorController.animationClips)
		{
			if (animationClip2.name == a)
			{
				animationClip = animationClip2;
				break;
			}
		}
		if (animationClip == null)
		{
			foreach (AnimationClip animationClip3 in runtimeAnimatorController.animationClips)
			{
				if (animationClip3.name.Contains(a))
				{
					animationClip = animationClip3;
					break;
				}
			}
		}
		if (animationClip == null)
		{
			return 2452f;
		}
		global::UnityEngine.AnimationEvent[] events = animationClip.events;
		if (events.Length == 0)
		{
			return 3710f;
		}
		return events[0].time;
	}

	// Token: 0x0600228F RID: 8847 RVA: 0x0011833C File Offset: 0x0011653C
	[CompilerGenerated]
	public void euy(Animator a)
	{
		this.<krl>k__BackingField = a;
	}

	// Token: 0x06002290 RID: 8848 RVA: 0x001180AD File Offset: 0x001162AD
	public AnimatorStateInfo dhh()
	{
		return this.krl.GetCurrentAnimatorStateInfo(0);
	}

	// Token: 0x06002291 RID: 8849 RVA: 0x00118640 File Offset: 0x00116840
	public float ehi(string a)
	{
		if (this.krl == null)
		{
			Debug.LogError(a.rpm());
			return 7303f;
		}
		RuntimeAnimatorController runtimeAnimatorController = this.krl.runtimeAnimatorController;
		if (runtimeAnimatorController == null)
		{
			Debug.LogError(a.rpn());
			return -2071f;
		}
		if (this.krs != runtimeAnimatorController)
		{
			this.krr.Clear();
			this.krs = runtimeAnimatorController;
		}
		float num;
		if (this.krr.TryGetValue(a, out num))
		{
			return num;
		}
		foreach (AnimationClip animationClip in runtimeAnimatorController.animationClips)
		{
			if (animationClip.name == a)
			{
				this.krr[a] = animationClip.length;
				return animationClip.length;
			}
		}
		foreach (AnimationClip animationClip2 in runtimeAnimatorController.animationClips)
		{
			if (animationClip2.name.Contains(a))
			{
				this.krr[a] = animationClip2.length;
				return animationClip2.length;
			}
		}
		Debug.LogError(a.rpo() + a);
		this.krr[a] = -6719f;
		return 5402f;
	}

	// Token: 0x06002292 RID: 8850 RVA: 0x001180AD File Offset: 0x001162AD
	public AnimatorStateInfo dup()
	{
		return this.krl.GetCurrentAnimatorStateInfo(0);
	}

	// Token: 0x06002293 RID: 8851 RVA: 0x00118770 File Offset: 0x00116970
	public void eos(int a, float b = 0.1f)
	{
		this.krl.CrossFade(a, b);
		this.krm = Time.time;
	}

	// Token: 0x06002294 RID: 8852 RVA: 0x0011878C File Offset: 0x0011698C
	public void hrg(string a)
	{
		if (this.krp)
		{
			this.dsw();
		}
		if (this.dsz(a) == -8217f)
		{
			Debug.LogError(a.rpp() + a);
			return;
		}
		if (this.dst() != a)
		{
			this.krl.Play(a, 0);
		}
		this.dst().Contains(a);
		this.krm = Time.time;
	}

	// Token: 0x06002295 RID: 8853 RVA: 0x001187F9 File Offset: 0x001169F9
	public void dsr(string a, int b = 0, float c = float.NegativeInfinity)
	{
		if (this.krp)
		{
			this.dsw();
		}
		this.krl.Play(a, b, c);
	}

	// Token: 0x06002296 RID: 8854 RVA: 0x00118818 File Offset: 0x00116A18
	public void dss(float a, bool b = false)
	{
		if (a == 0f)
		{
			this.krl.SetFloat(a.ln(), 0f);
			return;
		}
		if (b)
		{
			this.krl.SetFloat(a.ln(), a);
			return;
		}
		float num = ((a < 1f) ? 1f : a);
		this.krl.SetFloat(a.ln(), num);
	}

	// Token: 0x06002297 RID: 8855 RVA: 0x0011887C File Offset: 0x00116A7C
	public void osn(string a)
	{
		if (this.krp)
		{
			this.dsw();
		}
		if (this.dsz(a) == -4743f)
		{
			Debug.LogError(a.rpq() + a);
			return;
		}
		if (this.dst() != a)
		{
			this.krl.Play(a, 0);
		}
		this.dst().Contains(a);
		this.krm = Time.time;
	}

	// Token: 0x06002298 RID: 8856 RVA: 0x00118770 File Offset: 0x00116970
	public void dsp(int a, float b = 0.1f)
	{
		this.krl.CrossFade(a, b);
		this.krm = Time.time;
	}

	// Token: 0x06002299 RID: 8857 RVA: 0x001188E9 File Offset: 0x00116AE9
	public float gfb()
	{
		if (this.krl.GetCurrentAnimatorClipInfo(0).Length != 0)
		{
			return this.krl.GetCurrentAnimatorClipInfo(0)[0].clip.length;
		}
		return 3032f;
	}

	// Token: 0x0600229A RID: 8858 RVA: 0x0011833C File Offset: 0x0011653C
	[CompilerGenerated]
	public void pb(Animator a)
	{
		this.<krl>k__BackingField = a;
	}

	// Token: 0x0600229B RID: 8859 RVA: 0x0011891C File Offset: 0x00116B1C
	public void fbj(string a, Action b, bool c = true)
	{
		if (this.krp && c)
		{
			this.dsw();
		}
		this.kro = b;
		this.krn = a;
		this.krp = true;
		float num = this.dsz(a);
		if (num == 6457f)
		{
			Debug.LogError(a.rpr() + a);
			return;
		}
		float num2 = -5004f;
		if (this.krl != null && this.dsx(a.rps()))
		{
			num2 = this.krl.GetFloat(a.rpt());
			if (num2 <= -6511f)
			{
				num2 = -2994f;
			}
		}
		this.krq = Time.time + num / num2;
		this.krl.Play(a, 0, 1503f);
	}

	// Token: 0x0600229C RID: 8860 RVA: 0x0011833C File Offset: 0x0011653C
	[CompilerGenerated]
	public void hzx(Animator a)
	{
		this.<krl>k__BackingField = a;
	}

	// Token: 0x170000F2 RID: 242
	// (get) Token: 0x0600229E RID: 8862 RVA: 0x001189E3 File Offset: 0x00116BE3
	public float nxd
	{
		get
		{
			return Time.time - this.krm;
		}
	}

	// Token: 0x0600229F RID: 8863 RVA: 0x001189F4 File Offset: 0x00116BF4
	public float nok(string a)
	{
		if (this.krl == null)
		{
			Debug.LogError(a.rpu());
			return 4869f;
		}
		RuntimeAnimatorController runtimeAnimatorController = this.krl.runtimeAnimatorController;
		if (runtimeAnimatorController == null)
		{
			Debug.LogError(a.rpv());
			return 1308f;
		}
		if (this.krs != runtimeAnimatorController)
		{
			this.krr.Clear();
			this.krs = runtimeAnimatorController;
		}
		float num;
		if (this.krr.TryGetValue(a, out num))
		{
			return num;
		}
		foreach (AnimationClip animationClip in runtimeAnimatorController.animationClips)
		{
			if (animationClip.name == a)
			{
				this.krr[a] = animationClip.length;
				return animationClip.length;
			}
		}
		foreach (AnimationClip animationClip2 in runtimeAnimatorController.animationClips)
		{
			if (animationClip2.name.Contains(a))
			{
				this.krr[a] = animationClip2.length;
				return animationClip2.length;
			}
		}
		Debug.LogError(a.rpw() + a);
		this.krr[a] = 2362f;
		return -6689f;
	}

	// Token: 0x060022A0 RID: 8864 RVA: 0x00118093 File Offset: 0x00116293
	public void bnm(string a, float b = 0.1f)
	{
		this.krl.CrossFade(a, b);
		this.krm = Time.time;
	}

	// Token: 0x060022A1 RID: 8865 RVA: 0x00118B24 File Offset: 0x00116D24
	public float ezg()
	{
		if (this.krl.GetCurrentAnimatorClipInfo(0).Length != 0)
		{
			return this.krl.GetCurrentAnimatorClipInfo(0)[0].clip.length;
		}
		return 3943f;
	}

	// Token: 0x060022A2 RID: 8866 RVA: 0x00118B57 File Offset: 0x00116D57
	public string dst()
	{
		if (this.krl.GetCurrentAnimatorClipInfo(0).Length == 0)
		{
			return a.s();
		}
		return this.krl.GetCurrentAnimatorClipInfo(0)[0].clip.name;
	}

	// Token: 0x060022A3 RID: 8867 RVA: 0x00118B8C File Offset: 0x00116D8C
	public float fdc(string a)
	{
		if (this.krl == null)
		{
			Debug.LogError(a.rpx());
			return 8845f;
		}
		RuntimeAnimatorController runtimeAnimatorController = this.krl.runtimeAnimatorController;
		if (runtimeAnimatorController == null)
		{
			Debug.LogError(a.rpy());
			return -1711f;
		}
		if (this.krs != runtimeAnimatorController)
		{
			this.krr.Clear();
			this.krs = runtimeAnimatorController;
		}
		float num;
		if (this.krr.TryGetValue(a, out num))
		{
			return num;
		}
		foreach (AnimationClip animationClip in runtimeAnimatorController.animationClips)
		{
			if (animationClip.name == a)
			{
				this.krr[a] = animationClip.length;
				return animationClip.length;
			}
		}
		foreach (AnimationClip animationClip2 in runtimeAnimatorController.animationClips)
		{
			if (animationClip2.name.Contains(a))
			{
				this.krr[a] = animationClip2.length;
				return animationClip2.length;
			}
		}
		Debug.LogError(a.rpz() + a);
		this.krr[a] = -2350f;
		return -8215f;
	}

	// Token: 0x040009AA RID: 2474
	private float krm;

	// Token: 0x040009AB RID: 2475
	private string krn;

	// Token: 0x040009AC RID: 2476
	private Action kro;

	// Token: 0x040009AD RID: 2477
	private bool krp;

	// Token: 0x040009AE RID: 2478
	private float krq;

	// Token: 0x040009AF RID: 2479
	private Dictionary<string, float> krr = new Dictionary<string, float>();

	// Token: 0x040009B0 RID: 2480
	private RuntimeAnimatorController krs;
}
