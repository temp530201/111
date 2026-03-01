using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCircleCollider2D
{
	// Token: 0x02000428 RID: 1064
	[TaskCategory("Unity/CircleCollider2D")]
	[TaskDescription("Sets the offset of the CircleCollider2D. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetOffset : Action
	{
		// Token: 0x0600440B RID: 17419 RVA: 0x001B8BC8 File Offset: 0x001B6DC8
		public virtual void lpx()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.circleCollider2D = defaultGameObject.GetComponent<CircleCollider2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600440C RID: 17420 RVA: 0x001B8C08 File Offset: 0x001B6E08
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.circleCollider2D == null)
			{
				Debug.LogWarning(a.yep());
				return TaskStatus.Failure;
			}
			this.circleCollider2D.offset = this.offset.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600440D RID: 17421 RVA: 0x001B8C40 File Offset: 0x001B6E40
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.offset = Vector3.zero;
		}

		// Token: 0x0600440E RID: 17422 RVA: 0x001B8C59 File Offset: 0x001B6E59
		public virtual TaskStatus olp()
		{
			if (this.circleCollider2D == null)
			{
				Debug.LogWarning(a.yeq());
				return TaskStatus.Failure;
			}
			this.circleCollider2D.offset = this.offset.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600440F RID: 17423 RVA: 0x001B8C94 File Offset: 0x001B6E94
		public virtual void mak()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.circleCollider2D = defaultGameObject.GetComponent<CircleCollider2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004410 RID: 17424 RVA: 0x001B8CD4 File Offset: 0x001B6ED4
		public virtual TaskStatus lys()
		{
			if (this.circleCollider2D == null)
			{
				Debug.LogWarning(a.yer());
				return TaskStatus.Failure;
			}
			this.circleCollider2D.offset = this.offset.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004411 RID: 17425 RVA: 0x001B8D0C File Offset: 0x001B6F0C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.circleCollider2D = defaultGameObject.GetComponent<CircleCollider2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004412 RID: 17426 RVA: 0x001B8D4C File Offset: 0x001B6F4C
		public virtual void bsi()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.circleCollider2D = defaultGameObject.GetComponent<CircleCollider2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004413 RID: 17427 RVA: 0x001B8D8C File Offset: 0x001B6F8C
		public virtual void elw()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.circleCollider2D = defaultGameObject.GetComponent<CircleCollider2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004415 RID: 17429 RVA: 0x001B8C40 File Offset: 0x001B6E40
		public virtual void omt()
		{
			this.targetGameObject = null;
			this.offset = Vector3.zero;
		}

		// Token: 0x040014C5 RID: 5317
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040014C6 RID: 5318
		[Tooltip("The offset of the CircleCollider2D")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 offset;

		// Token: 0x040014C7 RID: 5319
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private CircleCollider2D circleCollider2D;

		// Token: 0x040014C8 RID: 5320
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
