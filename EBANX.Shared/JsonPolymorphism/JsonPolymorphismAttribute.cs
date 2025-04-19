[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class JsonDerivedTypeAttribute : Attribute
{
	public Type DerivedType { get; }
	public string Discriminator { get; }

	public JsonDerivedTypeAttribute(Type derivedType, string discriminator)
	{
		DerivedType = derivedType;
		Discriminator = discriminator;
	}
}
