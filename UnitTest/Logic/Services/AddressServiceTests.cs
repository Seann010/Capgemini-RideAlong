using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Moq;
using Assert = Xunit.Assert;
using RideAlong.Logic.IRepositories;
using RideAlong.Logic.Models;
using RideAlong.Logic.Services;
using UnitTest.Logic.Repositories;
using Xunit;

namespace UnitTest.Logic.Services
{
    public class AddressServiceTests
    {
        private readonly TestAddressRepository _addressRepository;
        private readonly AddressService _addressService;

        public AddressServiceTests()
        {
            // Arrange
            _addressRepository = new TestAddressRepository();
            _addressService = new AddressService(_addressRepository);
        }

        [Fact]
        public async Task GetAllAddressesAsync_ReturnsAllAddresses()
        {
            var result = await _addressService.GetAllAddressesAsync();

            Assert.Equal(3, result.Count);
            Assert.Contains(result, a => a.id == 1);
            Assert.Contains(result, a => a.id == 2);
            Assert.Contains(result, a => a.id == 3);
        }

        [Fact]
        public async Task GetAddressByIdAsync_WithValidId_ReturnsAddress()
        {
            var result = await _addressService.GetAddressByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.id);
            Assert.Equal("123 Main St", result.street);
            Assert.Equal("Springfield", result.city);
        }

        [Fact]
        public async Task GetAddressByIdAsync_WithInvalidId_ReturnsNull()
        {
            var result = await _addressService.GetAddressByIdAsync(999);

            Assert.Null(result);
        }

        [Fact]
        public async Task AddAddressAsync_WithValidAddress_AddsAddress()
        {
            var address = new Address
            {
                id = 4,
                street = "101 Elm St",
                city = "Rockford",
                state = "IL",
                postal_code = "61101",
                country = "USA"
            };

            await _addressService.AddAddressAsync(address);
            var addedAddress = await _addressService.GetAddressByIdAsync(4);

            Assert.NotNull(addedAddress);
            Assert.Equal(4, addedAddress.id);
            Assert.Equal("101 Elm St", addedAddress.street);
            Assert.Equal("Rockford", addedAddress.city);
        }

        [Fact]
        public async Task UpdateAddressAsync_WithValidAddress_UpdatesAddress()
        {
            var address = await _addressService.GetAddressByIdAsync(1);
            address.street = "456 Updated St";
            address.city = "Updated City";
            address.postal_code = "12345";

            await _addressService.UpdateAddressAsync(address);
            var updatedAddress = await _addressService.GetAddressByIdAsync(1);

            Assert.Equal("456 Updated St", updatedAddress.street);
            Assert.Equal("Updated City", updatedAddress.city);
            Assert.Equal("12345", updatedAddress.postal_code);
        }

        [Fact]
        public async Task DeleteAddressAsync_WithValidId_DeletesAddress()
        {
            await _addressService.DeleteAddressAsync(1);
            var deletedAddress = await _addressService.GetAddressByIdAsync(1);

            Assert.Null(deletedAddress);
        }

        [Fact]
        public async Task AddressExistsAsync_WithValidId_ReturnsTrue()
        {
            var exists = await _addressService.AddressExistsAsync(1);

            Assert.True(exists);
        }

        [Fact]
        public async Task AddressExistsAsync_WithInvalidId_ReturnsFalse()
        {
            var exists = await _addressService.AddressExistsAsync(999);

            Assert.False(exists);
        }

        [Fact]
        public async Task SaveAddressAsync_WithNewAddress_AddsAddress()
        {
            var address = new Address
            {
                id = 0, // New address (no ID)
                street = "202 New St",
                city = "Decatur",
                state = "IL",
                postal_code = "62521",
                country = "USA"
            };

            var savedAddress = await _addressService.SaveAddressAsync(address);

            Assert.NotNull(savedAddress);
            Assert.True(savedAddress.id > 0);
            Assert.Equal("202 New St", savedAddress.street);
            Assert.Equal("Decatur", savedAddress.city);
        }

        [Fact]
        public async Task SaveAddressAsync_WithExistingAddress_UpdatesAddress()
        {
            var existingAddress = await _addressService.GetAddressByIdAsync(2);
            existingAddress.street = "Updated via Save";

            var savedAddress = await _addressService.SaveAddressAsync(existingAddress);
            var retrievedAddress = await _addressService.GetAddressByIdAsync(2);

            Assert.Equal("Updated via Save", savedAddress.street);
            Assert.Equal("Updated via Save", retrievedAddress.street);
        }

        [Fact]
        public async Task GetAllAddressesAsync_WhenEmpty_ReturnsEmptyList()
        {
            // Delete all addresses first
            await _addressService.DeleteAddressAsync(1);
            await _addressService.DeleteAddressAsync(2);
            await _addressService.DeleteAddressAsync(3);

            var result = await _addressService.GetAllAddressesAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task AddAddressAsync_MultipleAddresses_AllAddedCorrectly()
        {
            var address1 = new Address
            {
                id = 10,
                street = "100 First St",
                city = "First City",
                state = "IL",
                postal_code = "11111",
                country = "USA"
            };

            var address2 = new Address
            {
                id = 11,
                street = "200 Second St",
                city = "Second City",
                state = "IL",
                postal_code = "22222",
                country = "USA"
            };

            await _addressService.AddAddressAsync(address1);
            await _addressService.AddAddressAsync(address2);

            var allAddresses = await _addressService.GetAllAddressesAsync();

            Assert.Equal(5, allAddresses.Count); // 3 original + 2 new
            Assert.Contains(allAddresses, a => a.id == 10);
            Assert.Contains(allAddresses, a => a.id == 11);
        }
    }
}