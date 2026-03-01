using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002C3 RID: 707
	[TaskDescription("Allows multiple conditional tasks to be added to a single node.")]
	[TaskIcon("{SkinColor}StackedConditionalIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class StackedConditional : Conditional
	{
		// Token: 0x060037FD RID: 14333 RVA: 0x0019DF14 File Offset: 0x0019C114
		public virtual void la(Collider other)
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnTriggerExit(other);
				}
			}
		}

		// Token: 0x060037FE RID: 14334 RVA: 0x0019DF58 File Offset: 0x0019C158
		public virtual void byd()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnFixedUpdate();
				}
			}
		}

		// Token: 0x060037FF RID: 14335 RVA: 0x0019DF98 File Offset: 0x0019C198
		public virtual void bqk(Collider2D other)
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnTriggerEnter2D(other);
				}
			}
		}

		// Token: 0x06003800 RID: 14336 RVA: 0x0019DFDC File Offset: 0x0019C1DC
		public virtual void cab()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].GameObject = this.gameObject;
					this.conditionals[i].Transform = this.transform;
					this.conditionals[i].Owner = base.Owner;
					this.conditionals[i].OnAwake();
				}
			}
		}

		// Token: 0x06003801 RID: 14337 RVA: 0x0019E058 File Offset: 0x0019C258
		public virtual void ixq()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnStart();
				}
			}
		}

		// Token: 0x06003802 RID: 14338 RVA: 0x0019E098 File Offset: 0x0019C298
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnEnd();
				}
			}
		}

		// Token: 0x06003803 RID: 14339 RVA: 0x0019E0D8 File Offset: 0x0019C2D8
		public virtual void mgo(Collision2D collision)
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnCollisionEnter2D(collision);
				}
			}
		}

		// Token: 0x06003804 RID: 14340 RVA: 0x0019E11C File Offset: 0x0019C31C
		public virtual void dpc()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnEnd();
				}
			}
		}

		// Token: 0x06003805 RID: 14341 RVA: 0x0019E15C File Offset: 0x0019C35C
		public virtual void hga()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnStart();
				}
			}
		}

		// Token: 0x06003806 RID: 14342 RVA: 0x0019E19C File Offset: 0x0019C39C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnTriggerExit2D(Collider2D other)
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnTriggerExit2D(other);
				}
			}
		}

		// Token: 0x06003807 RID: 14343 RVA: 0x0019E1E0 File Offset: 0x0019C3E0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnTriggerExit(Collider other)
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnTriggerExit(other);
				}
			}
		}

		// Token: 0x06003808 RID: 14344 RVA: 0x0019E224 File Offset: 0x0019C424
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnCollisionEnter2D(Collision2D collision)
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnCollisionEnter2D(collision);
				}
			}
		}

		// Token: 0x06003809 RID: 14345 RVA: 0x0019E268 File Offset: 0x0019C468
		public virtual void lln(Collider2D other)
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnTriggerEnter2D(other);
				}
			}
		}

		// Token: 0x0600380A RID: 14346 RVA: 0x0019E2AC File Offset: 0x0019C4AC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnCollisionExit2D(Collision2D collision)
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnCollisionExit2D(collision);
				}
			}
		}

		// Token: 0x0600380B RID: 14347 RVA: 0x0019E2F0 File Offset: 0x0019C4F0
		public virtual void njm()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnStart();
				}
			}
		}

		// Token: 0x0600380C RID: 14348 RVA: 0x0019E330 File Offset: 0x0019C530
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnTriggerEnter(Collider other)
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnTriggerEnter(other);
				}
			}
		}

		// Token: 0x0600380D RID: 14349 RVA: 0x0019E374 File Offset: 0x0019C574
		public virtual void dhh()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnEnd();
				}
			}
		}

		// Token: 0x0600380E RID: 14350 RVA: 0x0019E3B4 File Offset: 0x0019C5B4
		public virtual void dxd(Collider2D other)
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnTriggerExit2D(other);
				}
			}
		}

		// Token: 0x0600380F RID: 14351 RVA: 0x0019E3F8 File Offset: 0x0019C5F8
		public virtual void giw(Collision collision)
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnCollisionEnter(collision);
				}
			}
		}

		// Token: 0x06003810 RID: 14352 RVA: 0x0019E43C File Offset: 0x0019C63C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnAwake()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].GameObject = this.gameObject;
					this.conditionals[i].Transform = this.transform;
					this.conditionals[i].Owner = base.Owner;
					this.conditionals[i].OnAwake();
				}
			}
		}

		// Token: 0x06003811 RID: 14353 RVA: 0x0019E4B8 File Offset: 0x0019C6B8
		public virtual void iom()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnDrawGizmos();
				}
			}
		}

		// Token: 0x06003812 RID: 14354 RVA: 0x0019E4F8 File Offset: 0x0019C6F8
		public virtual void jy(Collider2D other)
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnTriggerEnter2D(other);
				}
			}
		}

		// Token: 0x06003813 RID: 14355 RVA: 0x0019E53C File Offset: 0x0019C73C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnStart();
				}
			}
		}

		// Token: 0x06003814 RID: 14356 RVA: 0x0019E57C File Offset: 0x0019C77C
		public virtual void xn()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnEnd();
				}
			}
		}

		// Token: 0x06003815 RID: 14357 RVA: 0x0019E5BC File Offset: 0x0019C7BC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnLateUpdate()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnLateUpdate();
				}
			}
		}

		// Token: 0x06003816 RID: 14358 RVA: 0x0019E5FC File Offset: 0x0019C7FC
		public virtual void hwv()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnDrawGizmos();
				}
			}
		}

		// Token: 0x06003817 RID: 14359 RVA: 0x0019E63C File Offset: 0x0019C83C
		public virtual void hqc(Collider other)
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnTriggerExit(other);
				}
			}
		}

		// Token: 0x06003819 RID: 14361 RVA: 0x0019E680 File Offset: 0x0019C880
		public virtual string buh()
		{
			if (this.conditionals == null || !this.graphLabel)
			{
				return string.Empty;
			}
			string text = string.Empty;
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					if (!string.IsNullOrEmpty(text))
					{
						text += a.xpc();
					}
					text += this.conditionals[i].GetType().Name;
				}
			}
			return text;
		}

		// Token: 0x0600381A RID: 14362 RVA: 0x0019E6F4 File Offset: 0x0019C8F4
		public virtual void bwh(Collision2D collision)
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnCollisionEnter2D(collision);
				}
			}
		}

		// Token: 0x0600381B RID: 14363 RVA: 0x0019E738 File Offset: 0x0019C938
		public virtual void lwd()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnFixedUpdate();
				}
			}
		}

		// Token: 0x0600381C RID: 14364 RVA: 0x0019E778 File Offset: 0x0019C978
		public virtual void kwg()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnFixedUpdate();
				}
			}
		}

		// Token: 0x0600381D RID: 14365 RVA: 0x0019E7B8 File Offset: 0x0019C9B8
		public virtual void hme()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnReset();
				}
			}
		}

		// Token: 0x0600381E RID: 14366 RVA: 0x0019E7F8 File Offset: 0x0019C9F8
		public virtual void equ()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].GameObject = this.gameObject;
					this.conditionals[i].Transform = this.transform;
					this.conditionals[i].Owner = base.Owner;
					this.conditionals[i].OnAwake();
				}
			}
		}

		// Token: 0x0600381F RID: 14367 RVA: 0x0019E874 File Offset: 0x0019CA74
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnFixedUpdate()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnFixedUpdate();
				}
			}
		}

		// Token: 0x06003820 RID: 14368 RVA: 0x0019E8B4 File Offset: 0x0019CAB4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnTriggerEnter2D(Collider2D other)
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnTriggerEnter2D(other);
				}
			}
		}

		// Token: 0x06003821 RID: 14369 RVA: 0x0019E8F8 File Offset: 0x0019CAF8
		public virtual void llu(Collider other)
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnTriggerExit(other);
				}
			}
		}

		// Token: 0x06003822 RID: 14370 RVA: 0x0019E93C File Offset: 0x0019CB3C
		public virtual void iow()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnReset();
				}
			}
		}

		// Token: 0x06003823 RID: 14371 RVA: 0x0019E97C File Offset: 0x0019CB7C
		public virtual TaskStatus cfk()
		{
			if (this.conditionals == null)
			{
				return TaskStatus.Failure;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					TaskStatus taskStatus = this.conditionals[i].OnUpdate();
					if (this.comparisonType == StackedConditional.ComparisonType.Sequence && taskStatus == TaskStatus.Failure)
					{
						return TaskStatus.Failure;
					}
					if (this.comparisonType == StackedConditional.ComparisonType.Selector && taskStatus == TaskStatus.Success)
					{
						return TaskStatus.Success;
					}
				}
			}
			if (this.comparisonType != StackedConditional.ComparisonType.Sequence)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003824 RID: 14372 RVA: 0x0019E9E8 File Offset: 0x0019CBE8
		public virtual void nfc()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnLateUpdate();
				}
			}
		}

		// Token: 0x06003825 RID: 14373 RVA: 0x0019EA28 File Offset: 0x0019CC28
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.conditionals == null)
			{
				return TaskStatus.Failure;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					TaskStatus taskStatus = this.conditionals[i].OnUpdate();
					if (this.comparisonType == StackedConditional.ComparisonType.Sequence && taskStatus == TaskStatus.Failure)
					{
						return TaskStatus.Failure;
					}
					if (this.comparisonType == StackedConditional.ComparisonType.Selector && taskStatus == TaskStatus.Success)
					{
						return TaskStatus.Success;
					}
				}
			}
			if (this.comparisonType != StackedConditional.ComparisonType.Sequence)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003826 RID: 14374 RVA: 0x0019EA94 File Offset: 0x0019CC94
		public virtual void kgn()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].GameObject = this.gameObject;
					this.conditionals[i].Transform = this.transform;
					this.conditionals[i].Owner = base.Owner;
					this.conditionals[i].OnAwake();
				}
			}
		}

		// Token: 0x06003827 RID: 14375 RVA: 0x0019EB10 File Offset: 0x0019CD10
		public virtual void mlf()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnStart();
				}
			}
		}

		// Token: 0x06003828 RID: 14376 RVA: 0x0019EB50 File Offset: 0x0019CD50
		public virtual void dbj(Collider other)
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnTriggerEnter(other);
				}
			}
		}

		// Token: 0x06003829 RID: 14377 RVA: 0x0019EB94 File Offset: 0x0019CD94
		public virtual void lxn(Collision collision)
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnCollisionExit(collision);
				}
			}
		}

		// Token: 0x0600382A RID: 14378 RVA: 0x0019EBD8 File Offset: 0x0019CDD8
		public virtual void gwf(Collider2D other)
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnTriggerExit2D(other);
				}
			}
		}

		// Token: 0x0600382B RID: 14379 RVA: 0x0019EC1C File Offset: 0x0019CE1C
		public virtual void dig()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].GameObject = this.gameObject;
					this.conditionals[i].Transform = this.transform;
					this.conditionals[i].Owner = base.Owner;
					this.conditionals[i].OnAwake();
				}
			}
		}

		// Token: 0x0600382C RID: 14380 RVA: 0x0019EC98 File Offset: 0x0019CE98
		public virtual void juz()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnDrawGizmos();
				}
			}
		}

		// Token: 0x0600382D RID: 14381 RVA: 0x0019ECD8 File Offset: 0x0019CED8
		public virtual TaskStatus fjp()
		{
			if (this.conditionals == null)
			{
				return TaskStatus.Failure;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					TaskStatus taskStatus = this.conditionals[i].OnUpdate();
					if (this.comparisonType == StackedConditional.ComparisonType.Sequence && taskStatus == TaskStatus.Failure)
					{
						return TaskStatus.Failure;
					}
					if (this.comparisonType == StackedConditional.ComparisonType.Selector && taskStatus == TaskStatus.Success)
					{
						return TaskStatus.Success;
					}
				}
			}
			if (this.comparisonType != StackedConditional.ComparisonType.Sequence)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600382E RID: 14382 RVA: 0x0019ED44 File Offset: 0x0019CF44
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnCollisionExit(Collision collision)
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnCollisionExit(collision);
				}
			}
		}

		// Token: 0x0600382F RID: 14383 RVA: 0x0019ED88 File Offset: 0x0019CF88
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnDrawGizmos()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnDrawGizmos();
				}
			}
		}

		// Token: 0x06003830 RID: 14384 RVA: 0x0019EDC8 File Offset: 0x0019CFC8
		public virtual void ta()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnFixedUpdate();
				}
			}
		}

		// Token: 0x06003831 RID: 14385 RVA: 0x0019EE08 File Offset: 0x0019D008
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override string OnDrawNodeText()
		{
			if (this.conditionals == null || !this.graphLabel)
			{
				return string.Empty;
			}
			string text = string.Empty;
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					if (!string.IsNullOrEmpty(text))
					{
						text += a.hvq();
					}
					text += this.conditionals[i].GetType().Name;
				}
			}
			return text;
		}

		// Token: 0x06003832 RID: 14386 RVA: 0x0019EE7C File Offset: 0x0019D07C
		public virtual TaskStatus ejs()
		{
			if (this.conditionals == null)
			{
				return TaskStatus.Failure;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					TaskStatus taskStatus = this.conditionals[i].OnUpdate();
					if (this.comparisonType == StackedConditional.ComparisonType.Sequence && taskStatus == TaskStatus.Failure)
					{
						return TaskStatus.Failure;
					}
					if (this.comparisonType == StackedConditional.ComparisonType.Selector && taskStatus == TaskStatus.Success)
					{
						return TaskStatus.Success;
					}
				}
			}
			if (this.comparisonType != StackedConditional.ComparisonType.Sequence)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003833 RID: 14387 RVA: 0x0019EEE8 File Offset: 0x0019D0E8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnCollisionEnter(Collision collision)
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnCollisionEnter(collision);
				}
			}
		}

		// Token: 0x06003834 RID: 14388 RVA: 0x0019EF2C File Offset: 0x0019D12C
		public virtual void ocx(Collider2D other)
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnTriggerExit2D(other);
				}
			}
		}

		// Token: 0x06003835 RID: 14389 RVA: 0x0019EF70 File Offset: 0x0019D170
		public virtual TaskStatus mjq()
		{
			if (this.conditionals == null)
			{
				return TaskStatus.Failure;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					TaskStatus taskStatus = this.conditionals[i].OnUpdate();
					if (this.comparisonType == StackedConditional.ComparisonType.Sequence && taskStatus == TaskStatus.Failure)
					{
						return TaskStatus.Failure;
					}
					if (this.comparisonType == StackedConditional.ComparisonType.Selector && taskStatus == TaskStatus.Success)
					{
						return TaskStatus.Success;
					}
				}
			}
			if (this.comparisonType != StackedConditional.ComparisonType.Sequence)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003836 RID: 14390 RVA: 0x0019EFDC File Offset: 0x0019D1DC
		public virtual void nuf()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnDrawGizmos();
				}
			}
		}

		// Token: 0x06003837 RID: 14391 RVA: 0x0019F01C File Offset: 0x0019D21C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			if (this.conditionals == null)
			{
				return;
			}
			for (int i = 0; i < this.conditionals.Length; i++)
			{
				if (this.conditionals[i] != null)
				{
					this.conditionals[i].OnReset();
				}
			}
		}

		// Token: 0x04001034 RID: 4148
		[InspectTask]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public Conditional[] conditionals;

		// Token: 0x04001035 RID: 4149
		[Tooltip("Specifies if the tasks should be traversed with an AND (Sequence) or an OR (Selector).")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public StackedConditional.ComparisonType comparisonType;

		// Token: 0x04001036 RID: 4150
		[Tooltip("Should the tasks be labeled within the graph?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public bool graphLabel;

		// Token: 0x020002C4 RID: 708
		[NotObfuscatedCause("Class: Because of some type skipping settings.")]
		[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
		[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		public enum ComparisonType
		{
			// Token: 0x04001038 RID: 4152
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			Sequence,
			// Token: 0x04001039 RID: 4153
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			Selector
		}
	}
}
