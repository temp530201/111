using System;
using System.Runtime.CompilerServices;
using System.Threading;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x02000201 RID: 513
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class InfoMouseEvent : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler
{
	// Token: 0x06002A05 RID: 10757 RVA: 0x0014B6C3 File Offset: 0x001498C3
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public void OnPointerEnter(PointerEventData eventData)
	{
		this.nym = true;
	}

	// Token: 0x06002A06 RID: 10758 RVA: 0x0014B6CC File Offset: 0x001498CC
	public bool hkd()
	{
		return this.lce;
	}

	// Token: 0x06002A07 RID: 10759 RVA: 0x0014B6D4 File Offset: 0x001498D4
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public void OnPointerDown(PointerEventData eventData)
	{
		Action onPointerDownChanged = this.OnPointerDownChanged;
		if (onPointerDownChanged == null)
		{
			return;
		}
		onPointerDownChanged();
	}

	// Token: 0x06002A08 RID: 10760 RVA: 0x0014B6E8 File Offset: 0x001498E8
	[CompilerGenerated]
	public void hwx(Action value)
	{
		Action action = this.OnExitChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnExitChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x14000033 RID: 51
	// (add) Token: 0x06002A10 RID: 10768 RVA: 0x0014B818 File Offset: 0x00149A18
	// (remove) Token: 0x06002A09 RID: 10761 RVA: 0x0014B720 File Offset: 0x00149920
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action OnExitChanged;

	// Token: 0x06002A0A RID: 10762 RVA: 0x0014B6CC File Offset: 0x001498CC
	public bool ceb()
	{
		return this.lce;
	}

	// Token: 0x06002A0B RID: 10763 RVA: 0x0014B758 File Offset: 0x00149958
	[CompilerGenerated]
	public void ghx(Action value)
	{
		Action action = this.OnPointerUpChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnPointerUpChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x14000035 RID: 53
	// (add) Token: 0x06002A20 RID: 10784 RVA: 0x0014BAB8 File Offset: 0x00149CB8
	// (remove) Token: 0x06002A0C RID: 10764 RVA: 0x0014B790 File Offset: 0x00149990
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action OnPointerDownChanged;

	// Token: 0x06002A0D RID: 10765 RVA: 0x0014B7C5 File Offset: 0x001499C5
	public void oqs(PointerEventData eventData)
	{
		this.nym = false;
	}

	// Token: 0x14000036 RID: 54
	// (add) Token: 0x06002A12 RID: 10770 RVA: 0x0014B888 File Offset: 0x00149A88
	// (remove) Token: 0x06002A0E RID: 10766 RVA: 0x0014B7D0 File Offset: 0x001499D0
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action OnPointerUpChanged;

	// Token: 0x06002A0F RID: 10767 RVA: 0x0014B805 File Offset: 0x00149A05
	public void etk(PointerEventData eventData)
	{
		Action onPointerUpChanged = this.OnPointerUpChanged;
		if (onPointerUpChanged == null)
		{
			return;
		}
		onPointerUpChanged();
	}

	// Token: 0x14000032 RID: 50
	// (add) Token: 0x06002A24 RID: 10788 RVA: 0x0014BB60 File Offset: 0x00149D60
	// (remove) Token: 0x06002A11 RID: 10769 RVA: 0x0014B850 File Offset: 0x00149A50
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action OnEnterChanged;

	// Token: 0x06002A13 RID: 10771 RVA: 0x0014B8C0 File Offset: 0x00149AC0
	[CompilerGenerated]
	public void emr(Action value)
	{
		Action action = this.OnExitChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnExitChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06002A14 RID: 10772 RVA: 0x0014B8F5 File Offset: 0x00149AF5
	public void ss(bool a)
	{
		if (this.lce != a)
		{
			this.lce = a;
			if (this.lce)
			{
				Action onEnterChanged = this.OnEnterChanged;
				if (onEnterChanged == null)
				{
					return;
				}
				onEnterChanged();
				return;
			}
			else
			{
				Action onExitChanged = this.OnExitChanged;
				if (onExitChanged == null)
				{
					return;
				}
				onExitChanged();
			}
		}
	}

	// Token: 0x06002A15 RID: 10773 RVA: 0x0014B930 File Offset: 0x00149B30
	[CompilerGenerated]
	public void izk(Action value)
	{
		Action action = this.OnEnterChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnEnterChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06002A17 RID: 10775 RVA: 0x0014B968 File Offset: 0x00149B68
	[CompilerGenerated]
	public void llz(Action value)
	{
		Action action = this.OnExitChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnExitChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06002A18 RID: 10776 RVA: 0x0014B9A0 File Offset: 0x00149BA0
	[CompilerGenerated]
	public void foy(Action value)
	{
		Action action = this.OnEnterChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnEnterChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06002A19 RID: 10777 RVA: 0x0014B805 File Offset: 0x00149A05
	public void bua(PointerEventData eventData)
	{
		Action onPointerUpChanged = this.OnPointerUpChanged;
		if (onPointerUpChanged == null)
		{
			return;
		}
		onPointerUpChanged();
	}

	// Token: 0x06002A1A RID: 10778 RVA: 0x0014B9D8 File Offset: 0x00149BD8
	[CompilerGenerated]
	public void hfk(Action value)
	{
		Action action = this.OnPointerDownChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnPointerDownChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06002A1B RID: 10779 RVA: 0x0014BA10 File Offset: 0x00149C10
	[CompilerGenerated]
	public void etb(Action value)
	{
		Action action = this.OnExitChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnExitChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06002A1C RID: 10780 RVA: 0x0014BA48 File Offset: 0x00149C48
	[CompilerGenerated]
	public void fol(Action value)
	{
		Action action = this.OnExitChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnExitChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06002A1D RID: 10781 RVA: 0x0014BA80 File Offset: 0x00149C80
	[CompilerGenerated]
	public void olo(Action value)
	{
		Action action = this.OnRightClick;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnRightClick, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06002A1E RID: 10782 RVA: 0x0014B8F5 File Offset: 0x00149AF5
	public void lkf(bool a)
	{
		if (this.lce != a)
		{
			this.lce = a;
			if (this.lce)
			{
				Action onEnterChanged = this.OnEnterChanged;
				if (onEnterChanged == null)
				{
					return;
				}
				onEnterChanged();
				return;
			}
			else
			{
				Action onExitChanged = this.OnExitChanged;
				if (onExitChanged == null)
				{
					return;
				}
				onExitChanged();
			}
		}
	}

	// Token: 0x06002A1F RID: 10783 RVA: 0x0014B7C5 File Offset: 0x001499C5
	public void joi(PointerEventData eventData)
	{
		this.nym = false;
	}

	// Token: 0x06002A21 RID: 10785 RVA: 0x0014BAF0 File Offset: 0x00149CF0
	[CompilerGenerated]
	public void gak(Action value)
	{
		Action action = this.OnRightClick;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnRightClick, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06002A22 RID: 10786 RVA: 0x0014B6CC File Offset: 0x001498CC
	public bool hfo()
	{
		return this.lce;
	}

	// Token: 0x06002A23 RID: 10787 RVA: 0x0014BB28 File Offset: 0x00149D28
	[CompilerGenerated]
	public void fnl(Action value)
	{
		Action action = this.OnRightClick;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnRightClick, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06002A25 RID: 10789 RVA: 0x0014B6C3 File Offset: 0x001498C3
	public void yw(PointerEventData eventData)
	{
		this.nym = true;
	}

	// Token: 0x06002A26 RID: 10790 RVA: 0x0014BB95 File Offset: 0x00149D95
	public void lkk(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Right)
		{
			Action onRightClick = this.OnRightClick;
			if (onRightClick == null)
			{
				return;
			}
			onRightClick();
		}
	}

	// Token: 0x06002A27 RID: 10791 RVA: 0x0014BBB0 File Offset: 0x00149DB0
	[CompilerGenerated]
	public void kyp(Action value)
	{
		Action action = this.OnPointerUpChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnPointerUpChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06002A28 RID: 10792 RVA: 0x0014B6D4 File Offset: 0x001498D4
	public void eof(PointerEventData eventData)
	{
		Action onPointerDownChanged = this.OnPointerDownChanged;
		if (onPointerDownChanged == null)
		{
			return;
		}
		onPointerDownChanged();
	}

	// Token: 0x06002A29 RID: 10793 RVA: 0x0014B8F5 File Offset: 0x00149AF5
	public void kie(bool a)
	{
		if (this.lce != a)
		{
			this.lce = a;
			if (this.lce)
			{
				Action onEnterChanged = this.OnEnterChanged;
				if (onEnterChanged == null)
				{
					return;
				}
				onEnterChanged();
				return;
			}
			else
			{
				Action onExitChanged = this.OnExitChanged;
				if (onExitChanged == null)
				{
					return;
				}
				onExitChanged();
			}
		}
	}

	// Token: 0x06002A2A RID: 10794 RVA: 0x0014BBE8 File Offset: 0x00149DE8
	[CompilerGenerated]
	public void kuk(Action value)
	{
		Action action = this.OnPointerDownChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnPointerDownChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06002A2B RID: 10795 RVA: 0x0014B6C3 File Offset: 0x001498C3
	public void git(PointerEventData eventData)
	{
		this.nym = true;
	}

	// Token: 0x06002A2C RID: 10796 RVA: 0x0014BC20 File Offset: 0x00149E20
	[CompilerGenerated]
	public void lho(Action value)
	{
		Action action = this.OnPointerUpChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnPointerUpChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06002A2D RID: 10797 RVA: 0x0014BB95 File Offset: 0x00149D95
	public void hqr(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Right)
		{
			Action onRightClick = this.OnRightClick;
			if (onRightClick == null)
			{
				return;
			}
			onRightClick();
		}
	}

	// Token: 0x06002A2E RID: 10798 RVA: 0x0014B6D4 File Offset: 0x001498D4
	public void hg(PointerEventData eventData)
	{
		Action onPointerDownChanged = this.OnPointerDownChanged;
		if (onPointerDownChanged == null)
		{
			return;
		}
		onPointerDownChanged();
	}

	// Token: 0x06002A2F RID: 10799 RVA: 0x0014B7C5 File Offset: 0x001499C5
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public void OnPointerExit(PointerEventData eventData)
	{
		this.nym = false;
	}

	// Token: 0x06002A30 RID: 10800 RVA: 0x0014B6C3 File Offset: 0x001498C3
	public void dip(PointerEventData eventData)
	{
		this.nym = true;
	}

	// Token: 0x1700011D RID: 285
	// (get) Token: 0x06002A31 RID: 10801 RVA: 0x0014B6CC File Offset: 0x001498CC
	// (set) Token: 0x06002A39 RID: 10809 RVA: 0x0014B8F5 File Offset: 0x00149AF5
	public bool nym
	{
		get
		{
			return this.lce;
		}
		set
		{
			if (this.lce != value)
			{
				this.lce = value;
				if (this.lce)
				{
					Action onEnterChanged = this.OnEnterChanged;
					if (onEnterChanged == null)
					{
						return;
					}
					onEnterChanged();
					return;
				}
				else
				{
					Action onExitChanged = this.OnExitChanged;
					if (onExitChanged == null)
					{
						return;
					}
					onExitChanged();
				}
			}
		}
	}

	// Token: 0x06002A32 RID: 10802 RVA: 0x0014B805 File Offset: 0x00149A05
	public void iws(PointerEventData eventData)
	{
		Action onPointerUpChanged = this.OnPointerUpChanged;
		if (onPointerUpChanged == null)
		{
			return;
		}
		onPointerUpChanged();
	}

	// Token: 0x06002A33 RID: 10803 RVA: 0x0014BC58 File Offset: 0x00149E58
	[CompilerGenerated]
	public void jat(Action value)
	{
		Action action = this.OnRightClick;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnRightClick, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06002A34 RID: 10804 RVA: 0x0014BB95 File Offset: 0x00149D95
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Right)
		{
			Action onRightClick = this.OnRightClick;
			if (onRightClick == null)
			{
				return;
			}
			onRightClick();
		}
	}

	// Token: 0x06002A35 RID: 10805 RVA: 0x0014B8F5 File Offset: 0x00149AF5
	public void esg(bool a)
	{
		if (this.lce != a)
		{
			this.lce = a;
			if (this.lce)
			{
				Action onEnterChanged = this.OnEnterChanged;
				if (onEnterChanged == null)
				{
					return;
				}
				onEnterChanged();
				return;
			}
			else
			{
				Action onExitChanged = this.OnExitChanged;
				if (onExitChanged == null)
				{
					return;
				}
				onExitChanged();
			}
		}
	}

	// Token: 0x06002A36 RID: 10806 RVA: 0x0014BB95 File Offset: 0x00149D95
	public void dca(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Right)
		{
			Action onRightClick = this.OnRightClick;
			if (onRightClick == null)
			{
				return;
			}
			onRightClick();
		}
	}

	// Token: 0x06002A37 RID: 10807 RVA: 0x0014B6D4 File Offset: 0x001498D4
	public void fxd(PointerEventData eventData)
	{
		Action onPointerDownChanged = this.OnPointerDownChanged;
		if (onPointerDownChanged == null)
		{
			return;
		}
		onPointerDownChanged();
	}

	// Token: 0x14000034 RID: 52
	// (add) Token: 0x06002A3E RID: 10814 RVA: 0x0014BD38 File Offset: 0x00149F38
	// (remove) Token: 0x06002A38 RID: 10808 RVA: 0x0014BC90 File Offset: 0x00149E90
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action OnRightClick;

	// Token: 0x06002A3A RID: 10810 RVA: 0x0014B6D4 File Offset: 0x001498D4
	public void jdm(PointerEventData eventData)
	{
		Action onPointerDownChanged = this.OnPointerDownChanged;
		if (onPointerDownChanged == null)
		{
			return;
		}
		onPointerDownChanged();
	}

	// Token: 0x06002A3B RID: 10811 RVA: 0x0014BCC8 File Offset: 0x00149EC8
	[CompilerGenerated]
	public void moo(Action value)
	{
		Action action = this.OnRightClick;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnRightClick, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06002A3C RID: 10812 RVA: 0x0014B6C3 File Offset: 0x001498C3
	public void gua(PointerEventData eventData)
	{
		this.nym = true;
	}

	// Token: 0x06002A3D RID: 10813 RVA: 0x0014BD00 File Offset: 0x00149F00
	[CompilerGenerated]
	public void hpn(Action value)
	{
		Action action = this.OnExitChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnExitChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06002A3F RID: 10815 RVA: 0x0014B805 File Offset: 0x00149A05
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public void OnPointerUp(PointerEventData eventData)
	{
		Action onPointerUpChanged = this.OnPointerUpChanged;
		if (onPointerUpChanged == null)
		{
			return;
		}
		onPointerUpChanged();
	}

	// Token: 0x04000BE4 RID: 3044
	private bool lce;
}
