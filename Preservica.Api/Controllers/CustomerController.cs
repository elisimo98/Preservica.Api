using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Preservica.Application.Interfaces;
using Preservica.Application.Models;

namespace Preservica.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService customerService;
        private readonly IValidator<CustomerDto> validator;
        private readonly ILogger<CustomerController> logger;

        public CustomerController(ICustomerService customerService,
            IValidator<CustomerDto> validator,
            ILogger<CustomerController> logger)
        {
            this.customerService = customerService;
            this.validator = validator;
            this.logger = logger;
        }


        // GET: api/<CustomerController>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            logger.LogInformation("Received request to get all Customers");

            try
            {
                var customers = await customerService.GetAllAsync();
                if (customers.Count == 0)
                {
                    logger.LogInformation("No Customers found");
                    return NotFound();
                }

                logger.LogInformation("Successfully fetched all Customers");

                return Ok(customers);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unexpected error fetching all Customers");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        // GET api/<CustomerController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get([FromRoute] int id)
        {
            logger.LogInformation("Received request to get Customer with id '{CustomerId}'", id);

            if (id <= 0)
            {
                return BadRequest("Id must be greater than 0");
            }

            try
            {
                var customer = await customerService.GetByIdAsync(id);
                if (customer == null)
                {
                    logger.LogInformation("Customer with id '{CustomerId}' not found", id);
                    return NotFound();
                }

                logger.LogInformation("Successfully fetched Customer '{CustomerId}'", id);

                return Ok(customer);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unexpected error fetching Customer '{CustomerId}'", id);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        // POST api/<CustomerController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CustomerDto request)
        {
            logger.LogInformation("Received request to create Customer '{CustomerName}'", request.Name);

            try
            {
                var validationResult = await validator.ValidateAsync(request);
                if (!validationResult.IsValid)
                {
                    logger.LogInformation("Validation failed for creating new Customer '{CustomerName}': {Errors}", request.Name, validationResult.Errors);
                    return BadRequest(validationResult.Errors);
                }

                var customer = await customerService.CreateAsync(request);
                if (customer == null)
                {
                    logger.LogInformation("Failed to create new Customer '{CustomerName}'", request.Name);
                    return NotFound();
                }

                logger.LogInformation("Successfully created Customer '{CustomerName}'", request.Name);

                return Ok(customer);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unexpected error creating Customer '{CustomerName}'", request.Name);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        // PUT api/<CustomerController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] CustomerDto request)
        {
            logger.LogInformation("Received request to update Customer '{CustomerId}'", id);

            try
            {
                var validationResult = await validator.ValidateAsync(request);
                if (!validationResult.IsValid)
                {
                    logger.LogInformation("Validation failed for updating new Customer '{CustomerName}': {Errors}", request.Name, validationResult.Errors);
                    return BadRequest(validationResult.Errors);
                }

                var customer = await customerService.UpdateAsync(id, request);
                if (customer == null)
                {
                    logger.LogInformation("Failed to update Customer '{CustomerId}'", id);
                    return NotFound();
                }

                logger.LogInformation("Successfully update Customer '{CustomerId}'", id);

                return Ok(customer);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unexpected error updating Customer '{CustomerId}'", id);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        // DELETE api/<CustomerController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            logger.LogInformation("Received request to delete Customer '{CustomerId}'", id);

            try
            {
                await customerService.DeleteAsync(id);

                logger.LogInformation("Successfully delete Customer '{CustomerId}'", id);

                return Ok();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unexpected error deleting Customer '{CustomerId}'", id);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }
    }
}
