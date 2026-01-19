using AutoMapper;
using Hotel.Application.DTOs.UsersDtos;
using Hotel.Application.Features.Users.Request.Queries;
using Hotel.Application.Intarface.Reposetory;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.Features.Users.Handler.Queries
{
    public class GetAllUsersHandler : IRequestHandler<GetAllListUserCommand, List<UsersDto>>
    {
        private readonly IUserReposetory _reposetory;
        private readonly IMapper _mapper;
        public GetAllUsersHandler(IUserReposetory reposetory, IMapper mapper) { _reposetory = reposetory;_mapper = mapper; }
        
            
        
        public async Task<List<UsersDto>> Handle(GetAllListUserCommand request, CancellationToken cancellationToken)
        {
            var Request = await _reposetory.GetUsersAsync();
            return _mapper.Map<List<UsersDto>>(Request);
        }
    }
}
