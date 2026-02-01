namespace MapsterLite
{
    internal interface IMapper
    {
        TDestination Map<TDestination>(object source);

    }
}
