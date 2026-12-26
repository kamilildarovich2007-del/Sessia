using System.Formats.Tar;
using System.Security.Cryptography.X509Certificates;
using BiletApi.models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BiletApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        [HttpGet("GetAll")]
        public async Task<ActionResult<List<User>>> GetAll()
        {
            return await DbContext.dbContext.LoadList<List<User>>(DbContext.dbContext.userPath);
        }
        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<User>> GetById(int id)
        {
            var users = await DbContext.dbContext.LoadList<List<User>>(DbContext.dbContext.userPath);
            var user = users.FirstOrDefault(u=> u.id == id);
            if (user == null)
            {
                return NotFound();
            }
            return user;
        }
        [HttpGet("GetByLogin/{login}/{password}")]
        public async Task<ActionResult<User>> GetById(string login, string password)
        {
            var users = await DbContext.dbContext.LoadList<List<User>>(DbContext.dbContext.userPath);
            var user = users.FirstOrDefault(u=> u.login == login && u.password == password);
            if (user == null)
            {
                return NotFound();
            }
            return user;
        }
        [HttpPost("Create")]
        public async Task<ActionResult> Create(User user)
        {
            if (!ModelState.IsValid || DbContext.dbContext.users.Any(u=> u.login == user.login))
            {
                return BadRequest();
            }
            user.id = DbContext.dbContext.users.Count() >= 1 ? DbContext.dbContext.users.Max(u=> u.id) + 1 : 1;
            DbContext.dbContext.users.Add(user);
            await DbContext.dbContext.SaveList(DbContext.dbContext.userPath, DbContext.dbContext.users);
            return CreatedAtAction(nameof(GetById), new {id = user.id}, user);
        }
        [HttpPut("Change")]
        public async Task<ActionResult> Change(User user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var old_user = DbContext.dbContext.users.FirstOrDefault(u=> u.id == user.id);
            if (old_user == null)
            {
                return NotFound();
            }
            old_user.login = user.login;
            old_user.password = user.password;
            old_user.name = user.name;
            old_user.surname = user.surname;
            old_user.middlename = user.middlename;
            await DbContext.dbContext.SaveList(DbContext.dbContext.userPath, DbContext.dbContext.users);
            return NoContent();
        }
        [HttpDelete("Delete")]
        public async Task<ActionResult> Delete(int id)
        {
            var user = DbContext.dbContext.users.FirstOrDefault(u=> u.id == id);
            if (user == null)
            {
                return NotFound();
            }
            DbContext.dbContext.users.Remove(user);
            await DbContext.dbContext.SaveList(DbContext.dbContext.userPath, DbContext.dbContext.users);
            return NoContent();
        }
    }
}
