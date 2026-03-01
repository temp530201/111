using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002A8 RID: 680
	[TaskDescription("Allows multiple action tasks to be added to a single node.")]
	[TaskIcon("{SkinColor}StackedActionIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class StackedAction : Action
	{
		// Token: 0x06003613 RID: 13843 RVA: 0x001996BC File Offset: 0x001978BC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnAwake()
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].GameObject = this.gameObject;
					this.actions[i].Transform = this.transform;
					this.actions[i].Owner = base.Owner;
					this.actions[i].OnAwake();
				}
			}
		}

		// Token: 0x06003614 RID: 13844 RVA: 0x00199738 File Offset: 0x00197938
		public virtual void fzj(Collision2D collision)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnCollisionExit2D(collision);
				}
			}
		}

		// Token: 0x06003615 RID: 13845 RVA: 0x0019977C File Offset: 0x0019797C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.actions == null)
			{
				return TaskStatus.Failure;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					TaskStatus taskStatus = this.actions[i].OnUpdate();
					if (this.comparisonType == StackedAction.ComparisonType.Sequence && taskStatus == TaskStatus.Failure)
					{
						return TaskStatus.Failure;
					}
					if (this.comparisonType == StackedAction.ComparisonType.Selector && taskStatus == TaskStatus.Success)
					{
						return TaskStatus.Success;
					}
				}
			}
			if (this.comparisonType != StackedAction.ComparisonType.Sequence)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003616 RID: 13846 RVA: 0x001997E8 File Offset: 0x001979E8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnDrawGizmos()
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnDrawGizmos();
				}
			}
		}

		// Token: 0x06003617 RID: 13847 RVA: 0x00199828 File Offset: 0x00197A28
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnTriggerEnter2D(Collider2D other)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnTriggerEnter2D(other);
				}
			}
		}

		// Token: 0x06003618 RID: 13848 RVA: 0x0019986C File Offset: 0x00197A6C
		public virtual void enn(Collider other)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnTriggerEnter(other);
				}
			}
		}

		// Token: 0x06003619 RID: 13849 RVA: 0x001998B0 File Offset: 0x00197AB0
		public virtual void nqv()
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnLateUpdate();
				}
			}
		}

		// Token: 0x0600361A RID: 13850 RVA: 0x001998F0 File Offset: 0x00197AF0
		public virtual void fji(Collider2D other)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnTriggerExit2D(other);
				}
			}
		}

		// Token: 0x0600361B RID: 13851 RVA: 0x00199934 File Offset: 0x00197B34
		public virtual void etw(Collision2D collision)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnCollisionExit2D(collision);
				}
			}
		}

		// Token: 0x0600361C RID: 13852 RVA: 0x00199978 File Offset: 0x00197B78
		public virtual string jpj()
		{
			if (this.actions == null || !this.graphLabel)
			{
				return string.Empty;
			}
			string text = string.Empty;
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					if (!string.IsNullOrEmpty(text))
					{
						text += a.xnj();
					}
					text += this.actions[i].GetType().Name;
				}
			}
			return text;
		}

		// Token: 0x0600361D RID: 13853 RVA: 0x001999EC File Offset: 0x00197BEC
		public virtual void imf(Collider other)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnTriggerExit(other);
				}
			}
		}

		// Token: 0x0600361E RID: 13854 RVA: 0x00199A30 File Offset: 0x00197C30
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnTriggerExit(Collider other)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnTriggerExit(other);
				}
			}
		}

		// Token: 0x0600361F RID: 13855 RVA: 0x00199A74 File Offset: 0x00197C74
		public virtual void dxo(Collision collision)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnCollisionEnter(collision);
				}
			}
		}

		// Token: 0x06003621 RID: 13857 RVA: 0x00199AB8 File Offset: 0x00197CB8
		public virtual TaskStatus mpu()
		{
			if (this.actions == null)
			{
				return TaskStatus.Failure;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					TaskStatus taskStatus = this.actions[i].OnUpdate();
					if (this.comparisonType == StackedAction.ComparisonType.Sequence && taskStatus == TaskStatus.Failure)
					{
						return TaskStatus.Failure;
					}
					if (this.comparisonType == StackedAction.ComparisonType.Selector && taskStatus == TaskStatus.Success)
					{
						return TaskStatus.Success;
					}
				}
			}
			if (this.comparisonType != StackedAction.ComparisonType.Sequence)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003622 RID: 13858 RVA: 0x00199B24 File Offset: 0x00197D24
		public virtual void eja()
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnDrawGizmos();
				}
			}
		}

		// Token: 0x06003623 RID: 13859 RVA: 0x00199B64 File Offset: 0x00197D64
		public virtual void mvi(Collision2D collision)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnCollisionExit2D(collision);
				}
			}
		}

		// Token: 0x06003624 RID: 13860 RVA: 0x00199BA8 File Offset: 0x00197DA8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnCollisionExit2D(Collision2D collision)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnCollisionExit2D(collision);
				}
			}
		}

		// Token: 0x06003625 RID: 13861 RVA: 0x00199BEC File Offset: 0x00197DEC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnLateUpdate()
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnLateUpdate();
				}
			}
		}

		// Token: 0x06003626 RID: 13862 RVA: 0x00199C2C File Offset: 0x00197E2C
		public virtual void mym()
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnStart();
				}
			}
		}

		// Token: 0x06003627 RID: 13863 RVA: 0x00199C6C File Offset: 0x00197E6C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnCollisionExit(Collision collision)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnCollisionExit(collision);
				}
			}
		}

		// Token: 0x06003628 RID: 13864 RVA: 0x00199CB0 File Offset: 0x00197EB0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnFixedUpdate()
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnFixedUpdate();
				}
			}
		}

		// Token: 0x06003629 RID: 13865 RVA: 0x00199CF0 File Offset: 0x00197EF0
		public virtual TaskStatus muh()
		{
			if (this.actions == null)
			{
				return TaskStatus.Failure;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					TaskStatus taskStatus = this.actions[i].OnUpdate();
					if (this.comparisonType == StackedAction.ComparisonType.Sequence && taskStatus == TaskStatus.Failure)
					{
						return TaskStatus.Failure;
					}
					if (this.comparisonType == StackedAction.ComparisonType.Selector && taskStatus == TaskStatus.Success)
					{
						return TaskStatus.Success;
					}
				}
			}
			if (this.comparisonType != StackedAction.ComparisonType.Sequence)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600362A RID: 13866 RVA: 0x00199D5C File Offset: 0x00197F5C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnEnd();
				}
			}
		}

		// Token: 0x0600362B RID: 13867 RVA: 0x00199D9C File Offset: 0x00197F9C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnCollisionEnter2D(Collision2D collision)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnCollisionEnter2D(collision);
				}
			}
		}

		// Token: 0x0600362C RID: 13868 RVA: 0x00199DE0 File Offset: 0x00197FE0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override string OnDrawNodeText()
		{
			if (this.actions == null || !this.graphLabel)
			{
				return string.Empty;
			}
			string text = string.Empty;
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					if (!string.IsNullOrEmpty(text))
					{
						text += a.hvq();
					}
					text += this.actions[i].GetType().Name;
				}
			}
			return text;
		}

		// Token: 0x0600362D RID: 13869 RVA: 0x00199E54 File Offset: 0x00198054
		public virtual void fou()
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnReset();
				}
			}
		}

		// Token: 0x0600362E RID: 13870 RVA: 0x00199E94 File Offset: 0x00198094
		public virtual void epk()
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnLateUpdate();
				}
			}
		}

		// Token: 0x0600362F RID: 13871 RVA: 0x00199ED4 File Offset: 0x001980D4
		public virtual void ewq(Collider2D other)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnTriggerExit2D(other);
				}
			}
		}

		// Token: 0x06003630 RID: 13872 RVA: 0x00199F18 File Offset: 0x00198118
		public virtual void lfd()
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnFixedUpdate();
				}
			}
		}

		// Token: 0x06003631 RID: 13873 RVA: 0x00199F58 File Offset: 0x00198158
		public virtual void huz()
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnEnd();
				}
			}
		}

		// Token: 0x06003632 RID: 13874 RVA: 0x00199F98 File Offset: 0x00198198
		public virtual TaskStatus lgb()
		{
			if (this.actions == null)
			{
				return TaskStatus.Failure;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					TaskStatus taskStatus = this.actions[i].OnUpdate();
					if (this.comparisonType == StackedAction.ComparisonType.Sequence && taskStatus == TaskStatus.Failure)
					{
						return TaskStatus.Failure;
					}
					if (this.comparisonType == StackedAction.ComparisonType.Selector && taskStatus == TaskStatus.Success)
					{
						return TaskStatus.Success;
					}
				}
			}
			if (this.comparisonType != StackedAction.ComparisonType.Sequence)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003633 RID: 13875 RVA: 0x0019A004 File Offset: 0x00198204
		public virtual void iku()
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnReset();
				}
			}
		}

		// Token: 0x06003634 RID: 13876 RVA: 0x0019A044 File Offset: 0x00198244
		public virtual void kpe(Collider other)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnTriggerEnter(other);
				}
			}
		}

		// Token: 0x06003635 RID: 13877 RVA: 0x0019A088 File Offset: 0x00198288
		public virtual void ndy()
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnEnd();
				}
			}
		}

		// Token: 0x06003636 RID: 13878 RVA: 0x0019A0C8 File Offset: 0x001982C8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnTriggerEnter(Collider other)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnTriggerEnter(other);
				}
			}
		}

		// Token: 0x06003637 RID: 13879 RVA: 0x0019A10C File Offset: 0x0019830C
		public virtual void dff(Collider other)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnTriggerExit(other);
				}
			}
		}

		// Token: 0x06003638 RID: 13880 RVA: 0x0019A150 File Offset: 0x00198350
		public virtual TaskStatus ltu()
		{
			if (this.actions == null)
			{
				return TaskStatus.Failure;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					TaskStatus taskStatus = this.actions[i].OnUpdate();
					if (this.comparisonType == StackedAction.ComparisonType.Sequence && taskStatus == TaskStatus.Failure)
					{
						return TaskStatus.Failure;
					}
					if (this.comparisonType == StackedAction.ComparisonType.Selector && taskStatus == TaskStatus.Success)
					{
						return TaskStatus.Success;
					}
				}
			}
			if (this.comparisonType != StackedAction.ComparisonType.Sequence)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003639 RID: 13881 RVA: 0x0019A1BC File Offset: 0x001983BC
		public virtual void lnk()
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnReset();
				}
			}
		}

		// Token: 0x0600363A RID: 13882 RVA: 0x0019A1FC File Offset: 0x001983FC
		public virtual void fcg(Collision collision)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnCollisionExit(collision);
				}
			}
		}

		// Token: 0x0600363B RID: 13883 RVA: 0x0019A240 File Offset: 0x00198440
		public virtual void iiy()
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnLateUpdate();
				}
			}
		}

		// Token: 0x0600363C RID: 13884 RVA: 0x0019A280 File Offset: 0x00198480
		public virtual void ijo(Collision collision)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnCollisionEnter(collision);
				}
			}
		}

		// Token: 0x0600363D RID: 13885 RVA: 0x0019A2C4 File Offset: 0x001984C4
		public virtual void buy(Collision2D collision)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnCollisionEnter2D(collision);
				}
			}
		}

		// Token: 0x0600363E RID: 13886 RVA: 0x0019A308 File Offset: 0x00198508
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnCollisionEnter(Collision collision)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnCollisionEnter(collision);
				}
			}
		}

		// Token: 0x0600363F RID: 13887 RVA: 0x0019A34C File Offset: 0x0019854C
		public virtual void xo(Collision2D collision)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnCollisionEnter2D(collision);
				}
			}
		}

		// Token: 0x06003640 RID: 13888 RVA: 0x0019A390 File Offset: 0x00198590
		public virtual string ctq()
		{
			if (this.actions == null || !this.graphLabel)
			{
				return string.Empty;
			}
			string text = string.Empty;
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					if (!string.IsNullOrEmpty(text))
					{
						text += a.xnk();
					}
					text += this.actions[i].GetType().Name;
				}
			}
			return text;
		}

		// Token: 0x06003641 RID: 13889 RVA: 0x0019A404 File Offset: 0x00198604
		public virtual void ide(Collider2D other)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnTriggerEnter2D(other);
				}
			}
		}

		// Token: 0x06003642 RID: 13890 RVA: 0x0019A448 File Offset: 0x00198648
		public virtual void bns()
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnStart();
				}
			}
		}

		// Token: 0x06003643 RID: 13891 RVA: 0x0019A488 File Offset: 0x00198688
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnReset();
				}
			}
		}

		// Token: 0x06003644 RID: 13892 RVA: 0x0019A4C8 File Offset: 0x001986C8
		public virtual void ffi(Collider other)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnTriggerEnter(other);
				}
			}
		}

		// Token: 0x06003645 RID: 13893 RVA: 0x0019A50C File Offset: 0x0019870C
		public virtual void opg()
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnLateUpdate();
				}
			}
		}

		// Token: 0x06003646 RID: 13894 RVA: 0x0019A54C File Offset: 0x0019874C
		public virtual string jnl()
		{
			if (this.actions == null || !this.graphLabel)
			{
				return string.Empty;
			}
			string text = string.Empty;
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					if (!string.IsNullOrEmpty(text))
					{
						text += a.xnl();
					}
					text += this.actions[i].GetType().Name;
				}
			}
			return text;
		}

		// Token: 0x06003647 RID: 13895 RVA: 0x0019A5C0 File Offset: 0x001987C0
		public virtual void khd(Collider other)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnTriggerEnter(other);
				}
			}
		}

		// Token: 0x06003648 RID: 13896 RVA: 0x0019A604 File Offset: 0x00198804
		public virtual void cns()
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnStart();
				}
			}
		}

		// Token: 0x06003649 RID: 13897 RVA: 0x0019A644 File Offset: 0x00198844
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnTriggerExit2D(Collider2D other)
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnTriggerExit2D(other);
				}
			}
		}

		// Token: 0x0600364A RID: 13898 RVA: 0x0019A688 File Offset: 0x00198888
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			if (this.actions == null)
			{
				return;
			}
			for (int i = 0; i < this.actions.Length; i++)
			{
				if (this.actions[i] != null)
				{
					this.actions[i].OnStart();
				}
			}
		}

		// Token: 0x04000FD4 RID: 4052
		[InspectTask]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public Action[] actions;

		// Token: 0x04000FD5 RID: 4053
		[Tooltip("Specifies if the tasks should be traversed with an AND (Sequence) or an OR (Selector).")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public StackedAction.ComparisonType comparisonType;

		// Token: 0x04000FD6 RID: 4054
		[Tooltip("Should the tasks be labeled within the graph?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public bool graphLabel;

		// Token: 0x020002A9 RID: 681
		[NotObfuscatedCause("Class: Because of some type skipping settings.")]
		[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
		[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		public enum ComparisonType
		{
			// Token: 0x04000FD8 RID: 4056
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			Sequence,
			// Token: 0x04000FD9 RID: 4057
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			Selector
		}
	}
}
