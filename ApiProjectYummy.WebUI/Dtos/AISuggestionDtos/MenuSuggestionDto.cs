namespace ApiProjectYummy.WebUI.Dtos.AISuggestionDtos
{
    public class MenuSuggestionDto
    {
        public string Cuisene { get; set; }
        public string CountryCode { get; set; }
        public string MenuTitle { get; set; }
        public List<MenuItemDto> Items { get; set; }
    }
}
