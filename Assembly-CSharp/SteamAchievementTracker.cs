using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using Steamworks;
using UnityEngine;

// Token: 0x0200019E RID: 414
[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class SteamAchievementTracker : MonoBehaviour
{
	// Token: 0x170000EA RID: 234
	// (get) Token: 0x060020BF RID: 8383 RVA: 0x0010FA6E File Offset: 0x0010DC6E
	public static SteamAchievementTracker nxa
	{
		get
		{
			if (SteamAchievementTracker.kqz == null)
			{
				SteamAchievementTracker.kqz = global::UnityEngine.Object.FindObjectOfType<SteamAchievementTracker>();
				if (SteamAchievementTracker.kqz == null)
				{
					SteamAchievementTracker.kqz = new GameObject(a.qei()).AddComponent<SteamAchievementTracker>();
				}
			}
			return SteamAchievementTracker.kqz;
		}
	}

	// Token: 0x060020C0 RID: 8384 RVA: 0x0010FAAD File Offset: 0x0010DCAD
	[CompilerGenerated]
	private bool dpp()
	{
		return this.doq(a.owj());
	}

	// Token: 0x060020C1 RID: 8385 RVA: 0x0010FABA File Offset: 0x0010DCBA
	[CompilerGenerated]
	private bool fnm()
	{
		return this.doq(a.qej());
	}

	// Token: 0x060020C2 RID: 8386 RVA: 0x0010FAC7 File Offset: 0x0010DCC7
	public bool ecr(string a)
	{
		return this.krd.Contains(a);
	}

	// Token: 0x060020C3 RID: 8387 RVA: 0x0010FAD5 File Offset: 0x0010DCD5
	[CompilerGenerated]
	private bool jql()
	{
		return this.doq(a.qek());
	}

	// Token: 0x060020C4 RID: 8388 RVA: 0x0010FAE2 File Offset: 0x0010DCE2
	[CompilerGenerated]
	private bool cwm()
	{
		return this.doq(a.qel());
	}

	// Token: 0x060020C5 RID: 8389 RVA: 0x0010FAEF File Offset: 0x0010DCEF
	public void dpc()
	{
		Debug.Log(this.dpb());
	}

	// Token: 0x060020C6 RID: 8390 RVA: 0x0010FAFC File Offset: 0x0010DCFC
	[CompilerGenerated]
	private bool jsd()
	{
		return this.doq(a.qem());
	}

	// Token: 0x060020C7 RID: 8391 RVA: 0x0010FB0C File Offset: 0x0010DD0C
	public void ihl(string a, bool b)
	{
		if (this.krc.ContainsKey(a))
		{
			if (this.krc[a] != b)
			{
				this.krc[a] = b;
				this.dpd(string.Format(a.qen(), a, b));
				return;
			}
		}
		else
		{
			this.krc[a] = b;
			this.dpd(string.Format(a.qeo(), a, b));
		}
	}

	// Token: 0x060020C8 RID: 8392 RVA: 0x0010FB80 File Offset: 0x0010DD80
	public void dok(string a, int b = 1)
	{
		if (!this.kra.ContainsKey(a))
		{
			this.kra[a] = 0;
		}
		Dictionary<string, int> dictionary = this.kra;
		dictionary[a] += b;
		this.dpd(string.Format(a.qep(), a, b, this.kra[a]));
	}

	// Token: 0x060020C9 RID: 8393 RVA: 0x0010FBE9 File Offset: 0x0010DDE9
	[CompilerGenerated]
	private bool kmp()
	{
		return this.doq(a.qeq());
	}

	// Token: 0x060020CA RID: 8394 RVA: 0x0010FBF8 File Offset: 0x0010DDF8
	public void hfj(SteamAchievementStatsData a)
	{
		if (a == null)
		{
			Debug.LogWarning(a.qer());
			return;
		}
		this.kra.Clear();
		this.krb.Clear();
		this.krc.Clear();
		if (a.intStats != null)
		{
			foreach (KeyValuePair<string, int> keyValuePair in a.intStats)
			{
				this.kra[keyValuePair.Key] = keyValuePair.Value;
			}
		}
		if (a.floatStats != null)
		{
			foreach (KeyValuePair<string, float> keyValuePair2 in a.floatStats)
			{
				this.krb[keyValuePair2.Key] = keyValuePair2.Value;
			}
		}
		if (a.boolStats != null)
		{
			foreach (KeyValuePair<string, bool> keyValuePair3 in a.boolStats)
			{
				this.krc[keyValuePair3.Key] = keyValuePair3.Value;
			}
		}
		this.dpd(string.Format(a.qes(), this.kra.Count, this.krb.Count, this.krc.Count));
		this.doy();
	}

	// Token: 0x060020CB RID: 8395 RVA: 0x0010FD94 File Offset: 0x0010DF94
	public bool mhm(string a)
	{
		return this.krc.ContainsKey(a) && this.krc[a];
	}

	// Token: 0x060020CC RID: 8396 RVA: 0x0010FDB2 File Offset: 0x0010DFB2
	public float doo(string a)
	{
		if (!this.krb.ContainsKey(a))
		{
			return 0f;
		}
		return this.krb[a];
	}

	// Token: 0x060020CD RID: 8397 RVA: 0x0010FDD4 File Offset: 0x0010DFD4
	[CompilerGenerated]
	private bool dqe()
	{
		return this.doq(a.pot());
	}

	// Token: 0x060020CE RID: 8398 RVA: 0x0010FDE1 File Offset: 0x0010DFE1
	private void erb()
	{
		base.StartCoroutine(this.doe());
	}

	// Token: 0x060020CF RID: 8399 RVA: 0x0010FDF0 File Offset: 0x0010DFF0
	[CompilerGenerated]
	private bool onv()
	{
		return this.doq(a.qet());
	}

	// Token: 0x060020D0 RID: 8400 RVA: 0x0010FE00 File Offset: 0x0010E000
	public void nzb(string a)
	{
		SteamAchievementTracker.gb gb = new SteamAchievementTracker.gb();
		gb.kqs = a;
		if (this.achievementDefinitions.Count == 0)
		{
			this.dpd(a.qeu() + gb.kqs);
			return;
		}
		AchievementDefinition achievementDefinition = this.achievementDefinitions.Find(new Predicate<AchievementDefinition>(gb.dnu));
		if (achievementDefinition != null)
		{
			this.dou(achievementDefinition);
			return;
		}
		Debug.LogWarning(a.qev() + gb.kqs + a.qew());
	}

	// Token: 0x060020D1 RID: 8401 RVA: 0x0010FE7C File Offset: 0x0010E07C
	public void dot()
	{
		if (!SteamManager.nxc)
		{
			return;
		}
		foreach (AchievementDefinition achievementDefinition in this.achievementDefinitions)
		{
			this.dou(achievementDefinition);
		}
	}

	// Token: 0x060020D2 RID: 8402 RVA: 0x0010FED8 File Offset: 0x0010E0D8
	[CompilerGenerated]
	private bool gyd()
	{
		return this.doq(a.qex());
	}

	// Token: 0x060020D3 RID: 8403 RVA: 0x0010FEE5 File Offset: 0x0010E0E5
	public void fpu()
	{
		this.kra.Clear();
		this.krb.Clear();
		this.krc.Clear();
		this.krd.Clear();
		this.dpd(a.qey());
	}

	// Token: 0x060020D4 RID: 8404 RVA: 0x0010FF20 File Offset: 0x0010E120
	private void edl()
	{
		this.achievementDefinitions.Clear();
		this.dog(new AchievementDefinition
		{
			achievementId = a.qez(),
			displayName = a.qfa(),
			checkCondition = new Func<bool>(this.dpk)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qfb(),
			displayName = a.qfc(),
			checkCondition = new Func<bool>(this.dpl)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qfd(),
			displayName = a.qfe(),
			checkCondition = new Func<bool>(this.dpm)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qff(),
			displayName = a.qfg(),
			checkCondition = new Func<bool>(this.dpn)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qfh(),
			displayName = a.qfi(),
			checkCondition = new Func<bool>(this.dpo)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qfj(),
			displayName = a.qfk(),
			checkCondition = new Func<bool>(this.dpp)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qfl(),
			displayName = a.qfm(),
			checkCondition = new Func<bool>(this.dpq)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qfn(),
			displayName = a.qfo(),
			checkCondition = new Func<bool>(this.dpr)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qfp(),
			displayName = a.qfq(),
			checkCondition = new Func<bool>(this.dpt)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qfr(),
			displayName = a.qfs(),
			checkCondition = new Func<bool>(this.dpu)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qft(),
			displayName = a.qfu(),
			checkCondition = new Func<bool>(this.dpv)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qfv(),
			displayName = a.qfw(),
			checkCondition = new Func<bool>(this.dpw)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qfx(),
			displayName = a.qfy(),
			checkCondition = new Func<bool>(this.dpx)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qfz(),
			displayName = a.qga(),
			checkCondition = new Func<bool>(this.dpy)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qgb(),
			displayName = a.qgc(),
			checkCondition = new Func<bool>(this.dpz)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qgd(),
			displayName = a.qge(),
			checkCondition = new Func<bool>(this.dqa)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qgf(),
			displayName = a.qgg(),
			checkCondition = new Func<bool>(this.dqb)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qgh(),
			displayName = a.qgi(),
			checkCondition = new Func<bool>(this.dqc)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qgj(),
			displayName = a.qgk(),
			checkCondition = new Func<bool>(this.dqd)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qgl(),
			displayName = a.qgm(),
			checkCondition = new Func<bool>(this.dqe)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qgn(),
			displayName = a.qgo(),
			checkCondition = new Func<bool>(this.dqf)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qgp(),
			displayName = a.qgq(),
			checkCondition = new Func<bool>(this.dqg)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qgr(),
			displayName = a.qgs(),
			checkCondition = new Func<bool>(this.dqh)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qgt(),
			displayName = a.qgu(),
			checkCondition = new Func<bool>(this.dqi)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qgv(),
			displayName = a.qgw(),
			checkCondition = new Func<bool>(this.dqj)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qgx(),
			displayName = a.qgy(),
			checkCondition = new Func<bool>(this.dqk)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qgz(),
			displayName = a.qha(),
			checkCondition = new Func<bool>(this.dql)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qhb(),
			displayName = a.qhc(),
			checkCondition = new Func<bool>(this.dqm)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qhd(),
			displayName = a.qhe(),
			checkCondition = new Func<bool>(this.dqn)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qhf(),
			displayName = a.qhg(),
			checkCondition = new Func<bool>(this.dqo)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qhh(),
			displayName = a.qhi(),
			checkCondition = new Func<bool>(this.dqp)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qhj(),
			displayName = a.qhk(),
			checkCondition = new Func<bool>(this.dqq)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qhl(),
			displayName = a.qhm(),
			checkCondition = new Func<bool>(this.dqr)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qhn(),
			displayName = a.qho(),
			checkCondition = new Func<bool>(this.dqs)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qhp(),
			displayName = a.qhq(),
			checkCondition = new Func<bool>(this.dqt)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qhr(),
			displayName = a.qhs(),
			checkCondition = new Func<bool>(this.dqu)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qht(),
			displayName = a.qhu(),
			checkCondition = new Func<bool>(this.dqv)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qhv(),
			displayName = a.qhw(),
			checkCondition = new Func<bool>(this.dqw)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qhx(),
			displayName = a.qhy(),
			checkCondition = new Func<bool>(this.dqx)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qhz(),
			displayName = a.qia(),
			checkCondition = new Func<bool>(this.dqy)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qib(),
			displayName = a.qic(),
			checkCondition = new Func<bool>(this.dqz)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qid(),
			displayName = a.qie(),
			checkCondition = new Func<bool>(this.dra)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qif(),
			displayName = a.qig(),
			checkCondition = new Func<bool>(this.drb)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qih(),
			displayName = a.qii(),
			checkCondition = new Func<bool>(this.drc)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qij(),
			displayName = a.qik(),
			checkCondition = new Func<bool>(this.drd)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qil(),
			displayName = a.qim(),
			checkCondition = new Func<bool>(this.dre)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qin(),
			displayName = a.qio(),
			checkCondition = new Func<bool>(this.drf)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qip(),
			displayName = a.qiq(),
			checkCondition = new Func<bool>(this.drg)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qir(),
			displayName = a.qis(),
			checkCondition = new Func<bool>(this.drh)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qit(),
			displayName = a.qiu(),
			checkCondition = new Func<bool>(this.dri)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qiv(),
			displayName = a.qiw(),
			checkCondition = new Func<bool>(this.drj)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qix(),
			displayName = a.qiy(),
			checkCondition = new Func<bool>(this.drk)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qiz(),
			displayName = a.qja(),
			checkCondition = new Func<bool>(this.drl)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qjb(),
			displayName = a.qjc(),
			checkCondition = new Func<bool>(this.drm)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qjd(),
			displayName = a.qje(),
			checkCondition = new Func<bool>(this.drn)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qjf(),
			displayName = a.qjg(),
			checkCondition = new Func<bool>(this.dro)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qjh(),
			displayName = a.qji(),
			checkCondition = new Func<bool>(this.drp)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qjj(),
			displayName = a.qjk(),
			checkCondition = new Func<bool>(this.drq)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qjl(),
			displayName = a.qjm(),
			checkCondition = new Func<bool>(this.drr)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qjn(),
			displayName = a.qjo(),
			checkCondition = new Func<bool>(this.drs)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qjp(),
			displayName = a.qjq(),
			checkCondition = new Func<bool>(this.drt)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qjr(),
			displayName = a.qjs(),
			checkCondition = new Func<bool>(this.dru)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qjt(),
			displayName = a.qju(),
			checkCondition = new Func<bool>(this.drv)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qjv(),
			displayName = a.qjw(),
			checkCondition = new Func<bool>(this.drw)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qjx(),
			displayName = a.qjy(),
			checkCondition = new Func<bool>(this.drx)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qjz(),
			displayName = a.qka(),
			checkCondition = new Func<bool>(this.dry)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qkb(),
			displayName = a.qkc(),
			checkCondition = new Func<bool>(this.drz)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qkd(),
			displayName = a.qke(),
			checkCondition = new Func<bool>(this.dsa)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qkf(),
			displayName = a.qkg(),
			checkCondition = new Func<bool>(this.dsb)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qkh(),
			displayName = a.qki(),
			checkCondition = new Func<bool>(this.dsc)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qkj(),
			displayName = a.qkk(),
			checkCondition = new Func<bool>(this.dsd)
		});
	}

	// Token: 0x060020D5 RID: 8405 RVA: 0x00110D5D File Offset: 0x0010EF5D
	[CompilerGenerated]
	private bool drk()
	{
		return this.doq(a.phd());
	}

	// Token: 0x060020D6 RID: 8406 RVA: 0x00110D6A File Offset: 0x0010EF6A
	[CompilerGenerated]
	private bool htu()
	{
		return this.doq(a.qkl());
	}

	// Token: 0x060020D7 RID: 8407 RVA: 0x00110D77 File Offset: 0x0010EF77
	[CompilerGenerated]
	private bool evd()
	{
		return this.doq(a.qkm());
	}

	// Token: 0x060020D8 RID: 8408 RVA: 0x00110D84 File Offset: 0x0010EF84
	private void mio(AchievementDefinition a)
	{
		if (this.krd.Contains(a.achievementId))
		{
			return;
		}
		try
		{
			if (a.checkCondition != null && a.checkCondition())
			{
				this.dov(a.achievementId, a.displayName);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.qkn() + a.achievementId + a.qko() + ex.Message);
		}
	}

	// Token: 0x060020D9 RID: 8409 RVA: 0x00110E04 File Offset: 0x0010F004
	private void dou(AchievementDefinition a)
	{
		if (this.krd.Contains(a.achievementId))
		{
			return;
		}
		try
		{
			if (a.checkCondition != null && a.checkCondition())
			{
				this.dov(a.achievementId, a.displayName);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.qkp() + a.achievementId + a.kcz() + ex.Message);
		}
	}

	// Token: 0x060020DA RID: 8410 RVA: 0x00110E84 File Offset: 0x0010F084
	public void doi()
	{
		this.achievementDefinitions.Clear();
	}

	// Token: 0x060020DB RID: 8411 RVA: 0x00110E91 File Offset: 0x0010F091
	[CompilerGenerated]
	private bool ghx()
	{
		return this.doq(a.qkq());
	}

	// Token: 0x060020DC RID: 8412 RVA: 0x00110E9E File Offset: 0x0010F09E
	[CompilerGenerated]
	private bool bdo()
	{
		return this.doq(a.qkr());
	}

	// Token: 0x060020DD RID: 8413 RVA: 0x00110EAB File Offset: 0x0010F0AB
	[CompilerGenerated]
	private bool iij()
	{
		return this.doq(a.qks());
	}

	// Token: 0x060020DE RID: 8414 RVA: 0x00110EB8 File Offset: 0x0010F0B8
	public SteamAchievementStatsData dpe()
	{
		SteamAchievementStatsData steamAchievementStatsData = new SteamAchievementStatsData();
		foreach (KeyValuePair<string, int> keyValuePair in this.kra)
		{
			steamAchievementStatsData.intStats[keyValuePair.Key] = keyValuePair.Value;
		}
		foreach (KeyValuePair<string, float> keyValuePair2 in this.krb)
		{
			steamAchievementStatsData.floatStats[keyValuePair2.Key] = keyValuePair2.Value;
		}
		foreach (KeyValuePair<string, bool> keyValuePair3 in this.krc)
		{
			steamAchievementStatsData.boolStats[keyValuePair3.Key] = keyValuePair3.Value;
		}
		this.dpd(string.Format(a.qkt(), steamAchievementStatsData.intStats.Count, steamAchievementStatsData.floatStats.Count, steamAchievementStatsData.boolStats.Count));
		return steamAchievementStatsData;
	}

	// Token: 0x060020DF RID: 8415 RVA: 0x00111010 File Offset: 0x0010F210
	[CompilerGenerated]
	private bool th()
	{
		return this.doq(a.qku());
	}

	// Token: 0x060020E0 RID: 8416 RVA: 0x0011101D File Offset: 0x0010F21D
	[CompilerGenerated]
	private bool drp()
	{
		return this.doq(a.oxn());
	}

	// Token: 0x060020E1 RID: 8417 RVA: 0x0011102A File Offset: 0x0010F22A
	private void gjp()
	{
		if (Application.isPlaying)
		{
			this.don(a.qkv(), Time.deltaTime);
		}
	}

	// Token: 0x060020E2 RID: 8418 RVA: 0x00111043 File Offset: 0x0010F243
	[CompilerGenerated]
	private bool mlu()
	{
		return this.doq(a.qkw());
	}

	// Token: 0x060020E3 RID: 8419 RVA: 0x00111050 File Offset: 0x0010F250
	[CompilerGenerated]
	private bool ikd()
	{
		return this.doq(a.qkx());
	}

	// Token: 0x060020E5 RID: 8421 RVA: 0x001110BC File Offset: 0x0010F2BC
	[CompilerGenerated]
	private bool fys()
	{
		return this.doq(a.qky());
	}

	// Token: 0x060020E6 RID: 8422 RVA: 0x001110C9 File Offset: 0x0010F2C9
	[CompilerGenerated]
	private bool drg()
	{
		return this.doq(a.puu());
	}

	// Token: 0x060020E7 RID: 8423 RVA: 0x001110D8 File Offset: 0x0010F2D8
	public void don(string a, float b)
	{
		if (!this.krb.ContainsKey(a))
		{
			this.krb[a] = 0f;
		}
		Dictionary<string, float> dictionary = this.krb;
		dictionary[a] += b;
	}

	// Token: 0x060020E8 RID: 8424 RVA: 0x00111120 File Offset: 0x0010F320
	public string gux()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(a.qkz());
		stringBuilder.AppendLine(a.qla());
		foreach (KeyValuePair<string, int> keyValuePair in this.kra)
		{
			stringBuilder.AppendLine(string.Format(a.qlb(), keyValuePair.Key, keyValuePair.Value));
		}
		stringBuilder.AppendLine(a.qlc());
		foreach (KeyValuePair<string, float> keyValuePair2 in this.krb)
		{
			stringBuilder.AppendLine(string.Format(a.qld(), keyValuePair2.Key, keyValuePair2.Value));
		}
		stringBuilder.AppendLine(a.qle());
		foreach (KeyValuePair<string, bool> keyValuePair3 in this.krc)
		{
			stringBuilder.AppendLine(string.Format(a.qlf(), keyValuePair3.Key, keyValuePair3.Value));
		}
		stringBuilder.AppendLine(string.Format(a.qlg(), this.krd.Count, this.achievementDefinitions.Count));
		return stringBuilder.ToString();
	}

	// Token: 0x060020E9 RID: 8425 RVA: 0x001112C0 File Offset: 0x0010F4C0
	private void dox()
	{
		if (!SteamManager.nxc)
		{
			return;
		}
		this.krd.Clear();
		foreach (AchievementDefinition achievementDefinition in this.achievementDefinitions)
		{
			bool flag = false;
			if (SteamUserStats.GetAchievement(achievementDefinition.achievementId, out flag) && flag)
			{
				this.krd.Add(achievementDefinition.achievementId);
			}
		}
		this.dpd(string.Format(a.qlh(), this.krd.Count));
	}

	// Token: 0x060020EA RID: 8426 RVA: 0x00111368 File Offset: 0x0010F568
	[CompilerGenerated]
	private bool dra()
	{
		return this.doq(a.pfb());
	}

	// Token: 0x060020EB RID: 8427 RVA: 0x00111375 File Offset: 0x0010F575
	[CompilerGenerated]
	private bool drw()
	{
		return this.doq(a.qdx());
	}

	// Token: 0x060020EC RID: 8428 RVA: 0x00111384 File Offset: 0x0010F584
	public void fck(string a, string b = "")
	{
		if (this.krd.Contains(a))
		{
			return;
		}
		if (this.kre != null)
		{
			this.kre.dmi(a);
			this.krd.Add(a);
			string text = (string.IsNullOrEmpty(b) ? a : b);
			Debug.Log(a.qli() + text);
			return;
		}
		Debug.LogError(a.qlj());
	}

	// Token: 0x060020ED RID: 8429 RVA: 0x001113EF File Offset: 0x0010F5EF
	[CompilerGenerated]
	private bool fmf()
	{
		return this.doq(a.qlk());
	}

	// Token: 0x060020EE RID: 8430 RVA: 0x001113FC File Offset: 0x0010F5FC
	[CompilerGenerated]
	private bool dpz()
	{
		return this.doq(a.poj());
	}

	// Token: 0x060020EF RID: 8431 RVA: 0x00111409 File Offset: 0x0010F609
	[CompilerGenerated]
	private bool drs()
	{
		return this.doq(a.pfh());
	}

	// Token: 0x060020F0 RID: 8432 RVA: 0x00111416 File Offset: 0x0010F616
	[CompilerGenerated]
	private bool nxr()
	{
		return this.doq(a.qll());
	}

	// Token: 0x060020F1 RID: 8433 RVA: 0x00111423 File Offset: 0x0010F623
	[CompilerGenerated]
	private bool mer()
	{
		return this.doq(a.qlm());
	}

	// Token: 0x060020F2 RID: 8434 RVA: 0x00111430 File Offset: 0x0010F630
	public void gjs(string a, string b = "")
	{
		if (this.krd.Contains(a))
		{
			return;
		}
		if (this.kre != null)
		{
			this.kre.dmi(a);
			this.krd.Add(a);
			string text = (string.IsNullOrEmpty(b) ? a : b);
			Debug.Log(a.qln() + text);
			return;
		}
		Debug.LogError(a.qlo());
	}

	// Token: 0x060020F3 RID: 8435 RVA: 0x0011149B File Offset: 0x0010F69B
	[CompilerGenerated]
	private bool dpr()
	{
		return this.doq(a.own());
	}

	// Token: 0x060020F4 RID: 8436 RVA: 0x001114A8 File Offset: 0x0010F6A8
	[CompilerGenerated]
	private bool dqo()
	{
		return this.doq(a.ppr());
	}

	// Token: 0x060020F5 RID: 8437 RVA: 0x0010FAEF File Offset: 0x0010DCEF
	public void csv()
	{
		Debug.Log(this.dpb());
	}

	// Token: 0x060020F6 RID: 8438 RVA: 0x001114B5 File Offset: 0x0010F6B5
	[CompilerGenerated]
	private bool drm()
	{
		return this.doq(a.phh());
	}

	// Token: 0x060020F7 RID: 8439 RVA: 0x001114C2 File Offset: 0x0010F6C2
	[CompilerGenerated]
	private bool dqd()
	{
		return this.doq(a.por());
	}

	// Token: 0x060020F8 RID: 8440 RVA: 0x001114D0 File Offset: 0x0010F6D0
	public void kzo(string a, string b, int c, int d = 100)
	{
		if (!SteamManager.nxc)
		{
			this.dpd(a.qlp());
			return;
		}
		if (this.doz(a))
		{
			return;
		}
		int num = 0;
		if (!SteamUserStats.GetStat(b, out num))
		{
			return;
		}
		Debug.Log(string.Format(a.qlq(), b, num, c));
		if (c < num)
		{
			this.dpd(string.Format(a.qlr(), c, num, b));
			return;
		}
		if (!SteamUserStats.SetStat(b, c))
		{
			Debug.LogError(a.qls() + b);
			return;
		}
		if (SteamUserStats.StoreStats())
		{
			this.dpd(string.Format(a.qlt(), b, c, d));
		}
		else
		{
			Debug.LogError(a.qlu() + b);
		}
		if (c >= d)
		{
			this.dov(a, string.Format(a.qlv(), a, c, d));
		}
	}

	// Token: 0x060020F9 RID: 8441 RVA: 0x001115BA File Offset: 0x0010F7BA
	public int mbn(string a)
	{
		if (!this.kra.ContainsKey(a))
		{
			return 0;
		}
		return this.kra[a];
	}

	// Token: 0x060020FA RID: 8442 RVA: 0x001115D8 File Offset: 0x0010F7D8
	private void ihk()
	{
		if (SteamAchievementTracker.kqz == null)
		{
			SteamAchievementTracker.kqz = this;
			return;
		}
		if (SteamAchievementTracker.kqz != this)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
	}

	// Token: 0x060020FB RID: 8443 RVA: 0x00111607 File Offset: 0x0010F807
	[CompilerGenerated]
	private bool dqh()
	{
		return this.doq(a.pea());
	}

	// Token: 0x060020FC RID: 8444 RVA: 0x00111614 File Offset: 0x0010F814
	[CompilerGenerated]
	private bool otj()
	{
		return this.dpj(a.qlw()) >= -18;
	}

	// Token: 0x060020FD RID: 8445 RVA: 0x00111628 File Offset: 0x0010F828
	[CompilerGenerated]
	private bool heq()
	{
		return this.doq(a.qlx());
	}

	// Token: 0x060020FE RID: 8446 RVA: 0x00111635 File Offset: 0x0010F835
	[CompilerGenerated]
	private bool drz()
	{
		return this.dpj(a.psk()) >= 27;
	}

	// Token: 0x060020FF RID: 8447 RVA: 0x00111649 File Offset: 0x0010F849
	[CompilerGenerated]
	private bool dqc()
	{
		return this.doq(a.pop());
	}

	// Token: 0x06002100 RID: 8448 RVA: 0x00111656 File Offset: 0x0010F856
	[CompilerGenerated]
	private bool dqs()
	{
		return this.doq(a.pzo());
	}

	// Token: 0x06002101 RID: 8449 RVA: 0x00111663 File Offset: 0x0010F863
	[CompilerGenerated]
	private bool fjd()
	{
		return this.doq(a.qly());
	}

	// Token: 0x06002102 RID: 8450 RVA: 0x00111670 File Offset: 0x0010F870
	[CompilerGenerated]
	private bool lns()
	{
		return this.doq(a.qlz());
	}

	// Token: 0x06002103 RID: 8451 RVA: 0x0011167D File Offset: 0x0010F87D
	[CompilerGenerated]
	private bool kdj()
	{
		return this.doq(a.qma());
	}

	// Token: 0x06002104 RID: 8452 RVA: 0x0011168A File Offset: 0x0010F88A
	private IEnumerator ilu()
	{
		yield return new WaitForSeconds(1f);
		this.kre = base.GetComponent<SteamAch>();
		if (this.kre == null)
		{
			Debug.LogError(a.qdz());
			base.enabled = false;
			yield break;
		}
		this.dpd(a.qea());
		this.dof();
		this.dox();
		if (this.krf != null)
		{
			base.StopCoroutine(this.krf);
		}
		this.krf = base.StartCoroutine(this.dos());
		this.dpd(a.qeb());
		yield break;
	}

	// Token: 0x06002105 RID: 8453 RVA: 0x00111699 File Offset: 0x0010F899
	[CompilerGenerated]
	private bool krk()
	{
		return this.doq(a.qmb());
	}

	// Token: 0x06002106 RID: 8454 RVA: 0x001116A6 File Offset: 0x0010F8A6
	[CompilerGenerated]
	private bool ius()
	{
		return this.doq(a.qmc());
	}

	// Token: 0x06002107 RID: 8455 RVA: 0x001116B4 File Offset: 0x0010F8B4
	public void doj(string a, int b)
	{
		if (this.kra.ContainsKey(a))
		{
			if (this.kra[a] != b)
			{
				this.kra[a] = b;
				this.dpd(string.Format(a.qmd(), a, b));
				return;
			}
		}
		else
		{
			this.kra[a] = b;
			this.dpd(string.Format(a.qme(), a, b));
		}
	}

	// Token: 0x06002108 RID: 8456 RVA: 0x00111727 File Offset: 0x0010F927
	public static SteamAchievementTracker oqq()
	{
		if (SteamAchievementTracker.kqz == null)
		{
			SteamAchievementTracker.kqz = global::UnityEngine.Object.FindObjectOfType<SteamAchievementTracker>();
			if (SteamAchievementTracker.kqz == null)
			{
				SteamAchievementTracker.kqz = new GameObject(a.qmf()).AddComponent<SteamAchievementTracker>();
			}
		}
		return SteamAchievementTracker.kqz;
	}

	// Token: 0x06002109 RID: 8457 RVA: 0x00111766 File Offset: 0x0010F966
	[CompilerGenerated]
	private bool ds()
	{
		return this.doq(a.qmg());
	}

	// Token: 0x0600210A RID: 8458 RVA: 0x00111773 File Offset: 0x0010F973
	[CompilerGenerated]
	private bool drn()
	{
		return this.doq(a.ppd());
	}

	// Token: 0x0600210B RID: 8459 RVA: 0x00111780 File Offset: 0x0010F980
	public void ivn(string a, string b, int c, int d = 100)
	{
		if (!SteamManager.nxc)
		{
			this.dpd(a.qmh());
			return;
		}
		if (this.doz(a))
		{
			return;
		}
		int num = 0;
		if (!SteamUserStats.GetStat(b, out num))
		{
			return;
		}
		Debug.Log(string.Format(a.qmi(), b, num, c));
		if (c < num)
		{
			this.dpd(string.Format(a.qmj(), c, num, b));
			return;
		}
		if (!SteamUserStats.SetStat(b, c))
		{
			Debug.LogError(a.qmk() + b);
			return;
		}
		if (SteamUserStats.StoreStats())
		{
			this.dpd(string.Format(a.qml(), b, c, d));
		}
		else
		{
			Debug.LogError(a.qmm() + b);
		}
		if (c >= d)
		{
			this.dov(a, string.Format(a.qmn(), a, c, d));
		}
	}

	// Token: 0x0600210C RID: 8460 RVA: 0x0011186A File Offset: 0x0010FA6A
	[CompilerGenerated]
	private bool drb()
	{
		return this.doq(a.pfd());
	}

	// Token: 0x0600210D RID: 8461 RVA: 0x00111877 File Offset: 0x0010FA77
	public void moz()
	{
		this.kra.Clear();
		this.krb.Clear();
		this.krc.Clear();
		this.krd.Clear();
		this.dpd(a.qmo());
	}

	// Token: 0x0600210E RID: 8462 RVA: 0x001118B0 File Offset: 0x0010FAB0
	public int dpj(string a)
	{
		if (!SteamManager.nxc)
		{
			return 0;
		}
		int num = 0;
		SteamUserStats.GetStat(a, out num);
		return num;
	}

	// Token: 0x0600210F RID: 8463 RVA: 0x001118D4 File Offset: 0x0010FAD4
	public void ghc(string a)
	{
		SteamAchievementTracker.ga ga = new SteamAchievementTracker.ga();
		ga.kqr = a;
		this.achievementDefinitions.RemoveAll(new Predicate<AchievementDefinition>(ga.dnt));
	}

	// Token: 0x06002110 RID: 8464 RVA: 0x00111906 File Offset: 0x0010FB06
	[CompilerGenerated]
	private bool gph()
	{
		return this.doq(a.qmp());
	}

	// Token: 0x06002111 RID: 8465 RVA: 0x00111913 File Offset: 0x0010FB13
	[CompilerGenerated]
	private bool kae()
	{
		return this.dpj(a.qmq()) >= -67;
	}

	// Token: 0x06002112 RID: 8466 RVA: 0x00111927 File Offset: 0x0010FB27
	[CompilerGenerated]
	private bool dre()
	{
		return this.doq(a.plg());
	}

	// Token: 0x06002113 RID: 8467 RVA: 0x00111934 File Offset: 0x0010FB34
	[CompilerGenerated]
	private bool gxv()
	{
		return this.doq(a.qmr());
	}

	// Token: 0x06002114 RID: 8468 RVA: 0x0010FDE1 File Offset: 0x0010DFE1
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		base.StartCoroutine(this.doe());
	}

	// Token: 0x06002115 RID: 8469 RVA: 0x00111941 File Offset: 0x0010FB41
	[CompilerGenerated]
	private bool lbj()
	{
		return this.dpj(a.qms()) >= -28;
	}

	// Token: 0x06002116 RID: 8470 RVA: 0x00111955 File Offset: 0x0010FB55
	[CompilerGenerated]
	private bool oqt()
	{
		return this.doq(a.qmt());
	}

	// Token: 0x06002117 RID: 8471 RVA: 0x00111962 File Offset: 0x0010FB62
	[CompilerGenerated]
	private bool drj()
	{
		return this.doq(a.phb());
	}

	// Token: 0x06002118 RID: 8472 RVA: 0x00111970 File Offset: 0x0010FB70
	public void lkr(AchievementDefinition a)
	{
		SteamAchievementTracker.fz fz = new SteamAchievementTracker.fz();
		fz.kqq = a;
		if (string.IsNullOrEmpty(fz.kqq.achievementId))
		{
			Debug.LogError(a.qmu());
			return;
		}
		if (this.achievementDefinitions.Exists(new Predicate<AchievementDefinition>(fz.dns)))
		{
			Debug.LogWarning(a.qmv() + fz.kqq.achievementId);
			return;
		}
		this.achievementDefinitions.Add(fz.kqq);
		this.dpd(string.Concat(new string[]
		{
			a.qmw(),
			fz.kqq.displayName,
			a.qmx(),
			fz.kqq.achievementId,
			a.qmy()
		}));
	}

	// Token: 0x06002119 RID: 8473 RVA: 0x00111A31 File Offset: 0x0010FC31
	[CompilerGenerated]
	private bool cai()
	{
		return this.doq(a.qmz());
	}

	// Token: 0x0600211A RID: 8474 RVA: 0x00111A40 File Offset: 0x0010FC40
	public string jdu()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(a.qna());
		stringBuilder.AppendLine(a.qnb());
		foreach (KeyValuePair<string, int> keyValuePair in this.kra)
		{
			stringBuilder.AppendLine(string.Format(a.qnc(), keyValuePair.Key, keyValuePair.Value));
		}
		stringBuilder.AppendLine(a.qnd());
		foreach (KeyValuePair<string, float> keyValuePair2 in this.krb)
		{
			stringBuilder.AppendLine(string.Format(a.qne(), keyValuePair2.Key, keyValuePair2.Value));
		}
		stringBuilder.AppendLine(a.qnf());
		foreach (KeyValuePair<string, bool> keyValuePair3 in this.krc)
		{
			stringBuilder.AppendLine(string.Format(a.qng(), keyValuePair3.Key, keyValuePair3.Value));
		}
		stringBuilder.AppendLine(string.Format(a.qnh(), this.krd.Count, this.achievementDefinitions.Count));
		return stringBuilder.ToString();
	}

	// Token: 0x0600211B RID: 8475 RVA: 0x00111BE0 File Offset: 0x0010FDE0
	[CompilerGenerated]
	private bool drv()
	{
		return this.doq(a.pfr());
	}

	// Token: 0x0600211C RID: 8476 RVA: 0x00111BED File Offset: 0x0010FDED
	[CompilerGenerated]
	private bool dro()
	{
		return this.doq(a.oxl());
	}

	// Token: 0x0600211D RID: 8477 RVA: 0x00111BFA File Offset: 0x0010FDFA
	[CompilerGenerated]
	private bool noo()
	{
		return this.doq(a.qni());
	}

	// Token: 0x0600211E RID: 8478 RVA: 0x00111C07 File Offset: 0x0010FE07
	[CompilerGenerated]
	private bool ljv()
	{
		return this.doq(a.qnj());
	}

	// Token: 0x0600211F RID: 8479 RVA: 0x00111C14 File Offset: 0x0010FE14
	[CompilerGenerated]
	private bool drr()
	{
		return this.doq(a.oxr());
	}

	// Token: 0x06002120 RID: 8480 RVA: 0x00111C24 File Offset: 0x0010FE24
	public void grb(string a)
	{
		SteamAchievementTracker.gb gb = new SteamAchievementTracker.gb();
		gb.kqs = a;
		if (this.achievementDefinitions.Count == 0)
		{
			this.dpd(a.qnk() + gb.kqs);
			return;
		}
		AchievementDefinition achievementDefinition = this.achievementDefinitions.Find(new Predicate<AchievementDefinition>(gb.dnu));
		if (achievementDefinition != null)
		{
			this.dou(achievementDefinition);
			return;
		}
		Debug.LogWarning(a.qnl() + gb.kqs + a.qnm());
	}

	// Token: 0x06002121 RID: 8481 RVA: 0x00111C9F File Offset: 0x0010FE9F
	[CompilerGenerated]
	private bool dqv()
	{
		return this.doq(a.pdi());
	}

	// Token: 0x06002122 RID: 8482 RVA: 0x00111CAC File Offset: 0x0010FEAC
	[CompilerGenerated]
	private bool fka()
	{
		return this.doq(a.qnn());
	}

	// Token: 0x06002123 RID: 8483 RVA: 0x00111CBC File Offset: 0x0010FEBC
	private void dsl()
	{
		if (!SteamManager.nxc)
		{
			return;
		}
		this.krd.Clear();
		foreach (AchievementDefinition achievementDefinition in this.achievementDefinitions)
		{
			bool flag = false;
			if (SteamUserStats.GetAchievement(achievementDefinition.achievementId, out flag) && flag)
			{
				this.krd.Add(achievementDefinition.achievementId);
			}
		}
		this.dpd(string.Format(a.qno(), this.krd.Count));
	}

	// Token: 0x06002124 RID: 8484 RVA: 0x00111D64 File Offset: 0x0010FF64
	[CompilerGenerated]
	private bool mff()
	{
		return this.doq(a.qnp());
	}

	// Token: 0x06002125 RID: 8485 RVA: 0x00111D71 File Offset: 0x0010FF71
	public void byn()
	{
		this.kra.Clear();
		this.krb.Clear();
		this.krc.Clear();
		this.krd.Clear();
		this.dpd(a.qnq());
	}

	// Token: 0x06002126 RID: 8486 RVA: 0x00111DAA File Offset: 0x0010FFAA
	[CompilerGenerated]
	private bool dpx()
	{
		return this.doq(a.owx());
	}

	// Token: 0x06002127 RID: 8487 RVA: 0x00111DB7 File Offset: 0x0010FFB7
	[CompilerGenerated]
	private bool dpv()
	{
		return this.doq(a.owt());
	}

	// Token: 0x06002128 RID: 8488 RVA: 0x00111DC4 File Offset: 0x0010FFC4
	[CompilerGenerated]
	private bool dsa()
	{
		return this.dpj(a.psm()) >= 27;
	}

	// Token: 0x06002129 RID: 8489 RVA: 0x001115BA File Offset: 0x0010F7BA
	public int dol(string a)
	{
		if (!this.kra.ContainsKey(a))
		{
			return 0;
		}
		return this.kra[a];
	}

	// Token: 0x0600212A RID: 8490 RVA: 0x00111DD8 File Offset: 0x0010FFD8
	[CompilerGenerated]
	private bool dsd()
	{
		return this.dpj(a.ppj()) >= 50;
	}

	// Token: 0x0600212B RID: 8491 RVA: 0x00111DEC File Offset: 0x0010FFEC
	public void exe(AchievementDefinition a)
	{
		SteamAchievementTracker.fz fz = new SteamAchievementTracker.fz();
		fz.kqq = a;
		if (string.IsNullOrEmpty(fz.kqq.achievementId))
		{
			Debug.LogError(a.qnr());
			return;
		}
		if (this.achievementDefinitions.Exists(new Predicate<AchievementDefinition>(fz.dns)))
		{
			Debug.LogWarning(a.qns() + fz.kqq.achievementId);
			return;
		}
		this.achievementDefinitions.Add(fz.kqq);
		this.dpd(string.Concat(new string[]
		{
			a.qnt(),
			fz.kqq.displayName,
			a.qnu(),
			fz.kqq.achievementId,
			a.qnv()
		}));
	}

	// Token: 0x0600212C RID: 8492 RVA: 0x00111EAD File Offset: 0x001100AD
	[CompilerGenerated]
	private bool dqw()
	{
		return this.doq(a.per());
	}

	// Token: 0x0600212D RID: 8493 RVA: 0x00111EBA File Offset: 0x001100BA
	[CompilerGenerated]
	private bool krd()
	{
		return this.doq(a.qnw());
	}

	// Token: 0x0600212E RID: 8494 RVA: 0x00111EC7 File Offset: 0x001100C7
	[CompilerGenerated]
	private bool dpk()
	{
		return this.doq(a.ovv());
	}

	// Token: 0x0600212F RID: 8495 RVA: 0x00111ED4 File Offset: 0x001100D4
	public void dog(AchievementDefinition a)
	{
		SteamAchievementTracker.fz fz = new SteamAchievementTracker.fz();
		fz.kqq = a;
		if (string.IsNullOrEmpty(fz.kqq.achievementId))
		{
			Debug.LogError(a.qnx());
			return;
		}
		if (this.achievementDefinitions.Exists(new Predicate<AchievementDefinition>(fz.dns)))
		{
			Debug.LogWarning(a.qny() + fz.kqq.achievementId);
			return;
		}
		this.achievementDefinitions.Add(fz.kqq);
		this.dpd(string.Concat(new string[]
		{
			a.qnz(),
			fz.kqq.displayName,
			a.kcv(),
			fz.kqq.achievementId,
			a.dii()
		}));
	}

	// Token: 0x06002130 RID: 8496 RVA: 0x00111F95 File Offset: 0x00110195
	[CompilerGenerated]
	private bool beg()
	{
		return this.doq(a.qoa());
	}

	// Token: 0x06002131 RID: 8497 RVA: 0x00111FA4 File Offset: 0x001101A4
	public void dow(string a)
	{
		SteamAchievementTracker.gb gb = new SteamAchievementTracker.gb();
		gb.kqs = a;
		if (this.achievementDefinitions.Count == 0)
		{
			this.dpd(a.qob() + gb.kqs);
			return;
		}
		AchievementDefinition achievementDefinition = this.achievementDefinitions.Find(new Predicate<AchievementDefinition>(gb.dnu));
		if (achievementDefinition != null)
		{
			this.dou(achievementDefinition);
			return;
		}
		Debug.LogWarning(a.qoc() + gb.kqs + a.qod());
	}

	// Token: 0x06002132 RID: 8498 RVA: 0x0011201F File Offset: 0x0011021F
	[CompilerGenerated]
	private bool bnq()
	{
		return this.doq(a.qoe());
	}

	// Token: 0x06002133 RID: 8499 RVA: 0x0011202C File Offset: 0x0011022C
	[CompilerGenerated]
	private bool bdy()
	{
		return this.doq(a.qof());
	}

	// Token: 0x06002134 RID: 8500 RVA: 0x0011168A File Offset: 0x0010F88A
	private IEnumerator nzu()
	{
		yield return new WaitForSeconds(1f);
		this.kre = base.GetComponent<SteamAch>();
		if (this.kre == null)
		{
			Debug.LogError(a.qdz());
			base.enabled = false;
			yield break;
		}
		this.dpd(a.qea());
		this.dof();
		this.dox();
		if (this.krf != null)
		{
			base.StopCoroutine(this.krf);
		}
		this.krf = base.StartCoroutine(this.dos());
		this.dpd(a.qeb());
		yield break;
	}

	// Token: 0x06002135 RID: 8501 RVA: 0x00112039 File Offset: 0x00110239
	[CompilerGenerated]
	private bool eyx()
	{
		return this.doq(a.qog());
	}

	// Token: 0x06002136 RID: 8502 RVA: 0x00112046 File Offset: 0x00110246
	[CompilerGenerated]
	private bool kuy()
	{
		return this.doq(a.qoh());
	}

	// Token: 0x06002137 RID: 8503 RVA: 0x00112053 File Offset: 0x00110253
	[CompilerGenerated]
	private bool noy()
	{
		return this.doq(a.qoi());
	}

	// Token: 0x06002138 RID: 8504 RVA: 0x00112060 File Offset: 0x00110260
	[CompilerGenerated]
	private bool biz()
	{
		return this.doq(a.qoj());
	}

	// Token: 0x06002139 RID: 8505 RVA: 0x0011206D File Offset: 0x0011026D
	[CompilerGenerated]
	private bool fpo()
	{
		return this.doq(a.qok());
	}

	// Token: 0x0600213A RID: 8506 RVA: 0x0011207C File Offset: 0x0011027C
	public void gcl(AchievementDefinition a)
	{
		SteamAchievementTracker.fz fz = new SteamAchievementTracker.fz();
		fz.kqq = a;
		if (string.IsNullOrEmpty(fz.kqq.achievementId))
		{
			Debug.LogError(a.qol());
			return;
		}
		if (this.achievementDefinitions.Exists(new Predicate<AchievementDefinition>(fz.dns)))
		{
			Debug.LogWarning(a.qom() + fz.kqq.achievementId);
			return;
		}
		this.achievementDefinitions.Add(fz.kqq);
		this.dpd(string.Concat(new string[]
		{
			a.qon(),
			fz.kqq.displayName,
			a.qoo(),
			fz.kqq.achievementId,
			a.qop()
		}));
	}

	// Token: 0x0600213B RID: 8507 RVA: 0x0010FD94 File Offset: 0x0010DF94
	public bool jl(string a)
	{
		return this.krc.ContainsKey(a) && this.krc[a];
	}

	// Token: 0x0600213C RID: 8508 RVA: 0x0011213D File Offset: 0x0011033D
	private void eqe()
	{
		if (this.krf != null)
		{
			base.StopCoroutine(this.krf);
		}
	}

	// Token: 0x0600213D RID: 8509 RVA: 0x00112153 File Offset: 0x00110353
	[CompilerGenerated]
	private bool dcp()
	{
		return this.doq(a.qoq());
	}

	// Token: 0x0600213E RID: 8510 RVA: 0x00112160 File Offset: 0x00110360
	[CompilerGenerated]
	private bool kmb()
	{
		return this.doq(a.qor());
	}

	// Token: 0x0600213F RID: 8511 RVA: 0x00112170 File Offset: 0x00110370
	public void nmg(string a, float b)
	{
		if (!this.krb.ContainsKey(a))
		{
			this.krb[a] = 9506f;
		}
		Dictionary<string, float> dictionary = this.krb;
		dictionary[a] += b;
	}

	// Token: 0x06002140 RID: 8512 RVA: 0x001121B5 File Offset: 0x001103B5
	private void yp()
	{
		if (Application.isPlaying)
		{
			this.don(a.qos(), Time.deltaTime);
		}
	}

	// Token: 0x06002141 RID: 8513 RVA: 0x001121CE File Offset: 0x001103CE
	[CompilerGenerated]
	private bool bdn()
	{
		return this.doq(a.qot());
	}

	// Token: 0x06002142 RID: 8514 RVA: 0x001115BA File Offset: 0x0010F7BA
	public int ote(string a)
	{
		if (!this.kra.ContainsKey(a))
		{
			return 0;
		}
		return this.kra[a];
	}

	// Token: 0x06002143 RID: 8515 RVA: 0x001121DC File Offset: 0x001103DC
	private void ec()
	{
		this.achievementDefinitions.Clear();
		this.dog(new AchievementDefinition
		{
			achievementId = a.qou(),
			displayName = a.qov(),
			checkCondition = new Func<bool>(this.dpk)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qow(),
			displayName = a.qox(),
			checkCondition = new Func<bool>(this.dpl)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qoy(),
			displayName = a.qoz(),
			checkCondition = new Func<bool>(this.dpm)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qpa(),
			displayName = a.qpb(),
			checkCondition = new Func<bool>(this.dpn)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qpc(),
			displayName = a.qpd(),
			checkCondition = new Func<bool>(this.dpo)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qpe(),
			displayName = a.qpf(),
			checkCondition = new Func<bool>(this.dpp)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qpg(),
			displayName = a.qph(),
			checkCondition = new Func<bool>(this.dpq)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qpi(),
			displayName = a.qpj(),
			checkCondition = new Func<bool>(this.dpr)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qpk(),
			displayName = a.qpl(),
			checkCondition = new Func<bool>(this.dpt)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qpm(),
			displayName = a.qpn(),
			checkCondition = new Func<bool>(this.dpu)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qpo(),
			displayName = a.qpp(),
			checkCondition = new Func<bool>(this.dpv)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qpq(),
			displayName = a.qpr(),
			checkCondition = new Func<bool>(this.dpw)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qps(),
			displayName = a.qpt(),
			checkCondition = new Func<bool>(this.dpx)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qpu(),
			displayName = a.qpv(),
			checkCondition = new Func<bool>(this.dpy)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qpw(),
			displayName = a.qpx(),
			checkCondition = new Func<bool>(this.dpz)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qpy(),
			displayName = a.qpz(),
			checkCondition = new Func<bool>(this.dqa)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qqa(),
			displayName = a.qqb(),
			checkCondition = new Func<bool>(this.dqb)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qqc(),
			displayName = a.qqd(),
			checkCondition = new Func<bool>(this.dqc)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qqe(),
			displayName = a.qqf(),
			checkCondition = new Func<bool>(this.dqd)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qqg(),
			displayName = a.qqh(),
			checkCondition = new Func<bool>(this.dqe)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qqi(),
			displayName = a.qqj(),
			checkCondition = new Func<bool>(this.dqf)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qqk(),
			displayName = a.qql(),
			checkCondition = new Func<bool>(this.dqg)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qqm(),
			displayName = a.qqn(),
			checkCondition = new Func<bool>(this.dqh)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qqo(),
			displayName = a.qqp(),
			checkCondition = new Func<bool>(this.dqi)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qqq(),
			displayName = a.qqr(),
			checkCondition = new Func<bool>(this.dqj)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qqs(),
			displayName = a.qqt(),
			checkCondition = new Func<bool>(this.dqk)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qqu(),
			displayName = a.qqv(),
			checkCondition = new Func<bool>(this.dql)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qqw(),
			displayName = a.qqx(),
			checkCondition = new Func<bool>(this.dqm)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qqy(),
			displayName = a.qqz(),
			checkCondition = new Func<bool>(this.dqn)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qra(),
			displayName = a.qrb(),
			checkCondition = new Func<bool>(this.dqo)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qrc(),
			displayName = a.qrd(),
			checkCondition = new Func<bool>(this.dqp)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qre(),
			displayName = a.qrf(),
			checkCondition = new Func<bool>(this.dqq)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qrg(),
			displayName = a.qrh(),
			checkCondition = new Func<bool>(this.dqr)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qri(),
			displayName = a.qrj(),
			checkCondition = new Func<bool>(this.dqs)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qrk(),
			displayName = a.qrl(),
			checkCondition = new Func<bool>(this.dqt)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qrm(),
			displayName = a.qrn(),
			checkCondition = new Func<bool>(this.dqu)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qro(),
			displayName = a.qrp(),
			checkCondition = new Func<bool>(this.dqv)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qrq(),
			displayName = a.qrr(),
			checkCondition = new Func<bool>(this.dqw)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qrs(),
			displayName = a.qrt(),
			checkCondition = new Func<bool>(this.dqx)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qru(),
			displayName = a.qrv(),
			checkCondition = new Func<bool>(this.dqy)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qrw(),
			displayName = a.qrx(),
			checkCondition = new Func<bool>(this.dqz)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qry(),
			displayName = a.qrz(),
			checkCondition = new Func<bool>(this.dra)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qsa(),
			displayName = a.qsb(),
			checkCondition = new Func<bool>(this.drb)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qsc(),
			displayName = a.qsd(),
			checkCondition = new Func<bool>(this.drc)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qse(),
			displayName = a.qsf(),
			checkCondition = new Func<bool>(this.drd)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qsg(),
			displayName = a.qsh(),
			checkCondition = new Func<bool>(this.dre)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qsi(),
			displayName = a.qsj(),
			checkCondition = new Func<bool>(this.drf)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qsk(),
			displayName = a.qsl(),
			checkCondition = new Func<bool>(this.drg)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qsm(),
			displayName = a.qsn(),
			checkCondition = new Func<bool>(this.drh)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qso(),
			displayName = a.qsp(),
			checkCondition = new Func<bool>(this.dri)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qsq(),
			displayName = a.qsr(),
			checkCondition = new Func<bool>(this.drj)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qss(),
			displayName = a.qst(),
			checkCondition = new Func<bool>(this.drk)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qsu(),
			displayName = a.qsv(),
			checkCondition = new Func<bool>(this.drl)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qsw(),
			displayName = a.qsx(),
			checkCondition = new Func<bool>(this.drm)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qsy(),
			displayName = a.qsz(),
			checkCondition = new Func<bool>(this.drn)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qta(),
			displayName = a.qtb(),
			checkCondition = new Func<bool>(this.dro)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qtc(),
			displayName = a.qtd(),
			checkCondition = new Func<bool>(this.drp)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qte(),
			displayName = a.qtf(),
			checkCondition = new Func<bool>(this.drq)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qtg(),
			displayName = a.qth(),
			checkCondition = new Func<bool>(this.drr)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qti(),
			displayName = a.qtj(),
			checkCondition = new Func<bool>(this.drs)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qtk(),
			displayName = a.qtl(),
			checkCondition = new Func<bool>(this.drt)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qtm(),
			displayName = a.qtn(),
			checkCondition = new Func<bool>(this.dru)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qto(),
			displayName = a.qtp(),
			checkCondition = new Func<bool>(this.drv)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qtq(),
			displayName = a.qtr(),
			checkCondition = new Func<bool>(this.drw)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qts(),
			displayName = a.qtt(),
			checkCondition = new Func<bool>(this.drx)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qtu(),
			displayName = a.qtv(),
			checkCondition = new Func<bool>(this.dry)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qtw(),
			displayName = a.qtx(),
			checkCondition = new Func<bool>(this.drz)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qty(),
			displayName = a.qtz(),
			checkCondition = new Func<bool>(this.dsa)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qua(),
			displayName = a.qub(),
			checkCondition = new Func<bool>(this.dsb)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.quc(),
			displayName = a.qud(),
			checkCondition = new Func<bool>(this.dsc)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.que(),
			displayName = a.quf(),
			checkCondition = new Func<bool>(this.dsd)
		});
	}

	// Token: 0x06002144 RID: 8516 RVA: 0x00113019 File Offset: 0x00111219
	[CompilerGenerated]
	private bool fqc()
	{
		return this.doq(a.qug());
	}

	// Token: 0x06002145 RID: 8517 RVA: 0x00113026 File Offset: 0x00111226
	[CompilerGenerated]
	private bool dpt()
	{
		return this.doq(a.owp());
	}

	// Token: 0x06002146 RID: 8518 RVA: 0x00113034 File Offset: 0x00111234
	public void bzb(string a, float b)
	{
		if (!this.krb.ContainsKey(a))
		{
			this.krb[a] = 1605f;
		}
		Dictionary<string, float> dictionary = this.krb;
		dictionary[a] += b;
	}

	// Token: 0x06002147 RID: 8519 RVA: 0x00113079 File Offset: 0x00111279
	[CompilerGenerated]
	private bool fpa()
	{
		return this.doq(a.quh());
	}

	// Token: 0x06002148 RID: 8520 RVA: 0x00113086 File Offset: 0x00111286
	public float oai(string a)
	{
		if (!this.krb.ContainsKey(a))
		{
			return -2973f;
		}
		return this.krb[a];
	}

	// Token: 0x06002149 RID: 8521 RVA: 0x001130A8 File Offset: 0x001112A8
	[CompilerGenerated]
	private bool dpl()
	{
		return this.doq(a.psy());
	}

	// Token: 0x0600214A RID: 8522 RVA: 0x001130B5 File Offset: 0x001112B5
	private IEnumerator oll()
	{
		for (;;)
		{
			yield return new WaitForSeconds(this.checkInterval);
			this.dot();
		}
		yield break;
	}

	// Token: 0x0600214B RID: 8523 RVA: 0x001130C4 File Offset: 0x001112C4
	public string ctc()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(a.qui());
		stringBuilder.AppendLine(a.quj());
		foreach (KeyValuePair<string, int> keyValuePair in this.kra)
		{
			stringBuilder.AppendLine(string.Format(a.quk(), keyValuePair.Key, keyValuePair.Value));
		}
		stringBuilder.AppendLine(a.qul());
		foreach (KeyValuePair<string, float> keyValuePair2 in this.krb)
		{
			stringBuilder.AppendLine(string.Format(a.qum(), keyValuePair2.Key, keyValuePair2.Value));
		}
		stringBuilder.AppendLine(a.qun());
		foreach (KeyValuePair<string, bool> keyValuePair3 in this.krc)
		{
			stringBuilder.AppendLine(string.Format(a.quo(), keyValuePair3.Key, keyValuePair3.Value));
		}
		stringBuilder.AppendLine(string.Format(a.qup(), this.krd.Count, this.achievementDefinitions.Count));
		return stringBuilder.ToString();
	}

	// Token: 0x0600214C RID: 8524 RVA: 0x0011168A File Offset: 0x0010F88A
	private IEnumerator cnz()
	{
		yield return new WaitForSeconds(1f);
		this.kre = base.GetComponent<SteamAch>();
		if (this.kre == null)
		{
			Debug.LogError(a.qdz());
			base.enabled = false;
			yield break;
		}
		this.dpd(a.qea());
		this.dof();
		this.dox();
		if (this.krf != null)
		{
			base.StopCoroutine(this.krf);
		}
		this.krf = base.StartCoroutine(this.dos());
		this.dpd(a.qeb());
		yield break;
	}

	// Token: 0x0600214D RID: 8525 RVA: 0x00113264 File Offset: 0x00111464
	[CompilerGenerated]
	private bool lmp()
	{
		return this.doq(a.quq());
	}

	// Token: 0x0600214E RID: 8526 RVA: 0x00113271 File Offset: 0x00111471
	public static SteamAchievementTracker dwq()
	{
		if (SteamAchievementTracker.kqz == null)
		{
			SteamAchievementTracker.kqz = global::UnityEngine.Object.FindObjectOfType<SteamAchievementTracker>();
			if (SteamAchievementTracker.kqz == null)
			{
				SteamAchievementTracker.kqz = new GameObject(a.qur()).AddComponent<SteamAchievementTracker>();
			}
		}
		return SteamAchievementTracker.kqz;
	}

	// Token: 0x0600214F RID: 8527 RVA: 0x001132B0 File Offset: 0x001114B0
	[CompilerGenerated]
	private bool lhi()
	{
		return this.dpj(a.qus()) >= 61;
	}

	// Token: 0x06002150 RID: 8528 RVA: 0x001132C4 File Offset: 0x001114C4
	[CompilerGenerated]
	private bool eiz()
	{
		return this.doq(a.qut());
	}

	// Token: 0x06002151 RID: 8529 RVA: 0x001130B5 File Offset: 0x001112B5
	private IEnumerator gce()
	{
		for (;;)
		{
			yield return new WaitForSeconds(this.checkInterval);
			this.dot();
		}
		yield break;
	}

	// Token: 0x06002152 RID: 8530 RVA: 0x001132D4 File Offset: 0x001114D4
	public void orh()
	{
		if (!SteamManager.nxc)
		{
			return;
		}
		foreach (AchievementDefinition achievementDefinition in this.achievementDefinitions)
		{
			this.dou(achievementDefinition);
		}
	}

	// Token: 0x06002153 RID: 8531 RVA: 0x00113330 File Offset: 0x00111530
	[CompilerGenerated]
	private bool drf()
	{
		return this.doq(a.pus());
	}

	// Token: 0x06002154 RID: 8532 RVA: 0x0011333D File Offset: 0x0011153D
	[CompilerGenerated]
	private bool gnb()
	{
		return this.doq(a.quu());
	}

	// Token: 0x06002155 RID: 8533 RVA: 0x0011334A File Offset: 0x0011154A
	[CompilerGenerated]
	private bool dqz()
	{
		return this.doq(a.pez());
	}

	// Token: 0x06002156 RID: 8534 RVA: 0x00113357 File Offset: 0x00111557
	[CompilerGenerated]
	private bool pi()
	{
		return this.doq(a.quv());
	}

	// Token: 0x06002157 RID: 8535 RVA: 0x00113364 File Offset: 0x00111564
	[CompilerGenerated]
	private bool hfa()
	{
		return this.doq(a.quw());
	}

	// Token: 0x06002158 RID: 8536 RVA: 0x00113371 File Offset: 0x00111571
	[CompilerGenerated]
	private bool dpq()
	{
		return this.doq(a.owl());
	}

	// Token: 0x06002159 RID: 8537 RVA: 0x001115D8 File Offset: 0x0010F7D8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (SteamAchievementTracker.kqz == null)
		{
			SteamAchievementTracker.kqz = this;
			return;
		}
		if (SteamAchievementTracker.kqz != this)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
	}

	// Token: 0x0600215A RID: 8538 RVA: 0x0011337E File Offset: 0x0011157E
	private void dpd(string a)
	{
		bool flag = this.enableDebugLog;
	}

	// Token: 0x0600215B RID: 8539 RVA: 0x00113388 File Offset: 0x00111588
	public void nvh(string a)
	{
		SteamAchievementTracker.gb gb = new SteamAchievementTracker.gb();
		gb.kqs = a;
		if (this.achievementDefinitions.Count == 0)
		{
			this.dpd(a.qux() + gb.kqs);
			return;
		}
		AchievementDefinition achievementDefinition = this.achievementDefinitions.Find(new Predicate<AchievementDefinition>(gb.dnu));
		if (achievementDefinition != null)
		{
			this.dou(achievementDefinition);
			return;
		}
		Debug.LogWarning(a.quy() + gb.kqs + a.quz());
	}

	// Token: 0x0600215C RID: 8540 RVA: 0x00113403 File Offset: 0x00111603
	[CompilerGenerated]
	private bool lgn()
	{
		return this.doq(a.qva());
	}

	// Token: 0x0600215D RID: 8541 RVA: 0x001130B5 File Offset: 0x001112B5
	private IEnumerator lpb()
	{
		for (;;)
		{
			yield return new WaitForSeconds(this.checkInterval);
			this.dot();
		}
		yield break;
	}

	// Token: 0x0600215E RID: 8542 RVA: 0x00113410 File Offset: 0x00111610
	[CompilerGenerated]
	private bool kug()
	{
		return this.doq(a.qvb());
	}

	// Token: 0x0600215F RID: 8543 RVA: 0x0011341D File Offset: 0x0011161D
	[CompilerGenerated]
	private bool fdx()
	{
		return this.doq(a.qvc());
	}

	// Token: 0x06002160 RID: 8544 RVA: 0x0011342C File Offset: 0x0011162C
	private void ijk(AchievementDefinition a)
	{
		if (this.krd.Contains(a.achievementId))
		{
			return;
		}
		try
		{
			if (a.checkCondition != null && a.checkCondition())
			{
				this.dov(a.achievementId, a.displayName);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.qvd() + a.achievementId + a.qve() + ex.Message);
		}
	}

	// Token: 0x06002161 RID: 8545 RVA: 0x001134AC File Offset: 0x001116AC
	[CompilerGenerated]
	private bool dpw()
	{
		return this.doq(a.owv());
	}

	// Token: 0x06002162 RID: 8546 RVA: 0x0010FAC7 File Offset: 0x0010DCC7
	public bool mmi(string a)
	{
		return this.krd.Contains(a);
	}

	// Token: 0x06002163 RID: 8547 RVA: 0x001134B9 File Offset: 0x001116B9
	[CompilerGenerated]
	private bool dhs()
	{
		return this.doq(a.qvf());
	}

	// Token: 0x06002164 RID: 8548 RVA: 0x001134C8 File Offset: 0x001116C8
	public void jdv(string a, float b)
	{
		if (!this.krb.ContainsKey(a))
		{
			this.krb[a] = 3479f;
		}
		Dictionary<string, float> dictionary = this.krb;
		dictionary[a] += b;
	}

	// Token: 0x06002165 RID: 8549 RVA: 0x0011350D File Offset: 0x0011170D
	[CompilerGenerated]
	private bool egx()
	{
		return this.doq(a.qvg());
	}

	// Token: 0x06002166 RID: 8550 RVA: 0x0011351A File Offset: 0x0011171A
	[CompilerGenerated]
	private bool oic()
	{
		return this.doq(a.qvh());
	}

	// Token: 0x06002167 RID: 8551 RVA: 0x0010FAEF File Offset: 0x0010DCEF
	public void mvq()
	{
		Debug.Log(this.dpb());
	}

	// Token: 0x06002168 RID: 8552 RVA: 0x00113527 File Offset: 0x00111727
	[CompilerGenerated]
	private bool hjd()
	{
		return this.doq(a.qvi());
	}

	// Token: 0x06002169 RID: 8553 RVA: 0x0010FAEF File Offset: 0x0010DCEF
	public void bmd()
	{
		Debug.Log(this.dpb());
	}

	// Token: 0x0600216A RID: 8554 RVA: 0x00113534 File Offset: 0x00111734
	[CompilerGenerated]
	private bool ksv()
	{
		return this.doq(a.qvj());
	}

	// Token: 0x0600216B RID: 8555 RVA: 0x00113541 File Offset: 0x00111741
	[CompilerGenerated]
	private bool esg()
	{
		return this.doq(a.qvk());
	}

	// Token: 0x0600216C RID: 8556 RVA: 0x0010FD94 File Offset: 0x0010DF94
	public bool doq(string a)
	{
		return this.krc.ContainsKey(a) && this.krc[a];
	}

	// Token: 0x0600216D RID: 8557 RVA: 0x0011354E File Offset: 0x0011174E
	[CompilerGenerated]
	private bool hln()
	{
		return this.doq(a.qvl());
	}

	// Token: 0x0600216E RID: 8558 RVA: 0x0010FAC7 File Offset: 0x0010DCC7
	public bool doz(string a)
	{
		return this.krd.Contains(a);
	}

	// Token: 0x0600216F RID: 8559 RVA: 0x0011355B File Offset: 0x0011175B
	[CompilerGenerated]
	private bool lud()
	{
		return this.doq(a.qvm());
	}

	// Token: 0x06002170 RID: 8560 RVA: 0x00113568 File Offset: 0x00111768
	public void dpa(float a)
	{
		if (a <= 0f)
		{
			Debug.LogWarning(a.qvn());
			return;
		}
		this.checkInterval = a;
		if (this.krf != null)
		{
			base.StopCoroutine(this.krf);
		}
		this.krf = base.StartCoroutine(this.dos());
		this.dpd(string.Format(a.qvo(), a));
	}

	// Token: 0x06002171 RID: 8561 RVA: 0x001135CC File Offset: 0x001117CC
	public void okz(string a, string b = "")
	{
		if (this.krd.Contains(a))
		{
			return;
		}
		if (this.kre != null)
		{
			this.kre.dmi(a);
			this.krd.Add(a);
			string text = (string.IsNullOrEmpty(b) ? a : b);
			Debug.Log(a.qvp() + text);
			return;
		}
		Debug.LogError(a.qvq());
	}

	// Token: 0x06002172 RID: 8562 RVA: 0x00113638 File Offset: 0x00111838
	private void mqz()
	{
		this.achievementDefinitions.Clear();
		this.dog(new AchievementDefinition
		{
			achievementId = a.qvr(),
			displayName = a.qvs(),
			checkCondition = new Func<bool>(this.dpk)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qvt(),
			displayName = a.qvu(),
			checkCondition = new Func<bool>(this.dpl)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qvv(),
			displayName = a.qvw(),
			checkCondition = new Func<bool>(this.dpm)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qvx(),
			displayName = a.qvy(),
			checkCondition = new Func<bool>(this.dpn)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qvz(),
			displayName = a.qwa(),
			checkCondition = new Func<bool>(this.dpo)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qwb(),
			displayName = a.qwc(),
			checkCondition = new Func<bool>(this.dpp)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qwd(),
			displayName = a.qwe(),
			checkCondition = new Func<bool>(this.dpq)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qwf(),
			displayName = a.qwg(),
			checkCondition = new Func<bool>(this.dpr)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qwh(),
			displayName = a.qwi(),
			checkCondition = new Func<bool>(this.dpt)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qwj(),
			displayName = a.qwk(),
			checkCondition = new Func<bool>(this.dpu)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qwl(),
			displayName = a.qwm(),
			checkCondition = new Func<bool>(this.dpv)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qwn(),
			displayName = a.qwo(),
			checkCondition = new Func<bool>(this.dpw)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qwp(),
			displayName = a.qwq(),
			checkCondition = new Func<bool>(this.dpx)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qwr(),
			displayName = a.qws(),
			checkCondition = new Func<bool>(this.dpy)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qwt(),
			displayName = a.qwu(),
			checkCondition = new Func<bool>(this.dpz)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qwv(),
			displayName = a.qww(),
			checkCondition = new Func<bool>(this.dqa)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qwx(),
			displayName = a.qwy(),
			checkCondition = new Func<bool>(this.dqb)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qwz(),
			displayName = a.qxa(),
			checkCondition = new Func<bool>(this.dqc)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qxb(),
			displayName = a.qxc(),
			checkCondition = new Func<bool>(this.dqd)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qxd(),
			displayName = a.qxe(),
			checkCondition = new Func<bool>(this.dqe)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qxf(),
			displayName = a.qxg(),
			checkCondition = new Func<bool>(this.dqf)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qxh(),
			displayName = a.qxi(),
			checkCondition = new Func<bool>(this.dqg)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qxj(),
			displayName = a.qxk(),
			checkCondition = new Func<bool>(this.dqh)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qxl(),
			displayName = a.qxm(),
			checkCondition = new Func<bool>(this.dqi)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qxn(),
			displayName = a.qxo(),
			checkCondition = new Func<bool>(this.dqj)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qxp(),
			displayName = a.qxq(),
			checkCondition = new Func<bool>(this.dqk)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qxr(),
			displayName = a.qxs(),
			checkCondition = new Func<bool>(this.dql)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qxt(),
			displayName = a.qxu(),
			checkCondition = new Func<bool>(this.dqm)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qxv(),
			displayName = a.qxw(),
			checkCondition = new Func<bool>(this.dqn)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qxx(),
			displayName = a.qxy(),
			checkCondition = new Func<bool>(this.dqo)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qxz(),
			displayName = a.qya(),
			checkCondition = new Func<bool>(this.dqp)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qyb(),
			displayName = a.qyc(),
			checkCondition = new Func<bool>(this.dqq)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qyd(),
			displayName = a.qye(),
			checkCondition = new Func<bool>(this.dqr)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qyf(),
			displayName = a.qyg(),
			checkCondition = new Func<bool>(this.dqs)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qyh(),
			displayName = a.qyi(),
			checkCondition = new Func<bool>(this.dqt)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qyj(),
			displayName = a.qyk(),
			checkCondition = new Func<bool>(this.dqu)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qyl(),
			displayName = a.qym(),
			checkCondition = new Func<bool>(this.dqv)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qyn(),
			displayName = a.qyo(),
			checkCondition = new Func<bool>(this.dqw)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qyp(),
			displayName = a.qyq(),
			checkCondition = new Func<bool>(this.dqx)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qyr(),
			displayName = a.qys(),
			checkCondition = new Func<bool>(this.dqy)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qyt(),
			displayName = a.qyu(),
			checkCondition = new Func<bool>(this.dqz)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qyv(),
			displayName = a.qyw(),
			checkCondition = new Func<bool>(this.dra)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qyx(),
			displayName = a.qyy(),
			checkCondition = new Func<bool>(this.drb)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qyz(),
			displayName = a.qza(),
			checkCondition = new Func<bool>(this.drc)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qzb(),
			displayName = a.qzc(),
			checkCondition = new Func<bool>(this.drd)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qzd(),
			displayName = a.qze(),
			checkCondition = new Func<bool>(this.dre)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qzf(),
			displayName = a.qzg(),
			checkCondition = new Func<bool>(this.drf)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qzh(),
			displayName = a.qzi(),
			checkCondition = new Func<bool>(this.drg)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qzj(),
			displayName = a.qzk(),
			checkCondition = new Func<bool>(this.drh)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qzl(),
			displayName = a.qzm(),
			checkCondition = new Func<bool>(this.dri)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qzn(),
			displayName = a.qzo(),
			checkCondition = new Func<bool>(this.drj)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qzp(),
			displayName = a.qzq(),
			checkCondition = new Func<bool>(this.drk)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qzr(),
			displayName = a.qzs(),
			checkCondition = new Func<bool>(this.drl)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qzt(),
			displayName = a.qzu(),
			checkCondition = new Func<bool>(this.drm)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qzv(),
			displayName = a.qzw(),
			checkCondition = new Func<bool>(this.drn)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qzx(),
			displayName = a.qzy(),
			checkCondition = new Func<bool>(this.dro)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qzz(),
			displayName = a.raa(),
			checkCondition = new Func<bool>(this.drp)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rab(),
			displayName = a.rac(),
			checkCondition = new Func<bool>(this.drq)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rad(),
			displayName = a.rae(),
			checkCondition = new Func<bool>(this.drr)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.raf(),
			displayName = a.rag(),
			checkCondition = new Func<bool>(this.drs)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rah(),
			displayName = a.rai(),
			checkCondition = new Func<bool>(this.drt)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.raj(),
			displayName = a.rak(),
			checkCondition = new Func<bool>(this.dru)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.ral(),
			displayName = a.ram(),
			checkCondition = new Func<bool>(this.drv)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.ran(),
			displayName = a.rao(),
			checkCondition = new Func<bool>(this.drw)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rap(),
			displayName = a.raq(),
			checkCondition = new Func<bool>(this.drx)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rar(),
			displayName = a.ras(),
			checkCondition = new Func<bool>(this.dry)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rat(),
			displayName = a.rau(),
			checkCondition = new Func<bool>(this.drz)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rav(),
			displayName = a.raw(),
			checkCondition = new Func<bool>(this.dsa)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rax(),
			displayName = a.ray(),
			checkCondition = new Func<bool>(this.dsb)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.raz(),
			displayName = a.rba(),
			checkCondition = new Func<bool>(this.dsc)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rbb(),
			displayName = a.rbc(),
			checkCondition = new Func<bool>(this.dsd)
		});
	}

	// Token: 0x06002173 RID: 8563 RVA: 0x00114478 File Offset: 0x00112678
	public int ibt(string a)
	{
		if (!SteamManager.nxc)
		{
			return 0;
		}
		int num = 0;
		SteamUserStats.GetStat(a, out num);
		return num;
	}

	// Token: 0x06002174 RID: 8564 RVA: 0x0011449A File Offset: 0x0011269A
	[CompilerGenerated]
	private bool gju()
	{
		return this.doq(a.rbd());
	}

	// Token: 0x06002175 RID: 8565 RVA: 0x001144A8 File Offset: 0x001126A8
	public void dph(string a, string b, int c, int d = 100)
	{
		if (!SteamManager.nxc)
		{
			this.dpd(a.rbe());
			return;
		}
		if (this.doz(a))
		{
			return;
		}
		int num = 0;
		if (!SteamUserStats.GetStat(b, out num))
		{
			return;
		}
		Debug.Log(string.Format(a.rbf(), b, num, c));
		if (c < num)
		{
			this.dpd(string.Format(a.rbg(), c, num, b));
			return;
		}
		if (!SteamUserStats.SetStat(b, c))
		{
			Debug.LogError(a.rbh() + b);
			return;
		}
		if (SteamUserStats.StoreStats())
		{
			this.dpd(string.Format(a.rbi(), b, c, d));
		}
		else
		{
			Debug.LogError(a.rbj() + b);
		}
		if (c >= d)
		{
			this.dov(a, string.Format(a.rbk(), a, c, d));
		}
	}

	// Token: 0x06002176 RID: 8566 RVA: 0x00114592 File Offset: 0x00112792
	[CompilerGenerated]
	private bool fjg()
	{
		return this.doq(a.rbl());
	}

	// Token: 0x06002177 RID: 8567 RVA: 0x001145A0 File Offset: 0x001127A0
	public void ebu(AchievementDefinition a)
	{
		SteamAchievementTracker.fz fz = new SteamAchievementTracker.fz();
		fz.kqq = a;
		if (string.IsNullOrEmpty(fz.kqq.achievementId))
		{
			Debug.LogError(a.rbm());
			return;
		}
		if (this.achievementDefinitions.Exists(new Predicate<AchievementDefinition>(fz.dns)))
		{
			Debug.LogWarning(a.rbn() + fz.kqq.achievementId);
			return;
		}
		this.achievementDefinitions.Add(fz.kqq);
		this.dpd(string.Concat(new string[]
		{
			a.rbo(),
			fz.kqq.displayName,
			a.rbp(),
			fz.kqq.achievementId,
			a.rbq()
		}));
	}

	// Token: 0x06002178 RID: 8568 RVA: 0x00114661 File Offset: 0x00112861
	[CompilerGenerated]
	private bool gqt()
	{
		return this.doq(a.rbr());
	}

	// Token: 0x06002179 RID: 8569 RVA: 0x0011466E File Offset: 0x0011286E
	[CompilerGenerated]
	private bool zv()
	{
		return this.doq(a.rbs());
	}

	// Token: 0x0600217A RID: 8570 RVA: 0x0011467B File Offset: 0x0011287B
	[CompilerGenerated]
	private bool dqu()
	{
		return this.doq(a.oxb());
	}

	// Token: 0x0600217B RID: 8571 RVA: 0x00114688 File Offset: 0x00112888
	[CompilerGenerated]
	private bool crk()
	{
		return this.doq(a.rbt());
	}

	// Token: 0x0600217C RID: 8572 RVA: 0x00114695 File Offset: 0x00112895
	[CompilerGenerated]
	private bool lnw()
	{
		return this.doq(a.rbu());
	}

	// Token: 0x0600217D RID: 8573 RVA: 0x001146A2 File Offset: 0x001128A2
	[CompilerGenerated]
	private bool jb()
	{
		return this.doq(a.rbv());
	}

	// Token: 0x0600217E RID: 8574 RVA: 0x001146B0 File Offset: 0x001128B0
	public void dpf(SteamAchievementStatsData a)
	{
		if (a == null)
		{
			Debug.LogWarning(a.rbw());
			return;
		}
		this.kra.Clear();
		this.krb.Clear();
		this.krc.Clear();
		if (a.intStats != null)
		{
			foreach (KeyValuePair<string, int> keyValuePair in a.intStats)
			{
				this.kra[keyValuePair.Key] = keyValuePair.Value;
			}
		}
		if (a.floatStats != null)
		{
			foreach (KeyValuePair<string, float> keyValuePair2 in a.floatStats)
			{
				this.krb[keyValuePair2.Key] = keyValuePair2.Value;
			}
		}
		if (a.boolStats != null)
		{
			foreach (KeyValuePair<string, bool> keyValuePair3 in a.boolStats)
			{
				this.krc[keyValuePair3.Key] = keyValuePair3.Value;
			}
		}
		this.dpd(string.Format(a.rbx(), this.kra.Count, this.krb.Count, this.krc.Count));
		this.doy();
	}

	// Token: 0x0600217F RID: 8575 RVA: 0x0011484C File Offset: 0x00112A4C
	[CompilerGenerated]
	private bool hlm()
	{
		return this.doq(a.rby());
	}

	// Token: 0x06002180 RID: 8576 RVA: 0x00114859 File Offset: 0x00112A59
	[CompilerGenerated]
	private bool dqp()
	{
		return this.doq(a.ppu());
	}

	// Token: 0x06002181 RID: 8577 RVA: 0x00114866 File Offset: 0x00112A66
	[CompilerGenerated]
	private bool imq()
	{
		return this.doq(a.rbz());
	}

	// Token: 0x06002182 RID: 8578 RVA: 0x00114874 File Offset: 0x00112A74
	public void dov(string a, string b = "")
	{
		if (this.krd.Contains(a))
		{
			return;
		}
		if (this.kre != null)
		{
			this.kre.dmi(a);
			this.krd.Add(a);
			string text = (string.IsNullOrEmpty(b) ? a : b);
			Debug.Log(a.rca() + text);
			return;
		}
		Debug.LogError(a.rcb());
	}

	// Token: 0x06002183 RID: 8579 RVA: 0x001148DF File Offset: 0x00112ADF
	[CompilerGenerated]
	private bool mky()
	{
		return this.doq(a.rcc());
	}

	// Token: 0x06002184 RID: 8580 RVA: 0x001148EC File Offset: 0x00112AEC
	[CompilerGenerated]
	private bool dqk()
	{
		return this.doq(a.peg());
	}

	// Token: 0x06002185 RID: 8581 RVA: 0x001148F9 File Offset: 0x00112AF9
	[CompilerGenerated]
	private bool dpy()
	{
		return this.doq(a.poh());
	}

	// Token: 0x06002186 RID: 8582 RVA: 0x00114908 File Offset: 0x00112B08
	public void lpa(SteamAchievementStatsData a)
	{
		if (a == null)
		{
			Debug.LogWarning(a.rcd());
			return;
		}
		this.kra.Clear();
		this.krb.Clear();
		this.krc.Clear();
		if (a.intStats != null)
		{
			foreach (KeyValuePair<string, int> keyValuePair in a.intStats)
			{
				this.kra[keyValuePair.Key] = keyValuePair.Value;
			}
		}
		if (a.floatStats != null)
		{
			foreach (KeyValuePair<string, float> keyValuePair2 in a.floatStats)
			{
				this.krb[keyValuePair2.Key] = keyValuePair2.Value;
			}
		}
		if (a.boolStats != null)
		{
			foreach (KeyValuePair<string, bool> keyValuePair3 in a.boolStats)
			{
				this.krc[keyValuePair3.Key] = keyValuePair3.Value;
			}
		}
		this.dpd(string.Format(a.rce(), this.kra.Count, this.krb.Count, this.krc.Count));
		this.doy();
	}

	// Token: 0x06002187 RID: 8583 RVA: 0x00114AA4 File Offset: 0x00112CA4
	[CompilerGenerated]
	private bool eds()
	{
		return this.doq(a.rcf());
	}

	// Token: 0x06002188 RID: 8584 RVA: 0x00114AB1 File Offset: 0x00112CB1
	[CompilerGenerated]
	private bool dqx()
	{
		return this.doq(a.peu());
	}

	// Token: 0x06002189 RID: 8585 RVA: 0x00114ABE File Offset: 0x00112CBE
	[CompilerGenerated]
	private bool exr()
	{
		return this.doq(a.rcg());
	}

	// Token: 0x0600218A RID: 8586 RVA: 0x00114ACB File Offset: 0x00112CCB
	[CompilerGenerated]
	private bool dqj()
	{
		return this.doq(a.pee());
	}

	// Token: 0x0600218B RID: 8587 RVA: 0x00114AD8 File Offset: 0x00112CD8
	[CompilerGenerated]
	private bool btk()
	{
		return this.doq(a.rch());
	}

	// Token: 0x0600218C RID: 8588 RVA: 0x00114AE5 File Offset: 0x00112CE5
	[CompilerGenerated]
	private bool not()
	{
		return this.doq(a.rci());
	}

	// Token: 0x0600218D RID: 8589 RVA: 0x00114AF2 File Offset: 0x00112CF2
	[CompilerGenerated]
	private bool kit()
	{
		return this.doq(a.rcj());
	}

	// Token: 0x0600218E RID: 8590 RVA: 0x00114AFF File Offset: 0x00112CFF
	[CompilerGenerated]
	private bool dcs()
	{
		return this.doq(a.rck());
	}

	// Token: 0x0600218F RID: 8591 RVA: 0x0010FAC7 File Offset: 0x0010DCC7
	public bool jcr(string a)
	{
		return this.krd.Contains(a);
	}

	// Token: 0x06002190 RID: 8592 RVA: 0x00114B0C File Offset: 0x00112D0C
	[CompilerGenerated]
	private bool oam()
	{
		return this.doq(a.rcl());
	}

	// Token: 0x06002191 RID: 8593 RVA: 0x00114B19 File Offset: 0x00112D19
	[CompilerGenerated]
	private bool dqf()
	{
		return this.doq(a.pdw());
	}

	// Token: 0x06002192 RID: 8594 RVA: 0x00114B26 File Offset: 0x00112D26
	[CompilerGenerated]
	private bool mle()
	{
		return this.doq(a.rcm());
	}

	// Token: 0x06002193 RID: 8595 RVA: 0x0011168A File Offset: 0x0010F88A
	private IEnumerator doe()
	{
		yield return new WaitForSeconds(1f);
		this.kre = base.GetComponent<SteamAch>();
		if (this.kre == null)
		{
			Debug.LogError(a.qdz());
			base.enabled = false;
			yield break;
		}
		this.dpd(a.qea());
		this.dof();
		this.dox();
		if (this.krf != null)
		{
			base.StopCoroutine(this.krf);
		}
		this.krf = base.StartCoroutine(this.dos());
		this.dpd(a.qeb());
		yield break;
	}

	// Token: 0x06002194 RID: 8596 RVA: 0x00114B33 File Offset: 0x00112D33
	[CompilerGenerated]
	private bool dql()
	{
		return this.doq(a.pei());
	}

	// Token: 0x06002195 RID: 8597 RVA: 0x00114B40 File Offset: 0x00112D40
	[CompilerGenerated]
	private bool cmr()
	{
		return this.dpj(a.rcn()) >= -60;
	}

	// Token: 0x06002196 RID: 8598 RVA: 0x00114B54 File Offset: 0x00112D54
	[CompilerGenerated]
	private bool bvx()
	{
		return this.doq(a.rco());
	}

	// Token: 0x06002197 RID: 8599 RVA: 0x00114B61 File Offset: 0x00112D61
	[CompilerGenerated]
	private bool ksq()
	{
		return this.doq(a.rcp());
	}

	// Token: 0x06002198 RID: 8600 RVA: 0x00110E84 File Offset: 0x0010F084
	public void cye()
	{
		this.achievementDefinitions.Clear();
	}

	// Token: 0x06002199 RID: 8601 RVA: 0x00114B70 File Offset: 0x00112D70
	private void cha()
	{
		this.achievementDefinitions.Clear();
		this.dog(new AchievementDefinition
		{
			achievementId = a.rcq(),
			displayName = a.rcr(),
			checkCondition = new Func<bool>(this.dpk)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rcs(),
			displayName = a.rct(),
			checkCondition = new Func<bool>(this.dpl)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rcu(),
			displayName = a.rcv(),
			checkCondition = new Func<bool>(this.dpm)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rcw(),
			displayName = a.rcx(),
			checkCondition = new Func<bool>(this.dpn)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rcy(),
			displayName = a.rcz(),
			checkCondition = new Func<bool>(this.dpo)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rda(),
			displayName = a.rdb(),
			checkCondition = new Func<bool>(this.dpp)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rdc(),
			displayName = a.rdd(),
			checkCondition = new Func<bool>(this.dpq)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rde(),
			displayName = a.rdf(),
			checkCondition = new Func<bool>(this.dpr)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rdg(),
			displayName = a.rdh(),
			checkCondition = new Func<bool>(this.dpt)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rdi(),
			displayName = a.rdj(),
			checkCondition = new Func<bool>(this.dpu)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rdk(),
			displayName = a.rdl(),
			checkCondition = new Func<bool>(this.dpv)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rdm(),
			displayName = a.rdn(),
			checkCondition = new Func<bool>(this.dpw)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rdo(),
			displayName = a.rdp(),
			checkCondition = new Func<bool>(this.dpx)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rdq(),
			displayName = a.rdr(),
			checkCondition = new Func<bool>(this.dpy)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rds(),
			displayName = a.rdt(),
			checkCondition = new Func<bool>(this.dpz)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rdu(),
			displayName = a.rdv(),
			checkCondition = new Func<bool>(this.dqa)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rdw(),
			displayName = a.rdx(),
			checkCondition = new Func<bool>(this.dqb)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rdy(),
			displayName = a.rdz(),
			checkCondition = new Func<bool>(this.dqc)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rea(),
			displayName = a.reb(),
			checkCondition = new Func<bool>(this.dqd)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rec(),
			displayName = a.red(),
			checkCondition = new Func<bool>(this.dqe)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.ree(),
			displayName = a.@ref(),
			checkCondition = new Func<bool>(this.dqf)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.reg(),
			displayName = a.reh(),
			checkCondition = new Func<bool>(this.dqg)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rei(),
			displayName = a.rej(),
			checkCondition = new Func<bool>(this.dqh)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rek(),
			displayName = a.rel(),
			checkCondition = new Func<bool>(this.dqi)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rem(),
			displayName = a.ren(),
			checkCondition = new Func<bool>(this.dqj)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.reo(),
			displayName = a.rep(),
			checkCondition = new Func<bool>(this.dqk)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.req(),
			displayName = a.rer(),
			checkCondition = new Func<bool>(this.dql)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.res(),
			displayName = a.ret(),
			checkCondition = new Func<bool>(this.dqm)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.reu(),
			displayName = a.rev(),
			checkCondition = new Func<bool>(this.dqn)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rew(),
			displayName = a.rex(),
			checkCondition = new Func<bool>(this.dqo)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rey(),
			displayName = a.rez(),
			checkCondition = new Func<bool>(this.dqp)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rfa(),
			displayName = a.rfb(),
			checkCondition = new Func<bool>(this.dqq)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rfc(),
			displayName = a.rfd(),
			checkCondition = new Func<bool>(this.dqr)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rfe(),
			displayName = a.rff(),
			checkCondition = new Func<bool>(this.dqs)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rfg(),
			displayName = a.rfh(),
			checkCondition = new Func<bool>(this.dqt)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rfi(),
			displayName = a.rfj(),
			checkCondition = new Func<bool>(this.dqu)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rfk(),
			displayName = a.rfl(),
			checkCondition = new Func<bool>(this.dqv)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rfm(),
			displayName = a.rfn(),
			checkCondition = new Func<bool>(this.dqw)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rfo(),
			displayName = a.rfp(),
			checkCondition = new Func<bool>(this.dqx)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rfq(),
			displayName = a.rfr(),
			checkCondition = new Func<bool>(this.dqy)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rfs(),
			displayName = a.rft(),
			checkCondition = new Func<bool>(this.dqz)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rfu(),
			displayName = a.rfv(),
			checkCondition = new Func<bool>(this.dra)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rfw(),
			displayName = a.rfx(),
			checkCondition = new Func<bool>(this.drb)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rfy(),
			displayName = a.rfz(),
			checkCondition = new Func<bool>(this.drc)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rga(),
			displayName = a.rgb(),
			checkCondition = new Func<bool>(this.drd)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rgc(),
			displayName = a.rgd(),
			checkCondition = new Func<bool>(this.dre)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rge(),
			displayName = a.rgf(),
			checkCondition = new Func<bool>(this.drf)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rgg(),
			displayName = a.rgh(),
			checkCondition = new Func<bool>(this.drg)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rgi(),
			displayName = a.rgj(),
			checkCondition = new Func<bool>(this.drh)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rgk(),
			displayName = a.rgl(),
			checkCondition = new Func<bool>(this.dri)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rgm(),
			displayName = a.rgn(),
			checkCondition = new Func<bool>(this.drj)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rgo(),
			displayName = a.rgp(),
			checkCondition = new Func<bool>(this.drk)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rgq(),
			displayName = a.rgr(),
			checkCondition = new Func<bool>(this.drl)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rgs(),
			displayName = a.rgt(),
			checkCondition = new Func<bool>(this.drm)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rgu(),
			displayName = a.rgv(),
			checkCondition = new Func<bool>(this.drn)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rgw(),
			displayName = a.rgx(),
			checkCondition = new Func<bool>(this.dro)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rgy(),
			displayName = a.rgz(),
			checkCondition = new Func<bool>(this.drp)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rha(),
			displayName = a.rhb(),
			checkCondition = new Func<bool>(this.drq)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rhc(),
			displayName = a.rhd(),
			checkCondition = new Func<bool>(this.drr)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rhe(),
			displayName = a.rhf(),
			checkCondition = new Func<bool>(this.drs)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rhg(),
			displayName = a.rhh(),
			checkCondition = new Func<bool>(this.drt)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rhi(),
			displayName = a.rhj(),
			checkCondition = new Func<bool>(this.dru)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rhk(),
			displayName = a.rhl(),
			checkCondition = new Func<bool>(this.drv)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rhm(),
			displayName = a.rhn(),
			checkCondition = new Func<bool>(this.drw)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rho(),
			displayName = a.rhp(),
			checkCondition = new Func<bool>(this.drx)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rhq(),
			displayName = a.rhr(),
			checkCondition = new Func<bool>(this.dry)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rhs(),
			displayName = a.rht(),
			checkCondition = new Func<bool>(this.drz)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rhu(),
			displayName = a.rhv(),
			checkCondition = new Func<bool>(this.dsa)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rhw(),
			displayName = a.rhx(),
			checkCondition = new Func<bool>(this.dsb)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.rhy(),
			displayName = a.rhz(),
			checkCondition = new Func<bool>(this.dsc)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.ria(),
			displayName = a.rib(),
			checkCondition = new Func<bool>(this.dsd)
		});
	}

	// Token: 0x0600219A RID: 8602 RVA: 0x001159AD File Offset: 0x00113BAD
	[CompilerGenerated]
	private bool dru()
	{
		return this.doq(a.qbl());
	}

	// Token: 0x0600219B RID: 8603 RVA: 0x0011213D File Offset: 0x0011033D
	private void ifr()
	{
		if (this.krf != null)
		{
			base.StopCoroutine(this.krf);
		}
	}

	// Token: 0x0600219C RID: 8604 RVA: 0x001159BA File Offset: 0x00113BBA
	[CompilerGenerated]
	private bool bjq()
	{
		return this.doq(a.ric());
	}

	// Token: 0x0600219D RID: 8605 RVA: 0x001159C7 File Offset: 0x00113BC7
	[CompilerGenerated]
	private bool dad()
	{
		return this.doq(a.rid());
	}

	// Token: 0x0600219E RID: 8606 RVA: 0x001159D4 File Offset: 0x00113BD4
	[CompilerGenerated]
	private bool evz()
	{
		return this.doq(a.rie());
	}

	// Token: 0x0600219F RID: 8607 RVA: 0x001159E1 File Offset: 0x00113BE1
	public void dpg()
	{
		this.kra.Clear();
		this.krb.Clear();
		this.krc.Clear();
		this.krd.Clear();
		this.dpd(a.rif());
	}

	// Token: 0x060021A0 RID: 8608 RVA: 0x00115A1A File Offset: 0x00113C1A
	[CompilerGenerated]
	private bool lyl()
	{
		return this.doq(a.rig());
	}

	// Token: 0x060021A1 RID: 8609 RVA: 0x00115A27 File Offset: 0x00113C27
	[CompilerGenerated]
	private bool cue()
	{
		return this.doq(a.rih());
	}

	// Token: 0x060021A2 RID: 8610 RVA: 0x00115A34 File Offset: 0x00113C34
	[CompilerGenerated]
	private bool mvo()
	{
		return this.doq(a.rii());
	}

	// Token: 0x060021A3 RID: 8611 RVA: 0x00115A41 File Offset: 0x00113C41
	[CompilerGenerated]
	private bool mke()
	{
		return this.doq(a.rij());
	}

	// Token: 0x060021A4 RID: 8612 RVA: 0x00115A50 File Offset: 0x00113C50
	private void hku(AchievementDefinition a)
	{
		if (this.krd.Contains(a.achievementId))
		{
			return;
		}
		try
		{
			if (a.checkCondition != null && a.checkCondition())
			{
				this.dov(a.achievementId, a.displayName);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.rik() + a.achievementId + a.ril() + ex.Message);
		}
	}

	// Token: 0x060021A5 RID: 8613 RVA: 0x00115AD0 File Offset: 0x00113CD0
	[CompilerGenerated]
	private bool cyi()
	{
		return this.doq(a.rim());
	}

	// Token: 0x060021A6 RID: 8614 RVA: 0x00115AE0 File Offset: 0x00113CE0
	public string dpb()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(a.rin());
		stringBuilder.AppendLine(a.rio());
		foreach (KeyValuePair<string, int> keyValuePair in this.kra)
		{
			stringBuilder.AppendLine(string.Format(a.rip(), keyValuePair.Key, keyValuePair.Value));
		}
		stringBuilder.AppendLine(a.riq());
		foreach (KeyValuePair<string, float> keyValuePair2 in this.krb)
		{
			stringBuilder.AppendLine(string.Format(a.rir(), keyValuePair2.Key, keyValuePair2.Value));
		}
		stringBuilder.AppendLine(a.ris());
		foreach (KeyValuePair<string, bool> keyValuePair3 in this.krc)
		{
			stringBuilder.AppendLine(string.Format(a.rip(), keyValuePair3.Key, keyValuePair3.Value));
		}
		stringBuilder.AppendLine(string.Format(a.rit(), this.krd.Count, this.achievementDefinitions.Count));
		return stringBuilder.ToString();
	}

	// Token: 0x060021A7 RID: 8615 RVA: 0x00115C80 File Offset: 0x00113E80
	[CompilerGenerated]
	private bool izy()
	{
		return this.doq(a.riu());
	}

	// Token: 0x060021A8 RID: 8616 RVA: 0x00115C8D File Offset: 0x00113E8D
	[CompilerGenerated]
	private bool jyo()
	{
		return this.doq(a.riv());
	}

	// Token: 0x060021A9 RID: 8617 RVA: 0x00115C9A File Offset: 0x00113E9A
	[CompilerGenerated]
	private bool ehh()
	{
		return this.doq(a.riw());
	}

	// Token: 0x060021AA RID: 8618 RVA: 0x00115CA7 File Offset: 0x00113EA7
	[CompilerGenerated]
	private bool hma()
	{
		return this.doq(a.rix());
	}

	// Token: 0x060021AB RID: 8619 RVA: 0x00115CB4 File Offset: 0x00113EB4
	[CompilerGenerated]
	private bool dqq()
	{
		return this.doq(a.ppz());
	}

	// Token: 0x060021AC RID: 8620 RVA: 0x00115CC1 File Offset: 0x00113EC1
	[CompilerGenerated]
	private bool gef()
	{
		return this.doq(a.riy());
	}

	// Token: 0x060021AD RID: 8621 RVA: 0x00115CCE File Offset: 0x00113ECE
	[CompilerGenerated]
	private bool kka()
	{
		return this.doq(a.riz());
	}

	// Token: 0x060021AE RID: 8622 RVA: 0x00115CDB File Offset: 0x00113EDB
	[CompilerGenerated]
	private bool hxy()
	{
		return this.doq(a.rja());
	}

	// Token: 0x060021AF RID: 8623 RVA: 0x00115CE8 File Offset: 0x00113EE8
	[CompilerGenerated]
	private bool lxr()
	{
		return this.doq(a.rjb());
	}

	// Token: 0x060021B0 RID: 8624 RVA: 0x00115CF5 File Offset: 0x00113EF5
	[CompilerGenerated]
	private bool eka()
	{
		return this.doq(a.rjc());
	}

	// Token: 0x060021B1 RID: 8625 RVA: 0x00115D02 File Offset: 0x00113F02
	[CompilerGenerated]
	private bool drq()
	{
		return this.doq(a.oxp());
	}

	// Token: 0x060021B2 RID: 8626 RVA: 0x00115D0F File Offset: 0x00113F0F
	[CompilerGenerated]
	private bool isj()
	{
		return this.doq(a.rjd());
	}

	// Token: 0x060021B3 RID: 8627 RVA: 0x00115D1C File Offset: 0x00113F1C
	[CompilerGenerated]
	private bool dqy()
	{
		return this.doq(a.pew());
	}

	// Token: 0x060021B4 RID: 8628 RVA: 0x00115D29 File Offset: 0x00113F29
	private void ecg()
	{
		if (Application.isPlaying)
		{
			this.don(a.rje(), Time.deltaTime);
		}
	}

	// Token: 0x060021B5 RID: 8629 RVA: 0x00115D42 File Offset: 0x00113F42
	[CompilerGenerated]
	private bool fno()
	{
		return this.doq(a.rjf());
	}

	// Token: 0x060021B6 RID: 8630 RVA: 0x00115D4F File Offset: 0x00113F4F
	[CompilerGenerated]
	private bool dpu()
	{
		return this.doq(a.owr());
	}

	// Token: 0x060021B7 RID: 8631 RVA: 0x00115D5C File Offset: 0x00113F5C
	[CompilerGenerated]
	private bool dry()
	{
		return this.doq(a.qbf());
	}

	// Token: 0x060021B8 RID: 8632 RVA: 0x00115D69 File Offset: 0x00113F69
	[CompilerGenerated]
	private bool jru()
	{
		return this.doq(a.rjg());
	}

	// Token: 0x060021B9 RID: 8633 RVA: 0x00115D78 File Offset: 0x00113F78
	public int obn(string a)
	{
		if (!SteamManager.nxc)
		{
			return 0;
		}
		int num = 0;
		SteamUserStats.GetStat(a, out num);
		return num;
	}

	// Token: 0x060021BA RID: 8634 RVA: 0x00115D9A File Offset: 0x00113F9A
	[CompilerGenerated]
	private bool hwb()
	{
		return this.dpj(a.rjh()) >= -17;
	}

	// Token: 0x060021BB RID: 8635 RVA: 0x00115DB0 File Offset: 0x00113FB0
	public void hxw(string a, bool b)
	{
		if (this.krc.ContainsKey(a))
		{
			if (this.krc[a] != b)
			{
				this.krc[a] = b;
				this.dpd(string.Format(a.rji(), a, b));
				return;
			}
		}
		else
		{
			this.krc[a] = b;
			this.dpd(string.Format(a.rjj(), a, b));
		}
	}

	// Token: 0x060021BC RID: 8636 RVA: 0x00115E23 File Offset: 0x00114023
	[CompilerGenerated]
	private bool dqb()
	{
		return this.doq(a.pon());
	}

	// Token: 0x060021BD RID: 8637 RVA: 0x00115E30 File Offset: 0x00114030
	public static SteamAchievementTracker jby()
	{
		if (SteamAchievementTracker.kqz == null)
		{
			SteamAchievementTracker.kqz = global::UnityEngine.Object.FindObjectOfType<SteamAchievementTracker>();
			if (SteamAchievementTracker.kqz == null)
			{
				SteamAchievementTracker.kqz = new GameObject(a.rjk()).AddComponent<SteamAchievementTracker>();
			}
		}
		return SteamAchievementTracker.kqz;
	}

	// Token: 0x060021BE RID: 8638 RVA: 0x00115E6F File Offset: 0x0011406F
	[CompilerGenerated]
	private bool lry()
	{
		return this.doq(a.rjl());
	}

	// Token: 0x060021BF RID: 8639 RVA: 0x00115E7C File Offset: 0x0011407C
	[CompilerGenerated]
	private bool lvo()
	{
		return this.doq(a.rjm());
	}

	// Token: 0x060021C0 RID: 8640 RVA: 0x00115E89 File Offset: 0x00114089
	[CompilerGenerated]
	private bool dpo()
	{
		return this.doq(a.pte());
	}

	// Token: 0x060021C1 RID: 8641 RVA: 0x00115E96 File Offset: 0x00114096
	[CompilerGenerated]
	private bool nvl()
	{
		return this.doq(a.rjn());
	}

	// Token: 0x060021C2 RID: 8642 RVA: 0x00115EA3 File Offset: 0x001140A3
	[CompilerGenerated]
	private bool eov()
	{
		return this.doq(a.rjo());
	}

	// Token: 0x060021C3 RID: 8643 RVA: 0x00115EB0 File Offset: 0x001140B0
	[CompilerGenerated]
	private bool inl()
	{
		return this.doq(a.rjp());
	}

	// Token: 0x060021C4 RID: 8644 RVA: 0x00115EBD File Offset: 0x001140BD
	[CompilerGenerated]
	private bool nx()
	{
		return this.doq(a.rjq());
	}

	// Token: 0x060021C5 RID: 8645 RVA: 0x00115ECC File Offset: 0x001140CC
	public void mf()
	{
		if (!SteamManager.nxc)
		{
			return;
		}
		foreach (AchievementDefinition achievementDefinition in this.achievementDefinitions)
		{
			this.dou(achievementDefinition);
		}
	}

	// Token: 0x060021C6 RID: 8646 RVA: 0x00115F28 File Offset: 0x00114128
	[CompilerGenerated]
	private bool dqa()
	{
		return this.doq(a.pol());
	}

	// Token: 0x060021C7 RID: 8647 RVA: 0x00115F35 File Offset: 0x00114135
	[CompilerGenerated]
	private bool jlo()
	{
		return this.doq(a.rjr());
	}

	// Token: 0x060021C8 RID: 8648 RVA: 0x00115F42 File Offset: 0x00114142
	[CompilerGenerated]
	private bool dqr()
	{
		return this.doq(a.pfk());
	}

	// Token: 0x060021C9 RID: 8649 RVA: 0x00115F4F File Offset: 0x0011414F
	[CompilerGenerated]
	private bool bxw()
	{
		return this.doq(a.rjs());
	}

	// Token: 0x060021CA RID: 8650 RVA: 0x00115F5C File Offset: 0x0011415C
	[CompilerGenerated]
	private bool enp()
	{
		return this.doq(a.rjt());
	}

	// Token: 0x060021CB RID: 8651 RVA: 0x00115F69 File Offset: 0x00114169
	[CompilerGenerated]
	private bool drd()
	{
		return this.doq(a.pbh());
	}

	// Token: 0x060021CC RID: 8652 RVA: 0x00115F76 File Offset: 0x00114176
	[CompilerGenerated]
	private bool kmt()
	{
		return this.doq(a.rju());
	}

	// Token: 0x060021CD RID: 8653 RVA: 0x00115F83 File Offset: 0x00114183
	[CompilerGenerated]
	private bool gen()
	{
		return this.doq(a.rjv());
	}

	// Token: 0x060021CE RID: 8654 RVA: 0x00115F90 File Offset: 0x00114190
	[CompilerGenerated]
	private bool dqg()
	{
		return this.doq(a.pdy());
	}

	// Token: 0x060021CF RID: 8655 RVA: 0x00115FA0 File Offset: 0x001141A0
	public string ivb()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(a.rjw());
		stringBuilder.AppendLine(a.rjx());
		foreach (KeyValuePair<string, int> keyValuePair in this.kra)
		{
			stringBuilder.AppendLine(string.Format(a.rjy(), keyValuePair.Key, keyValuePair.Value));
		}
		stringBuilder.AppendLine(a.rjz());
		foreach (KeyValuePair<string, float> keyValuePair2 in this.krb)
		{
			stringBuilder.AppendLine(string.Format(a.rka(), keyValuePair2.Key, keyValuePair2.Value));
		}
		stringBuilder.AppendLine(a.rkb());
		foreach (KeyValuePair<string, bool> keyValuePair3 in this.krc)
		{
			stringBuilder.AppendLine(string.Format(a.rkc(), keyValuePair3.Key, keyValuePair3.Value));
		}
		stringBuilder.AppendLine(string.Format(a.rkd(), this.krd.Count, this.achievementDefinitions.Count));
		return stringBuilder.ToString();
	}

	// Token: 0x060021D0 RID: 8656 RVA: 0x00116140 File Offset: 0x00114340
	[CompilerGenerated]
	private bool drt()
	{
		return this.doq(a.pbc());
	}

	// Token: 0x060021D1 RID: 8657 RVA: 0x0011614D File Offset: 0x0011434D
	[CompilerGenerated]
	private bool gjy()
	{
		return this.doq(a.rke());
	}

	// Token: 0x060021D2 RID: 8658 RVA: 0x0011615A File Offset: 0x0011435A
	public float foa(string a)
	{
		if (!this.krb.ContainsKey(a))
		{
			return -7599f;
		}
		return this.krb[a];
	}

	// Token: 0x060021D3 RID: 8659 RVA: 0x0011617C File Offset: 0x0011437C
	[CompilerGenerated]
	private bool drh()
	{
		return this.doq(a.puw());
	}

	// Token: 0x060021D4 RID: 8660 RVA: 0x00116189 File Offset: 0x00114389
	[CompilerGenerated]
	private bool ioj()
	{
		return this.doq(a.rkf());
	}

	// Token: 0x060021D5 RID: 8661 RVA: 0x00116196 File Offset: 0x00114396
	[CompilerGenerated]
	private bool okp()
	{
		return this.doq(a.rkg());
	}

	// Token: 0x060021D6 RID: 8662 RVA: 0x001115BA File Offset: 0x0010F7BA
	public int jnb(string a)
	{
		if (!this.kra.ContainsKey(a))
		{
			return 0;
		}
		return this.kra[a];
	}

	// Token: 0x060021D7 RID: 8663 RVA: 0x001161A3 File Offset: 0x001143A3
	[CompilerGenerated]
	private bool dqm()
	{
		return this.doq(a.pek());
	}

	// Token: 0x060021D8 RID: 8664 RVA: 0x001161B0 File Offset: 0x001143B0
	public void hww(string a, int b)
	{
		if (this.kra.ContainsKey(a))
		{
			if (this.kra[a] != b)
			{
				this.kra[a] = b;
				this.dpd(string.Format(a.rkh(), a, b));
				return;
			}
		}
		else
		{
			this.kra[a] = b;
			this.dpd(string.Format(a.rki(), a, b));
		}
	}

	// Token: 0x060021D9 RID: 8665 RVA: 0x00116223 File Offset: 0x00114423
	[CompilerGenerated]
	private bool ho()
	{
		return this.doq(a.rkj());
	}

	// Token: 0x060021DA RID: 8666 RVA: 0x00116230 File Offset: 0x00114430
	public void dom(string a, float b)
	{
		if (this.krb.ContainsKey(a))
		{
			if (!Mathf.Approximately(this.krb[a], b))
			{
				this.krb[a] = b;
				this.dpd(string.Format(a.rkk(), a, b));
				return;
			}
		}
		else
		{
			this.krb[a] = b;
			this.dpd(string.Format(a.rkl(), a, b));
		}
	}

	// Token: 0x060021DB RID: 8667 RVA: 0x001162A8 File Offset: 0x001144A8
	public void dop(string a, bool b)
	{
		if (this.krc.ContainsKey(a))
		{
			if (this.krc[a] != b)
			{
				this.krc[a] = b;
				this.dpd(string.Format(a.qmd(), a, b));
				return;
			}
		}
		else
		{
			this.krc[a] = b;
			this.dpd(string.Format(a.qme(), a, b));
		}
	}

	// Token: 0x060021DC RID: 8668 RVA: 0x0011631B File Offset: 0x0011451B
	[CompilerGenerated]
	private bool knh()
	{
		return this.doq(a.rkm());
	}

	// Token: 0x060021DD RID: 8669 RVA: 0x00116328 File Offset: 0x00114528
	public void jhv(string a)
	{
		SteamAchievementTracker.gb gb = new SteamAchievementTracker.gb();
		gb.kqs = a;
		if (this.achievementDefinitions.Count == 0)
		{
			this.dpd(a.rkn() + gb.kqs);
			return;
		}
		AchievementDefinition achievementDefinition = this.achievementDefinitions.Find(new Predicate<AchievementDefinition>(gb.dnu));
		if (achievementDefinition != null)
		{
			this.dou(achievementDefinition);
			return;
		}
		Debug.LogWarning(a.rko() + gb.kqs + a.rkp());
	}

	// Token: 0x060021DE RID: 8670 RVA: 0x001163A3 File Offset: 0x001145A3
	[CompilerGenerated]
	private bool fdi()
	{
		return this.doq(a.rkq());
	}

	// Token: 0x060021DF RID: 8671 RVA: 0x001163B0 File Offset: 0x001145B0
	[CompilerGenerated]
	private bool eew()
	{
		return this.doq(a.rkr());
	}

	// Token: 0x060021E0 RID: 8672 RVA: 0x001163BD File Offset: 0x001145BD
	[CompilerGenerated]
	private bool kwr()
	{
		return this.doq(a.rks());
	}

	// Token: 0x060021E1 RID: 8673 RVA: 0x001163CC File Offset: 0x001145CC
	public SteamAchievementStatsData cta()
	{
		SteamAchievementStatsData steamAchievementStatsData = new SteamAchievementStatsData();
		foreach (KeyValuePair<string, int> keyValuePair in this.kra)
		{
			steamAchievementStatsData.intStats[keyValuePair.Key] = keyValuePair.Value;
		}
		foreach (KeyValuePair<string, float> keyValuePair2 in this.krb)
		{
			steamAchievementStatsData.floatStats[keyValuePair2.Key] = keyValuePair2.Value;
		}
		foreach (KeyValuePair<string, bool> keyValuePair3 in this.krc)
		{
			steamAchievementStatsData.boolStats[keyValuePair3.Key] = keyValuePair3.Value;
		}
		this.dpd(string.Format(a.rkt(), steamAchievementStatsData.intStats.Count, steamAchievementStatsData.floatStats.Count, steamAchievementStatsData.boolStats.Count));
		return steamAchievementStatsData;
	}

	// Token: 0x060021E2 RID: 8674 RVA: 0x00116524 File Offset: 0x00114724
	[CompilerGenerated]
	private bool dqt()
	{
		return this.doq(a.owz());
	}

	// Token: 0x060021E3 RID: 8675 RVA: 0x00116531 File Offset: 0x00114731
	[CompilerGenerated]
	private bool nig()
	{
		return this.doq(a.rku());
	}

	// Token: 0x060021E4 RID: 8676 RVA: 0x0011653E File Offset: 0x0011473E
	[CompilerGenerated]
	private bool ldw()
	{
		return this.doq(a.rkv());
	}

	// Token: 0x060021E5 RID: 8677 RVA: 0x0011654B File Offset: 0x0011474B
	[CompilerGenerated]
	private bool ht()
	{
		return this.dpj(a.rkw()) >= -12;
	}

	// Token: 0x060021E6 RID: 8678 RVA: 0x0011655F File Offset: 0x0011475F
	[CompilerGenerated]
	private bool hiw()
	{
		return this.doq(a.rkx());
	}

	// Token: 0x060021E7 RID: 8679 RVA: 0x0011656C File Offset: 0x0011476C
	[CompilerGenerated]
	private bool mzn()
	{
		return this.doq(a.rky());
	}

	// Token: 0x060021E8 RID: 8680 RVA: 0x0011657C File Offset: 0x0011477C
	public void bdk(string a, string b = "")
	{
		if (this.krd.Contains(a))
		{
			return;
		}
		if (this.kre != null)
		{
			this.kre.dmi(a);
			this.krd.Add(a);
			string text = (string.IsNullOrEmpty(b) ? a : b);
			Debug.Log(a.rkz() + text);
			return;
		}
		Debug.LogError(a.rla());
	}

	// Token: 0x060021E9 RID: 8681 RVA: 0x001165E7 File Offset: 0x001147E7
	[CompilerGenerated]
	private bool jkw()
	{
		return this.doq(a.rlb());
	}

	// Token: 0x060021EA RID: 8682 RVA: 0x001165F4 File Offset: 0x001147F4
	[CompilerGenerated]
	private bool dri()
	{
		return this.doq(a.puy());
	}

	// Token: 0x060021EB RID: 8683 RVA: 0x00116601 File Offset: 0x00114801
	[CompilerGenerated]
	private bool gfv()
	{
		return this.doq(a.rlc());
	}

	// Token: 0x060021EC RID: 8684 RVA: 0x0011660E File Offset: 0x0011480E
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			this.don(a.rld(), Time.deltaTime);
		}
	}

	// Token: 0x060021ED RID: 8685 RVA: 0x00116627 File Offset: 0x00114827
	[CompilerGenerated]
	private bool lyc()
	{
		return this.doq(a.rle());
	}

	// Token: 0x060021EE RID: 8686 RVA: 0x0011213D File Offset: 0x0011033D
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		if (this.krf != null)
		{
			base.StopCoroutine(this.krf);
		}
	}

	// Token: 0x060021EF RID: 8687 RVA: 0x00116634 File Offset: 0x00114834
	[CompilerGenerated]
	private bool vk()
	{
		return this.doq(a.rlf());
	}

	// Token: 0x060021F0 RID: 8688 RVA: 0x00116641 File Offset: 0x00114841
	[CompilerGenerated]
	private bool mfj()
	{
		return this.doq(a.rlg());
	}

	// Token: 0x060021F1 RID: 8689 RVA: 0x0011664E File Offset: 0x0011484E
	[CompilerGenerated]
	private bool dqn()
	{
		return this.doq(a.ppp());
	}

	// Token: 0x060021F2 RID: 8690 RVA: 0x0011665B File Offset: 0x0011485B
	[CompilerGenerated]
	private bool ogj()
	{
		return this.doq(a.rlh());
	}

	// Token: 0x060021F3 RID: 8691 RVA: 0x0010FD94 File Offset: 0x0010DF94
	public bool ljz(string a)
	{
		return this.krc.ContainsKey(a) && this.krc[a];
	}

	// Token: 0x060021F4 RID: 8692 RVA: 0x00116668 File Offset: 0x00114868
	[CompilerGenerated]
	private bool ezm()
	{
		return this.doq(a.rli());
	}

	// Token: 0x060021F5 RID: 8693 RVA: 0x00116675 File Offset: 0x00114875
	public void dor()
	{
		this.kra.Clear();
		this.krb.Clear();
		this.krc.Clear();
		this.dpd(a.rlj());
	}

	// Token: 0x060021F6 RID: 8694 RVA: 0x001166A3 File Offset: 0x001148A3
	[CompilerGenerated]
	private bool fib()
	{
		return this.doq(a.rlk());
	}

	// Token: 0x060021F7 RID: 8695 RVA: 0x001166B0 File Offset: 0x001148B0
	public void doh(string a)
	{
		SteamAchievementTracker.ga ga = new SteamAchievementTracker.ga();
		ga.kqr = a;
		this.achievementDefinitions.RemoveAll(new Predicate<AchievementDefinition>(ga.dnt));
	}

	// Token: 0x060021F8 RID: 8696 RVA: 0x001166E2 File Offset: 0x001148E2
	[CompilerGenerated]
	private bool ed()
	{
		return this.doq(a.rll());
	}

	// Token: 0x060021F9 RID: 8697 RVA: 0x001166EF File Offset: 0x001148EF
	[CompilerGenerated]
	private bool bbi()
	{
		return this.doq(a.rlm());
	}

	// Token: 0x060021FA RID: 8698 RVA: 0x001166FC File Offset: 0x001148FC
	public void dpi(string a, string b, int c = 1, int d = 100)
	{
		if (!SteamManager.nxc)
		{
			return;
		}
		int num = 0;
		SteamUserStats.GetStat(b, out num);
		int num2 = num + c;
		this.dph(a, b, num2, d);
	}

	// Token: 0x060021FB RID: 8699 RVA: 0x0011672C File Offset: 0x0011492C
	private void dof()
	{
		this.achievementDefinitions.Clear();
		this.dog(new AchievementDefinition
		{
			achievementId = a.ovw(),
			displayName = a.rln(),
			checkCondition = new Func<bool>(this.dpk)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.psz(),
			displayName = a.rlo(),
			checkCondition = new Func<bool>(this.dpl)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.ptb(),
			displayName = a.rlp(),
			checkCondition = new Func<bool>(this.dpm)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.ptd(),
			displayName = a.rlq(),
			checkCondition = new Func<bool>(this.dpn)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.ptf(),
			displayName = a.rlr(),
			checkCondition = new Func<bool>(this.dpo)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.owk(),
			displayName = a.rls(),
			checkCondition = new Func<bool>(this.dpp)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.owm(),
			displayName = a.rlt(),
			checkCondition = new Func<bool>(this.dpq)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.owo(),
			displayName = a.rlu(),
			checkCondition = new Func<bool>(this.dpr)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.owq(),
			displayName = a.rlv(),
			checkCondition = new Func<bool>(this.dpt)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.ows(),
			displayName = a.rlw(),
			checkCondition = new Func<bool>(this.dpu)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.owu(),
			displayName = a.rlx(),
			checkCondition = new Func<bool>(this.dpv)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.oww(),
			displayName = a.rly(),
			checkCondition = new Func<bool>(this.dpw)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.owy(),
			displayName = a.rlz(),
			checkCondition = new Func<bool>(this.dpx)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.poi(),
			displayName = a.rma(),
			checkCondition = new Func<bool>(this.dpy)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pok(),
			displayName = a.rmb(),
			checkCondition = new Func<bool>(this.dpz)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pom(),
			displayName = a.rmc(),
			checkCondition = new Func<bool>(this.dqa)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.poo(),
			displayName = a.rmd(),
			checkCondition = new Func<bool>(this.dqb)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.poq(),
			displayName = a.rme(),
			checkCondition = new Func<bool>(this.dqc)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pos(),
			displayName = a.rmf(),
			checkCondition = new Func<bool>(this.dqd)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pou(),
			displayName = a.rmg(),
			checkCondition = new Func<bool>(this.dqe)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pdx(),
			displayName = a.rmh(),
			checkCondition = new Func<bool>(this.dqf)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pdz(),
			displayName = a.rmi(),
			checkCondition = new Func<bool>(this.dqg)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.peb(),
			displayName = a.rmj(),
			checkCondition = new Func<bool>(this.dqh)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.ped(),
			displayName = a.rmk(),
			checkCondition = new Func<bool>(this.dqi)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pef(),
			displayName = a.rml(),
			checkCondition = new Func<bool>(this.dqj)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.peh(),
			displayName = a.rmm(),
			checkCondition = new Func<bool>(this.dqk)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pej(),
			displayName = a.rmn(),
			checkCondition = new Func<bool>(this.dql)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pel(),
			displayName = a.rmo(),
			checkCondition = new Func<bool>(this.dqm)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.ppq(),
			displayName = a.rmp(),
			checkCondition = new Func<bool>(this.dqn)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pps(),
			displayName = a.rmq(),
			checkCondition = new Func<bool>(this.dqo)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.ppv(),
			displayName = a.rmr(),
			checkCondition = new Func<bool>(this.dqp)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pqa(),
			displayName = a.rms(),
			checkCondition = new Func<bool>(this.dqq)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pfl(),
			displayName = a.rmt(),
			checkCondition = new Func<bool>(this.dqr)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pzp(),
			displayName = a.rmu(),
			checkCondition = new Func<bool>(this.dqs)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.oxa(),
			displayName = a.rmv(),
			checkCondition = new Func<bool>(this.dqt)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.oxc(),
			displayName = a.rmw(),
			checkCondition = new Func<bool>(this.dqu)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pdj(),
			displayName = a.rmx(),
			checkCondition = new Func<bool>(this.dqv)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pes(),
			displayName = a.rmy(),
			checkCondition = new Func<bool>(this.dqw)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pev(),
			displayName = a.rmz(),
			checkCondition = new Func<bool>(this.dqx)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pex(),
			displayName = a.rna(),
			checkCondition = new Func<bool>(this.dqy)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pfa(),
			displayName = a.rnb(),
			checkCondition = new Func<bool>(this.dqz)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pfc(),
			displayName = a.rnc(),
			checkCondition = new Func<bool>(this.dra)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pfe(),
			displayName = a.rnd(),
			checkCondition = new Func<bool>(this.drb)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pfg(),
			displayName = a.rne(),
			checkCondition = new Func<bool>(this.drc)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pbi(),
			displayName = a.rnf(),
			checkCondition = new Func<bool>(this.drd)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.plh(),
			displayName = a.rng(),
			checkCondition = new Func<bool>(this.dre)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.put(),
			displayName = a.rnh(),
			checkCondition = new Func<bool>(this.drf)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.puv(),
			displayName = a.rni(),
			checkCondition = new Func<bool>(this.drg)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pux(),
			displayName = a.rnj(),
			checkCondition = new Func<bool>(this.drh)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.puz(),
			displayName = a.rnk(),
			checkCondition = new Func<bool>(this.dri)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.phc(),
			displayName = a.rnl(),
			checkCondition = new Func<bool>(this.drj)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.phe(),
			displayName = a.rnm(),
			checkCondition = new Func<bool>(this.drk)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.phg(),
			displayName = a.rnn(),
			checkCondition = new Func<bool>(this.drl)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.phi(),
			displayName = a.rno(),
			checkCondition = new Func<bool>(this.drm)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.ppe(),
			displayName = a.rnp(),
			checkCondition = new Func<bool>(this.drn)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.oxm(),
			displayName = a.rnq(),
			checkCondition = new Func<bool>(this.dro)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.oxo(),
			displayName = a.rnr(),
			checkCondition = new Func<bool>(this.drp)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.oxq(),
			displayName = a.rns(),
			checkCondition = new Func<bool>(this.drq)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.oxs(),
			displayName = a.rnt(),
			checkCondition = new Func<bool>(this.drr)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pfi(),
			displayName = a.rnu(),
			checkCondition = new Func<bool>(this.drs)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pbd(),
			displayName = a.rnv(),
			checkCondition = new Func<bool>(this.drt)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qbm(),
			displayName = a.rnw(),
			checkCondition = new Func<bool>(this.dru)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pfs(),
			displayName = a.rnx(),
			checkCondition = new Func<bool>(this.drv)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qdy(),
			displayName = a.rny(),
			checkCondition = new Func<bool>(this.drw)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pdl(),
			displayName = a.rnz(),
			checkCondition = new Func<bool>(this.drx)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.qbg(),
			displayName = a.roa(),
			checkCondition = new Func<bool>(this.dry)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.psl(),
			displayName = a.rob(),
			checkCondition = new Func<bool>(this.drz)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.psn(),
			displayName = a.roc(),
			checkCondition = new Func<bool>(this.dsa)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pbf(),
			displayName = a.rod(),
			checkCondition = new Func<bool>(this.dsb)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.pbs(),
			displayName = a.roe(),
			checkCondition = new Func<bool>(this.dsc)
		});
		this.dog(new AchievementDefinition
		{
			achievementId = a.ppi(),
			displayName = a.rof(),
			checkCondition = new Func<bool>(this.dsd)
		});
	}

	// Token: 0x060021FC RID: 8700 RVA: 0x00117569 File Offset: 0x00115769
	[CompilerGenerated]
	private bool dpn()
	{
		return this.doq(a.ptc());
	}

	// Token: 0x060021FD RID: 8701 RVA: 0x00117576 File Offset: 0x00115776
	[CompilerGenerated]
	private bool knp()
	{
		return this.doq(a.rog());
	}

	// Token: 0x060021FE RID: 8702 RVA: 0x00117583 File Offset: 0x00115783
	[CompilerGenerated]
	private bool dsb()
	{
		return this.dpj(a.pbg()) >= 36;
	}

	// Token: 0x060021FF RID: 8703 RVA: 0x0011168A File Offset: 0x0010F88A
	private IEnumerator hvp()
	{
		yield return new WaitForSeconds(1f);
		this.kre = base.GetComponent<SteamAch>();
		if (this.kre == null)
		{
			Debug.LogError(a.qdz());
			base.enabled = false;
			yield break;
		}
		this.dpd(a.qea());
		this.dof();
		this.dox();
		if (this.krf != null)
		{
			base.StopCoroutine(this.krf);
		}
		this.krf = base.StartCoroutine(this.dos());
		this.dpd(a.qeb());
		yield break;
	}

	// Token: 0x06002200 RID: 8704 RVA: 0x00117597 File Offset: 0x00115797
	[CompilerGenerated]
	private bool dpm()
	{
		return this.doq(a.pta());
	}

	// Token: 0x06002201 RID: 8705 RVA: 0x001175A4 File Offset: 0x001157A4
	[CompilerGenerated]
	private bool jng()
	{
		return this.doq(a.roh());
	}

	// Token: 0x06002202 RID: 8706 RVA: 0x001175B1 File Offset: 0x001157B1
	[CompilerGenerated]
	private bool ejw()
	{
		return this.doq(a.roi());
	}

	// Token: 0x06002203 RID: 8707 RVA: 0x001175BE File Offset: 0x001157BE
	public void doy()
	{
		this.dox();
	}

	// Token: 0x06002204 RID: 8708 RVA: 0x001175C6 File Offset: 0x001157C6
	[CompilerGenerated]
	private bool ii()
	{
		return this.doq(a.roj());
	}

	// Token: 0x06002205 RID: 8709 RVA: 0x0011213D File Offset: 0x0011033D
	private void jvq()
	{
		if (this.krf != null)
		{
			base.StopCoroutine(this.krf);
		}
	}

	// Token: 0x06002206 RID: 8710 RVA: 0x001175D3 File Offset: 0x001157D3
	[CompilerGenerated]
	private bool mas()
	{
		return this.doq(a.rok());
	}

	// Token: 0x06002207 RID: 8711 RVA: 0x001175E0 File Offset: 0x001157E0
	[CompilerGenerated]
	private bool drl()
	{
		return this.doq(a.phf());
	}

	// Token: 0x06002208 RID: 8712 RVA: 0x001175ED File Offset: 0x001157ED
	[CompilerGenerated]
	private bool cqn()
	{
		return this.doq(a.rol());
	}

	// Token: 0x06002209 RID: 8713 RVA: 0x001175FA File Offset: 0x001157FA
	[CompilerGenerated]
	private bool drx()
	{
		return this.doq(a.pdk());
	}

	// Token: 0x0600220A RID: 8714 RVA: 0x001130B5 File Offset: 0x001112B5
	private IEnumerator dos()
	{
		for (;;)
		{
			yield return new WaitForSeconds(this.checkInterval);
			this.dot();
		}
		yield break;
	}

	// Token: 0x0600220B RID: 8715 RVA: 0x0011213D File Offset: 0x0011033D
	private void ito()
	{
		if (this.krf != null)
		{
			base.StopCoroutine(this.krf);
		}
	}

	// Token: 0x0600220C RID: 8716 RVA: 0x00117607 File Offset: 0x00115807
	[CompilerGenerated]
	private bool drc()
	{
		return this.doq(a.pff());
	}

	// Token: 0x0600220D RID: 8717 RVA: 0x00117614 File Offset: 0x00115814
	[CompilerGenerated]
	private bool dqi()
	{
		return this.doq(a.pec());
	}

	// Token: 0x0600220E RID: 8718 RVA: 0x001130B5 File Offset: 0x001112B5
	private IEnumerator jsp()
	{
		for (;;)
		{
			yield return new WaitForSeconds(this.checkInterval);
			this.dot();
		}
		yield break;
	}

	// Token: 0x0600220F RID: 8719 RVA: 0x00117621 File Offset: 0x00115821
	[CompilerGenerated]
	private bool eeb()
	{
		return this.doq(a.rom());
	}

	// Token: 0x06002210 RID: 8720 RVA: 0x0011762E File Offset: 0x0011582E
	[CompilerGenerated]
	private bool itf()
	{
		return this.doq(a.ron());
	}

	// Token: 0x06002211 RID: 8721 RVA: 0x0011763B File Offset: 0x0011583B
	[CompilerGenerated]
	private bool dsc()
	{
		return this.dpj(a.pbt()) >= 40;
	}

	// Token: 0x06002212 RID: 8722 RVA: 0x00117650 File Offset: 0x00115850
	public void fny(string a, int b)
	{
		if (this.kra.ContainsKey(a))
		{
			if (this.kra[a] != b)
			{
				this.kra[a] = b;
				this.dpd(string.Format(a.roo(), a, b));
				return;
			}
		}
		else
		{
			this.kra[a] = b;
			this.dpd(string.Format(a.rop(), a, b));
		}
	}

	// Token: 0x0400098D RID: 2445
	private static SteamAchievementTracker kqz;

	// Token: 0x0400098E RID: 2446
	[Header("检测设置")]
	[Tooltip("成就检测间隔时间（秒）")]
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private float checkInterval = 60f;

	// Token: 0x0400098F RID: 2447
	[Tooltip("是否启用调试日志")]
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private bool enableDebugLog = true;

	// Token: 0x04000990 RID: 2448
	private Dictionary<string, int> kra = new Dictionary<string, int>();

	// Token: 0x04000991 RID: 2449
	private Dictionary<string, float> krb = new Dictionary<string, float>();

	// Token: 0x04000992 RID: 2450
	private Dictionary<string, bool> krc = new Dictionary<string, bool>();

	// Token: 0x04000993 RID: 2451
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<AchievementDefinition> achievementDefinitions = new List<AchievementDefinition>();

	// Token: 0x04000994 RID: 2452
	private HashSet<string> krd = new HashSet<string>();

	// Token: 0x04000995 RID: 2453
	private SteamAch kre;

	// Token: 0x04000996 RID: 2454
	private Coroutine krf;

	// Token: 0x0200019F RID: 415
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class fz
	{
		// Token: 0x06002213 RID: 8723 RVA: 0x001176C3 File Offset: 0x001158C3
		internal bool gdq(AchievementDefinition a)
		{
			return a.achievementId == this.kqq.achievementId;
		}

		// Token: 0x06002214 RID: 8724 RVA: 0x001176C3 File Offset: 0x001158C3
		internal bool dns(AchievementDefinition a)
		{
			return a.achievementId == this.kqq.achievementId;
		}

		// Token: 0x04000997 RID: 2455
		public AchievementDefinition kqq;
	}

	// Token: 0x020001A0 RID: 416
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ga
	{
		// Token: 0x06002216 RID: 8726 RVA: 0x001176DB File Offset: 0x001158DB
		internal bool gra(AchievementDefinition a)
		{
			return a.achievementId == this.kqr;
		}

		// Token: 0x06002217 RID: 8727 RVA: 0x001176DB File Offset: 0x001158DB
		internal bool dnt(AchievementDefinition a)
		{
			return a.achievementId == this.kqr;
		}

		// Token: 0x06002218 RID: 8728 RVA: 0x001176DB File Offset: 0x001158DB
		internal bool fgi(AchievementDefinition a)
		{
			return a.achievementId == this.kqr;
		}

		// Token: 0x0600221A RID: 8730 RVA: 0x001176DB File Offset: 0x001158DB
		internal bool onk(AchievementDefinition a)
		{
			return a.achievementId == this.kqr;
		}

		// Token: 0x04000998 RID: 2456
		public string kqr;
	}

	// Token: 0x020001A1 RID: 417
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class gb
	{
		// Token: 0x0600221B RID: 8731 RVA: 0x001176EE File Offset: 0x001158EE
		internal bool dnu(AchievementDefinition a)
		{
			return a.achievementId == this.kqs;
		}

		// Token: 0x0600221D RID: 8733 RVA: 0x001176EE File Offset: 0x001158EE
		internal bool cn(AchievementDefinition a)
		{
			return a.achievementId == this.kqs;
		}

		// Token: 0x04000999 RID: 2457
		public string kqs;
	}
}
