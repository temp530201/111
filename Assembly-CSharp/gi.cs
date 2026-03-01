using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using <PrivateImplementationDetails>{C44006B3-5E18-4FDF-83B7-40FD29B03D55};
using DG.Tweening;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020001AD RID: 429
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public static class gi
{
	// Token: 0x060022C6 RID: 8902 RVA: 0x0011A760 File Offset: 0x00118960
	public static void dtx(GameObject a, string b)
	{
		foreach (DOTweenAnimation dotweenAnimation in a.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.Kill(false);
				dotweenAnimation.tween.Rewind(true);
				Debug.Log(a.rxh() + b + a.rxi());
				return;
			}
		}
		Debug.LogWarning(string.Concat(new string[]
		{
			a.dmh(),
			b,
			a.rxj(),
			a.name,
			a.rxk()
		}));
	}

	// Token: 0x060022C7 RID: 8903 RVA: 0x0011A800 File Offset: 0x00118A00
	public static void dtm(Animator a, GameObject b, string c)
	{
		gi.gf gf = new gi.gf();
		gf.kru = b;
		if (gi.ksc.ContainsKey(gf.kru))
		{
			Animator animator = gi.ksc[gf.kru];
			if (animator != null)
			{
				animator.enabled = true;
			}
			gi.ksc.Remove(gf.kru);
		}
		if (a != null)
		{
			a.enabled = false;
			gi.ksc[gf.kru] = a;
		}
		gi.dtl(gf.kru, c);
		foreach (DOTweenAnimation dotweenAnimation in gf.kru.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == c && dotweenAnimation.tween != null)
			{
				Tween tween = dotweenAnimation.tween;
				TweenCallback tweenCallback;
				if ((tweenCallback = gf.krv) == null)
				{
					tweenCallback = (gf.krv = new TweenCallback(gf.dti));
				}
				tween.OnComplete(tweenCallback);
				return;
			}
		}
	}

	// Token: 0x060022C8 RID: 8904 RVA: 0x0011A8F4 File Offset: 0x00118AF4
	public static void dtp(GameObject a, string b)
	{
		a.transform.DOComplete(a);
		DOTweenAnimation[] components = a.GetComponents<DOTweenAnimation>();
		Tween tween = null;
		foreach (DOTweenAnimation dotweenAnimation in components)
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.PlayForward();
				tween = dotweenAnimation.tween;
			}
		}
		if (tween == null)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.rxl(),
				a.name,
				a.rxm(),
				b,
				a.rxn()
			}));
		}
	}

	// Token: 0x060022C9 RID: 8905 RVA: 0x0011A990 File Offset: 0x00118B90
	public static void jtf(GameObject a, string b)
	{
		a.transform.DOComplete(a);
		DOTweenAnimation[] components = a.GetComponents<DOTweenAnimation>();
		Tween tween = null;
		foreach (DOTweenAnimation dotweenAnimation in components)
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.Rewind(true);
				dotweenAnimation.tween.Play<Tween>();
				tween = dotweenAnimation.tween;
			}
		}
		if (tween == null)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.rxo(),
				a.name,
				a.rxp(),
				b,
				a.rxq()
			}));
		}
	}

	// Token: 0x060022CA RID: 8906 RVA: 0x0011AA37 File Offset: 0x00118C37
	// Note: this type is marked as 'beforefieldinit'.
	static gi()
	{
		b.b();
		gi.ksc = new Dictionary<GameObject, Animator>();
	}

	// Token: 0x060022CB RID: 8907 RVA: 0x0011AA4C File Offset: 0x00118C4C
	public static void eje(GameObject a, string b)
	{
		foreach (DOTweenAnimation dotweenAnimation in a.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == b)
			{
				dotweenAnimation.DORestart();
				Debug.Log(a.rxr() + b + a.rxs());
				return;
			}
		}
		Debug.LogWarning(string.Concat(new string[]
		{
			a.rxt(),
			b,
			a.rxu(),
			a.name,
			a.rxv()
		}));
	}

	// Token: 0x060022CC RID: 8908 RVA: 0x0011AAD4 File Offset: 0x00118CD4
	public static void dtr(GameObject a, string b, Action c)
	{
		gi.gg gg = new gi.gg();
		gg.krw = c;
		foreach (DOTweenAnimation dotweenAnimation in a.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				Tween tween = dotweenAnimation.tween;
				TweenCallback tweenCallback;
				if ((tweenCallback = gg.krx) == null)
				{
					tweenCallback = (gg.krx = new TweenCallback(gg.dtj));
				}
				tween.OnComplete(tweenCallback);
			}
		}
	}

	// Token: 0x060022CD RID: 8909 RVA: 0x0011AB4C File Offset: 0x00118D4C
	public static void ifl(GameObject a, string b, float c)
	{
		foreach (DOTweenAnimation dotweenAnimation in a.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.SetDelay(dotweenAnimation.tween.Delay() + c);
			}
		}
	}

	// Token: 0x060022CE RID: 8910 RVA: 0x0011ABA4 File Offset: 0x00118DA4
	public static void lpr(GameObject a, string b, Action c)
	{
		gi.gg gg = new gi.gg();
		gg.krw = c;
		foreach (DOTweenAnimation dotweenAnimation in a.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				Tween tween = dotweenAnimation.tween;
				TweenCallback tweenCallback;
				if ((tweenCallback = gg.krx) == null)
				{
					tweenCallback = (gg.krx = new TweenCallback(gg.dtj));
				}
				tween.OnComplete(tweenCallback);
			}
		}
	}

	// Token: 0x060022CF RID: 8911 RVA: 0x0011AC1C File Offset: 0x00118E1C
	public static void dtu(GameObject a, string b)
	{
		foreach (DOTweenAnimation dotweenAnimation in a.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.Complete();
				Debug.Log(a.rxh() + b + a.rxw());
				return;
			}
		}
		Debug.LogWarning(string.Concat(new string[]
		{
			a.dmh(),
			b,
			a.rxj(),
			a.name,
			a.rxk()
		}));
	}

	// Token: 0x060022D0 RID: 8912 RVA: 0x0011ACB0 File Offset: 0x00118EB0
	public static void kyq(GameObject a, string b)
	{
		foreach (DOTweenAnimation dotweenAnimation in a.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.Complete();
				Debug.Log(a.rxx() + b + a.rxy());
				return;
			}
		}
		Debug.LogWarning(string.Concat(new string[]
		{
			a.rxz(),
			b,
			a.rya(),
			a.name,
			a.ryb()
		}));
	}

	// Token: 0x060022D1 RID: 8913 RVA: 0x0011AD44 File Offset: 0x00118F44
	public static void kr(GameObject a, string b)
	{
		a.transform.DOComplete(a);
		DOTweenAnimation[] components = a.GetComponents<DOTweenAnimation>();
		Tween tween = null;
		foreach (DOTweenAnimation dotweenAnimation in components)
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.PlayForward();
				tween = dotweenAnimation.tween;
			}
		}
		if (tween == null)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.ryc(),
				a.name,
				a.ryd(),
				b,
				a.rye()
			}));
		}
	}

	// Token: 0x060022D2 RID: 8914 RVA: 0x0011ADE0 File Offset: 0x00118FE0
	public static void bjc(GameObject a, string b)
	{
		foreach (DOTweenAnimation dotweenAnimation in a.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.Rewind(true);
				Debug.Log(a.ryf() + b + a.ryg());
				return;
			}
		}
		Debug.LogWarning(string.Concat(new string[]
		{
			a.ryh(),
			b,
			a.ryi(),
			a.name,
			a.ryj()
		}));
	}

	// Token: 0x060022D3 RID: 8915 RVA: 0x0011AE74 File Offset: 0x00119074
	public static void dtq(GameObject a, string b)
	{
		a.transform.DOComplete(a);
		DOTweenAnimation[] components = a.GetComponents<DOTweenAnimation>();
		Tween tween = null;
		foreach (DOTweenAnimation dotweenAnimation in components)
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.Play<Tween>();
				tween = dotweenAnimation.tween;
			}
		}
		if (tween == null)
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.rxl(),
				a.name,
				a.rxm(),
				b,
				a.rxn()
			}));
		}
	}

	// Token: 0x060022D4 RID: 8916 RVA: 0x0011AF10 File Offset: 0x00119110
	public static void dxk(GameObject a, string b)
	{
		foreach (DOTweenAnimation dotweenAnimation in a.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == b)
			{
				dotweenAnimation.DORestart();
				Debug.Log(a.ryk() + b + a.ryl());
				return;
			}
		}
		Debug.LogWarning(string.Concat(new string[]
		{
			a.rym(),
			b,
			a.ryn(),
			a.name,
			a.ryo()
		}));
	}

	// Token: 0x060022D5 RID: 8917 RVA: 0x0011AF98 File Offset: 0x00119198
	public static void ktb(GameObject a, string b)
	{
		a.transform.DOComplete(a);
		DOTweenAnimation[] components = a.GetComponents<DOTweenAnimation>();
		Tween tween = null;
		foreach (DOTweenAnimation dotweenAnimation in components)
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.Rewind(true);
				dotweenAnimation.tween.Play<Tween>();
				tween = dotweenAnimation.tween;
			}
		}
		if (tween == null)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.ryp(),
				a.name,
				a.ryq(),
				b,
				a.ryr()
			}));
		}
	}

	// Token: 0x060022D6 RID: 8918 RVA: 0x0011B040 File Offset: 0x00119240
	public static void dtv(GameObject a)
	{
		DOTweenAnimation[] components = a.GetComponents<DOTweenAnimation>();
		int num = 0;
		foreach (DOTweenAnimation dotweenAnimation in components)
		{
			if (dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.Rewind(true);
				num++;
			}
		}
	}

	// Token: 0x060022D7 RID: 8919 RVA: 0x0011B080 File Offset: 0x00119280
	public static void dtw(GameObject a)
	{
		DOTweenAnimation[] components = a.GetComponents<DOTweenAnimation>();
		int num = 0;
		foreach (DOTweenAnimation dotweenAnimation in components)
		{
			if (dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.Complete();
				num++;
			}
		}
	}

	// Token: 0x060022D8 RID: 8920 RVA: 0x0011B0C0 File Offset: 0x001192C0
	public static void mdk(GameObject a, string b, float c)
	{
		foreach (DOTweenAnimation dotweenAnimation in a.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.SetDelay(dotweenAnimation.tween.Delay() + c);
			}
		}
	}

	// Token: 0x060022D9 RID: 8921 RVA: 0x0011B118 File Offset: 0x00119318
	public static void mel(GameObject a, string b)
	{
		foreach (DOTweenAnimation dotweenAnimation in a.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.Rewind(true);
				Debug.Log(a.rys() + b + a.ryt());
				return;
			}
		}
		Debug.LogWarning(string.Concat(new string[]
		{
			a.ryu(),
			b,
			a.ryv(),
			a.name,
			a.ryw()
		}));
	}

	// Token: 0x060022DA RID: 8922 RVA: 0x0011B1AC File Offset: 0x001193AC
	public static void bwm(Animator a, GameObject b, string c)
	{
		gi.gf gf = new gi.gf();
		gf.kru = b;
		if (gi.ksc.ContainsKey(gf.kru))
		{
			Animator animator = gi.ksc[gf.kru];
			if (animator != null)
			{
				animator.enabled = true;
			}
			gi.ksc.Remove(gf.kru);
		}
		if (a != null)
		{
			a.enabled = false;
			gi.ksc[gf.kru] = a;
		}
		gi.dtl(gf.kru, c);
		foreach (DOTweenAnimation dotweenAnimation in gf.kru.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == c && dotweenAnimation.tween != null)
			{
				Tween tween = dotweenAnimation.tween;
				TweenCallback tweenCallback;
				if ((tweenCallback = gf.krv) == null)
				{
					tweenCallback = (gf.krv = new TweenCallback(gf.dti));
				}
				tween.OnComplete(tweenCallback);
				return;
			}
		}
	}

	// Token: 0x060022DB RID: 8923 RVA: 0x0011B2A0 File Offset: 0x001194A0
	public static void yo(GameObject a, string b)
	{
		a.transform.DOComplete(a);
		DOTweenAnimation[] components = a.GetComponents<DOTweenAnimation>();
		Tween tween = null;
		foreach (DOTweenAnimation dotweenAnimation in components)
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.PlayForward();
				tween = dotweenAnimation.tween;
			}
		}
		if (tween == null)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.ryx(),
				a.name,
				a.ryy(),
				b,
				a.ryz()
			}));
		}
	}

	// Token: 0x060022DC RID: 8924 RVA: 0x0011B33C File Offset: 0x0011953C
	public static void lfl(GameObject a, string b)
	{
		foreach (DOTweenAnimation dotweenAnimation in a.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == b)
			{
				dotweenAnimation.DORestart();
				Debug.Log(a.rza() + b + a.rzb());
				return;
			}
		}
		Debug.LogWarning(string.Concat(new string[]
		{
			a.rzc(),
			b,
			a.rzd(),
			a.name,
			a.rze()
		}));
	}

	// Token: 0x060022DD RID: 8925 RVA: 0x0011B3C4 File Offset: 0x001195C4
	public static void dto(GameObject a, string b)
	{
		a.transform.DOComplete(a);
		DOTweenAnimation[] components = a.GetComponents<DOTweenAnimation>();
		Tween tween = null;
		foreach (DOTweenAnimation dotweenAnimation in components)
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.PlayBackwards();
				tween = dotweenAnimation.tween;
			}
		}
		if (tween == null)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.rxl(),
				a.name,
				a.rxm(),
				b,
				a.rxn()
			}));
		}
	}

	// Token: 0x060022DE RID: 8926 RVA: 0x0011B460 File Offset: 0x00119660
	public static void enm(GameObject a, string b, float c)
	{
		foreach (DOTweenAnimation dotweenAnimation in a.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.SetDelay(dotweenAnimation.tween.Delay() + c);
			}
		}
	}

	// Token: 0x060022DF RID: 8927 RVA: 0x0011B4B8 File Offset: 0x001196B8
	public static void dtt(GameObject a, string b)
	{
		foreach (DOTweenAnimation dotweenAnimation in a.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.Rewind(true);
				Debug.Log(a.rxh() + b + a.rzf());
				return;
			}
		}
		Debug.LogWarning(string.Concat(new string[]
		{
			a.dmh(),
			b,
			a.rxj(),
			a.name,
			a.rxk()
		}));
	}

	// Token: 0x060022E0 RID: 8928 RVA: 0x0011B54C File Offset: 0x0011974C
	public static void ftn(GameObject a, string b, Action c)
	{
		gi.gg gg = new gi.gg();
		gg.krw = c;
		foreach (DOTweenAnimation dotweenAnimation in a.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				Tween tween = dotweenAnimation.tween;
				TweenCallback tweenCallback;
				if ((tweenCallback = gg.krx) == null)
				{
					tweenCallback = (gg.krx = new TweenCallback(gg.dtj));
				}
				tween.OnComplete(tweenCallback);
			}
		}
	}

	// Token: 0x060022E1 RID: 8929 RVA: 0x0011B5C4 File Offset: 0x001197C4
	public static void bfd(GameObject a, string b)
	{
		a.transform.DOComplete(a);
		DOTweenAnimation[] components = a.GetComponents<DOTweenAnimation>();
		Tween tween = null;
		foreach (DOTweenAnimation dotweenAnimation in components)
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.PlayForward();
				tween = dotweenAnimation.tween;
			}
		}
		if (tween == null)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.rzg(),
				a.name,
				a.rzh(),
				b,
				a.rzi()
			}));
		}
	}

	// Token: 0x060022E2 RID: 8930 RVA: 0x0011B660 File Offset: 0x00119860
	public static void dtn(GameObject a, string b, float c)
	{
		foreach (DOTweenAnimation dotweenAnimation in a.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.SetDelay(dotweenAnimation.tween.Delay() + c);
			}
		}
	}

	// Token: 0x060022E3 RID: 8931 RVA: 0x0011B6B8 File Offset: 0x001198B8
	public static void byw(GameObject a, string b)
	{
		a.transform.DOComplete(a);
		DOTweenAnimation[] components = a.GetComponents<DOTweenAnimation>();
		Tween tween = null;
		foreach (DOTweenAnimation dotweenAnimation in components)
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.PlayBackwards();
				tween = dotweenAnimation.tween;
			}
		}
		if (tween == null)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.rzj(),
				a.name,
				a.rzk(),
				b,
				a.rzl()
			}));
		}
	}

	// Token: 0x060022E4 RID: 8932 RVA: 0x0011B754 File Offset: 0x00119954
	public static void inc(GameObject a, string b)
	{
		a.transform.DOComplete(a);
		DOTweenAnimation[] components = a.GetComponents<DOTweenAnimation>();
		Tween tween = null;
		foreach (DOTweenAnimation dotweenAnimation in components)
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.PlayBackwards();
				tween = dotweenAnimation.tween;
			}
		}
		if (tween == null)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.rzm(),
				a.name,
				a.rzn(),
				b,
				a.rzo()
			}));
		}
	}

	// Token: 0x060022E5 RID: 8933 RVA: 0x0011B7F0 File Offset: 0x001199F0
	public static void egs(GameObject a, string b)
	{
		a.transform.DOComplete(a);
		DOTweenAnimation[] components = a.GetComponents<DOTweenAnimation>();
		Tween tween = null;
		foreach (DOTweenAnimation dotweenAnimation in components)
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.PlayBackwards();
				tween = dotweenAnimation.tween;
			}
		}
		if (tween == null)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.rzp(),
				a.name,
				a.rzq(),
				b,
				a.rzr()
			}));
		}
	}

	// Token: 0x060022E6 RID: 8934 RVA: 0x0011B88C File Offset: 0x00119A8C
	public static void mbx(GameObject a, string b)
	{
		foreach (DOTweenAnimation dotweenAnimation in a.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == b)
			{
				dotweenAnimation.DORestart();
				Debug.Log(a.rzs() + b + a.rzt());
				return;
			}
		}
		Debug.LogWarning(string.Concat(new string[]
		{
			a.rzu(),
			b,
			a.rzv(),
			a.name,
			a.rzw()
		}));
	}

	// Token: 0x060022E7 RID: 8935 RVA: 0x0011B914 File Offset: 0x00119B14
	public static void jly(Animator a, GameObject b, string c)
	{
		gi.gf gf = new gi.gf();
		gf.kru = b;
		if (gi.ksc.ContainsKey(gf.kru))
		{
			Animator animator = gi.ksc[gf.kru];
			if (animator != null)
			{
				animator.enabled = true;
			}
			gi.ksc.Remove(gf.kru);
		}
		if (a != null)
		{
			a.enabled = false;
			gi.ksc[gf.kru] = a;
		}
		gi.dtl(gf.kru, c);
		foreach (DOTweenAnimation dotweenAnimation in gf.kru.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == c && dotweenAnimation.tween != null)
			{
				Tween tween = dotweenAnimation.tween;
				TweenCallback tweenCallback;
				if ((tweenCallback = gf.krv) == null)
				{
					tweenCallback = (gf.krv = new TweenCallback(gf.dti));
				}
				tween.OnComplete(tweenCallback);
				return;
			}
		}
	}

	// Token: 0x060022E8 RID: 8936 RVA: 0x0011BA08 File Offset: 0x00119C08
	public static void jgk(Animator a, GameObject b, string c)
	{
		gi.gf gf = new gi.gf();
		gf.kru = b;
		if (gi.ksc.ContainsKey(gf.kru))
		{
			Animator animator = gi.ksc[gf.kru];
			if (animator != null)
			{
				animator.enabled = true;
			}
			gi.ksc.Remove(gf.kru);
		}
		if (a != null)
		{
			a.enabled = false;
			gi.ksc[gf.kru] = a;
		}
		gi.dtl(gf.kru, c);
		foreach (DOTweenAnimation dotweenAnimation in gf.kru.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == c && dotweenAnimation.tween != null)
			{
				Tween tween = dotweenAnimation.tween;
				TweenCallback tweenCallback;
				if ((tweenCallback = gf.krv) == null)
				{
					tweenCallback = (gf.krv = new TweenCallback(gf.dti));
				}
				tween.OnComplete(tweenCallback);
				return;
			}
		}
	}

	// Token: 0x060022E9 RID: 8937 RVA: 0x0011BAFC File Offset: 0x00119CFC
	public static void fvo(GameObject a, string b)
	{
		foreach (DOTweenAnimation dotweenAnimation in a.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.Rewind(true);
				Debug.Log(a.rzx() + b + a.rzy());
				return;
			}
		}
		Debug.LogWarning(string.Concat(new string[]
		{
			a.rzz(),
			b,
			a.saa(),
			a.name,
			a.sab()
		}));
	}

	// Token: 0x060022EA RID: 8938 RVA: 0x0011BB90 File Offset: 0x00119D90
	public static void gff(GameObject a, string b)
	{
		foreach (DOTweenAnimation dotweenAnimation in a.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.Rewind(true);
				Debug.Log(a.sac() + b + a.sad());
				return;
			}
		}
		Debug.LogWarning(string.Concat(new string[]
		{
			a.sae(),
			b,
			a.saf(),
			a.name,
			a.sag()
		}));
	}

	// Token: 0x060022EB RID: 8939 RVA: 0x0011BC24 File Offset: 0x00119E24
	public static void lrv(Animator a, GameObject b, string c)
	{
		gi.gf gf = new gi.gf();
		gf.kru = b;
		if (gi.ksc.ContainsKey(gf.kru))
		{
			Animator animator = gi.ksc[gf.kru];
			if (animator != null)
			{
				animator.enabled = true;
			}
			gi.ksc.Remove(gf.kru);
		}
		if (a != null)
		{
			a.enabled = false;
			gi.ksc[gf.kru] = a;
		}
		gi.dtl(gf.kru, c);
		foreach (DOTweenAnimation dotweenAnimation in gf.kru.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == c && dotweenAnimation.tween != null)
			{
				Tween tween = dotweenAnimation.tween;
				TweenCallback tweenCallback;
				if ((tweenCallback = gf.krv) == null)
				{
					tweenCallback = (gf.krv = new TweenCallback(gf.dti));
				}
				tween.OnComplete(tweenCallback);
				return;
			}
		}
	}

	// Token: 0x060022EC RID: 8940 RVA: 0x0011BD18 File Offset: 0x00119F18
	public static void imr(GameObject a, string b, float c)
	{
		foreach (DOTweenAnimation dotweenAnimation in a.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.SetDelay(dotweenAnimation.tween.Delay() + c);
			}
		}
	}

	// Token: 0x060022ED RID: 8941 RVA: 0x0011BD70 File Offset: 0x00119F70
	public static void dts<a, b>(GameObject a, string b, Action<a, b> c, a d, b e)
	{
		gi.gh<a, b> gh = new gi.gh<a, b>();
		gh.kry = c;
		gh.krz = d;
		gh.ksa = e;
		foreach (DOTweenAnimation dotweenAnimation in a.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				Debug.Log(a.gameObject.name + b + a.sah());
				Tween tween = dotweenAnimation.tween;
				TweenCallback tweenCallback;
				if ((tweenCallback = gh.ksb) == null)
				{
					tweenCallback = (gh.ksb = new TweenCallback(gh.dtk));
				}
				tween.OnComplete(tweenCallback);
			}
		}
	}

	// Token: 0x060022EE RID: 8942 RVA: 0x0011BE10 File Offset: 0x0011A010
	public static void dty(GameObject a, string b)
	{
		foreach (DOTweenAnimation dotweenAnimation in a.GetComponents<DOTweenAnimation>())
		{
			if (dotweenAnimation.id == b)
			{
				dotweenAnimation.DORestart();
				Debug.Log(a.rxh() + b + a.sai());
				return;
			}
		}
		Debug.LogWarning(string.Concat(new string[]
		{
			a.dmh(),
			b,
			a.rxj(),
			a.name,
			a.rxk()
		}));
	}

	// Token: 0x060022EF RID: 8943 RVA: 0x0011BE98 File Offset: 0x0011A098
	public static void ego(GameObject a, string b)
	{
		a.transform.DOComplete(a);
		DOTweenAnimation[] components = a.GetComponents<DOTweenAnimation>();
		Tween tween = null;
		foreach (DOTweenAnimation dotweenAnimation in components)
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.Rewind(true);
				dotweenAnimation.tween.Play<Tween>();
				tween = dotweenAnimation.tween;
			}
		}
		if (tween == null)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.saj(),
				a.name,
				a.sak(),
				b,
				a.sal()
			}));
		}
	}

	// Token: 0x060022F0 RID: 8944 RVA: 0x0011BF40 File Offset: 0x0011A140
	public static void dtl(GameObject a, string b)
	{
		a.transform.DOComplete(a);
		DOTweenAnimation[] components = a.GetComponents<DOTweenAnimation>();
		Tween tween = null;
		foreach (DOTweenAnimation dotweenAnimation in components)
		{
			if (dotweenAnimation.id == b && dotweenAnimation.tween != null)
			{
				dotweenAnimation.tween.Rewind(true);
				dotweenAnimation.tween.Play<Tween>();
				tween = dotweenAnimation.tween;
			}
		}
		if (tween == null)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.rxl(),
				a.name,
				a.rxm(),
				b,
				a.rxn()
			}));
		}
	}

	// Token: 0x040009B4 RID: 2484
	private static Dictionary<GameObject, Animator> ksc;

	// Token: 0x020001AE RID: 430
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class gf
	{
		// Token: 0x060022F1 RID: 8945 RVA: 0x0011BFE8 File Offset: 0x0011A1E8
		internal void nlf()
		{
			if (gi.ksc.ContainsKey(this.kru))
			{
				Animator animator = gi.ksc[this.kru];
				if (animator != null)
				{
					animator.enabled = true;
				}
				gi.ksc.Remove(this.kru);
			}
		}

		// Token: 0x060022F2 RID: 8946 RVA: 0x0011C03C File Offset: 0x0011A23C
		internal void mds()
		{
			if (gi.ksc.ContainsKey(this.kru))
			{
				Animator animator = gi.ksc[this.kru];
				if (animator != null)
				{
					animator.enabled = true;
				}
				gi.ksc.Remove(this.kru);
			}
		}

		// Token: 0x060022F4 RID: 8948 RVA: 0x0011C090 File Offset: 0x0011A290
		internal void hjt()
		{
			if (gi.ksc.ContainsKey(this.kru))
			{
				Animator animator = gi.ksc[this.kru];
				if (animator != null)
				{
					animator.enabled = true;
				}
				gi.ksc.Remove(this.kru);
			}
		}

		// Token: 0x060022F5 RID: 8949 RVA: 0x0011C0E4 File Offset: 0x0011A2E4
		internal void dti()
		{
			if (gi.ksc.ContainsKey(this.kru))
			{
				Animator animator = gi.ksc[this.kru];
				if (animator != null)
				{
					animator.enabled = true;
				}
				gi.ksc.Remove(this.kru);
			}
		}

		// Token: 0x040009B5 RID: 2485
		public GameObject kru;

		// Token: 0x040009B6 RID: 2486
		public TweenCallback krv;
	}

	// Token: 0x020001AF RID: 431
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class gg
	{
		// Token: 0x060022F7 RID: 8951 RVA: 0x0011C135 File Offset: 0x0011A335
		internal void efk()
		{
			this.krw();
		}

		// Token: 0x060022F8 RID: 8952 RVA: 0x0011C135 File Offset: 0x0011A335
		internal void dtj()
		{
			this.krw();
		}

		// Token: 0x060022F9 RID: 8953 RVA: 0x0011C135 File Offset: 0x0011A335
		internal void lie()
		{
			this.krw();
		}

		// Token: 0x060022FA RID: 8954 RVA: 0x0011C135 File Offset: 0x0011A335
		internal void ty()
		{
			this.krw();
		}

		// Token: 0x060022FB RID: 8955 RVA: 0x0011C135 File Offset: 0x0011A335
		internal void jo()
		{
			this.krw();
		}

		// Token: 0x040009B7 RID: 2487
		public Action krw;

		// Token: 0x040009B8 RID: 2488
		public TweenCallback krx;
	}

	// Token: 0x020001B0 RID: 432
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class gh<a, b>
	{
		// Token: 0x060022FC RID: 8956 RVA: 0x0011C142 File Offset: 0x0011A342
		internal void dtk()
		{
			this.kry(this.krz, this.ksa);
		}

		// Token: 0x040009B9 RID: 2489
		public Action<a, b> kry;

		// Token: 0x040009BA RID: 2490
		public a krz;

		// Token: 0x040009BB RID: 2491
		public b ksa;

		// Token: 0x040009BC RID: 2492
		public TweenCallback ksb;
	}
}
