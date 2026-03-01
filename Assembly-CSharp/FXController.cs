using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000103 RID: 259
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class FXController : MonoBehaviour
{
	// Token: 0x0600135B RID: 4955 RVA: 0x000AF3F0 File Offset: 0x000AD5F0
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ReturnToPool(GameObject prefab, GameObject obj)
	{
		if (obj == null)
		{
			return;
		}
		BubbleText component = obj.GetComponent<BubbleText>();
		if (component != null)
		{
			component.eig();
		}
		obj.SetActive(false);
		this.chh(obj.transform, this.FXTransform.transform);
		if (!this.kee.ContainsKey(prefab))
		{
			this.kee[prefab] = new Queue<GameObject>();
		}
		if (this.kee[prefab].Count < 10)
		{
			this.kee[prefab].Enqueue(obj);
			return;
		}
		global::UnityEngine.Object.Destroy(obj);
	}

	// Token: 0x0600135C RID: 4956 RVA: 0x000AF488 File Offset: 0x000AD688
	private void joz(Transform a, Transform b)
	{
		if (a == null || b == null)
		{
			return;
		}
		if (a.GetComponent<RectTransform>() != null)
		{
			a.SetParent(b, true);
			return;
		}
		a.SetParent(b, true);
	}

	// Token: 0x0600135E RID: 4958 RVA: 0x000AF4D0 File Offset: 0x000AD6D0
	public GameObject kfq(GameObject a, Transform b)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(a, b.position, b.rotation);
		this.chh(gameObject.transform, b);
		gameObject.SetActive(true);
		return gameObject;
	}

	// Token: 0x0600135F RID: 4959 RVA: 0x000AF508 File Offset: 0x000AD708
	private GameObject nom(GameObject a)
	{
		Queue<GameObject> queue;
		if (this.kee.TryGetValue(a, out queue) && queue.Count > 0)
		{
			GameObject gameObject = queue.Dequeue();
			if (gameObject != null)
			{
				BubbleText component = gameObject.GetComponent<BubbleText>();
				if (component != null)
				{
					component.eif();
				}
				gameObject.SetActive(true);
				return gameObject;
			}
		}
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(a);
		this.chh(gameObject2.transform, this.FXTransform.transform);
		return gameObject2;
	}

	// Token: 0x06001360 RID: 4960 RVA: 0x000AF57C File Offset: 0x000AD77C
	public GameObject chg(GameObject a, float b = 0f)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(a, base.transform.position, Quaternion.identity);
		this.chh(gameObject.transform, this.FXTransform.transform);
		gameObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, gameObject.transform.position.z + b);
		gameObject.SetActive(true);
		this.fx_mouse_follow_obj = gameObject;
		return gameObject;
	}

	// Token: 0x06001361 RID: 4961 RVA: 0x000AF608 File Offset: 0x000AD808
	public GameObject chb(GameObject a, Transform b, Vector3 c)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(a, b.position, b.rotation);
		this.chh(gameObject.transform, this.FXTransform.transform);
		gameObject.SetActive(true);
		gameObject.transform.position = new Vector3(gameObject.transform.position.x + c.x, gameObject.transform.position.y + c.y, gameObject.transform.position.z + c.z);
		return gameObject;
	}

	// Token: 0x06001362 RID: 4962 RVA: 0x000AF69C File Offset: 0x000AD89C
	public GameObject cha(GameObject a, Transform b, float c = 15f)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(a, b.position, b.rotation);
		this.chh(gameObject.transform, this.FXTransform.transform);
		gameObject.SetActive(true);
		gameObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, gameObject.transform.position.z - c);
		return gameObject;
	}

	// Token: 0x17000087 RID: 135
	// (get) Token: 0x06001363 RID: 4963 RVA: 0x000AF71D File Offset: 0x000AD91D
	// (set) Token: 0x06001386 RID: 4998 RVA: 0x000AF73B File Offset: 0x000AD93B
	public static FXController ntt
	{
		get
		{
			if (FXController.keh == null)
			{
				FXController.keh = global::UnityEngine.Object.FindObjectOfType<FXController>();
			}
			return FXController.keh;
		}
		set
		{
			FXController.keh = value;
		}
	}

	// Token: 0x06001364 RID: 4964 RVA: 0x000AF488 File Offset: 0x000AD688
	private void dnx(Transform a, Transform b)
	{
		if (a == null || b == null)
		{
			return;
		}
		if (a.GetComponent<RectTransform>() != null)
		{
			a.SetParent(b, true);
			return;
		}
		a.SetParent(b, true);
	}

	// Token: 0x06001365 RID: 4965 RVA: 0x000AF73B File Offset: 0x000AD93B
	public static void jsf(FXController a)
	{
		FXController.keh = a;
	}

	// Token: 0x06001366 RID: 4966 RVA: 0x000AF488 File Offset: 0x000AD688
	private void chh(Transform a, Transform b)
	{
		if (a == null || b == null)
		{
			return;
		}
		if (a.GetComponent<RectTransform>() != null)
		{
			a.SetParent(b, true);
			return;
		}
		a.SetParent(b, true);
	}

	// Token: 0x06001367 RID: 4967 RVA: 0x000AF744 File Offset: 0x000AD944
	public GameObject chc(GameObject a, Transform b)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(a, b.position, b.rotation);
		this.chh(gameObject.transform, b);
		gameObject.SetActive(true);
		return gameObject;
	}

	// Token: 0x06001368 RID: 4968 RVA: 0x000AF77C File Offset: 0x000AD97C
	private GameObject che(GameObject a)
	{
		Queue<GameObject> queue;
		if (this.kee.TryGetValue(a, out queue) && queue.Count > 0)
		{
			GameObject gameObject = queue.Dequeue();
			if (gameObject != null)
			{
				BubbleText component = gameObject.GetComponent<BubbleText>();
				if (component != null)
				{
					component.eif();
				}
				gameObject.SetActive(true);
				return gameObject;
			}
		}
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(a);
		this.chh(gameObject2.transform, this.FXTransform.transform);
		return gameObject2;
	}

	// Token: 0x06001369 RID: 4969 RVA: 0x000AF7F0 File Offset: 0x000AD9F0
	public void lxq(GameObject a)
	{
		global::UnityEngine.Object.Destroy(a);
	}

	// Token: 0x0600136A RID: 4970 RVA: 0x000AF7F8 File Offset: 0x000AD9F8
	public GameObject chd(GameObject a, Transform b)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(a, b.position, Quaternion.identity);
		this.chh(gameObject.transform, b);
		gameObject.SetActive(true);
		return gameObject;
	}

	// Token: 0x0600136B RID: 4971 RVA: 0x000AF82C File Offset: 0x000ADA2C
	public GameObject cdj(GameObject a, Transform b)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(a, b.position, Quaternion.identity);
		this.chh(gameObject.transform, b);
		gameObject.SetActive(true);
		return gameObject;
	}

	// Token: 0x0600136C RID: 4972 RVA: 0x000AF860 File Offset: 0x000ADA60
	public GameObject ddm(GameObject a, float b = 0f)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(a, base.transform.position, Quaternion.identity);
		this.chh(gameObject.transform, this.FXTransform.transform);
		gameObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, gameObject.transform.position.z + b);
		gameObject.SetActive(true);
		this.fx_mouse_follow_obj = gameObject;
		return gameObject;
	}

	// Token: 0x0600136D RID: 4973 RVA: 0x000AF8EC File Offset: 0x000ADAEC
	public GameObject qa(GameObject a, float b = 0f)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(a, base.transform.position, Quaternion.identity);
		this.chh(gameObject.transform, this.FXTransform.transform);
		gameObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, gameObject.transform.position.z + b);
		gameObject.SetActive(true);
		this.fx_mouse_follow_obj = gameObject;
		return gameObject;
	}

	// Token: 0x0600136E RID: 4974 RVA: 0x000AF978 File Offset: 0x000ADB78
	public void ohs()
	{
		this.fx_lvup = Resources.Load<GameObject>(a.iiw());
		this.fx_heal = Resources.Load<GameObject>(a.iix());
		this.fx_monster_born = Resources.Load<GameObject>(a.iiy());
		this.fx_coin = Resources.Load<GameObject>(a.iiz());
		this.fx_honor = Resources.Load<GameObject>(a.ija());
		this.fx_treasure = Resources.Load<GameObject>(a.ijb());
		this.fx_gem = Resources.Load<GameObject>(a.ijc());
		this.fx_item = Resources.Load<GameObject>(a.ijd());
		this.fx_teamup = Resources.Load<GameObject>(a.ije());
		this.fx_disteamup = Resources.Load<GameObject>(a.ijf());
		this.fx_wait_to_register = Resources.Load<GameObject>(a.ijg());
		this.fx_finger = Resources.Load<GameObject>(a.ijh());
		this.fx_empty_room_arrow = Resources.Load<GameObject>(a.iji());
		this.fx_emoji_sleep = Resources.Load<GameObject>(a.ijj());
		this.fx_emoji_sleepy = Resources.Load<GameObject>(a.ijk());
		this.fx_emoji_dead = Resources.Load<GameObject>(a.ijl());
		this.fx_emoji_storage = Resources.Load<GameObject>(a.ijm());
		this.fx_emoji_shackle = Resources.Load<GameObject>(a.ijn());
		this.fx_emoji_fear = Resources.Load<GameObject>(a.ijo());
		this.fx_spirite = Resources.Load<GameObject>(a.ijp());
		this.fx_smoke = Resources.Load<GameObject>(a.ijq());
		this.fx_hero_born = Resources.Load<GameObject>(a.ijr());
		this.fx_boss_born = Resources.Load<GameObject>(a.ijs());
		this.fx_damage_word = Resources.Load<GameObject>(a.ijt());
		this.fx_evade_word = Resources.Load<GameObject>(a.iju());
		this.fx_stone_magic_explode = Resources.Load<GameObject>(a.ijv());
		this.fx_run_smoke = Resources.Load<GameObject>(a.ijw());
		this.fx_coin_particle = Resources.Load<GameObject>(a.ijx());
		this.fx_mouse_follow_light = Resources.Load<GameObject>(a.ijy());
		this.fx_slime_fragment = Resources.Load<GameObject>(a.ijz());
		this.fx_beAttack = Resources.Load<GameObject>(a.ika());
		this.fx_buff_frozen = Resources.Load<GameObject>(a.ikb());
		this.fx_buff_burn = Resources.Load<GameObject>(a.ikc());
		this.fx_buff_poison = Resources.Load<GameObject>(a.ikd());
		this.fx_buff_love = Resources.Load<GameObject>(a.ike());
		this.fx_buff_coin_mark = Resources.Load<GameObject>(a.ikf());
		this.fx_buff_stun = Resources.Load<GameObject>(a.ikg());
		this.fx_ui_magic_field = Resources.Load<GameObject>(a.ikh());
		this.fx_shield_word = Resources.Load<GameObject>(a.iki());
		this.fx_gain_shield = Resources.Load<GameObject>(a.ikj());
		this.fx_magic_shield = Resources.Load<GameObject>(a.ikk());
		this.fx_shield_beAttack = Resources.Load<GameObject>(a.ikl());
		this.fx_shield_buff = Resources.Load<GameObject>(a.ikm());
		this.fx_rage = Resources.Load<GameObject>(a.ikn());
		this.fx_card_apply = Resources.Load<GameObject>(a.iko());
		this.fx_event_burning_particle = Resources.Load<GameObject>(a.ikp());
		this.fx_event_heroic_spirit_smoke = Resources.Load<GameObject>(a.ikq());
		this.fx_event_demon_gift = Resources.Load<GameObject>(a.ikr());
		this.fx_bless_light = Resources.Load<GameObject>(a.iks());
		this.fx_point_goblin_magic = Resources.Load<GameObject>(a.ikt());
		this.fx_point_grace_magic = Resources.Load<GameObject>(a.iku());
		this.fx_ui_patrol_range = Resources.Load<GameObject>(a.ikv());
		this.keg = base.gameObject.dun<AnimatorUtil>();
	}

	// Token: 0x0600136F RID: 4975 RVA: 0x000AF73B File Offset: 0x000AD93B
	public static void hcw(FXController a)
	{
		FXController.keh = a;
	}

	// Token: 0x06001370 RID: 4976 RVA: 0x000AFCD8 File Offset: 0x000ADED8
	public GameObject chs(GameObject a, Transform b)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(a, b.position, Quaternion.identity);
		this.chh(gameObject.transform, b);
		gameObject.SetActive(true);
		return gameObject;
	}

	// Token: 0x06001371 RID: 4977 RVA: 0x000AFD0C File Offset: 0x000ADF0C
	private GameObject dsz(GameObject a)
	{
		Queue<GameObject> queue;
		if (this.kee.TryGetValue(a, out queue) && queue.Count > 0)
		{
			GameObject gameObject = queue.Dequeue();
			if (gameObject != null)
			{
				BubbleText component = gameObject.GetComponent<BubbleText>();
				if (component != null)
				{
					component.eif();
				}
				gameObject.SetActive(true);
				return gameObject;
			}
		}
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(a);
		this.chh(gameObject2.transform, this.FXTransform.transform);
		return gameObject2;
	}

	// Token: 0x06001372 RID: 4978 RVA: 0x000AFD80 File Offset: 0x000ADF80
	public void idu()
	{
		this.fx_lvup = Resources.Load<GameObject>(a.ikw());
		this.fx_heal = Resources.Load<GameObject>(a.ikx());
		this.fx_monster_born = Resources.Load<GameObject>(a.iky());
		this.fx_coin = Resources.Load<GameObject>(a.ikz());
		this.fx_honor = Resources.Load<GameObject>(a.ila());
		this.fx_treasure = Resources.Load<GameObject>(a.ilb());
		this.fx_gem = Resources.Load<GameObject>(a.ilc());
		this.fx_item = Resources.Load<GameObject>(a.ild());
		this.fx_teamup = Resources.Load<GameObject>(a.ile());
		this.fx_disteamup = Resources.Load<GameObject>(a.ilf());
		this.fx_wait_to_register = Resources.Load<GameObject>(a.ilg());
		this.fx_finger = Resources.Load<GameObject>(a.ilh());
		this.fx_empty_room_arrow = Resources.Load<GameObject>(a.ili());
		this.fx_emoji_sleep = Resources.Load<GameObject>(a.ilj());
		this.fx_emoji_sleepy = Resources.Load<GameObject>(a.ilk());
		this.fx_emoji_dead = Resources.Load<GameObject>(a.ill());
		this.fx_emoji_storage = Resources.Load<GameObject>(a.ilm());
		this.fx_emoji_shackle = Resources.Load<GameObject>(a.iln());
		this.fx_emoji_fear = Resources.Load<GameObject>(a.ilo());
		this.fx_spirite = Resources.Load<GameObject>(a.ilp());
		this.fx_smoke = Resources.Load<GameObject>(a.ilq());
		this.fx_hero_born = Resources.Load<GameObject>(a.ilr());
		this.fx_boss_born = Resources.Load<GameObject>(a.ils());
		this.fx_damage_word = Resources.Load<GameObject>(a.ilt());
		this.fx_evade_word = Resources.Load<GameObject>(a.ilu());
		this.fx_stone_magic_explode = Resources.Load<GameObject>(a.ilv());
		this.fx_run_smoke = Resources.Load<GameObject>(a.ilw());
		this.fx_coin_particle = Resources.Load<GameObject>(a.ilx());
		this.fx_mouse_follow_light = Resources.Load<GameObject>(a.ily());
		this.fx_slime_fragment = Resources.Load<GameObject>(a.ilz());
		this.fx_beAttack = Resources.Load<GameObject>(a.ima());
		this.fx_buff_frozen = Resources.Load<GameObject>(a.imb());
		this.fx_buff_burn = Resources.Load<GameObject>(a.imc());
		this.fx_buff_poison = Resources.Load<GameObject>(a.imd());
		this.fx_buff_love = Resources.Load<GameObject>(a.ime());
		this.fx_buff_coin_mark = Resources.Load<GameObject>(a.imf());
		this.fx_buff_stun = Resources.Load<GameObject>(a.img());
		this.fx_ui_magic_field = Resources.Load<GameObject>(a.imh());
		this.fx_shield_word = Resources.Load<GameObject>(a.imi());
		this.fx_gain_shield = Resources.Load<GameObject>(a.imj());
		this.fx_magic_shield = Resources.Load<GameObject>(a.imk());
		this.fx_shield_beAttack = Resources.Load<GameObject>(a.iml());
		this.fx_shield_buff = Resources.Load<GameObject>(a.imm());
		this.fx_rage = Resources.Load<GameObject>(a.imn());
		this.fx_card_apply = Resources.Load<GameObject>(a.imo());
		this.fx_event_burning_particle = Resources.Load<GameObject>(a.imp());
		this.fx_event_heroic_spirit_smoke = Resources.Load<GameObject>(a.imq());
		this.fx_event_demon_gift = Resources.Load<GameObject>(a.imr());
		this.fx_bless_light = Resources.Load<GameObject>(a.ims());
		this.fx_point_goblin_magic = Resources.Load<GameObject>(a.imt());
		this.fx_point_grace_magic = Resources.Load<GameObject>(a.imu());
		this.fx_ui_patrol_range = Resources.Load<GameObject>(a.imv());
		this.keg = base.gameObject.dun<AnimatorUtil>();
	}

	// Token: 0x06001373 RID: 4979 RVA: 0x000B00E0 File Offset: 0x000AE2E0
	public void osb(GameObject prefab, GameObject obj)
	{
		if (obj == null)
		{
			return;
		}
		BubbleText component = obj.GetComponent<BubbleText>();
		if (component != null)
		{
			component.eig();
		}
		obj.SetActive(false);
		this.chh(obj.transform, this.FXTransform.transform);
		if (!this.kee.ContainsKey(prefab))
		{
			this.kee[prefab] = new Queue<GameObject>();
		}
		if (this.kee[prefab].Count < 4)
		{
			this.kee[prefab].Enqueue(obj);
			return;
		}
		global::UnityEngine.Object.Destroy(obj);
	}

	// Token: 0x06001374 RID: 4980 RVA: 0x000B0178 File Offset: 0x000AE378
	public GameObject fhq(GameObject a, Transform b)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(a, b.position, b.rotation);
		this.chh(gameObject.transform, b);
		gameObject.SetActive(true);
		return gameObject;
	}

	// Token: 0x06001375 RID: 4981 RVA: 0x000B01B0 File Offset: 0x000AE3B0
	public GameObject gwc(GameObject a, Transform b)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(a, b.position, Quaternion.identity);
		this.chh(gameObject.transform, b);
		gameObject.SetActive(true);
		return gameObject;
	}

	// Token: 0x06001376 RID: 4982 RVA: 0x000B01E4 File Offset: 0x000AE3E4
	public GameObject beu(GameObject a, float b = 0f)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(a, base.transform.position, Quaternion.identity);
		this.chh(gameObject.transform, this.FXTransform.transform);
		gameObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, gameObject.transform.position.z + b);
		gameObject.SetActive(true);
		this.fx_mouse_follow_obj = gameObject;
		return gameObject;
	}

	// Token: 0x06001377 RID: 4983 RVA: 0x000B0270 File Offset: 0x000AE470
	public void lha()
	{
		this.fx_lvup = Resources.Load<GameObject>(a.imw());
		this.fx_heal = Resources.Load<GameObject>(a.imx());
		this.fx_monster_born = Resources.Load<GameObject>(a.imy());
		this.fx_coin = Resources.Load<GameObject>(a.imz());
		this.fx_honor = Resources.Load<GameObject>(a.ina());
		this.fx_treasure = Resources.Load<GameObject>(a.inb());
		this.fx_gem = Resources.Load<GameObject>(a.inc());
		this.fx_item = Resources.Load<GameObject>(a.ind());
		this.fx_teamup = Resources.Load<GameObject>(a.ine());
		this.fx_disteamup = Resources.Load<GameObject>(a.inf());
		this.fx_wait_to_register = Resources.Load<GameObject>(a.ing());
		this.fx_finger = Resources.Load<GameObject>(a.inh());
		this.fx_empty_room_arrow = Resources.Load<GameObject>(a.ini());
		this.fx_emoji_sleep = Resources.Load<GameObject>(a.inj());
		this.fx_emoji_sleepy = Resources.Load<GameObject>(a.ink());
		this.fx_emoji_dead = Resources.Load<GameObject>(a.inl());
		this.fx_emoji_storage = Resources.Load<GameObject>(a.inm());
		this.fx_emoji_shackle = Resources.Load<GameObject>(a.inn());
		this.fx_emoji_fear = Resources.Load<GameObject>(a.ino());
		this.fx_spirite = Resources.Load<GameObject>(a.inp());
		this.fx_smoke = Resources.Load<GameObject>(a.inq());
		this.fx_hero_born = Resources.Load<GameObject>(a.inr());
		this.fx_boss_born = Resources.Load<GameObject>(a.ins());
		this.fx_damage_word = Resources.Load<GameObject>(a.@int());
		this.fx_evade_word = Resources.Load<GameObject>(a.inu());
		this.fx_stone_magic_explode = Resources.Load<GameObject>(a.inv());
		this.fx_run_smoke = Resources.Load<GameObject>(a.inw());
		this.fx_coin_particle = Resources.Load<GameObject>(a.inx());
		this.fx_mouse_follow_light = Resources.Load<GameObject>(a.iny());
		this.fx_slime_fragment = Resources.Load<GameObject>(a.inz());
		this.fx_beAttack = Resources.Load<GameObject>(a.ioa());
		this.fx_buff_frozen = Resources.Load<GameObject>(a.iob());
		this.fx_buff_burn = Resources.Load<GameObject>(a.ioc());
		this.fx_buff_poison = Resources.Load<GameObject>(a.iod());
		this.fx_buff_love = Resources.Load<GameObject>(a.ioe());
		this.fx_buff_coin_mark = Resources.Load<GameObject>(a.iof());
		this.fx_buff_stun = Resources.Load<GameObject>(a.iog());
		this.fx_ui_magic_field = Resources.Load<GameObject>(a.ioh());
		this.fx_shield_word = Resources.Load<GameObject>(a.ioi());
		this.fx_gain_shield = Resources.Load<GameObject>(a.ioj());
		this.fx_magic_shield = Resources.Load<GameObject>(a.iok());
		this.fx_shield_beAttack = Resources.Load<GameObject>(a.iol());
		this.fx_shield_buff = Resources.Load<GameObject>(a.iom());
		this.fx_rage = Resources.Load<GameObject>(a.ion());
		this.fx_card_apply = Resources.Load<GameObject>(a.ioo());
		this.fx_event_burning_particle = Resources.Load<GameObject>(a.iop());
		this.fx_event_heroic_spirit_smoke = Resources.Load<GameObject>(a.ioq());
		this.fx_event_demon_gift = Resources.Load<GameObject>(a.ior());
		this.fx_bless_light = Resources.Load<GameObject>(a.ios());
		this.fx_point_goblin_magic = Resources.Load<GameObject>(a.iot());
		this.fx_point_grace_magic = Resources.Load<GameObject>(a.iou());
		this.fx_ui_patrol_range = Resources.Load<GameObject>(a.iov());
		this.keg = base.gameObject.dun<AnimatorUtil>();
	}

	// Token: 0x06001378 RID: 4984 RVA: 0x000AF7F0 File Offset: 0x000AD9F0
	public void low(GameObject a)
	{
		global::UnityEngine.Object.Destroy(a);
	}

	// Token: 0x06001379 RID: 4985 RVA: 0x000B05D0 File Offset: 0x000AE7D0
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
		if (this.fx_mouse_follow_obj != null)
		{
			this.fx_mouse_follow_obj.transform.position = new Vector3(ZZTool.dxn(base.transform).x, ZZTool.dxn(base.transform).y, this.fx_mouse_follow_obj.transform.position.z);
		}
	}

	// Token: 0x0600137A RID: 4986 RVA: 0x000B0638 File Offset: 0x000AE838
	public GameObject chf(GameObject a, Transform b)
	{
		GameObject gameObject = this.che(a);
		gameObject.transform.position = b.position;
		gameObject.SetActive(true);
		BubbleText bubbleText = gameObject.GetComponent<BubbleText>();
		if (bubbleText == null)
		{
			bubbleText = gameObject.AddComponent<BubbleText>();
		}
		bubbleText.eie(a);
		return gameObject;
	}

	// Token: 0x0600137B RID: 4987 RVA: 0x000B0684 File Offset: 0x000AE884
	public void dvc()
	{
		this.fx_lvup = Resources.Load<GameObject>(a.iow());
		this.fx_heal = Resources.Load<GameObject>(a.iox());
		this.fx_monster_born = Resources.Load<GameObject>(a.ioy());
		this.fx_coin = Resources.Load<GameObject>(a.ioz());
		this.fx_honor = Resources.Load<GameObject>(a.ipa());
		this.fx_treasure = Resources.Load<GameObject>(a.ipb());
		this.fx_gem = Resources.Load<GameObject>(a.ipc());
		this.fx_item = Resources.Load<GameObject>(a.ipd());
		this.fx_teamup = Resources.Load<GameObject>(a.ipe());
		this.fx_disteamup = Resources.Load<GameObject>(a.ipf());
		this.fx_wait_to_register = Resources.Load<GameObject>(a.ipg());
		this.fx_finger = Resources.Load<GameObject>(a.iph());
		this.fx_empty_room_arrow = Resources.Load<GameObject>(a.ipi());
		this.fx_emoji_sleep = Resources.Load<GameObject>(a.ipj());
		this.fx_emoji_sleepy = Resources.Load<GameObject>(a.ipk());
		this.fx_emoji_dead = Resources.Load<GameObject>(a.ipl());
		this.fx_emoji_storage = Resources.Load<GameObject>(a.ipm());
		this.fx_emoji_shackle = Resources.Load<GameObject>(a.ipn());
		this.fx_emoji_fear = Resources.Load<GameObject>(a.ipo());
		this.fx_spirite = Resources.Load<GameObject>(a.ipp());
		this.fx_smoke = Resources.Load<GameObject>(a.ipq());
		this.fx_hero_born = Resources.Load<GameObject>(a.ipr());
		this.fx_boss_born = Resources.Load<GameObject>(a.ips());
		this.fx_damage_word = Resources.Load<GameObject>(a.ipt());
		this.fx_evade_word = Resources.Load<GameObject>(a.ipu());
		this.fx_stone_magic_explode = Resources.Load<GameObject>(a.ipv());
		this.fx_run_smoke = Resources.Load<GameObject>(a.ipw());
		this.fx_coin_particle = Resources.Load<GameObject>(a.ipx());
		this.fx_mouse_follow_light = Resources.Load<GameObject>(a.ipy());
		this.fx_slime_fragment = Resources.Load<GameObject>(a.ipz());
		this.fx_beAttack = Resources.Load<GameObject>(a.iqa());
		this.fx_buff_frozen = Resources.Load<GameObject>(a.iqb());
		this.fx_buff_burn = Resources.Load<GameObject>(a.iqc());
		this.fx_buff_poison = Resources.Load<GameObject>(a.iqd());
		this.fx_buff_love = Resources.Load<GameObject>(a.iqe());
		this.fx_buff_coin_mark = Resources.Load<GameObject>(a.iqf());
		this.fx_buff_stun = Resources.Load<GameObject>(a.iqg());
		this.fx_ui_magic_field = Resources.Load<GameObject>(a.iqh());
		this.fx_shield_word = Resources.Load<GameObject>(a.iqi());
		this.fx_gain_shield = Resources.Load<GameObject>(a.iqj());
		this.fx_magic_shield = Resources.Load<GameObject>(a.iqk());
		this.fx_shield_beAttack = Resources.Load<GameObject>(a.iql());
		this.fx_shield_buff = Resources.Load<GameObject>(a.iqm());
		this.fx_rage = Resources.Load<GameObject>(a.iqn());
		this.fx_card_apply = Resources.Load<GameObject>(a.iqo());
		this.fx_event_burning_particle = Resources.Load<GameObject>(a.iqp());
		this.fx_event_heroic_spirit_smoke = Resources.Load<GameObject>(a.iqq());
		this.fx_event_demon_gift = Resources.Load<GameObject>(a.iqr());
		this.fx_bless_light = Resources.Load<GameObject>(a.iqs());
		this.fx_point_goblin_magic = Resources.Load<GameObject>(a.iqt());
		this.fx_point_grace_magic = Resources.Load<GameObject>(a.iqu());
		this.fx_ui_patrol_range = Resources.Load<GameObject>(a.iqv());
		this.keg = base.gameObject.dun<AnimatorUtil>();
	}

	// Token: 0x0600137C RID: 4988 RVA: 0x000AF488 File Offset: 0x000AD688
	private void dup(Transform a, Transform b)
	{
		if (a == null || b == null)
		{
			return;
		}
		if (a.GetComponent<RectTransform>() != null)
		{
			a.SetParent(b, true);
			return;
		}
		a.SetParent(b, true);
	}

	// Token: 0x0600137D RID: 4989 RVA: 0x000B09E4 File Offset: 0x000AEBE4
	public GameObject izt(GameObject a, Transform b, float c = 15f)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(a, b.position, b.rotation);
		this.chh(gameObject.transform, this.FXTransform.transform);
		gameObject.SetActive(true);
		gameObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, gameObject.transform.position.z - c);
		return gameObject;
	}

	// Token: 0x0600137E RID: 4990 RVA: 0x000AF73B File Offset: 0x000AD93B
	public static void ibo(FXController a)
	{
		FXController.keh = a;
	}

	// Token: 0x0600137F RID: 4991 RVA: 0x000B0A68 File Offset: 0x000AEC68
	public void cgz()
	{
		this.fx_lvup = Resources.Load<GameObject>(a.iqw());
		this.fx_heal = Resources.Load<GameObject>(a.iqx());
		this.fx_monster_born = Resources.Load<GameObject>(a.iqy());
		this.fx_coin = Resources.Load<GameObject>(a.iqz());
		this.fx_honor = Resources.Load<GameObject>(a.ira());
		this.fx_treasure = Resources.Load<GameObject>(a.irb());
		this.fx_gem = Resources.Load<GameObject>(a.irc());
		this.fx_item = Resources.Load<GameObject>(a.ird());
		this.fx_teamup = Resources.Load<GameObject>(a.ire());
		this.fx_disteamup = Resources.Load<GameObject>(a.irf());
		this.fx_wait_to_register = Resources.Load<GameObject>(a.irg());
		this.fx_finger = Resources.Load<GameObject>(a.irh());
		this.fx_empty_room_arrow = Resources.Load<GameObject>(a.iri());
		this.fx_emoji_sleep = Resources.Load<GameObject>(a.irj());
		this.fx_emoji_sleepy = Resources.Load<GameObject>(a.irk());
		this.fx_emoji_dead = Resources.Load<GameObject>(a.irl());
		this.fx_emoji_storage = Resources.Load<GameObject>(a.irm());
		this.fx_emoji_shackle = Resources.Load<GameObject>(a.irn());
		this.fx_emoji_fear = Resources.Load<GameObject>(a.iro());
		this.fx_spirite = Resources.Load<GameObject>(a.irp());
		this.fx_smoke = Resources.Load<GameObject>(a.irq());
		this.fx_hero_born = Resources.Load<GameObject>(a.irr());
		this.fx_boss_born = Resources.Load<GameObject>(a.irs());
		this.fx_damage_word = Resources.Load<GameObject>(a.irt());
		this.fx_evade_word = Resources.Load<GameObject>(a.iru());
		this.fx_stone_magic_explode = Resources.Load<GameObject>(a.irv());
		this.fx_run_smoke = Resources.Load<GameObject>(a.irw());
		this.fx_coin_particle = Resources.Load<GameObject>(a.irx());
		this.fx_mouse_follow_light = Resources.Load<GameObject>(a.iry());
		this.fx_slime_fragment = Resources.Load<GameObject>(a.irz());
		this.fx_beAttack = Resources.Load<GameObject>(a.isa());
		this.fx_buff_frozen = Resources.Load<GameObject>(a.isb());
		this.fx_buff_burn = Resources.Load<GameObject>(a.isc());
		this.fx_buff_poison = Resources.Load<GameObject>(a.isd());
		this.fx_buff_love = Resources.Load<GameObject>(a.ise());
		this.fx_buff_coin_mark = Resources.Load<GameObject>(a.isf());
		this.fx_buff_stun = Resources.Load<GameObject>(a.isg());
		this.fx_ui_magic_field = Resources.Load<GameObject>(a.ish());
		this.fx_shield_word = Resources.Load<GameObject>(a.isi());
		this.fx_gain_shield = Resources.Load<GameObject>(a.isj());
		this.fx_magic_shield = Resources.Load<GameObject>(a.isk());
		this.fx_shield_beAttack = Resources.Load<GameObject>(a.isl());
		this.fx_shield_buff = Resources.Load<GameObject>(a.ism());
		this.fx_rage = Resources.Load<GameObject>(a.isn());
		this.fx_card_apply = Resources.Load<GameObject>(a.iso());
		this.fx_event_burning_particle = Resources.Load<GameObject>(a.isp());
		this.fx_event_heroic_spirit_smoke = Resources.Load<GameObject>(a.isq());
		this.fx_event_demon_gift = Resources.Load<GameObject>(a.isr());
		this.fx_bless_light = Resources.Load<GameObject>(a.iss());
		this.fx_point_goblin_magic = Resources.Load<GameObject>(a.ist());
		this.fx_point_grace_magic = Resources.Load<GameObject>(a.isu());
		this.fx_ui_patrol_range = Resources.Load<GameObject>(a.isv());
		this.keg = base.gameObject.dun<AnimatorUtil>();
	}

	// Token: 0x06001380 RID: 4992 RVA: 0x000B0DC8 File Offset: 0x000AEFC8
	public GameObject lhe(GameObject a, Transform b)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(a, b.position, b.rotation);
		this.chh(gameObject.transform, b);
		gameObject.SetActive(true);
		return gameObject;
	}

	// Token: 0x06001381 RID: 4993 RVA: 0x000AF7F0 File Offset: 0x000AD9F0
	public void npi(GameObject a)
	{
		global::UnityEngine.Object.Destroy(a);
	}

	// Token: 0x06001382 RID: 4994 RVA: 0x000AF7F0 File Offset: 0x000AD9F0
	public void chi(GameObject a)
	{
		global::UnityEngine.Object.Destroy(a);
	}

	// Token: 0x06001383 RID: 4995 RVA: 0x000B0E00 File Offset: 0x000AF000
	public GameObject xm(GameObject a, Transform b)
	{
		GameObject gameObject = this.che(a);
		gameObject.transform.position = b.position;
		gameObject.SetActive(true);
		BubbleText bubbleText = gameObject.GetComponent<BubbleText>();
		if (bubbleText == null)
		{
			bubbleText = gameObject.AddComponent<BubbleText>();
		}
		bubbleText.eie(a);
		return gameObject;
	}

	// Token: 0x06001384 RID: 4996 RVA: 0x000B0E4C File Offset: 0x000AF04C
	public GameObject fhn(GameObject a, float b = 0f)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(a, base.transform.position, Quaternion.identity);
		this.chh(gameObject.transform, this.FXTransform.transform);
		gameObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, gameObject.transform.position.z + b);
		gameObject.SetActive(true);
		this.fx_mouse_follow_obj = gameObject;
		return gameObject;
	}

	// Token: 0x06001385 RID: 4997 RVA: 0x000AF488 File Offset: 0x000AD688
	private void dto(Transform a, Transform b)
	{
		if (a == null || b == null)
		{
			return;
		}
		if (a.GetComponent<RectTransform>() != null)
		{
			a.SetParent(b, true);
			return;
		}
		a.SetParent(b, true);
	}

	// Token: 0x040005D1 RID: 1489
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject FXTransform;

	// Token: 0x040005D2 RID: 1490
	private Dictionary<GameObject, Queue<GameObject>> kee = new Dictionary<GameObject, Queue<GameObject>>();

	// Token: 0x040005D3 RID: 1491
	private const int kef = 10;

	// Token: 0x040005D4 RID: 1492
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_lvup;

	// Token: 0x040005D5 RID: 1493
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_heal;

	// Token: 0x040005D6 RID: 1494
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_monster_born;

	// Token: 0x040005D7 RID: 1495
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_coin;

	// Token: 0x040005D8 RID: 1496
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_honor;

	// Token: 0x040005D9 RID: 1497
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_gem;

	// Token: 0x040005DA RID: 1498
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_item;

	// Token: 0x040005DB RID: 1499
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_teamup;

	// Token: 0x040005DC RID: 1500
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_disteamup;

	// Token: 0x040005DD RID: 1501
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_wait_to_register;

	// Token: 0x040005DE RID: 1502
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_finger;

	// Token: 0x040005DF RID: 1503
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_empty_room_arrow;

	// Token: 0x040005E0 RID: 1504
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_emoji_sleep;

	// Token: 0x040005E1 RID: 1505
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_emoji_sleepy;

	// Token: 0x040005E2 RID: 1506
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_emoji_dead;

	// Token: 0x040005E3 RID: 1507
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_emoji_storage;

	// Token: 0x040005E4 RID: 1508
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_emoji_shackle;

	// Token: 0x040005E5 RID: 1509
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_emoji_fear;

	// Token: 0x040005E6 RID: 1510
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_spirite;

	// Token: 0x040005E7 RID: 1511
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_smoke;

	// Token: 0x040005E8 RID: 1512
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_hero_born;

	// Token: 0x040005E9 RID: 1513
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_boss_born;

	// Token: 0x040005EA RID: 1514
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_damage_word;

	// Token: 0x040005EB RID: 1515
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_evade_word;

	// Token: 0x040005EC RID: 1516
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_shield_word;

	// Token: 0x040005ED RID: 1517
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_stone_magic_explode;

	// Token: 0x040005EE RID: 1518
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_treasure;

	// Token: 0x040005EF RID: 1519
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_run_smoke;

	// Token: 0x040005F0 RID: 1520
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_coin_particle;

	// Token: 0x040005F1 RID: 1521
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_mouse_follow_light;

	// Token: 0x040005F2 RID: 1522
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_slime_fragment;

	// Token: 0x040005F3 RID: 1523
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_beAttack;

	// Token: 0x040005F4 RID: 1524
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_buff_frozen;

	// Token: 0x040005F5 RID: 1525
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_buff_burn;

	// Token: 0x040005F6 RID: 1526
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_buff_poison;

	// Token: 0x040005F7 RID: 1527
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_buff_love;

	// Token: 0x040005F8 RID: 1528
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_buff_coin_mark;

	// Token: 0x040005F9 RID: 1529
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_buff_stun;

	// Token: 0x040005FA RID: 1530
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_ui_magic_field;

	// Token: 0x040005FB RID: 1531
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_gain_shield;

	// Token: 0x040005FC RID: 1532
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_magic_shield;

	// Token: 0x040005FD RID: 1533
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_magic_firewall;

	// Token: 0x040005FE RID: 1534
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_shield_beAttack;

	// Token: 0x040005FF RID: 1535
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_shield_buff;

	// Token: 0x04000600 RID: 1536
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_rage;

	// Token: 0x04000601 RID: 1537
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_card_apply;

	// Token: 0x04000602 RID: 1538
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_event_burning_particle;

	// Token: 0x04000603 RID: 1539
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_event_heroic_spirit_smoke;

	// Token: 0x04000604 RID: 1540
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_event_demon_gift;

	// Token: 0x04000605 RID: 1541
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_bless_light;

	// Token: 0x04000606 RID: 1542
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_point_goblin_magic;

	// Token: 0x04000607 RID: 1543
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_point_grace_magic;

	// Token: 0x04000608 RID: 1544
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_ui_patrol_range;

	// Token: 0x04000609 RID: 1545
	private AnimatorUtil keg;

	// Token: 0x0400060A RID: 1546
	private static FXController keh;

	// Token: 0x0400060B RID: 1547
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_mouse_follow_obj;
}
