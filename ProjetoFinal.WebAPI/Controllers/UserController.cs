using Assembly.Cinemas.WebAPI.Controllers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjetoFinal.Application.Interfaces;

namespace ProjetoFinal.Presentation.Controllers
{
    public class UsersController : BaseController
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService, ILogger<UsersController> logger)
            : base(logger)
        {
            _userService = userService;
        }
            
        [HttpGet("{id}")]
        //public async Task<IActionResult> GetById(Guid id)
        //{
        //    var user = await _userService.GetByIdAsync(id);
        //    return ResultOrNotFound(user);
        //}
    }
}
