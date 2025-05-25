using RideAlong.Logic.IRepositories;
using RideAlong.Logic.Models;

public class MessagingService
{
    private readonly IMessageRepository _messageRepository;
    private readonly IContactRepository _contactRepository;
    private readonly IUserRepository _userRepository;

    public MessagingService(
        IMessageRepository messageRepository,
        IContactRepository contactRepository,
        IUserRepository userRepository)
    {
        _messageRepository = messageRepository;
        _contactRepository = contactRepository;
        _userRepository = userRepository;
    }

    public async Task<List<Message>> GetMessagesForUserAsync(int userId)
    {
        return await _messageRepository.GetMessagesByUserIdAsync(userId);
    }

    public async Task<List<Message>> GetMessagesBetweenUsersAsync(int userId, int contactId)
    {
        return await _messageRepository.GetMessagesBetweenUsersAsync(userId, contactId);
    }

    public async Task<List<Contact>> GetContactsAsync(int userId)
    {
        return await _contactRepository.GetContactsByUserIdAsync(userId);
    }

    public async Task SendMessageAsync(int senderId, int receiverId, string content)
    {
        if (string.IsNullOrEmpty(content))
            throw new ArgumentException("Message cannot be empty.");

        if (content.Length > 500)
            throw new ArgumentException("Message cannot exceed 500 characters.");

        if (senderId == receiverId)
            throw new ArgumentException("You cannot message yourself.");

        // Verify both users exist
        if (!await _userRepository.ExistsAsync(senderId) || !await _userRepository.ExistsAsync(receiverId))
            throw new ArgumentException("One or both users do not exist.");

        // Add contact if not already exists (bidirectional)
        if (!await _contactRepository.ContactExistsAsync(senderId, receiverId))
        {
            await _contactRepository.AddAsync(new Contact(senderId, receiverId));
        }

        // Also add the reverse contact so both users can see each other
        if (!await _contactRepository.ContactExistsAsync(receiverId, senderId))
        {
            await _contactRepository.AddAsync(new Contact(receiverId, senderId));
        }

        // Create and save message
        var message = new Message(senderId, receiverId, content);
        await _messageRepository.AddAsync(message);
    }

    public async Task<bool> CreateContactAsync(int userId, int contactUserId)
    {
        if (userId == contactUserId)
            throw new ArgumentException("You cannot add yourself as a contact.");

        if (!await _userRepository.ExistsAsync(userId) || !await _userRepository.ExistsAsync(contactUserId))
            throw new ArgumentException("One or both users do not exist.");

        if (await _contactRepository.ContactExistsAsync(userId, contactUserId))
            return false;

        try
        {
            await _contactRepository.AddAsync(new Contact(userId, contactUserId));
        }
        catch (Exception ex)
        {
            throw new Exception("Failed to add contact: " + ex.InnerException?.Message ?? ex.Message, ex);
        }

        return true;
    }


    public async Task DeleteMessageAsync(int messageId)
    {
        await _messageRepository.DeleteAsync(messageId);
    }

    public async Task<bool> ContactExistsAsync(int userId, int contactUserId)
    {
        return await _contactRepository.ContactExistsAsync(userId, contactUserId);
    }
}