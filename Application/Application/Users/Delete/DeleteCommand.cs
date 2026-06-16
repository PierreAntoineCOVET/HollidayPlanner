using MediatR;

namespace Application.Users.Delete
{
    public record DeleteCommand(string? Email): IRequest<bool>;
}
