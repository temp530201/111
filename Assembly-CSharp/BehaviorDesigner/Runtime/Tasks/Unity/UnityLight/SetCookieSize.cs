using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityLight
{
	// Token: 0x020003F9 RID: 1017
	[TaskCategory("Unity/Light")]
	[TaskDescription("Sets the light's cookie size.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetCookieSize : Action
	{
		// Token: 0x060042A2 RID: 17058 RVA: 0x001B6630 File Offset: 0x001B4830
		public virtual void ohf()
		{
			this.targetGameObject = null;
			this.cookieSize = -3742f;
		}

		// Token: 0x060042A3 RID: 17059 RVA: 0x001B6649 File Offset: 0x001B4849
		public virtual void fdp()
		{
			this.targetGameObject = null;
			this.cookieSize = -5798f;
		}

		// Token: 0x060042A4 RID: 17060 RVA: 0x001B6662 File Offset: 0x001B4862
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.cookieSize = 0f;
		}

		// Token: 0x060042A5 RID: 17061 RVA: 0x001B667B File Offset: 0x001B487B
		public virtual void gxe()
		{
			this.targetGameObject = null;
			this.cookieSize = -8489f;
		}

		// Token: 0x060042A6 RID: 17062 RVA: 0x001B6694 File Offset: 0x001B4894
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycd());
				return TaskStatus.Failure;
			}
			this.light.cookieSize = this.cookieSize.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060042A8 RID: 17064 RVA: 0x001B66C8 File Offset: 0x001B48C8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0400144E RID: 5198
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400144F RID: 5199
		[Tooltip("The size to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat cookieSize;

		// Token: 0x04001450 RID: 5200
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Light light;

		// Token: 0x04001451 RID: 5201
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
