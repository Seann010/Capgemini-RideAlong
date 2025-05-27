using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RideAlong.Logic.Models;
using RideAlong.Logic.Services;
using UnitTest.Logic.Repositories;
using Xunit;

namespace UnitTest.Logic.Services
{
    public class MessagingServiceTests
    {
        private readonly MessagingService _messagingService;
        private readonly TestMessageRepository _messageRepo;
        private readonly TestContactRepository _contactRepo;
        private readonly TestUserRepository _userRepo;


        public MessagingServiceTests()
        {
            _messageRepo = new TestMessageRepository();
            _messageRepo.ClearMessages(); // <-- hier
            _contactRepo = new TestContactRepository();
            _userRepo = new TestUserRepository();

            _messagingService = new MessagingService(_messageRepo, _contactRepo, _userRepo);
        }

        [Fact]
        public async Task SendMessageAsync_ValidMessage_AddsMessage()
        {
            await _messagingService.SendMessageAsync(1, 2, "Hello from 1 to 2");

            var messages = await _messageRepo.GetMessagesBetweenUsersAsync(1, 2);

            Assert.Single(messages);
            Assert.Equal("Hello from 1 to 2", messages[0].Content);
        }

        [Fact]
        public async Task SendMessageAsync_InvalidUsers_ThrowsException()
        {
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _messagingService.SendMessageAsync(1, 999, "Invalid user"));
        }

        [Fact]
        public async Task SendMessageAsync_EmptyContent_ThrowsException()
        {
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _messagingService.SendMessageAsync(1, 2, ""));
        }

        [Fact]
        public async Task GetMessagesForUserAsync_ReturnsUserMessages()
        {
            await _messagingService.SendMessageAsync(1, 2, "Hi");
            await _messagingService.SendMessageAsync(2, 1, "Hello");

            var messages = await _messagingService.GetMessagesForUserAsync(1);

            Assert.Equal(2, messages.Count);
        }

        [Fact]
        public async Task CreateContactAsync_AddsContact_WhenNotExists()
        {
            bool result = await _messagingService.CreateContactAsync(1, 2);

            //Assert.True(result, "Contact should be created successfully.");
            Assert.True(await _contactRepo.ContactExistsAsync(1, 2));
        }

        [Fact]
        public async Task CreateContactAsync_WhenAlreadyExists_ReturnsFalse()
        {
            await _contactRepo.AddAsync(new Contact(1, 2));
            bool result = await _messagingService.CreateContactAsync(1, 2);

            Assert.False(result);
        }

        [Fact]
        public async Task DeleteMessageAsync_RemovesMessage()
        {
            var message = new Message(1, 2, "Test delete") { Id = 99 };
            await _messageRepo.AddAsync(message);

            await _messagingService.DeleteMessageAsync(99);

            Assert.False(await _messageRepo.ExistsAsync(99));
        }

        [Fact]
        public async Task ContactExistsAsync_ReturnsCorrectResult()
        {
            await _contactRepo.AddAsync(new Contact(1, 2));
            bool exists = await _messagingService.ContactExistsAsync(1, 2);

            Assert.True(exists);

            bool notExists = await _messagingService.ContactExistsAsync(2, 3);
            Assert.False(notExists);
        }
    }
}
