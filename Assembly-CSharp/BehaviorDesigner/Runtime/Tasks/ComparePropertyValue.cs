using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002C2 RID: 706
	[TaskDescription("Compares the property value to the value specified. Returns success if the values are the same.")]
	[TaskCategory("Reflection")]
	[TaskIcon("{SkinColor}ReflectionIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class ComparePropertyValue : Conditional
	{
		// Token: 0x060037F6 RID: 14326 RVA: 0x0019DAFC File Offset: 0x0019BCFC
		public virtual TaskStatus fky()
		{
			if (this.compareValue == null)
			{
				Debug.LogWarning(a.xoo());
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning(a.xop());
				return TaskStatus.Failure;
			}
			Component component = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning(a.xoq() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			object value = component.GetType().GetProperty(this.propertyName.Value).GetValue(component, null);
			if (value == null && this.compareValue.GetValue() == null)
			{
				return TaskStatus.Success;
			}
			if (!value.Equals(this.compareValue.GetValue()))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060037F7 RID: 14327 RVA: 0x0019DBC8 File Offset: 0x0019BDC8
		public virtual TaskStatus bjs()
		{
			if (this.compareValue == null)
			{
				Debug.LogWarning(a.xor());
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning(a.xos());
				return TaskStatus.Failure;
			}
			Component component = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning(a.xot() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			object value = component.GetType().GetProperty(this.propertyName.Value).GetValue(component, null);
			if (value == null && this.compareValue.GetValue() == null)
			{
				return TaskStatus.Success;
			}
			if (!value.Equals(this.compareValue.GetValue()))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060037F8 RID: 14328 RVA: 0x0019DC94 File Offset: 0x0019BE94
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.compareValue == null)
			{
				Debug.LogWarning(a.xoc());
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning(a.xou());
				return TaskStatus.Failure;
			}
			Component component = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning(a.xov() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			object value = component.GetType().GetProperty(this.propertyName.Value).GetValue(component, null);
			if (value == null && this.compareValue.GetValue() == null)
			{
				return TaskStatus.Success;
			}
			if (!value.Equals(this.compareValue.GetValue()))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060037F9 RID: 14329 RVA: 0x0019DD60 File Offset: 0x0019BF60
		public virtual TaskStatus oia()
		{
			if (this.compareValue == null)
			{
				Debug.LogWarning(a.xow());
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning(a.xox());
				return TaskStatus.Failure;
			}
			Component component = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning(a.xoy() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			object value = component.GetType().GetProperty(this.propertyName.Value).GetValue(component, null);
			if (value == null && this.compareValue.GetValue() == null)
			{
				return TaskStatus.Success;
			}
			if (!value.Equals(this.compareValue.GetValue()))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060037FB RID: 14331 RVA: 0x0019DE2C File Offset: 0x0019C02C
		public virtual TaskStatus oqx()
		{
			if (this.compareValue == null)
			{
				Debug.LogWarning(a.xoz());
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning(a.xpa());
				return TaskStatus.Failure;
			}
			Component component = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning(a.xpb() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			object value = component.GetType().GetProperty(this.propertyName.Value).GetValue(component, null);
			if (value == null && this.compareValue.GetValue() == null)
			{
				return TaskStatus.Success;
			}
			if (!value.Equals(this.compareValue.GetValue()))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060037FC RID: 14332 RVA: 0x0019DEF6 File Offset: 0x0019C0F6
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.componentName = null;
			this.propertyName = null;
			this.compareValue = null;
		}

		// Token: 0x04001030 RID: 4144
		[Tooltip("The GameObject to compare the property of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001031 RID: 4145
		[Tooltip("The component to compare the property of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString componentName;

		// Token: 0x04001032 RID: 4146
		[Tooltip("The name of the property")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString propertyName;

		// Token: 0x04001033 RID: 4147
		[Tooltip("The value to compare to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVariable compareValue;
	}
}
