using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002A5 RID: 677
	[TaskDescription("Sets the property to the value specified. Returns success if the property was set.")]
	[TaskCategory("Reflection")]
	[TaskIcon("{SkinColor}ReflectionIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetPropertyValue : Action
	{
		// Token: 0x060035F8 RID: 13816 RVA: 0x00198E4E File Offset: 0x0019704E
		public virtual void gcl()
		{
			this.targetGameObject = null;
			this.componentName = null;
			this.propertyName = null;
			this.propertyValue = null;
		}

		// Token: 0x060035FA RID: 13818 RVA: 0x00198E6C File Offset: 0x0019706C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.propertyValue == null)
			{
				Debug.LogWarning(a.xkz());
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning(a.xnd());
				return TaskStatus.Failure;
			}
			Component component = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning(a.xne() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			component.GetType().GetProperty(this.propertyName.Value).SetValue(component, this.propertyValue.GetValue(), null);
			return TaskStatus.Success;
		}

		// Token: 0x060035FB RID: 13819 RVA: 0x00198E4E File Offset: 0x0019704E
		public virtual void ldl()
		{
			this.targetGameObject = null;
			this.componentName = null;
			this.propertyName = null;
			this.propertyValue = null;
		}

		// Token: 0x060035FC RID: 13820 RVA: 0x00198F1C File Offset: 0x0019711C
		public virtual TaskStatus cug()
		{
			if (this.propertyValue == null)
			{
				Debug.LogWarning(a.xnf());
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning(a.xng());
				return TaskStatus.Failure;
			}
			Component component = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning(a.xnh() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			component.GetType().GetProperty(this.propertyName.Value).SetValue(component, this.propertyValue.GetValue(), null);
			return TaskStatus.Success;
		}

		// Token: 0x060035FD RID: 13821 RVA: 0x00198E4E File Offset: 0x0019704E
		public virtual void dha()
		{
			this.targetGameObject = null;
			this.componentName = null;
			this.propertyName = null;
			this.propertyValue = null;
		}

		// Token: 0x060035FE RID: 13822 RVA: 0x00198E4E File Offset: 0x0019704E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.componentName = null;
			this.propertyName = null;
			this.propertyValue = null;
		}

		// Token: 0x060035FF RID: 13823 RVA: 0x00198E4E File Offset: 0x0019704E
		public virtual void ier()
		{
			this.targetGameObject = null;
			this.componentName = null;
			this.propertyName = null;
			this.propertyValue = null;
		}

		// Token: 0x04000FC6 RID: 4038
		[Tooltip("The GameObject to set the property on")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000FC7 RID: 4039
		[Tooltip("The component to set the property on")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString componentName;

		// Token: 0x04000FC8 RID: 4040
		[Tooltip("The name of the property")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString propertyName;

		// Token: 0x04000FC9 RID: 4041
		[Tooltip("The value to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVariable propertyValue;
	}
}
