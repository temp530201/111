using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x02000488 RID: 1160
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Sets the playback speed of the Animator. 1 is normal playback speed. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSpeed : Action
	{
		// Token: 0x060047CE RID: 18382 RVA: 0x001C1F5D File Offset: 0x001C015D
		public virtual void lux()
		{
			this.targetGameObject = null;
			this.speed = -3605f;
		}

		// Token: 0x060047CF RID: 18383 RVA: 0x001C1F78 File Offset: 0x001C0178
		public virtual void cds()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060047D0 RID: 18384 RVA: 0x001C1FB8 File Offset: 0x001C01B8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.speed = 0f;
		}

		// Token: 0x060047D1 RID: 18385 RVA: 0x001C1FD4 File Offset: 0x001C01D4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060047D2 RID: 18386 RVA: 0x001C2014 File Offset: 0x001C0214
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			this.animator.speed = this.speed.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060047D3 RID: 18387 RVA: 0x001C2048 File Offset: 0x001C0248
		public virtual void sy()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060047D5 RID: 18389 RVA: 0x001C2088 File Offset: 0x001C0288
		public virtual TaskStatus nrw()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ynb());
				return TaskStatus.Failure;
			}
			this.animator.speed = this.speed.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060047D6 RID: 18390 RVA: 0x001C20BB File Offset: 0x001C02BB
		public virtual TaskStatus epg()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ync());
				return TaskStatus.Failure;
			}
			this.animator.speed = this.speed.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060047D7 RID: 18391 RVA: 0x001C20F0 File Offset: 0x001C02F0
		public virtual void luh()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060047D8 RID: 18392 RVA: 0x001C2130 File Offset: 0x001C0330
		public virtual TaskStatus jzo()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ynd());
				return TaskStatus.Failure;
			}
			this.animator.speed = this.speed.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060047D9 RID: 18393 RVA: 0x001C2163 File Offset: 0x001C0363
		public virtual void dqa()
		{
			this.targetGameObject = null;
			this.speed = -3468f;
		}

		// Token: 0x04001654 RID: 5716
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001655 RID: 5717
		[Tooltip("The playback speed of the Animator")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat speed;

		// Token: 0x04001656 RID: 5718
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x04001657 RID: 5719
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
