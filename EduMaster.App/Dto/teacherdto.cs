namespace EduMaster.App.Dto
{
    public class teacherdto
    {

        public Guid Id { get; set; }
        public bool IsVerified { get; set; }
        public string? Bio { get; set; }
        public int ExperienceYears { get; set; }
        public decimal Rating { get; set; }
        public string? Specelization { get; set; }
        public string UserId { get; set; }
        public string? ZoomAccessToken { get; set; }
        public string? ZoomRefreshToken { get; set; }
        public DateTime? ZoomTokenExpiryDate { get; set; }
    }
}
