using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using Models;
using BusinessLayer;
using OnlineBankingAPI.Models;

namespace OnlineBankingAPI.Controllers { 


[ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly Businesslayer _business = new Businesslayer();

        // GET: api/User/details/{username}
        [HttpGet("details/{username}")]
        public IActionResult GetUserDetails(string username)
        {
            var user = _business.GetUserAccDetails(username);

            if (user == null || !user.Any())
            {
                return NotFound();
            }

            return Ok(user);
        }

        // GET: api/User/transactions/{username}
        [HttpGet("transactions/{username}")]
        public IActionResult GetTransactions(string username)
        {
            var transactions = _business.GetUserBillTransactions(username);

            return Ok(transactions);
        }

        // POST: api/User/create-account
        [HttpPost("create-account")]
        public IActionResult CreateAccount([FromBody] UserAccountViewModel model)
        {
            if (model == null)
            {
                return BadRequest();
            }

            bool result = _business.CreateAccount(
                model.FullName,
                model.CellNum,
                model.Username,
                model.Password);

            if (!result)
            {
                return BadRequest("Unable to create account.");
            }

            return Ok("Account created successfully.");
        }

        // POST: api/User/login
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginViewModel model)
        {
            if (model == null)
            {
                return BadRequest();
            }

            bool valid = _business.CheckLoginCredentials(
                model.Username,
                model.Password);

            if (!valid)
            {
                return Unauthorized();
            }

            return Ok("Login successful.");
        }

        // POST: api/User/create-payment-account
        [HttpPost("create-payment-account")]
        public IActionResult CreatePaymentAccount([FromBody] PaymentAccountViewModel model)
        {
            if (model == null)
            {
                return BadRequest();
            }

            bool result = _business.CreatePaymentAccount(
                model.Username,
                model.AccountName,
                model.AccountNumber,
                model.Balance,
                model.PaymentType);

            if (!result)
            {
                return BadRequest("Failed to create payment account.");
            }

            return Ok("Payment account created successfully.");
        }
    }


}

