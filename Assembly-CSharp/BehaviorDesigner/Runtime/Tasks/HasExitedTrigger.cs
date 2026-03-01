using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002BE RID: 702
	[TaskDescription("Returns success when an object exits the trigger. This task will only receive the physics callback if it is being reevaluated (with a conditional abort or under a parallel task).")]
	[TaskCategory("Physics")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class HasExitedTrigger : Conditional
	{
		// Token: 0x060037CE RID: 14286 RVA: 0x0019D40F File Offset: 0x0019B60F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!this.exitedTrigger)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060037CF RID: 14287 RVA: 0x0019D40F File Offset: 0x0019B60F
		public virtual TaskStatus exo()
		{
			if (!this.exitedTrigger)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060037D0 RID: 14288 RVA: 0x0019D41C File Offset: 0x0019B61C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.exitedTrigger = false;
		}

		// Token: 0x060037D1 RID: 14289 RVA: 0x0019D41C File Offset: 0x0019B61C
		public virtual void eil()
		{
			this.exitedTrigger = false;
		}

		// Token: 0x060037D2 RID: 14290 RVA: 0x0019D41C File Offset: 0x0019B61C
		public virtual void dmw()
		{
			this.exitedTrigger = false;
		}

		// Token: 0x060037D3 RID: 14291 RVA: 0x0019D425 File Offset: 0x0019B625
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.tag = a.s();
			this.otherGameObject = null;
		}

		// Token: 0x060037D4 RID: 14292 RVA: 0x0019D440 File Offset: 0x0019B640
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnTriggerExit(Collider other)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || other.gameObject.CompareTag(this.tag.Value))
			{
				this.otherGameObject.Value = other.gameObject;
				this.exitedTrigger = true;
			}
		}

		// Token: 0x060037D5 RID: 14293 RVA: 0x0019D48F File Offset: 0x0019B68F
		public virtual void ip()
		{
			this.tag = a.xny();
			this.otherGameObject = null;
		}

		// Token: 0x060037D6 RID: 14294 RVA: 0x0019D4A8 File Offset: 0x0019B6A8
		public virtual void lmf()
		{
			this.tag = a.xnz();
			this.otherGameObject = null;
		}

		// Token: 0x060037D7 RID: 14295 RVA: 0x0019D41C File Offset: 0x0019B61C
		public virtual void izb()
		{
			this.exitedTrigger = false;
		}

		// Token: 0x060037D8 RID: 14296 RVA: 0x0019D4C1 File Offset: 0x0019B6C1
		public virtual void grc()
		{
			this.tag = a.xoa();
			this.otherGameObject = null;
		}

		// Token: 0x060037D9 RID: 14297 RVA: 0x0019D4DA File Offset: 0x0019B6DA
		public virtual void juw()
		{
			this.tag = a.xob();
			this.otherGameObject = null;
		}

		// Token: 0x04001023 RID: 4131
		[Tooltip("The tag of the GameObject to check for a trigger against")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString tag = a.s();

		// Token: 0x04001024 RID: 4132
		[Tooltip("The object that exited the trigger")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject otherGameObject;

		// Token: 0x04001025 RID: 4133
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool exitedTrigger;
	}
}
