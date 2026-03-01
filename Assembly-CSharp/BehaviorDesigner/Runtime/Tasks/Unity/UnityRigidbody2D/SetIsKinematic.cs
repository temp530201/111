using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D
{
	// Token: 0x02000364 RID: 868
	[TaskCategory("Unity/Rigidbody2D")]
	[TaskDescription("Sets the is kinematic value of the Rigidbody2D. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetIsKinematic : Action
	{
		// Token: 0x06003D8E RID: 15758 RVA: 0x001A9B89 File Offset: 0x001A7D89
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.isKinematic = false;
		}

		// Token: 0x06003D8F RID: 15759 RVA: 0x001A9B89 File Offset: 0x001A7D89
		public virtual void dav()
		{
			this.targetGameObject = null;
			this.isKinematic = false;
		}

		// Token: 0x06003D90 RID: 15760 RVA: 0x001A9BA0 File Offset: 0x001A7DA0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D91 RID: 15761 RVA: 0x001A9BE0 File Offset: 0x001A7DE0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xub());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.isKinematic = this.isKinematic.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003D92 RID: 15762 RVA: 0x001A9C14 File Offset: 0x001A7E14
		public virtual void fvg()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D93 RID: 15763 RVA: 0x001A9C54 File Offset: 0x001A7E54
		public virtual void knw()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D95 RID: 15765 RVA: 0x001A9C94 File Offset: 0x001A7E94
		public virtual void fkl()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D96 RID: 15766 RVA: 0x001A9B89 File Offset: 0x001A7D89
		public virtual void ejx()
		{
			this.targetGameObject = null;
			this.isKinematic = false;
		}

		// Token: 0x06003D97 RID: 15767 RVA: 0x001A9B89 File Offset: 0x001A7D89
		public virtual void jnz()
		{
			this.targetGameObject = null;
			this.isKinematic = false;
		}

		// Token: 0x0400121E RID: 4638
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400121F RID: 4639
		[Tooltip("The is kinematic value of the Rigidbody2D")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool isKinematic;

		// Token: 0x04001220 RID: 4640
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody2D rigidbody2D;

		// Token: 0x04001221 RID: 4641
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
