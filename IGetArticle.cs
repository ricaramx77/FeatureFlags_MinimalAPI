namespace FeatureFlags_MinimalAPI
{
    public interface IGetArticle
    {
        Article Execute(Guid id);
    }
}
