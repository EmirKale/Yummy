namespace ApiProjectYummy.WebApi.Dtos.CategoryDtos
{
    public class ResultCategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Status { get; set; }
        public int ProductCount { get; set; }
    }
}
