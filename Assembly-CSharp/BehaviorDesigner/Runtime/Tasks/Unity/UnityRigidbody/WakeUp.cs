using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x0200038C RID: 908
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Forces the Rigidbody to wake up. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class WakeUp : Conditional
	{
		// Token: 0x06003F22 RID: 16162 RVA: 0x001AD604 File Offset: 0x001AB804
		public virtual void lgt()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003F23 RID: 16163 RVA: 0x001AD644 File Offset: 0x001AB844
		public virtual void ogv()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003F24 RID: 16164 RVA: 0x001AD684 File Offset: 0x001AB884
		public virtual TaskStatus fgy()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxu());
				return TaskStatus.Failure;
			}
			this.rigidbody.WakeUp();
			return TaskStatus.Success;
		}

		// Token: 0x06003F25 RID: 16165 RVA: 0x001AD6AC File Offset: 0x001AB8AC
		public virtual void elo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003F26 RID: 16166 RVA: 0x001AD6EC File Offset: 0x001AB8EC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.rigidbody.WakeUp();
			return TaskStatus.Success;
		}

		// Token: 0x06003F27 RID: 16167 RVA: 0x001AD714 File Offset: 0x001AB914
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003F29 RID: 16169 RVA: 0x001AD720 File Offset: 0x001AB920
		public virtual void ijc()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003F2A RID: 16170 RVA: 0x001AD760 File Offset: 0x001AB960
		public virtual TaskStatus wc()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxv());
				return TaskStatus.Failure;
			}
			this.rigidbody.WakeUp();
			return TaskStatus.Success;
		}

		// Token: 0x06003F2B RID: 16171 RVA: 0x001AD788 File Offset: 0x001AB988
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003F2C RID: 16172 RVA: 0x001AD7C8 File Offset: 0x001AB9C8
		public virtual TaskStatus mds()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxw());
				return TaskStatus.Failure;
			}
			this.rigidbody.WakeUp();
			return TaskStatus.Success;
		}

		// Token: 0x06003F2D RID: 16173 RVA: 0x001AD7F0 File Offset: 0x001AB9F0
		public virtual TaskStatus kos()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxx());
				return TaskStatus.Failure;
			}
			this.rigidbody.WakeUp();
			return TaskStatus.Success;
		}

		// Token: 0x06003F2E RID: 16174 RVA: 0x001AD714 File Offset: 0x001AB914
		public virtual void flw()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040012C2 RID: 4802
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040012C3 RID: 4803
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x040012C4 RID: 4804
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
