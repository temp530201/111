using System;
using System.Runtime.CompilerServices;
using System.Threading;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000124 RID: 292
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PlayerInputHandler : MonoBehaviour
{
	// Token: 0x1400001A RID: 26
	// (add) Token: 0x06001630 RID: 5680 RVA: 0x000C0620 File Offset: 0x000BE820
	// (remove) Token: 0x060015D1 RID: 5585 RVA: 0x000BEEA8 File Offset: 0x000BD0A8
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<KeyCode> OnKeyGPress;

	// Token: 0x14000011 RID: 17
	// (add) Token: 0x060015D2 RID: 5586 RVA: 0x000BEEE0 File Offset: 0x000BD0E0
	// (remove) Token: 0x06001631 RID: 5681 RVA: 0x000C0658 File Offset: 0x000BE858
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<Vector3> OnLeftMouseBuildDrag;

	// Token: 0x060015D3 RID: 5587 RVA: 0x000BEF18 File Offset: 0x000BD118
	[CompilerGenerated]
	public void crx(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnMouseSceneMove;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnMouseSceneMove, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060015D4 RID: 5588 RVA: 0x000BEF50 File Offset: 0x000BD150
	[CompilerGenerated]
	public void jhg(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF12Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF12Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060015D5 RID: 5589 RVA: 0x000BEF88 File Offset: 0x000BD188
	[CompilerGenerated]
	public void mky(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnLeftMouseSceneDown;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnLeftMouseSceneDown, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x14000010 RID: 16
	// (add) Token: 0x060015D6 RID: 5590 RVA: 0x000BEFC0 File Offset: 0x000BD1C0
	// (remove) Token: 0x06001616 RID: 5654 RVA: 0x000BFEEC File Offset: 0x000BE0EC
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<Vector3> OnLeftMouseBuildClick;

	// Token: 0x1400000F RID: 15
	// (add) Token: 0x0600167E RID: 5758 RVA: 0x000C1A34 File Offset: 0x000BFC34
	// (remove) Token: 0x060015D7 RID: 5591 RVA: 0x000BEFF8 File Offset: 0x000BD1F8
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<Vector3> OnMiddleMouseSceneDrag;

	// Token: 0x060015D8 RID: 5592 RVA: 0x000BF030 File Offset: 0x000BD230
	[CompilerGenerated]
	public void nrp(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyAltRelease;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyAltRelease, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x14000014 RID: 20
	// (add) Token: 0x060015D9 RID: 5593 RVA: 0x000BF068 File Offset: 0x000BD268
	// (remove) Token: 0x06001608 RID: 5640 RVA: 0x000BFC40 File Offset: 0x000BDE40
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<Vector3> OnRightMouseSceneDown;

	// Token: 0x060015DA RID: 5594 RVA: 0x000BF0A0 File Offset: 0x000BD2A0
	[CompilerGenerated]
	public void hkj(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF3Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF3Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060015DB RID: 5595 RVA: 0x000BF0D8 File Offset: 0x000BD2D8
	[CompilerGenerated]
	public void jfs(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyGPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyGPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060015DC RID: 5596 RVA: 0x000BF110 File Offset: 0x000BD310
	[CompilerGenerated]
	public void gib(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF3Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF3Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060015DD RID: 5597 RVA: 0x000BF148 File Offset: 0x000BD348
	[CompilerGenerated]
	public void kzh(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnRightMouseSceneUp;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnRightMouseSceneUp, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x14000013 RID: 19
	// (add) Token: 0x0600167D RID: 5757 RVA: 0x000C19FC File Offset: 0x000BFBFC
	// (remove) Token: 0x060015DE RID: 5598 RVA: 0x000BF180 File Offset: 0x000BD380
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<Vector3> OnLeftMouseSceneUp;

	// Token: 0x1400001E RID: 30
	// (add) Token: 0x060015DF RID: 5599 RVA: 0x000BF1B8 File Offset: 0x000BD3B8
	// (remove) Token: 0x060015E8 RID: 5608 RVA: 0x000BF348 File Offset: 0x000BD548
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<KeyCode> OnKeyF2Press;

	// Token: 0x060015E0 RID: 5600 RVA: 0x000BF1F0 File Offset: 0x000BD3F0
	[CompilerGenerated]
	public void cbi(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyGPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyGPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060015E1 RID: 5601 RVA: 0x000BF225 File Offset: 0x000BD425
	public void eku()
	{
		this.kgo = true;
	}

	// Token: 0x1400001C RID: 28
	// (add) Token: 0x06001679 RID: 5753 RVA: 0x000C177C File Offset: 0x000BF97C
	// (remove) Token: 0x060015E2 RID: 5602 RVA: 0x000BF230 File Offset: 0x000BD430
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<Vector3> OnBuildMouseEnter;

	// Token: 0x060015E3 RID: 5603 RVA: 0x000BF268 File Offset: 0x000BD468
	[CompilerGenerated]
	public void lia(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF12Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF12Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060015E4 RID: 5604 RVA: 0x000BF225 File Offset: 0x000BD425
	public void ffb()
	{
		this.kgo = true;
	}

	// Token: 0x060015E5 RID: 5605 RVA: 0x000BF2A0 File Offset: 0x000BD4A0
	[CompilerGenerated]
	public void lzm(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnLeftMouseBuildClick;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnLeftMouseBuildClick, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060015E6 RID: 5606 RVA: 0x000BF2D8 File Offset: 0x000BD4D8
	[CompilerGenerated]
	public void kfc(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyGPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyGPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x14000018 RID: 24
	// (add) Token: 0x060015E7 RID: 5607 RVA: 0x000BF310 File Offset: 0x000BD510
	// (remove) Token: 0x06001604 RID: 5636 RVA: 0x000BFB60 File Offset: 0x000BDD60
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<KeyCode> OnKeyDPress;

	// Token: 0x060015E9 RID: 5609 RVA: 0x000BF380 File Offset: 0x000BD580
	[CompilerGenerated]
	public void otv(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnRightMouseSceneDown;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnRightMouseSceneDown, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060015EA RID: 5610 RVA: 0x000BF3B8 File Offset: 0x000BD5B8
	[CompilerGenerated]
	public void mar(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyEscPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyEscPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x1400001F RID: 31
	// (add) Token: 0x06001615 RID: 5653 RVA: 0x000BFEB4 File Offset: 0x000BE0B4
	// (remove) Token: 0x060015EB RID: 5611 RVA: 0x000BF3F0 File Offset: 0x000BD5F0
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<KeyCode> OnKeyF3Press;

	// Token: 0x1400000E RID: 14
	// (add) Token: 0x060015EC RID: 5612 RVA: 0x000BF428 File Offset: 0x000BD628
	// (remove) Token: 0x0600166B RID: 5739 RVA: 0x000C1340 File Offset: 0x000BF540
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<Vector3> OnLeftMouseSceneDown;

	// Token: 0x1400001B RID: 27
	// (add) Token: 0x060015ED RID: 5613 RVA: 0x000BF460 File Offset: 0x000BD660
	// (remove) Token: 0x06001655 RID: 5717 RVA: 0x000C0E20 File Offset: 0x000BF020
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<KeyCode> OnKeyF12Press;

	// Token: 0x060015EE RID: 5614 RVA: 0x000BF498 File Offset: 0x000BD698
	[CompilerGenerated]
	public void of(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyGPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyGPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060015EF RID: 5615 RVA: 0x000BF4D0 File Offset: 0x000BD6D0
	[CompilerGenerated]
	public void ofv(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyEPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyEPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x14000021 RID: 33
	// (add) Token: 0x06001676 RID: 5750 RVA: 0x000C16D4 File Offset: 0x000BF8D4
	// (remove) Token: 0x060015F0 RID: 5616 RVA: 0x000BF508 File Offset: 0x000BD708
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<KeyCode> OnKeyF6Press;

	// Token: 0x060015F1 RID: 5617 RVA: 0x000BF540 File Offset: 0x000BD740
	[CompilerGenerated]
	public void ixo(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF12Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF12Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x14000020 RID: 32
	// (add) Token: 0x0600163B RID: 5691 RVA: 0x000C0888 File Offset: 0x000BEA88
	// (remove) Token: 0x060015F2 RID: 5618 RVA: 0x000BF578 File Offset: 0x000BD778
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<KeyCode> OnKeyF5Press;

	// Token: 0x14000022 RID: 34
	// (add) Token: 0x060015F3 RID: 5619 RVA: 0x000BF5B0 File Offset: 0x000BD7B0
	// (remove) Token: 0x06001668 RID: 5736 RVA: 0x000C1298 File Offset: 0x000BF498
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<KeyCode> OnKeyWPress;

	// Token: 0x060015F4 RID: 5620 RVA: 0x000BF5E8 File Offset: 0x000BD7E8
	[CompilerGenerated]
	public void bc(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyAltRelease;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyAltRelease, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x1400001D RID: 29
	// (add) Token: 0x06001643 RID: 5699 RVA: 0x000C0A48 File Offset: 0x000BEC48
	// (remove) Token: 0x060015F5 RID: 5621 RVA: 0x000BF620 File Offset: 0x000BD820
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<KeyCode> OnKeyF1Press;

	// Token: 0x060015F6 RID: 5622 RVA: 0x000BF658 File Offset: 0x000BD858
	[CompilerGenerated]
	public void dnt(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnMouseEnter;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnMouseEnter, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060015F7 RID: 5623 RVA: 0x000BF690 File Offset: 0x000BD890
	[CompilerGenerated]
	public void jna(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnRightMouseSceneDown;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnRightMouseSceneDown, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060015F8 RID: 5624 RVA: 0x000BF6C8 File Offset: 0x000BD8C8
	[CompilerGenerated]
	public void cnu(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnLeftMouseBuildClick;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnLeftMouseBuildClick, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060015F9 RID: 5625 RVA: 0x000BF6FD File Offset: 0x000BD8FD
	public void dsl(du a)
	{
		this.kgu = a;
	}

	// Token: 0x060015FA RID: 5626 RVA: 0x000BF708 File Offset: 0x000BD908
	[CompilerGenerated]
	public void egn(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnRightMouseSceneDown;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnRightMouseSceneDown, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060015FB RID: 5627 RVA: 0x000BF740 File Offset: 0x000BD940
	private void ipd()
	{
		Action<Vector3> onMouseEnter = this.OnMouseEnter;
		if (onMouseEnter != null)
		{
			onMouseEnter(Input.mousePosition);
		}
		if (Input.GetMouseButtonDown(0))
		{
			Action<Vector3> onLeftMouseSceneDown = this.OnLeftMouseSceneDown;
			if (onLeftMouseSceneDown != null)
			{
				onLeftMouseSceneDown(Input.mousePosition);
			}
		}
		if (Input.GetMouseButtonUp(0))
		{
			Action<Vector3> onLeftMouseSceneUp = this.OnLeftMouseSceneUp;
			if (onLeftMouseSceneUp != null)
			{
				onLeftMouseSceneUp(Input.mousePosition);
			}
		}
		if (Input.GetMouseButtonDown(1))
		{
			Action<Vector3> onRightMouseSceneDown = this.OnRightMouseSceneDown;
			if (onRightMouseSceneDown != null)
			{
				onRightMouseSceneDown(Input.mousePosition);
			}
			this.kgs = true;
			this.kgq = Input.mousePosition;
			this.kgp = this.kgq;
		}
		if (this.kgs && Input.GetMouseButton(1))
		{
			this.kgq = Input.mousePosition;
			this.kgr = this.kgq - this.kgp;
			Action<Vector3> onMiddleMouseSceneDrag = this.OnMiddleMouseSceneDrag;
			if (onMiddleMouseSceneDrag != null)
			{
				onMiddleMouseSceneDrag(this.kgr);
			}
			this.kgp = this.kgq;
		}
		if (Input.GetMouseButtonUp(1))
		{
			this.kgs = false;
			Action<Vector3> onRightMouseSceneUp = this.OnRightMouseSceneUp;
			if (onRightMouseSceneUp == null)
			{
				return;
			}
			onRightMouseSceneUp(Input.mousePosition);
		}
	}

	// Token: 0x14000024 RID: 36
	// (add) Token: 0x060015FC RID: 5628 RVA: 0x000BF854 File Offset: 0x000BDA54
	// (remove) Token: 0x06001642 RID: 5698 RVA: 0x000C0A10 File Offset: 0x000BEC10
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<KeyCode> OnKeyAltPress;

	// Token: 0x060015FD RID: 5629 RVA: 0x000BF88C File Offset: 0x000BDA8C
	[CompilerGenerated]
	public void mag(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyEscPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyEscPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060015FE RID: 5630 RVA: 0x000BF8C4 File Offset: 0x000BDAC4
	private void cnm()
	{
		if (Input.GetKeyDown(KeyCode.D))
		{
			Action<KeyCode> onKeyDPress = this.OnKeyDPress;
			if (onKeyDPress != null)
			{
				onKeyDPress(KeyCode.D);
			}
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			Action<KeyCode> onKeyEscPress = this.OnKeyEscPress;
			if (onKeyEscPress != null)
			{
				onKeyEscPress(KeyCode.Escape);
			}
		}
		if (Input.GetKeyDown(KeyCode.G))
		{
			Action<KeyCode> onKeyGPress = this.OnKeyGPress;
			if (onKeyGPress != null)
			{
				onKeyGPress(KeyCode.G);
			}
		}
		if (Input.GetKeyDown(KeyCode.F12))
		{
			Action<KeyCode> onKeyF12Press = this.OnKeyF12Press;
			if (onKeyF12Press != null)
			{
				onKeyF12Press(KeyCode.F12);
			}
		}
		if (Input.GetKeyDown(KeyCode.F1))
		{
			Action<KeyCode> onKeyF1Press = this.OnKeyF1Press;
			if (onKeyF1Press != null)
			{
				onKeyF1Press(KeyCode.F1);
			}
		}
		if (Input.GetKeyDown(KeyCode.F2))
		{
			Action<KeyCode> onKeyF2Press = this.OnKeyF2Press;
			if (onKeyF2Press != null)
			{
				onKeyF2Press(KeyCode.F2);
			}
		}
		if (Input.GetKeyDown(KeyCode.F3))
		{
			Action<KeyCode> onKeyF3Press = this.OnKeyF3Press;
			if (onKeyF3Press != null)
			{
				onKeyF3Press(KeyCode.F3);
			}
		}
		if (Input.GetKeyDown(KeyCode.F5))
		{
			Action<KeyCode> onKeyF5Press = this.OnKeyF5Press;
			if (onKeyF5Press != null)
			{
				onKeyF5Press(KeyCode.F5);
			}
		}
		if (Input.GetKeyDown(KeyCode.F6))
		{
			Action<KeyCode> onKeyF6Press = this.OnKeyF6Press;
			if (onKeyF6Press != null)
			{
				onKeyF6Press(KeyCode.F6);
			}
		}
		if (Input.GetKeyDown(KeyCode.W))
		{
			Action<KeyCode> onKeyWPress = this.OnKeyWPress;
			if (onKeyWPress != null)
			{
				onKeyWPress(KeyCode.W);
			}
		}
		if (Input.GetKeyDown(KeyCode.E))
		{
			Action<KeyCode> onKeyEPress = this.OnKeyEPress;
			if (onKeyEPress != null)
			{
				onKeyEPress(KeyCode.E);
			}
		}
		if (Input.GetKeyDown(KeyCode.LeftAlt) || Input.GetKeyDown(KeyCode.RightAlt))
		{
			Action<KeyCode> onKeyAltPress = this.OnKeyAltPress;
			if (onKeyAltPress != null)
			{
				onKeyAltPress(KeyCode.LeftAlt);
			}
			Action<KeyCode> onKeyAltPress2 = this.OnKeyAltPress;
			if (onKeyAltPress2 != null)
			{
				onKeyAltPress2(KeyCode.RightAlt);
			}
		}
		if (Input.GetKeyUp(KeyCode.LeftAlt) || Input.GetKeyUp(KeyCode.RightAlt))
		{
			Action<KeyCode> onKeyAltRelease = this.OnKeyAltRelease;
			if (onKeyAltRelease != null)
			{
				onKeyAltRelease(KeyCode.LeftAlt);
			}
			Action<KeyCode> onKeyAltRelease2 = this.OnKeyAltRelease;
			if (onKeyAltRelease2 == null)
			{
				return;
			}
			onKeyAltRelease2(KeyCode.RightAlt);
		}
	}

	// Token: 0x060015FF RID: 5631 RVA: 0x000BFAB0 File Offset: 0x000BDCB0
	[CompilerGenerated]
	public void eix(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyAltPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyAltPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001600 RID: 5632 RVA: 0x000BFAE5 File Offset: 0x000BDCE5
	public void emn()
	{
		this.kgo = false;
	}

	// Token: 0x06001601 RID: 5633 RVA: 0x000BF225 File Offset: 0x000BD425
	public void jzq()
	{
		this.kgo = true;
	}

	// Token: 0x14000025 RID: 37
	// (add) Token: 0x06001665 RID: 5733 RVA: 0x000C11F0 File Offset: 0x000BF3F0
	// (remove) Token: 0x06001602 RID: 5634 RVA: 0x000BFAF0 File Offset: 0x000BDCF0
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<KeyCode> OnKeyAltRelease;

	// Token: 0x06001603 RID: 5635 RVA: 0x000BFB28 File Offset: 0x000BDD28
	[CompilerGenerated]
	public void ear(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyAltRelease;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyAltRelease, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001605 RID: 5637 RVA: 0x000BFB98 File Offset: 0x000BDD98
	[CompilerGenerated]
	public void kpn(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyDPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyDPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001606 RID: 5638 RVA: 0x000BFBD0 File Offset: 0x000BDDD0
	[CompilerGenerated]
	public void lha(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF6Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF6Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001607 RID: 5639 RVA: 0x000BFC08 File Offset: 0x000BDE08
	[CompilerGenerated]
	public void cox(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyEscPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyEscPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001609 RID: 5641 RVA: 0x000BFC78 File Offset: 0x000BDE78
	[CompilerGenerated]
	public void laz(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnRightMouseBuildDown;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnRightMouseBuildDown, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600160B RID: 5643 RVA: 0x000BFCBC File Offset: 0x000BDEBC
	[CompilerGenerated]
	public void jju(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnRightMouseSceneDown;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnRightMouseSceneDown, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600160C RID: 5644 RVA: 0x000BFCF4 File Offset: 0x000BDEF4
	[CompilerGenerated]
	public void jgr(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnBuildMouseEnter;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnBuildMouseEnter, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x14000019 RID: 25
	// (add) Token: 0x06001618 RID: 5656 RVA: 0x000BFF5C File Offset: 0x000BE15C
	// (remove) Token: 0x0600160D RID: 5645 RVA: 0x000BFD2C File Offset: 0x000BDF2C
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<KeyCode> OnKeyEscPress;

	// Token: 0x0600160E RID: 5646 RVA: 0x000BFD64 File Offset: 0x000BDF64
	[CompilerGenerated]
	public void cup(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnMouseSceneMove;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnMouseSceneMove, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600160F RID: 5647 RVA: 0x000BFD9C File Offset: 0x000BDF9C
	[CompilerGenerated]
	public void iou(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF12Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF12Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001610 RID: 5648 RVA: 0x000BFDD4 File Offset: 0x000BDFD4
	[CompilerGenerated]
	public void nzk(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnLeftMouseBuildUp;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnLeftMouseBuildUp, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001611 RID: 5649 RVA: 0x000BFE0C File Offset: 0x000BE00C
	[CompilerGenerated]
	public void fbp(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF6Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF6Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001612 RID: 5650 RVA: 0x000BFAE5 File Offset: 0x000BDCE5
	public void cnq()
	{
		this.kgo = false;
	}

	// Token: 0x06001613 RID: 5651 RVA: 0x000BFE44 File Offset: 0x000BE044
	[CompilerGenerated]
	public void fgk(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyEscPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyEscPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001614 RID: 5652 RVA: 0x000BFE7C File Offset: 0x000BE07C
	[CompilerGenerated]
	public void hgu(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnLeftMouseBuildClick;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnLeftMouseBuildClick, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x14000016 RID: 22
	// (add) Token: 0x0600164A RID: 5706 RVA: 0x000C0BF0 File Offset: 0x000BEDF0
	// (remove) Token: 0x06001617 RID: 5655 RVA: 0x000BFF24 File Offset: 0x000BE124
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<Vector3> OnRightMouseBuildDown;

	// Token: 0x14000023 RID: 35
	// (add) Token: 0x06001619 RID: 5657 RVA: 0x000BFF94 File Offset: 0x000BE194
	// (remove) Token: 0x0600164C RID: 5708 RVA: 0x000C0C60 File Offset: 0x000BEE60
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<KeyCode> OnKeyEPress;

	// Token: 0x0600161A RID: 5658 RVA: 0x000BFFCC File Offset: 0x000BE1CC
	[CompilerGenerated]
	public void gva(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyDPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyDPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600161B RID: 5659 RVA: 0x000C0004 File Offset: 0x000BE204
	[CompilerGenerated]
	public void dup(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyEPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyEPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600161C RID: 5660 RVA: 0x000C003C File Offset: 0x000BE23C
	[CompilerGenerated]
	public void icq(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnLeftMouseBuildUp;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnLeftMouseBuildUp, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600161D RID: 5661 RVA: 0x000BF6FD File Offset: 0x000BD8FD
	public void cnl(du a)
	{
		this.kgu = a;
	}

	// Token: 0x0600161E RID: 5662 RVA: 0x000C0074 File Offset: 0x000BE274
	[CompilerGenerated]
	public void fdp(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyAltPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyAltPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600161F RID: 5663 RVA: 0x000C00AC File Offset: 0x000BE2AC
	[CompilerGenerated]
	public void bsx(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnMouseEnter;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnMouseEnter, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001620 RID: 5664 RVA: 0x000C00E4 File Offset: 0x000BE2E4
	[CompilerGenerated]
	public void mwn(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnLeftMouseSceneUp;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnLeftMouseSceneUp, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001621 RID: 5665 RVA: 0x000C011C File Offset: 0x000BE31C
	[CompilerGenerated]
	public void joz(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnLeftMouseSceneUp;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnLeftMouseSceneUp, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001622 RID: 5666 RVA: 0x000C0154 File Offset: 0x000BE354
	[CompilerGenerated]
	public void gbi(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnRightMouseBuildDown;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnRightMouseBuildDown, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001623 RID: 5667 RVA: 0x000C018C File Offset: 0x000BE38C
	[CompilerGenerated]
	public void nte(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnRightMouseBuildDown;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnRightMouseBuildDown, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001624 RID: 5668 RVA: 0x000C01C4 File Offset: 0x000BE3C4
	[CompilerGenerated]
	public void gtc(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnLeftMouseBuildDrag;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnLeftMouseBuildDrag, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001625 RID: 5669 RVA: 0x000C01FC File Offset: 0x000BE3FC
	[CompilerGenerated]
	public void mpl(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF1Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF1Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x14000017 RID: 23
	// (add) Token: 0x06001626 RID: 5670 RVA: 0x000C0234 File Offset: 0x000BE434
	// (remove) Token: 0x06001673 RID: 5747 RVA: 0x000C1490 File Offset: 0x000BF690
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<Vector3> OnMouseEnter;

	// Token: 0x06001627 RID: 5671 RVA: 0x000C026C File Offset: 0x000BE46C
	[CompilerGenerated]
	public void now(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF1Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF1Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001628 RID: 5672 RVA: 0x000C02A4 File Offset: 0x000BE4A4
	[CompilerGenerated]
	public void ezm(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnMiddleMouseSceneDrag;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnMiddleMouseSceneDrag, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001629 RID: 5673 RVA: 0x000C02DC File Offset: 0x000BE4DC
	private void cnn()
	{
		Action<Vector3> onMouseEnter = this.OnMouseEnter;
		if (onMouseEnter != null)
		{
			onMouseEnter(Input.mousePosition);
		}
		if (Input.GetMouseButtonDown(0))
		{
			Action<Vector3> onLeftMouseSceneDown = this.OnLeftMouseSceneDown;
			if (onLeftMouseSceneDown != null)
			{
				onLeftMouseSceneDown(Input.mousePosition);
			}
		}
		if (Input.GetMouseButtonUp(0))
		{
			Action<Vector3> onLeftMouseSceneUp = this.OnLeftMouseSceneUp;
			if (onLeftMouseSceneUp != null)
			{
				onLeftMouseSceneUp(Input.mousePosition);
			}
		}
		if (Input.GetMouseButtonDown(1))
		{
			Action<Vector3> onRightMouseSceneDown = this.OnRightMouseSceneDown;
			if (onRightMouseSceneDown != null)
			{
				onRightMouseSceneDown(Input.mousePosition);
			}
			this.kgs = true;
			this.kgq = Input.mousePosition;
			this.kgp = this.kgq;
		}
		if (this.kgs && Input.GetMouseButton(1))
		{
			this.kgq = Input.mousePosition;
			this.kgr = this.kgq - this.kgp;
			Action<Vector3> onMiddleMouseSceneDrag = this.OnMiddleMouseSceneDrag;
			if (onMiddleMouseSceneDrag != null)
			{
				onMiddleMouseSceneDrag(this.kgr);
			}
			this.kgp = this.kgq;
		}
		if (Input.GetMouseButtonUp(1))
		{
			this.kgs = false;
			Action<Vector3> onRightMouseSceneUp = this.OnRightMouseSceneUp;
			if (onRightMouseSceneUp == null)
			{
				return;
			}
			onRightMouseSceneUp(Input.mousePosition);
		}
	}

	// Token: 0x0600162A RID: 5674 RVA: 0x000C03F0 File Offset: 0x000BE5F0
	private void elg()
	{
		Action<Vector3> onBuildMouseEnter = this.OnBuildMouseEnter;
		if (onBuildMouseEnter != null)
		{
			onBuildMouseEnter(Input.mousePosition);
		}
		if (!Input.GetMouseButtonDown(0) && !Input.GetMouseButtonDown(1) && !Input.GetMouseButtonDown(2) && !Input.GetMouseButton(0) && !Input.GetMouseButton(1) && !Input.GetMouseButton(2))
		{
			Action<Vector3> onMouseSceneMove = this.OnMouseSceneMove;
			if (onMouseSceneMove != null)
			{
				onMouseSceneMove(Input.mousePosition);
			}
		}
		if (Input.GetMouseButtonDown(0))
		{
			this.kgt = true;
			Action<Vector3> onLeftMouseBuildClick = this.OnLeftMouseBuildClick;
			if (onLeftMouseBuildClick != null)
			{
				onLeftMouseBuildClick(Input.mousePosition);
			}
		}
		if (Input.GetMouseButton(0) && this.kgt)
		{
			Action<Vector3> onLeftMouseBuildDrag = this.OnLeftMouseBuildDrag;
			if (onLeftMouseBuildDrag != null)
			{
				onLeftMouseBuildDrag(Input.mousePosition);
			}
		}
		if (Input.GetMouseButtonUp(0))
		{
			this.kgt = false;
			Action<Vector3> onLeftMouseBuildUp = this.OnLeftMouseBuildUp;
			if (onLeftMouseBuildUp != null)
			{
				onLeftMouseBuildUp(Input.mousePosition);
			}
		}
		if (Input.GetMouseButtonDown(1))
		{
			Action<Vector3> onRightMouseBuildDown = this.OnRightMouseBuildDown;
			if (onRightMouseBuildDown == null)
			{
				return;
			}
			onRightMouseBuildDown(Input.mousePosition);
		}
	}

	// Token: 0x0600162B RID: 5675 RVA: 0x000C04E8 File Offset: 0x000BE6E8
	[CompilerGenerated]
	public void ckt(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF6Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF6Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600162C RID: 5676 RVA: 0x000C0520 File Offset: 0x000BE720
	[CompilerGenerated]
	public void kgr(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnRightMouseBuildDown;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnRightMouseBuildDown, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600162D RID: 5677 RVA: 0x000C0558 File Offset: 0x000BE758
	[CompilerGenerated]
	public void enw(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnRightMouseBuildDown;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnRightMouseBuildDown, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600162E RID: 5678 RVA: 0x000C0590 File Offset: 0x000BE790
	[CompilerGenerated]
	public void kln(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyDPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyDPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600162F RID: 5679 RVA: 0x000C05C8 File Offset: 0x000BE7C8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (!this.kgo)
		{
			return;
		}
		if (this.kgu == du.SceneMode)
		{
			this.cnn();
			MainController.kfg.buildMoveScene.cex();
		}
		if (this.kgu == du.BuildMode)
		{
			this.cno();
			MainController.kfg.buildMoveScene.cew();
		}
		this.cnm();
	}

	// Token: 0x06001632 RID: 5682 RVA: 0x000C0690 File Offset: 0x000BE890
	[CompilerGenerated]
	public void jdw(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF5Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF5Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001633 RID: 5683 RVA: 0x000C06C8 File Offset: 0x000BE8C8
	[CompilerGenerated]
	public void nyt(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnLeftMouseBuildDrag;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnLeftMouseBuildDrag, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001634 RID: 5684 RVA: 0x000C0700 File Offset: 0x000BE900
	[CompilerGenerated]
	public void bon(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnMouseEnter;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnMouseEnter, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001635 RID: 5685 RVA: 0x000C0738 File Offset: 0x000BE938
	[CompilerGenerated]
	public void lse(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyDPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyDPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001636 RID: 5686 RVA: 0x000C0770 File Offset: 0x000BE970
	[CompilerGenerated]
	public void cpu(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyDPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyDPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001637 RID: 5687 RVA: 0x000C07A8 File Offset: 0x000BE9A8
	[CompilerGenerated]
	public void dwa(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF3Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF3Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001638 RID: 5688 RVA: 0x000C07E0 File Offset: 0x000BE9E0
	[CompilerGenerated]
	public void nuf(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF3Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF3Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001639 RID: 5689 RVA: 0x000C0818 File Offset: 0x000BEA18
	[CompilerGenerated]
	public void nom(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyDPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyDPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600163A RID: 5690 RVA: 0x000C0850 File Offset: 0x000BEA50
	[CompilerGenerated]
	public void lrk(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyDPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyDPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600163C RID: 5692 RVA: 0x000C08C0 File Offset: 0x000BEAC0
	[CompilerGenerated]
	public void bhs(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnMouseEnter;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnMouseEnter, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600163D RID: 5693 RVA: 0x000C08F8 File Offset: 0x000BEAF8
	[CompilerGenerated]
	public void iiw(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnLeftMouseBuildClick;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnLeftMouseBuildClick, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600163E RID: 5694 RVA: 0x000C0930 File Offset: 0x000BEB30
	[CompilerGenerated]
	public void okn(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyAltPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyAltPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600163F RID: 5695 RVA: 0x000C0968 File Offset: 0x000BEB68
	[CompilerGenerated]
	public void mqc(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnLeftMouseSceneUp;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnLeftMouseSceneUp, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001640 RID: 5696 RVA: 0x000C09A0 File Offset: 0x000BEBA0
	[CompilerGenerated]
	public void iaw(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnBuildMouseEnter;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnBuildMouseEnter, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001641 RID: 5697 RVA: 0x000C09D8 File Offset: 0x000BEBD8
	[CompilerGenerated]
	public void hve(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnMouseSceneMove;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnMouseSceneMove, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001644 RID: 5700 RVA: 0x000C0A80 File Offset: 0x000BEC80
	private void etj()
	{
		if (!this.kgo)
		{
			return;
		}
		if (this.kgu == du.SceneMode)
		{
			this.cnn();
			MainController.kfg.buildMoveScene.cex();
		}
		if (this.kgu == du.BuildMode)
		{
			this.cno();
			MainController.kfg.buildMoveScene.cew();
		}
		this.cnm();
	}

	// Token: 0x06001645 RID: 5701 RVA: 0x000C0AD8 File Offset: 0x000BECD8
	[CompilerGenerated]
	public void hul(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyDPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyDPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001646 RID: 5702 RVA: 0x000C0B10 File Offset: 0x000BED10
	[CompilerGenerated]
	public void bcc(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnMouseEnter;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnMouseEnter, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001647 RID: 5703 RVA: 0x000C0B48 File Offset: 0x000BED48
	[CompilerGenerated]
	public void nnd(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnMouseSceneMove;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnMouseSceneMove, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001648 RID: 5704 RVA: 0x000C0B80 File Offset: 0x000BED80
	[CompilerGenerated]
	public void lqi(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnRightMouseSceneDown;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnRightMouseSceneDown, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001649 RID: 5705 RVA: 0x000C0BB8 File Offset: 0x000BEDB8
	[CompilerGenerated]
	public void euk(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF6Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF6Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600164B RID: 5707 RVA: 0x000C0C28 File Offset: 0x000BEE28
	[CompilerGenerated]
	public void ign(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnLeftMouseBuildUp;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnLeftMouseBuildUp, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600164D RID: 5709 RVA: 0x000C0C98 File Offset: 0x000BEE98
	[CompilerGenerated]
	public void nbh(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF1Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF1Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600164E RID: 5710 RVA: 0x000C0CD0 File Offset: 0x000BEED0
	[CompilerGenerated]
	public void jkh(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnLeftMouseSceneDown;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnLeftMouseSceneDown, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600164F RID: 5711 RVA: 0x000C0D08 File Offset: 0x000BEF08
	[CompilerGenerated]
	public void fbo(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF2Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF2Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001650 RID: 5712 RVA: 0x000C0D40 File Offset: 0x000BEF40
	[CompilerGenerated]
	public void hhl(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF2Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF2Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001651 RID: 5713 RVA: 0x000C0D78 File Offset: 0x000BEF78
	[CompilerGenerated]
	public void kxc(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyEPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyEPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x14000015 RID: 21
	// (add) Token: 0x0600167F RID: 5759 RVA: 0x000C1A6C File Offset: 0x000BFC6C
	// (remove) Token: 0x06001652 RID: 5714 RVA: 0x000C0DB0 File Offset: 0x000BEFB0
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<Vector3> OnRightMouseSceneUp;

	// Token: 0x06001653 RID: 5715 RVA: 0x000C0DE8 File Offset: 0x000BEFE8
	[CompilerGenerated]
	public void eqy(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyAltRelease;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyAltRelease, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001654 RID: 5716 RVA: 0x000BFAE5 File Offset: 0x000BDCE5
	public void bev()
	{
		this.kgo = false;
	}

	// Token: 0x1400000D RID: 13
	// (add) Token: 0x06001672 RID: 5746 RVA: 0x000C1458 File Offset: 0x000BF658
	// (remove) Token: 0x06001656 RID: 5718 RVA: 0x000C0E58 File Offset: 0x000BF058
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<Vector3> OnMouseSceneMove;

	// Token: 0x06001657 RID: 5719 RVA: 0x000C0E90 File Offset: 0x000BF090
	[CompilerGenerated]
	public void cyc(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyAltPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyAltPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001658 RID: 5720 RVA: 0x000C0EC8 File Offset: 0x000BF0C8
	[CompilerGenerated]
	public void mvt(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnLeftMouseBuildDrag;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnLeftMouseBuildDrag, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001659 RID: 5721 RVA: 0x000C0F00 File Offset: 0x000BF100
	[CompilerGenerated]
	public void ewi(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF6Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF6Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600165A RID: 5722 RVA: 0x000C0F38 File Offset: 0x000BF138
	[CompilerGenerated]
	public void cur(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF6Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF6Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600165B RID: 5723 RVA: 0x000C0F70 File Offset: 0x000BF170
	[CompilerGenerated]
	public void ihy(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF6Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF6Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600165C RID: 5724 RVA: 0x000C0FA8 File Offset: 0x000BF1A8
	[CompilerGenerated]
	public void gkx(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnLeftMouseSceneUp;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnLeftMouseSceneUp, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600165D RID: 5725 RVA: 0x000BFAE5 File Offset: 0x000BDCE5
	public void w()
	{
		this.kgo = false;
	}

	// Token: 0x0600165E RID: 5726 RVA: 0x000C0FE0 File Offset: 0x000BF1E0
	[CompilerGenerated]
	public void gij(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF5Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF5Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600165F RID: 5727 RVA: 0x000C1018 File Offset: 0x000BF218
	[CompilerGenerated]
	public void cbu(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF2Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF2Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001660 RID: 5728 RVA: 0x000C1050 File Offset: 0x000BF250
	[CompilerGenerated]
	public void gsi(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyEPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyEPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001661 RID: 5729 RVA: 0x000C1088 File Offset: 0x000BF288
	[CompilerGenerated]
	public void fdt(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyAltPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyAltPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001662 RID: 5730 RVA: 0x000C10C0 File Offset: 0x000BF2C0
	private void cno()
	{
		Action<Vector3> onBuildMouseEnter = this.OnBuildMouseEnter;
		if (onBuildMouseEnter != null)
		{
			onBuildMouseEnter(Input.mousePosition);
		}
		if (!Input.GetMouseButtonDown(0) && !Input.GetMouseButtonDown(1) && !Input.GetMouseButtonDown(2) && !Input.GetMouseButton(0) && !Input.GetMouseButton(1) && !Input.GetMouseButton(2))
		{
			Action<Vector3> onMouseSceneMove = this.OnMouseSceneMove;
			if (onMouseSceneMove != null)
			{
				onMouseSceneMove(Input.mousePosition);
			}
		}
		if (Input.GetMouseButtonDown(0))
		{
			this.kgt = true;
			Action<Vector3> onLeftMouseBuildClick = this.OnLeftMouseBuildClick;
			if (onLeftMouseBuildClick != null)
			{
				onLeftMouseBuildClick(Input.mousePosition);
			}
		}
		if (Input.GetMouseButton(0) && this.kgt)
		{
			Action<Vector3> onLeftMouseBuildDrag = this.OnLeftMouseBuildDrag;
			if (onLeftMouseBuildDrag != null)
			{
				onLeftMouseBuildDrag(Input.mousePosition);
			}
		}
		if (Input.GetMouseButtonUp(0))
		{
			this.kgt = false;
			Action<Vector3> onLeftMouseBuildUp = this.OnLeftMouseBuildUp;
			if (onLeftMouseBuildUp != null)
			{
				onLeftMouseBuildUp(Input.mousePosition);
			}
		}
		if (Input.GetMouseButtonDown(1))
		{
			Action<Vector3> onRightMouseBuildDown = this.OnRightMouseBuildDown;
			if (onRightMouseBuildDown == null)
			{
				return;
			}
			onRightMouseBuildDown(Input.mousePosition);
		}
	}

	// Token: 0x06001663 RID: 5731 RVA: 0x000C11B8 File Offset: 0x000BF3B8
	[CompilerGenerated]
	public void dpa(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnMouseEnter;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnMouseEnter, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001664 RID: 5732 RVA: 0x000BF225 File Offset: 0x000BD425
	public void cnp()
	{
		this.kgo = true;
	}

	// Token: 0x06001666 RID: 5734 RVA: 0x000C1228 File Offset: 0x000BF428
	[CompilerGenerated]
	public void jom(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyAltPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyAltPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001667 RID: 5735 RVA: 0x000C1260 File Offset: 0x000BF460
	[CompilerGenerated]
	public void mks(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF2Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF2Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001669 RID: 5737 RVA: 0x000C12D0 File Offset: 0x000BF4D0
	[CompilerGenerated]
	public void mpc(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnLeftMouseSceneDown;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnLeftMouseSceneDown, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600166A RID: 5738 RVA: 0x000C1308 File Offset: 0x000BF508
	[CompilerGenerated]
	public void lyq(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnLeftMouseBuildDrag;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnLeftMouseBuildDrag, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600166C RID: 5740 RVA: 0x000C1378 File Offset: 0x000BF578
	[CompilerGenerated]
	public void nay(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnBuildMouseEnter;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnBuildMouseEnter, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600166D RID: 5741 RVA: 0x000BFAE5 File Offset: 0x000BDCE5
	public void cpn()
	{
		this.kgo = false;
	}

	// Token: 0x14000012 RID: 18
	// (add) Token: 0x0600166E RID: 5742 RVA: 0x000C13B0 File Offset: 0x000BF5B0
	// (remove) Token: 0x06001678 RID: 5752 RVA: 0x000C1744 File Offset: 0x000BF944
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action<Vector3> OnLeftMouseBuildUp;

	// Token: 0x0600166F RID: 5743 RVA: 0x000C13E8 File Offset: 0x000BF5E8
	[CompilerGenerated]
	public void muk(Action<Vector3> value)
	{
		Action<Vector3> action = this.OnLeftMouseSceneUp;
		Action<Vector3> action2;
		do
		{
			action2 = action;
			Action<Vector3> action3 = (Action<Vector3>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<Vector3>>(ref this.OnLeftMouseSceneUp, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001670 RID: 5744 RVA: 0x000BF6FD File Offset: 0x000BD8FD
	public void kyp(du a)
	{
		this.kgu = a;
	}

	// Token: 0x06001671 RID: 5745 RVA: 0x000C1420 File Offset: 0x000BF620
	[CompilerGenerated]
	public void cuk(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyAltPress;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyAltPress, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001674 RID: 5748 RVA: 0x000C14C8 File Offset: 0x000BF6C8
	private void cfw()
	{
		Action<Vector3> onMouseEnter = this.OnMouseEnter;
		if (onMouseEnter != null)
		{
			onMouseEnter(Input.mousePosition);
		}
		if (Input.GetMouseButtonDown(0))
		{
			Action<Vector3> onLeftMouseSceneDown = this.OnLeftMouseSceneDown;
			if (onLeftMouseSceneDown != null)
			{
				onLeftMouseSceneDown(Input.mousePosition);
			}
		}
		if (Input.GetMouseButtonUp(0))
		{
			Action<Vector3> onLeftMouseSceneUp = this.OnLeftMouseSceneUp;
			if (onLeftMouseSceneUp != null)
			{
				onLeftMouseSceneUp(Input.mousePosition);
			}
		}
		if (Input.GetMouseButtonDown(1))
		{
			Action<Vector3> onRightMouseSceneDown = this.OnRightMouseSceneDown;
			if (onRightMouseSceneDown != null)
			{
				onRightMouseSceneDown(Input.mousePosition);
			}
			this.kgs = true;
			this.kgq = Input.mousePosition;
			this.kgp = this.kgq;
		}
		if (this.kgs && Input.GetMouseButton(1))
		{
			this.kgq = Input.mousePosition;
			this.kgr = this.kgq - this.kgp;
			Action<Vector3> onMiddleMouseSceneDrag = this.OnMiddleMouseSceneDrag;
			if (onMiddleMouseSceneDrag != null)
			{
				onMiddleMouseSceneDrag(this.kgr);
			}
			this.kgp = this.kgq;
		}
		if (Input.GetMouseButtonUp(1))
		{
			this.kgs = false;
			Action<Vector3> onRightMouseSceneUp = this.OnRightMouseSceneUp;
			if (onRightMouseSceneUp == null)
			{
				return;
			}
			onRightMouseSceneUp(Input.mousePosition);
		}
	}

	// Token: 0x06001675 RID: 5749 RVA: 0x000C15DC File Offset: 0x000BF7DC
	private void mzj()
	{
		Action<Vector3> onBuildMouseEnter = this.OnBuildMouseEnter;
		if (onBuildMouseEnter != null)
		{
			onBuildMouseEnter(Input.mousePosition);
		}
		if (!Input.GetMouseButtonDown(0) && !Input.GetMouseButtonDown(1) && !Input.GetMouseButtonDown(2) && !Input.GetMouseButton(0) && !Input.GetMouseButton(1) && !Input.GetMouseButton(2))
		{
			Action<Vector3> onMouseSceneMove = this.OnMouseSceneMove;
			if (onMouseSceneMove != null)
			{
				onMouseSceneMove(Input.mousePosition);
			}
		}
		if (Input.GetMouseButtonDown(0))
		{
			this.kgt = true;
			Action<Vector3> onLeftMouseBuildClick = this.OnLeftMouseBuildClick;
			if (onLeftMouseBuildClick != null)
			{
				onLeftMouseBuildClick(Input.mousePosition);
			}
		}
		if (Input.GetMouseButton(0) && this.kgt)
		{
			Action<Vector3> onLeftMouseBuildDrag = this.OnLeftMouseBuildDrag;
			if (onLeftMouseBuildDrag != null)
			{
				onLeftMouseBuildDrag(Input.mousePosition);
			}
		}
		if (Input.GetMouseButtonUp(0))
		{
			this.kgt = false;
			Action<Vector3> onLeftMouseBuildUp = this.OnLeftMouseBuildUp;
			if (onLeftMouseBuildUp != null)
			{
				onLeftMouseBuildUp(Input.mousePosition);
			}
		}
		if (Input.GetMouseButtonDown(1))
		{
			Action<Vector3> onRightMouseBuildDown = this.OnRightMouseBuildDown;
			if (onRightMouseBuildDown == null)
			{
				return;
			}
			onRightMouseBuildDown(Input.mousePosition);
		}
	}

	// Token: 0x06001677 RID: 5751 RVA: 0x000C170C File Offset: 0x000BF90C
	[CompilerGenerated]
	public void mzw(Action<KeyCode> value)
	{
		Action<KeyCode> action = this.OnKeyF6Press;
		Action<KeyCode> action2;
		do
		{
			action2 = action;
			Action<KeyCode> action3 = (Action<KeyCode>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<KeyCode>>(ref this.OnKeyF6Press, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600167A RID: 5754 RVA: 0x000C17B4 File Offset: 0x000BF9B4
	private void cza()
	{
		Action<Vector3> onBuildMouseEnter = this.OnBuildMouseEnter;
		if (onBuildMouseEnter != null)
		{
			onBuildMouseEnter(Input.mousePosition);
		}
		if (!Input.GetMouseButtonDown(0) && !Input.GetMouseButtonDown(1) && !Input.GetMouseButtonDown(2) && !Input.GetMouseButton(0) && !Input.GetMouseButton(1) && !Input.GetMouseButton(2))
		{
			Action<Vector3> onMouseSceneMove = this.OnMouseSceneMove;
			if (onMouseSceneMove != null)
			{
				onMouseSceneMove(Input.mousePosition);
			}
		}
		if (Input.GetMouseButtonDown(0))
		{
			this.kgt = true;
			Action<Vector3> onLeftMouseBuildClick = this.OnLeftMouseBuildClick;
			if (onLeftMouseBuildClick != null)
			{
				onLeftMouseBuildClick(Input.mousePosition);
			}
		}
		if (Input.GetMouseButton(0) && this.kgt)
		{
			Action<Vector3> onLeftMouseBuildDrag = this.OnLeftMouseBuildDrag;
			if (onLeftMouseBuildDrag != null)
			{
				onLeftMouseBuildDrag(Input.mousePosition);
			}
		}
		if (Input.GetMouseButtonUp(0))
		{
			this.kgt = false;
			Action<Vector3> onLeftMouseBuildUp = this.OnLeftMouseBuildUp;
			if (onLeftMouseBuildUp != null)
			{
				onLeftMouseBuildUp(Input.mousePosition);
			}
		}
		if (Input.GetMouseButtonDown(1))
		{
			Action<Vector3> onRightMouseBuildDown = this.OnRightMouseBuildDown;
			if (onRightMouseBuildDown == null)
			{
				return;
			}
			onRightMouseBuildDown(Input.mousePosition);
		}
	}

	// Token: 0x0600167B RID: 5755 RVA: 0x000C18AC File Offset: 0x000BFAAC
	private void hit()
	{
		Action<Vector3> onBuildMouseEnter = this.OnBuildMouseEnter;
		if (onBuildMouseEnter != null)
		{
			onBuildMouseEnter(Input.mousePosition);
		}
		if (!Input.GetMouseButtonDown(0) && !Input.GetMouseButtonDown(1) && !Input.GetMouseButtonDown(2) && !Input.GetMouseButton(0) && !Input.GetMouseButton(1) && !Input.GetMouseButton(2))
		{
			Action<Vector3> onMouseSceneMove = this.OnMouseSceneMove;
			if (onMouseSceneMove != null)
			{
				onMouseSceneMove(Input.mousePosition);
			}
		}
		if (Input.GetMouseButtonDown(0))
		{
			this.kgt = true;
			Action<Vector3> onLeftMouseBuildClick = this.OnLeftMouseBuildClick;
			if (onLeftMouseBuildClick != null)
			{
				onLeftMouseBuildClick(Input.mousePosition);
			}
		}
		if (Input.GetMouseButton(0) && this.kgt)
		{
			Action<Vector3> onLeftMouseBuildDrag = this.OnLeftMouseBuildDrag;
			if (onLeftMouseBuildDrag != null)
			{
				onLeftMouseBuildDrag(Input.mousePosition);
			}
		}
		if (Input.GetMouseButtonUp(0))
		{
			this.kgt = false;
			Action<Vector3> onLeftMouseBuildUp = this.OnLeftMouseBuildUp;
			if (onLeftMouseBuildUp != null)
			{
				onLeftMouseBuildUp(Input.mousePosition);
			}
		}
		if (Input.GetMouseButtonDown(1))
		{
			Action<Vector3> onRightMouseBuildDown = this.OnRightMouseBuildDown;
			if (onRightMouseBuildDown == null)
			{
				return;
			}
			onRightMouseBuildDown(Input.mousePosition);
		}
	}

	// Token: 0x0600167C RID: 5756 RVA: 0x000C19A4 File Offset: 0x000BFBA4
	private void juu()
	{
		if (!this.kgo)
		{
			return;
		}
		if (this.kgu == du.SceneMode)
		{
			this.cnn();
			MainController.kfg.buildMoveScene.cex();
		}
		if (this.kgu == du.BuildMode)
		{
			this.cno();
			MainController.kfg.buildMoveScene.cew();
		}
		this.cnm();
	}

	// Token: 0x040006DB RID: 1755
	private bool kgo = true;

	// Token: 0x040006DC RID: 1756
	private Vector3 kgp;

	// Token: 0x040006DD RID: 1757
	private Vector3 kgq;

	// Token: 0x040006DE RID: 1758
	private Vector3 kgr;

	// Token: 0x040006DF RID: 1759
	private bool kgs;

	// Token: 0x040006E0 RID: 1760
	private bool kgt;

	// Token: 0x040006E1 RID: 1761
	private du kgu;
}
