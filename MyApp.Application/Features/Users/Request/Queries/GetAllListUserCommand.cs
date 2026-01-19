using Hotel.Application.DTOs.UsersDtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.Features.Users.Request.Queries
{
    public class GetAllListUserCommand:IRequest<List<UsersDto>>
    {

    }
}
