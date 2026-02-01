namespace MapsterLite
{
    public class Mapper : IMapper
    {
        public TDestination Map<TDestination>(object source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            Console.WriteLine(source.GetType());
            var destination = Activator.CreateInstance<TDestination>();
            var sourceProps = source.GetType().GetProperties();
            var destprops = typeof(TDestination).GetProperties();
            foreach (var item in destprops)
            {
                var sourceProp = sourceProps.FirstOrDefault(sp => sp.Name == item.Name && sp.PropertyType == item.PropertyType);
                if (sourceProp != null && item.CanWrite)
                {
                    var value = sourceProp.GetValue(source);
                    item.SetValue(destination, value);
                }
            }
            return destination;
        }
    }
}
