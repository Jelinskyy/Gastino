namespace Gastino.Models;

public record ReviewDto(
    string Author,
    double Rating,
    string Comment,
    DateTime CreatedAt
);
