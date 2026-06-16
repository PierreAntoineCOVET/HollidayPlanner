using MediatR;

namespace Application.Users.List
{
    public record ListUsersQuery(): IRequest<IEnumerable<ListUsersResponse>>;
}
