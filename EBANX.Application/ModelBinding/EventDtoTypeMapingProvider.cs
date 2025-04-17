using System.Reflection;

public class EventDtoTypeMappingProvider : Dictionary<string, Type>, IEventDtoTypeMappingProvider
{
  public EventDtoTypeMappingProvider()
  {
    var eventDtoTypes = Assembly.GetExecutingAssembly()
      .GetTypes()
      .Where(t => typeof(IEventDto).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

    foreach (var type in eventDtoTypes)
    {
      var attribute = type.GetCustomAttribute<EventTypeAttribute>();
      if (attribute == null)
      {
        throw new InvalidOperationException($"Missing [EventType] attribute on {type.Name}");
      }

      if (ContainsKey(attribute.Name))
      {
        throw new InvalidOperationException($"Duplicate event type '{attribute.Name}' detected.");
      }

      this[attribute.Name] = type;
    }
  }
}
