namespace FeatureFlags_MinimalAPI
{
    public class GetArticle : IGetArticle
    {
        public Article Execute(Guid id)
        {
            return new Article
            {
                Id = id,
                Content = "This is the full content of the article for demonstration purposes."
            };
        }
    }

}
