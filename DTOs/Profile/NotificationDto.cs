namespace Car_House.DTOs;

public class NotificationsResponseDto
{
    public int UnreadCount { get; set; }
    public IReadOnlyList<NotificationItemDto> Items { get; set; } = Array.Empty<NotificationItemDto>();
}

public class NotificationItemDto
{
    public Guid Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? RelatedEntityType { get; set; }
    public Guid? RelatedEntityId { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
