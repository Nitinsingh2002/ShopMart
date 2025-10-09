using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoapMart.Api.DTOs;
using ShoapMart.Api.interfaces;
using ShopMart.Api.Entities;


namespace ShopMart.Api.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AddressController : ControllerBase
    {
        private readonly IAddressInterface addressInterface;
        private readonly IMapper _mapper;

        public AddressController(IAddressInterface addressInterface, IMapper mapper)
        {
            this.addressInterface = addressInterface;
            this._mapper = mapper;
        }

        //api to create address
        [HttpPost]
        public async Task<IActionResult> CreateAddress([FromBody] AddressRequestDTO addressRequestDTO)
        {
            try
            {
                // Get UserId from JWT
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { suceess = false, message = "User not authenticated" });
                }
                // Map DTO to entity
                var address = _mapper.Map<Address>(addressRequestDTO);
                address.UserId = userId;
                var createdAddress = await addressInterface.CreateAddressAsync(address);
                var addressResponse = _mapper.Map<AddressResponseDTO>(createdAddress);
                return CreatedAtAction(nameof(GetAddressById), new { id = createdAddress.Id }, addressResponse);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { suceess = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { suceess = false, message = "An unexpected error occurred", detail = ex.Message });
            }
        }


        //api to get address by id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAddressById([FromRoute] string id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            try
            {
                var address = await addressInterface.GetAddressByIdAsync(userId,id);
                if (address == null)
                {
                    return NotFound(new { suceess = false, message = "Address not found" });
                }

                var addressResponse = _mapper.Map<AddressResponseDTO>(address);

                return Ok(new { success = true, data = addressResponse });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { suceess = false, message = "An unexpected error occurred", detail = ex.Message });
            }

        }


        //api to get all addresses

        [HttpGet]
        public async Task<IActionResult> GetAllAddresses()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            try
            {
                var addresses = await addressInterface.GetAllAddressesAsync(userId);
                var addressResponses = _mapper.Map<IEnumerable<AddressResponseDTO>>(addresses);
                return Ok(new { success = true, data = addressResponses });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { suceess = false, message = "An unexpected error occurred", detail = ex.Message });
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateAddress([FromBody] UpdateAddressDTO updateAddressDTO)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }
            try
            {
                var addressId = updateAddressDTO.Id;
                var address = _mapper.Map<Address>(updateAddressDTO);

                var updatedAddress = await addressInterface.UpdateAddressAsync(address, userId,addressId);
                if (updatedAddress == null)
                {
                    return NotFound(new { suceess = false, message = "Address not found" });
                }
                var addressResponse = _mapper.Map<AddressResponseDTO>(updatedAddress);
                return Ok(new { success = true, data = addressResponse });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { succeess = false, message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { sucxcess = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { success = false, message = "An unexpected error occurred", detail = ex.Message });
            }

        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAddress([FromRoute] string id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }
            try
            {
                bool result = await addressInterface.DeleteAddressAsync(userId, id);
                return Ok(new { success = true, message = "Address deleted successfully" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { success = false, message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { success = false, message = "An unexpected error occurred", });
            }
        }
    }
}