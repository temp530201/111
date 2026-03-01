using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000007 RID: 7
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BehaviorSelection : MonoBehaviour
{
	// Token: 0x06000011 RID: 17 RVA: 0x000020DF File Offset: 0x000002DF
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private IEnumerator EnableBehavior()
	{
		yield return new WaitForSeconds(0.5f);
		this.jbv[(int)this.jbx].EnableBehavior();
		if (this.jbx == BehaviorSelection.a.LeaderFollow)
		{
			this.jbv[17].EnableBehavior();
		}
		yield break;
	}

	// Token: 0x06000012 RID: 18 RVA: 0x000020F0 File Offset: 0x000002F0
	private string end()
	{
		string text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.a();
		switch (this.jbx)
		{
		case BehaviorSelection.a.MoveTowards:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.b();
			break;
		case BehaviorSelection.a.RotateTowards:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.c();
			break;
		case BehaviorSelection.a.Seek:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.d();
			break;
		case BehaviorSelection.a.Flee:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.e();
			break;
		case BehaviorSelection.a.Pursue:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.f();
			break;
		case BehaviorSelection.a.Evade:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.g();
			break;
		case BehaviorSelection.a.Follow:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.h();
			break;
		case BehaviorSelection.a.Patrol:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.i();
			break;
		case BehaviorSelection.a.Cover:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.j();
			break;
		case BehaviorSelection.a.Wander:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.k();
			break;
		case BehaviorSelection.a.Search:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.l();
			break;
		case BehaviorSelection.a.WithinDistance:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.m();
			break;
		case BehaviorSelection.a.CanSeeObject:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.n();
			break;
		case BehaviorSelection.a.CanHearObject:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.o();
			break;
		case BehaviorSelection.a.Flock:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.p();
			break;
		case BehaviorSelection.a.LeaderFollow:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.q();
			break;
		case BehaviorSelection.a.Queue:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.r();
			break;
		}
		return text;
	}

	// Token: 0x06000013 RID: 19 RVA: 0x000021EC File Offset: 0x000003EC
	private string ul()
	{
		string text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.s();
		switch (this.jbx)
		{
		case BehaviorSelection.a.MoveTowards:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.t();
			break;
		case BehaviorSelection.a.RotateTowards:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.u();
			break;
		case BehaviorSelection.a.Seek:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.v();
			break;
		case BehaviorSelection.a.Flee:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.w();
			break;
		case BehaviorSelection.a.Pursue:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.x();
			break;
		case BehaviorSelection.a.Evade:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.y();
			break;
		case BehaviorSelection.a.Follow:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.z();
			break;
		case BehaviorSelection.a.Patrol:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.ba();
			break;
		case BehaviorSelection.a.Cover:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.bb();
			break;
		case BehaviorSelection.a.Wander:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.bc();
			break;
		case BehaviorSelection.a.Search:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.bd();
			break;
		case BehaviorSelection.a.WithinDistance:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.be();
			break;
		case BehaviorSelection.a.CanSeeObject:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.bf();
			break;
		case BehaviorSelection.a.CanHearObject:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.bg();
			break;
		case BehaviorSelection.a.Flock:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.bh();
			break;
		case BehaviorSelection.a.LeaderFollow:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.bi();
			break;
		case BehaviorSelection.a.Queue:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.bj();
			break;
		}
		return text;
	}

	// Token: 0x06000014 RID: 20 RVA: 0x000022E8 File Offset: 0x000004E8
	private static string um(string a)
	{
		a = new Regex(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.bk(), RegexOptions.IgnorePatternWhitespace).Replace(a, global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.bl());
		return (char.ToUpper(a[0]).ToString() + a.Substring(1)).Trim();
	}

	// Token: 0x06000015 RID: 21 RVA: 0x00002338 File Offset: 0x00000538
	private void kl()
	{
		this.uo();
		switch (this.jbx)
		{
		case BehaviorSelection.a.MoveTowards:
			this.marker.transform.position = new Vector3(-4824f, -9826f, -2411f);
			this.marker.SetActive(true);
			this.mainBot.transform.position = new Vector3(857f, -817f, 658f);
			this.mainBot.transform.eulerAngles = new Vector3(-4270f, 4033f, 2413f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.RotateTowards:
			this.marker.transform.position = new Vector3(-1090f, -586f, 9604f);
			this.marker.SetActive(true);
			this.mainBot.transform.position = new Vector3(2287f, -738f, 9071f);
			this.mainBot.transform.eulerAngles = new Vector3(8465f, -8523f, 6669f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.Seek:
			this.marker.transform.position = new Vector3(9104f, 3271f, 3255f);
			this.marker.SetActive(true);
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.bm()].time = 846f;
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.bn()].speed = 9668f;
			this.jbw.Play(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.bo());
			this.mainBot.transform.position = new Vector3(-6753f, 9742f, -527f);
			this.mainBot.transform.eulerAngles = new Vector3(-7884f, -9150f, 5164f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.Flee:
			this.marker.transform.position = new Vector3(9779f, -3922f, -3740f);
			this.marker.SetActive(true);
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.bp()].time = -5944f;
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.bq()].speed = -9864f;
			this.jbw.Play(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.br());
			this.mainBot.transform.position = new Vector3(-7400f, -9189f, -1413f);
			this.mainBot.transform.eulerAngles = new Vector3(7890f, 5957f, 6389f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.Pursue:
			this.marker.transform.position = new Vector3(-3519f, -5337f, 7022f);
			this.marker.SetActive(true);
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.bs()].time = 4143f;
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.bt()].speed = -9540f;
			this.jbw.Play(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.bu());
			this.mainBot.transform.position = new Vector3(7939f, -330f, -5584f);
			this.mainBot.transform.eulerAngles = new Vector3(8113f, 1077f, 6544f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.Evade:
			this.marker.transform.position = new Vector3(5820f, 8313f, 2498f);
			this.marker.SetActive(true);
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.bv()].time = 6143f;
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.bw()].speed = -7068f;
			this.jbw.Play(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.bx());
			this.mainBot.transform.position = new Vector3(5662f, -2370f, -4934f);
			this.mainBot.transform.eulerAngles = new Vector3(5502f, -2337f, -656f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.Follow:
			this.marker.transform.position = new Vector3(-7416f, -4252f, 42f);
			this.marker.SetActive(true);
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.by()].time = 2948f;
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.bz()].speed = -4782f;
			this.jbw.Play(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.ca());
			this.mainBot.transform.position = new Vector3(6154f, -5060f, 8398f);
			this.mainBot.transform.eulerAngles = new Vector3(8982f, 5688f, -7175f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.Patrol:
		{
			for (int i = 0; i < this.waypoints.Length; i++)
			{
				this.waypoints[i].SetActive(true);
			}
			this.mainBot.transform.position = new Vector3(3171f, 4937f, 181f);
			this.mainBot.transform.eulerAngles = new Vector3(-129f, -3264f, 9525f);
			this.mainBot.SetActive(true);
			break;
		}
		case BehaviorSelection.a.Cover:
			this.mainBot.transform.position = new Vector3(9432f, 1063f, -8917f);
			this.mainBot.transform.eulerAngles = new Vector3(-9285f, -5711f, -8811f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.Wander:
			this.mainBot.transform.position = new Vector3(-3681f, 9864f, 8245f);
			this.mainBot.transform.eulerAngles = new Vector3(2549f, -2860f, -100f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.Search:
			this.marker.transform.position = new Vector3(3773f, -9145f, 6689f);
			this.marker.SetActive(true);
			this.mainBot.transform.position = new Vector3(-4220f, -2126f, 9703f);
			this.mainBot.transform.eulerAngles = new Vector3(6559f, 28f, 4120f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.WithinDistance:
			this.marker.SetActive(true);
			this.marker.transform.position = new Vector3(9027f, -2135f, -189f);
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.cb()].time = -6802f;
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.cc()].speed = 2546f;
			this.jbw.Play(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.cd());
			this.mainBot.transform.position = new Vector3(5707f, 5354f, 2832f);
			this.mainBot.transform.eulerAngles = new Vector3(-743f, -9416f, 5094f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.CanSeeObject:
			this.marker.SetActive(true);
			this.marker.transform.position = new Vector3(-3498f, 9005f, 6179f);
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.ce()].time = -8814f;
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.cf()].speed = 2083f;
			this.jbw.Play(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.cg());
			this.jbw.enabled = true;
			this.mainBot.transform.position = new Vector3(4096f, -8283f, -6876f);
			this.mainBot.transform.eulerAngles = new Vector3(6214f, -6793f, 8596f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.CanHearObject:
			this.marker.SetActive(true);
			this.marker.transform.position = new Vector3(-1360f, 7727f, -4061f);
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.ch()].time = -6468f;
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.ci()].speed = 2915f;
			this.jbw.Play(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.cj());
			this.mainBot.transform.position = new Vector3(-5107f, 5183f, -9291f);
			this.mainBot.transform.eulerAngles = new Vector3(9118f, 9591f, -4568f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.Flock:
		{
			Camera.main.transform.position = new Vector3(7719f, -9031f, -1175f);
			for (int j = 0; j < this.flockGroup.transform.childCount; j++)
			{
				this.flockGroup.transform.GetChild(j).gameObject.SetActive(true);
			}
			break;
		}
		case BehaviorSelection.a.LeaderFollow:
		{
			for (int k = 0; k < this.waypointsA.Length; k++)
			{
				this.waypointsA[k].SetActive(true);
			}
			this.mainBot.transform.position = new Vector3(-9767f, 3720f, 5215f);
			this.mainBot.SetActive(true);
			Camera.main.transform.position = new Vector3(-105f, -5692f, 4361f);
			for (int l = 0; l < this.followGroup.transform.childCount; l++)
			{
				this.followGroup.transform.GetChild(l).gameObject.SetActive(true);
			}
			break;
		}
		case BehaviorSelection.a.Queue:
		{
			this.marker.transform.position = new Vector3(-7302f, 6600f, 6972f);
			for (int m = 0; m < this.queueGroup.transform.childCount; m++)
			{
				this.queueGroup.transform.GetChild(m).gameObject.SetActive(true);
			}
			break;
		}
		}
		base.StartCoroutine(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.ck());
	}

	// Token: 0x06000016 RID: 22 RVA: 0x00002E64 File Offset: 0x00001064
	private void uo()
	{
		base.StopCoroutine(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.cl());
		this.jbv[(int)this.jby].DisableBehavior();
		if (this.jby == BehaviorSelection.a.LeaderFollow)
		{
			this.jbv[17].DisableBehavior();
		}
		this.jbw.Stop();
		this.marker.SetActive(false);
		this.mainBot.SetActive(false);
		Camera.main.transform.position = new Vector3(0f, 90f, 0f);
		for (int i = 0; i < this.flockGroup.transform.childCount; i++)
		{
			this.flockGroup.transform.GetChild(i).gameObject.SetActive(false);
			this.flockGroup.transform.GetChild(i).transform.position = this.jbp[i];
			this.flockGroup.transform.GetChild(i).transform.rotation = this.jbs[i];
		}
		for (int j = 0; j < this.followGroup.transform.childCount; j++)
		{
			this.followGroup.transform.GetChild(j).gameObject.SetActive(false);
			this.followGroup.transform.GetChild(j).transform.position = this.jbq[j];
			this.followGroup.transform.GetChild(j).transform.rotation = this.jbt[j];
		}
		for (int k = 0; k < this.queueGroup.transform.childCount; k++)
		{
			this.queueGroup.transform.GetChild(k).gameObject.SetActive(false);
			this.queueGroup.transform.GetChild(k).transform.position = this.jbr[k];
			this.queueGroup.transform.GetChild(k).transform.rotation = this.jbu[k];
		}
		for (int l = 0; l < this.waypoints.Length; l++)
		{
			this.waypoints[l].SetActive(false);
		}
		for (int m = 0; m < this.waypointsA.Length; m++)
		{
			this.waypointsA[m].SetActive(false);
		}
	}

	// Token: 0x06000017 RID: 23 RVA: 0x000030D4 File Offset: 0x000012D4
	private string cmq()
	{
		string text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.cm();
		switch (this.jbx)
		{
		case BehaviorSelection.a.MoveTowards:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.cn();
			break;
		case BehaviorSelection.a.RotateTowards:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.co();
			break;
		case BehaviorSelection.a.Seek:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.cp();
			break;
		case BehaviorSelection.a.Flee:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.cq();
			break;
		case BehaviorSelection.a.Pursue:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.cr();
			break;
		case BehaviorSelection.a.Evade:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.cs();
			break;
		case BehaviorSelection.a.Follow:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.ct();
			break;
		case BehaviorSelection.a.Patrol:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.cu();
			break;
		case BehaviorSelection.a.Cover:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.cv();
			break;
		case BehaviorSelection.a.Wander:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.cw();
			break;
		case BehaviorSelection.a.Search:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.cx();
			break;
		case BehaviorSelection.a.WithinDistance:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.cy();
			break;
		case BehaviorSelection.a.CanSeeObject:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.cz();
			break;
		case BehaviorSelection.a.CanHearObject:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.da();
			break;
		case BehaviorSelection.a.Flock:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.db();
			break;
		case BehaviorSelection.a.LeaderFollow:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dc();
			break;
		case BehaviorSelection.a.Queue:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dd();
			break;
		}
		return text;
	}

	// Token: 0x06000018 RID: 24 RVA: 0x000031D0 File Offset: 0x000013D0
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnGUI()
	{
		GUILayout.BeginVertical(new GUILayoutOption[] { GUILayout.Width(300f) });
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		if (GUILayout.Button(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.de(), Array.Empty<GUILayoutOption>()))
		{
			this.jby = this.jbx;
			this.jbx = (this.jbx - 1) % BehaviorSelection.a.Last;
			if (this.jbx < BehaviorSelection.a.MoveTowards)
			{
				this.jbx = BehaviorSelection.a.Queue;
			}
			this.un();
		}
		GUILayout.Box(BehaviorSelection.um(this.jbx.ToString()), new GUILayoutOption[] { GUILayout.Width(220f) });
		if (GUILayout.Button(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.df(), Array.Empty<GUILayoutOption>()))
		{
			this.jby = this.jbx;
			this.jbx = (this.jbx + 1) % BehaviorSelection.a.Last;
			this.un();
		}
		GUILayout.EndHorizontal();
		GUILayout.Box(this.ul(), this.descriptionGUISkin.box, Array.Empty<GUILayoutOption>());
		if (this.jbx == BehaviorSelection.a.CanHearObject && GUILayout.Button(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dg(), Array.Empty<GUILayoutOption>()))
		{
			this.marker.GetComponent<AudioSource>().Play();
		}
		GUILayout.EndVertical();
	}

	// Token: 0x06000019 RID: 25 RVA: 0x000032F8 File Offset: 0x000014F8
	private void iwb()
	{
		base.StopCoroutine(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dh());
		this.jbv[(int)this.jby].DisableBehavior();
		if (this.jby == (BehaviorSelection.a)(-7))
		{
			this.jbv[-20].DisableBehavior();
		}
		this.jbw.Stop();
		this.marker.SetActive(false);
		this.mainBot.SetActive(false);
		Camera.main.transform.position = new Vector3(-1834f, -2957f, 6655f);
		for (int i = 0; i < this.flockGroup.transform.childCount; i++)
		{
			this.flockGroup.transform.GetChild(i).gameObject.SetActive(false);
			this.flockGroup.transform.GetChild(i).transform.position = this.jbp[i];
			this.flockGroup.transform.GetChild(i).transform.rotation = this.jbs[i];
		}
		for (int j = 0; j < this.followGroup.transform.childCount; j++)
		{
			this.followGroup.transform.GetChild(j).gameObject.SetActive(false);
			this.followGroup.transform.GetChild(j).transform.position = this.jbq[j];
			this.followGroup.transform.GetChild(j).transform.rotation = this.jbt[j];
		}
		for (int k = 0; k < this.queueGroup.transform.childCount; k++)
		{
			this.queueGroup.transform.GetChild(k).gameObject.SetActive(false);
			this.queueGroup.transform.GetChild(k).transform.position = this.jbr[k];
			this.queueGroup.transform.GetChild(k).transform.rotation = this.jbu[k];
		}
		for (int l = 0; l < this.waypoints.Length; l++)
		{
			this.waypoints[l].SetActive(false);
		}
		for (int m = 0; m < this.waypointsA.Length; m++)
		{
			this.waypointsA[m].SetActive(false);
		}
	}

	// Token: 0x0600001B RID: 27 RVA: 0x0000357C File Offset: 0x0000177C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Start()
	{
		BehaviorTree[] array = this.mainBot.GetComponents<BehaviorTree>();
		for (int i = 0; i < array.Length; i++)
		{
			this.jbv.Add(array[i].Group, array[i]);
		}
		array = Camera.main.GetComponents<BehaviorTree>();
		for (int j = 0; j < array.Length; j++)
		{
			this.jbv.Add(array[j].Group, array[j]);
		}
		this.jbp = new Vector3[this.flockGroup.transform.childCount];
		this.jbs = new Quaternion[this.flockGroup.transform.childCount];
		for (int k = 0; k < this.flockGroup.transform.childCount; k++)
		{
			this.flockGroup.transform.GetChild(k).gameObject.SetActive(false);
			this.jbp[k] = this.flockGroup.transform.GetChild(k).transform.position;
			this.jbs[k] = this.flockGroup.transform.GetChild(k).transform.rotation;
		}
		this.jbq = new Vector3[this.followGroup.transform.childCount];
		this.jbt = new Quaternion[this.followGroup.transform.childCount];
		for (int l = 0; l < this.followGroup.transform.childCount; l++)
		{
			this.followGroup.transform.GetChild(l).gameObject.SetActive(false);
			this.jbq[l] = this.followGroup.transform.GetChild(l).transform.position;
			this.jbt[l] = this.followGroup.transform.GetChild(l).transform.rotation;
		}
		this.jbr = new Vector3[this.queueGroup.transform.childCount];
		this.jbu = new Quaternion[this.queueGroup.transform.childCount];
		for (int m = 0; m < this.queueGroup.transform.childCount; m++)
		{
			this.queueGroup.transform.GetChild(m).gameObject.SetActive(false);
			this.jbr[m] = this.queueGroup.transform.GetChild(m).transform.position;
			this.jbu[m] = this.queueGroup.transform.GetChild(m).transform.rotation;
		}
		this.jbw = this.marker.GetComponent<Animation>();
		this.un();
	}

	// Token: 0x0600001C RID: 28 RVA: 0x0000384C File Offset: 0x00001A4C
	private void we()
	{
		base.StopCoroutine(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.di());
		this.jbv[(int)this.jby].DisableBehavior();
		if (this.jby == (BehaviorSelection.a)51)
		{
			this.jbv[-4].DisableBehavior();
		}
		this.jbw.Stop();
		this.marker.SetActive(false);
		this.mainBot.SetActive(false);
		Camera.main.transform.position = new Vector3(2367f, 2486f, -1598f);
		for (int i = 0; i < this.flockGroup.transform.childCount; i++)
		{
			this.flockGroup.transform.GetChild(i).gameObject.SetActive(false);
			this.flockGroup.transform.GetChild(i).transform.position = this.jbp[i];
			this.flockGroup.transform.GetChild(i).transform.rotation = this.jbs[i];
		}
		for (int j = 0; j < this.followGroup.transform.childCount; j++)
		{
			this.followGroup.transform.GetChild(j).gameObject.SetActive(false);
			this.followGroup.transform.GetChild(j).transform.position = this.jbq[j];
			this.followGroup.transform.GetChild(j).transform.rotation = this.jbt[j];
		}
		for (int k = 0; k < this.queueGroup.transform.childCount; k++)
		{
			this.queueGroup.transform.GetChild(k).gameObject.SetActive(false);
			this.queueGroup.transform.GetChild(k).transform.position = this.jbr[k];
			this.queueGroup.transform.GetChild(k).transform.rotation = this.jbu[k];
		}
		for (int l = 0; l < this.waypoints.Length; l++)
		{
			this.waypoints[l].SetActive(false);
		}
		for (int m = 0; m < this.waypointsA.Length; m++)
		{
			this.waypointsA[m].SetActive(false);
		}
	}

	// Token: 0x0600001D RID: 29 RVA: 0x00003ABC File Offset: 0x00001CBC
	private void un()
	{
		this.uo();
		switch (this.jbx)
		{
		case BehaviorSelection.a.MoveTowards:
			this.marker.transform.position = new Vector3(20f, 1f, -20f);
			this.marker.SetActive(true);
			this.mainBot.transform.position = new Vector3(-20f, 1f, -20f);
			this.mainBot.transform.eulerAngles = new Vector3(0f, 180f, 0f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.RotateTowards:
			this.marker.transform.position = new Vector3(20f, 1f, 10f);
			this.marker.SetActive(true);
			this.mainBot.transform.position = new Vector3(0f, 1f, -20f);
			this.mainBot.transform.eulerAngles = new Vector3(0f, 180f, 0f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.Seek:
			this.marker.transform.position = new Vector3(20f, 1f, 20f);
			this.marker.SetActive(true);
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dj()].time = 0f;
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dj()].speed = 1f;
			this.jbw.Play(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dj());
			this.mainBot.transform.position = new Vector3(-20f, 1f, -20f);
			this.mainBot.transform.eulerAngles = new Vector3(0f, 180f, 0f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.Flee:
			this.marker.transform.position = new Vector3(20f, 1f, 20f);
			this.marker.SetActive(true);
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dk()].time = 0f;
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dk()].speed = 1f;
			this.jbw.Play(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dk());
			this.mainBot.transform.position = new Vector3(10f, 1f, 18f);
			this.mainBot.transform.eulerAngles = new Vector3(0f, 180f, 0f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.Pursue:
			this.marker.transform.position = new Vector3(20f, 1f, 20f);
			this.marker.SetActive(true);
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dl()].time = 0f;
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dl()].speed = 1f;
			this.jbw.Play(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dl());
			this.mainBot.transform.position = new Vector3(-20f, 1f, 0f);
			this.mainBot.transform.eulerAngles = new Vector3(0f, 90f, 0f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.Evade:
			this.marker.transform.position = new Vector3(20f, 1f, 20f);
			this.marker.SetActive(true);
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dm()].time = 0f;
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dm()].speed = 1f;
			this.jbw.Play(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dm());
			this.mainBot.transform.position = new Vector3(0f, 1f, 18f);
			this.mainBot.transform.eulerAngles = new Vector3(0f, 180f, 0f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.Follow:
			this.marker.transform.position = new Vector3(20f, 1f, 20f);
			this.marker.SetActive(true);
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dn()].time = 0f;
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dn()].speed = 1f;
			this.jbw.Play(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dn());
			this.mainBot.transform.position = new Vector3(20f, 1f, 15f);
			this.mainBot.transform.eulerAngles = new Vector3(0f, 0f, 0f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.Patrol:
		{
			for (int i = 0; i < this.waypoints.Length; i++)
			{
				this.waypoints[i].SetActive(true);
			}
			this.mainBot.transform.position = new Vector3(-20f, 1f, 20f);
			this.mainBot.transform.eulerAngles = new Vector3(0f, 180f, 0f);
			this.mainBot.SetActive(true);
			break;
		}
		case BehaviorSelection.a.Cover:
			this.mainBot.transform.position = new Vector3(-5f, 1f, -10f);
			this.mainBot.transform.eulerAngles = new Vector3(0f, 0f, 0f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.Wander:
			this.mainBot.transform.position = new Vector3(-20f, 1f, -20f);
			this.mainBot.transform.eulerAngles = new Vector3(0f, 0f, 0f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.Search:
			this.marker.transform.position = new Vector3(20f, 1f, 20f);
			this.marker.SetActive(true);
			this.mainBot.transform.position = new Vector3(-20f, 1f, -20f);
			this.mainBot.transform.eulerAngles = new Vector3(0f, 0f, 0f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.WithinDistance:
			this.marker.SetActive(true);
			this.marker.transform.position = new Vector3(20f, 1f, 20f);
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dl()].time = 0f;
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dl()].speed = 1f;
			this.jbw.Play(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dl());
			this.mainBot.transform.position = new Vector3(-15f, 1f, 2f);
			this.mainBot.transform.eulerAngles = new Vector3(0f, 0f, 0f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.CanSeeObject:
			this.marker.SetActive(true);
			this.marker.transform.position = new Vector3(20f, 1f, 20f);
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dl()].time = 0f;
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dl()].speed = 1f;
			this.jbw.Play(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dl());
			this.jbw.enabled = true;
			this.mainBot.transform.position = new Vector3(-15f, 1f, -10f);
			this.mainBot.transform.eulerAngles = new Vector3(0f, 0f, 0f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.CanHearObject:
			this.marker.SetActive(true);
			this.marker.transform.position = new Vector3(20f, 1f, 20f);
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dl()].time = 0f;
			this.jbw[global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dl()].speed = 1f;
			this.jbw.Play(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dl());
			this.mainBot.transform.position = new Vector3(-15f, 1f, -10f);
			this.mainBot.transform.eulerAngles = new Vector3(0f, 0f, 0f);
			this.mainBot.SetActive(true);
			break;
		case BehaviorSelection.a.Flock:
		{
			Camera.main.transform.position = new Vector3(0f, 90f, -150f);
			for (int j = 0; j < this.flockGroup.transform.childCount; j++)
			{
				this.flockGroup.transform.GetChild(j).gameObject.SetActive(true);
			}
			break;
		}
		case BehaviorSelection.a.LeaderFollow:
		{
			for (int k = 0; k < this.waypointsA.Length; k++)
			{
				this.waypointsA[k].SetActive(true);
			}
			this.mainBot.transform.position = new Vector3(0f, 1f, -130f);
			this.mainBot.SetActive(true);
			Camera.main.transform.position = new Vector3(0f, 90f, -150f);
			for (int l = 0; l < this.followGroup.transform.childCount; l++)
			{
				this.followGroup.transform.GetChild(l).gameObject.SetActive(true);
			}
			break;
		}
		case BehaviorSelection.a.Queue:
		{
			this.marker.transform.position = new Vector3(45f, 1f, 0f);
			for (int m = 0; m < this.queueGroup.transform.childCount; m++)
			{
				this.queueGroup.transform.GetChild(m).gameObject.SetActive(true);
			}
			break;
		}
		}
		base.StartCoroutine(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.cl());
	}

	// Token: 0x0600001E RID: 30 RVA: 0x000045E8 File Offset: 0x000027E8
	private static string gap(string a)
	{
		a = new Regex(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.@do(), RegexOptions.ExplicitCapture).Replace(a, global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dp());
		return (char.ToUpper(a[0]).ToString() + a.Substring(1)).Trim();
	}

	// Token: 0x0600001F RID: 31 RVA: 0x00004634 File Offset: 0x00002834
	private void lmy()
	{
		base.StopCoroutine(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dq());
		this.jbv[(int)this.jby].DisableBehavior();
		if (this.jby == (BehaviorSelection.a)71)
		{
			this.jbv[-91].DisableBehavior();
		}
		this.jbw.Stop();
		this.marker.SetActive(false);
		this.mainBot.SetActive(false);
		Camera.main.transform.position = new Vector3(4924f, 1105f, 1835f);
		for (int i = 0; i < this.flockGroup.transform.childCount; i++)
		{
			this.flockGroup.transform.GetChild(i).gameObject.SetActive(false);
			this.flockGroup.transform.GetChild(i).transform.position = this.jbp[i];
			this.flockGroup.transform.GetChild(i).transform.rotation = this.jbs[i];
		}
		for (int j = 0; j < this.followGroup.transform.childCount; j++)
		{
			this.followGroup.transform.GetChild(j).gameObject.SetActive(false);
			this.followGroup.transform.GetChild(j).transform.position = this.jbq[j];
			this.followGroup.transform.GetChild(j).transform.rotation = this.jbt[j];
		}
		for (int k = 0; k < this.queueGroup.transform.childCount; k++)
		{
			this.queueGroup.transform.GetChild(k).gameObject.SetActive(false);
			this.queueGroup.transform.GetChild(k).transform.position = this.jbr[k];
			this.queueGroup.transform.GetChild(k).transform.rotation = this.jbu[k];
		}
		for (int l = 0; l < this.waypoints.Length; l++)
		{
			this.waypoints[l].SetActive(false);
		}
		for (int m = 0; m < this.waypointsA.Length; m++)
		{
			this.waypointsA[m].SetActive(false);
		}
	}

	// Token: 0x06000020 RID: 32 RVA: 0x000048A4 File Offset: 0x00002AA4
	private static string dmi(string a)
	{
		a = new Regex(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dr(), ~(RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline)).Replace(a, global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.ds());
		return (char.ToUpper(a[0]).ToString() + a.Substring(1)).Trim();
	}

	// Token: 0x06000021 RID: 33 RVA: 0x000048F4 File Offset: 0x00002AF4
	private string fzs()
	{
		string text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dt();
		switch (this.jbx)
		{
		case BehaviorSelection.a.MoveTowards:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.du();
			break;
		case BehaviorSelection.a.RotateTowards:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dv();
			break;
		case BehaviorSelection.a.Seek:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dw();
			break;
		case BehaviorSelection.a.Flee:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dx();
			break;
		case BehaviorSelection.a.Pursue:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dy();
			break;
		case BehaviorSelection.a.Evade:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.dz();
			break;
		case BehaviorSelection.a.Follow:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.ea();
			break;
		case BehaviorSelection.a.Patrol:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.eb();
			break;
		case BehaviorSelection.a.Cover:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.ec();
			break;
		case BehaviorSelection.a.Wander:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.ed();
			break;
		case BehaviorSelection.a.Search:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.ee();
			break;
		case BehaviorSelection.a.WithinDistance:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.ef();
			break;
		case BehaviorSelection.a.CanSeeObject:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.eg();
			break;
		case BehaviorSelection.a.CanHearObject:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.eh();
			break;
		case BehaviorSelection.a.Flock:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.ei();
			break;
		case BehaviorSelection.a.LeaderFollow:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.ej();
			break;
		case BehaviorSelection.a.Queue:
			text = global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.ek();
			break;
		}
		return text;
	}

	// Token: 0x04000005 RID: 5
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject marker;

	// Token: 0x04000006 RID: 6
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject mainBot;

	// Token: 0x04000007 RID: 7
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject flockGroup;

	// Token: 0x04000008 RID: 8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject followGroup;

	// Token: 0x04000009 RID: 9
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject queueGroup;

	// Token: 0x0400000A RID: 10
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject[] waypoints;

	// Token: 0x0400000B RID: 11
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject[] waypointsA;

	// Token: 0x0400000C RID: 12
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GUISkin descriptionGUISkin;

	// Token: 0x0400000D RID: 13
	private Vector3[] jbp;

	// Token: 0x0400000E RID: 14
	private Vector3[] jbq;

	// Token: 0x0400000F RID: 15
	private Vector3[] jbr;

	// Token: 0x04000010 RID: 16
	private Quaternion[] jbs;

	// Token: 0x04000011 RID: 17
	private Quaternion[] jbt;

	// Token: 0x04000012 RID: 18
	private Quaternion[] jbu;

	// Token: 0x04000013 RID: 19
	private Dictionary<int, BehaviorTree> jbv = new Dictionary<int, BehaviorTree>();

	// Token: 0x04000014 RID: 20
	private Animation jbw;

	// Token: 0x04000015 RID: 21
	private BehaviorSelection.a jbx;

	// Token: 0x04000016 RID: 22
	private BehaviorSelection.a jby;

	// Token: 0x02000008 RID: 8
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private enum a
	{
		// Token: 0x04000018 RID: 24
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		MoveTowards,
		// Token: 0x04000019 RID: 25
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		RotateTowards,
		// Token: 0x0400001A RID: 26
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Seek,
		// Token: 0x0400001B RID: 27
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Flee,
		// Token: 0x0400001C RID: 28
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Pursue,
		// Token: 0x0400001D RID: 29
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Evade,
		// Token: 0x0400001E RID: 30
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Follow,
		// Token: 0x0400001F RID: 31
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Patrol,
		// Token: 0x04000020 RID: 32
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Cover,
		// Token: 0x04000021 RID: 33
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Wander,
		// Token: 0x04000022 RID: 34
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Search,
		// Token: 0x04000023 RID: 35
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		WithinDistance,
		// Token: 0x04000024 RID: 36
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		CanSeeObject,
		// Token: 0x04000025 RID: 37
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		CanHearObject,
		// Token: 0x04000026 RID: 38
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Flock,
		// Token: 0x04000027 RID: 39
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		LeaderFollow,
		// Token: 0x04000028 RID: 40
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Queue,
		// Token: 0x04000029 RID: 41
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Last
	}
}
