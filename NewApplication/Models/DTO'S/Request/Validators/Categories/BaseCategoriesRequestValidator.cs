using FluentValidation;

namespace NewApplication.Models.DTO_S.Request.Validators.Categories
{
    public class BaseCategoriesRequestValidator<T> :AbstractValidator<T> where T : BaseCategoriesRequest
    {
        public BaseCategoriesRequestValidator() { }
    }
}
