using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRenderer
{
	// Token: 0x0200038D RID: 909
	[TaskCategory("Unity/Renderer")]
	[TaskDescription("Returns Success if the Renderer is visible, otherwise Failure.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsVisible : Conditional
	{
		// Token: 0x06003F2F RID: 16175 RVA: 0x001AD818 File Offset: 0x001ABA18
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.renderer = defaultGameObject.GetComponent<Renderer>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003F30 RID: 16176 RVA: 0x001AD858 File Offset: 0x001ABA58
		public virtual void mfk()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003F31 RID: 16177 RVA: 0x001AD858 File Offset: 0x001ABA58
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003F32 RID: 16178 RVA: 0x001AD858 File Offset: 0x001ABA58
		public virtual void kue()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003F34 RID: 16180 RVA: 0x001AD864 File Offset: 0x001ABA64
		public virtual void lun()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.renderer = defaultGameObject.GetComponent<Renderer>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003F35 RID: 16181 RVA: 0x001AD858 File Offset: 0x001ABA58
		public virtual void hvw()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003F36 RID: 16182 RVA: 0x001AD8A4 File Offset: 0x001ABAA4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.renderer == null)
			{
				Debug.LogWarning(a.xxy());
				return TaskStatus.Failure;
			}
			if (!this.renderer.isVisible)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003F37 RID: 16183 RVA: 0x001AD858 File Offset: 0x001ABA58
		public virtual void mle()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040012C5 RID: 4805
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040012C6 RID: 4806
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Renderer renderer;

		// Token: 0x040012C7 RID: 4807
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
