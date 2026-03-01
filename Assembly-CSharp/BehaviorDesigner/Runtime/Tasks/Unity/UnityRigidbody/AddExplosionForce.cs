using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x02000369 RID: 873
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Applies a force to the rigidbody that simulates explosion effects. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class AddExplosionForce : Action
	{
		// Token: 0x06003DC3 RID: 15811 RVA: 0x001AA254 File Offset: 0x001A8454
		public virtual void olm()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003DC4 RID: 15812 RVA: 0x001AA294 File Offset: 0x001A8494
		public virtual void lrb()
		{
			this.targetGameObject = null;
			this.explosionForce = 7069f;
			this.explosionPosition = Vector3.zero;
			this.explosionRadius = -4270f;
			this.upwardsModifier = 259f;
			this.forceMode = ForceMode.Force;
		}

		// Token: 0x06003DC5 RID: 15813 RVA: 0x001AA2EC File Offset: 0x001A84EC
		public virtual void kp()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003DC7 RID: 15815 RVA: 0x001AA32C File Offset: 0x001A852C
		public virtual void cpt()
		{
			this.targetGameObject = null;
			this.explosionForce = 5903f;
			this.explosionPosition = Vector3.zero;
			this.explosionRadius = -3117f;
			this.upwardsModifier = 1404f;
			this.forceMode = ForceMode.Force;
		}

		// Token: 0x06003DC8 RID: 15816 RVA: 0x001AA384 File Offset: 0x001A8584
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.explosionForce = 0f;
			this.explosionPosition = Vector3.zero;
			this.explosionRadius = 0f;
			this.upwardsModifier = 0f;
			this.forceMode = ForceMode.Force;
		}

		// Token: 0x06003DC9 RID: 15817 RVA: 0x001AA3DC File Offset: 0x001A85DC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.rigidbody.AddExplosionForce(this.explosionForce.Value, this.explosionPosition.Value, this.explosionRadius.Value, this.upwardsModifier, this.forceMode);
			return TaskStatus.Success;
		}

		// Token: 0x06003DCA RID: 15818 RVA: 0x001AA43C File Offset: 0x001A863C
		public virtual void oki()
		{
			this.targetGameObject = null;
			this.explosionForce = -6920f;
			this.explosionPosition = Vector3.zero;
			this.explosionRadius = 3543f;
			this.upwardsModifier = -3920f;
			this.forceMode = ForceMode.Force;
		}

		// Token: 0x06003DCB RID: 15819 RVA: 0x001AA494 File Offset: 0x001A8694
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

		// Token: 0x04001230 RID: 4656
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001231 RID: 4657
		[Tooltip("The force of the explosion")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat explosionForce;

		// Token: 0x04001232 RID: 4658
		[Tooltip("The position of the explosion")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 explosionPosition;

		// Token: 0x04001233 RID: 4659
		[Tooltip("The radius of the explosion")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat explosionRadius;

		// Token: 0x04001234 RID: 4660
		[Tooltip("Applies the force as if it was applied from beneath the object")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public float upwardsModifier;

		// Token: 0x04001235 RID: 4661
		[Tooltip("The type of force")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public ForceMode forceMode;

		// Token: 0x04001236 RID: 4662
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x04001237 RID: 4663
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
