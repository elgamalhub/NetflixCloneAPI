namespace Portal.Application.DTOs;

public record TodoDto(
 Guid Id,
 string NameAr,
 string NameEn,
 string DescriptionAr,
 string DescriptionEn,
 bool IsCompleted,
 Guid UserId,
 DateTime CreatedAt,
 DateTime? UpdatedAt
);

public record CreateTodoDto(
 string NameAr,
 string NameEn,
 string DescriptionAr,
 string DescriptionEn,
 Guid UserId
);

public record UpdateTodoDto(
 Guid Id,
 string NameAr,
 string NameEn,
 string DescriptionAr,
 string DescriptionEn,
 bool IsCompleted
);
