namespace HNet.Auth.DTO
{
    public record UserQueryParams
    {
        public string? SearchTerm { get; set; } // For filtering by email or username
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public string SortBy { get; set; } = "Email";
        public bool SortAscending { get; set; } = true;
    }
}
