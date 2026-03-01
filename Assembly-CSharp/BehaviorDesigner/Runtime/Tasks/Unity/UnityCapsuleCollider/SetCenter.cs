using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCapsuleCollider
{
	// Token: 0x0200043D RID: 1085
	[TaskCategory("Unity/CapsuleCollider")]
	[TaskDescription("Sets the center of the CapsuleCollider. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetCenter : Action
	{
		// Token: 0x060044D5 RID: 17621 RVA: 0x001BABE4 File Offset: 0x001B8DE4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.center = Vector3.zero;
		}

		// Token: 0x060044D6 RID: 17622 RVA: 0x001BABE4 File Offset: 0x001B8DE4
		public virtual void mwu()
		{
			this.targetGameObject = null;
			this.center = Vector3.zero;
		}

		// Token: 0x060044D7 RID: 17623 RVA: 0x001BABFD File Offset: 0x001B8DFD
		public virtual TaskStatus nel()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning(a.ygp());
				return TaskStatus.Failure;
			}
			this.capsuleCollider.center = this.center.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060044D8 RID: 17624 RVA: 0x001BAC30 File Offset: 0x001B8E30
		public virtual TaskStatus moy()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning(a.ygq());
				return TaskStatus.Failure;
			}
			this.capsuleCollider.center = this.center.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060044D9 RID: 17625 RVA: 0x001BABE4 File Offset: 0x001B8DE4
		public virtual void hmp()
		{
			this.targetGameObject = null;
			this.center = Vector3.zero;
		}

		// Token: 0x060044DA RID: 17626 RVA: 0x001BAC64 File Offset: 0x001B8E64
		public virtual void nqi()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.capsuleCollider = defaultGameObject.GetComponent<CapsuleCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060044DB RID: 17627 RVA: 0x001BACA4 File Offset: 0x001B8EA4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning(a.ygf());
				return TaskStatus.Failure;
			}
			this.capsuleCollider.center = this.center.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060044DD RID: 17629 RVA: 0x001BACD8 File Offset: 0x001B8ED8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.capsuleCollider = defaultGameObject.GetComponent<CapsuleCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060044DE RID: 17630 RVA: 0x001BAD18 File Offset: 0x001B8F18
		public virtual TaskStatus yd()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning(a.ygr());
				return TaskStatus.Failure;
			}
			this.capsuleCollider.center = this.center.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060044DF RID: 17631 RVA: 0x001BABE4 File Offset: 0x001B8DE4
		public virtual void lfg()
		{
			this.targetGameObject = null;
			this.center = Vector3.zero;
		}

		// Token: 0x060044E0 RID: 17632 RVA: 0x001BABE4 File Offset: 0x001B8DE4
		public virtual void djz()
		{
			this.targetGameObject = null;
			this.center = Vector3.zero;
		}

		// Token: 0x04001518 RID: 5400
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001519 RID: 5401
		[Tooltip("The center of the CapsuleCollider")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 center;

		// Token: 0x0400151A RID: 5402
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private CapsuleCollider capsuleCollider;

		// Token: 0x0400151B RID: 5403
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
