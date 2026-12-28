using YoutubeBlog.Entity.DTOs.Articles;

namespace YoutubeBlog.Service.Services.Abstractions
{
    public interface IArticleService
    {
        Task CreateArticleAsync(ArticleAddDTO articleAddDTO);
        Task<string> SafeDeleteArticleAsync(Guid articleId);
        Task<List<ArticleDTO>> GetAllArticlesWithCategoryNotDeletedAsync();
        Task<List<ArticleDTO>> GetAllArticlesWithCategoryDeletedAsync();
        Task<ArticleDTO> GetArticleWithCategoryNotDeletedAsync(Guid articleId);
        Task<string> UpdateArticleAsync(ArticleUpdateDTO articleUpdateDTO);
        Task<string> UndoDeleteArticleAsync(Guid articleId);
        Task<ArticleListDTO> GetAllByPagingAsync(Guid? categoryId, Guid? authorId ,int currentPage = 1, int pageSize = 3, bool isAscending = false);
        Task<ArticleListDTO> SearchAsync(string keyword, int currentPage = 1, int pageSize = 3, bool isAscending = false);
        Task<ArticleDTO> GetArticleDetailForVisitorAsync(Guid articleId);
        Task<List<ArticleDTO>> GetMostReadArticlesAsync(int count = 3);
        Task<(bool success, string message)> HardDeleteArticleAsync(Guid categoryId);
        Task<(bool success, string message)> ApproveArticleAsync(Guid articleId);

    }
}
 