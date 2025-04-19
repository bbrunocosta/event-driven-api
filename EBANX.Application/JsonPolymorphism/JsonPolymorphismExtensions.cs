public static class JsonPolymorphismExtensions
{
	public static void AddJsonPolymorphism<TBase>(this IServiceCollection services) where TBase : class
	{
		services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
		{
			options.SerializerOptions.Converters.Add(new JsonPolymorphicConverter<TBase>());
		});

		services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(options =>
		{
			options.JsonSerializerOptions.Converters.Add(new JsonPolymorphicConverter<TBase>());
		});
	}
}
