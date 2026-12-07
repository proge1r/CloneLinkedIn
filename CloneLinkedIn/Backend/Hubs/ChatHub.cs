using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace CloneLinkedIn.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        public async Task JoinConversation(string otherUserId)
        {
            var currentUserId = Context.UserIdentifier;
            if (!string.IsNullOrEmpty(currentUserId) && !string.IsNullOrEmpty(otherUserId))
            {
                var roomName = GetRoomName(currentUserId, otherUserId);
                await Groups.AddToGroupAsync(Context.ConnectionId, roomName);
            }
        }

        public static string GetRoomName(string userA, string userB)
        {
            return string.CompareOrdinal(userA, userB) < 0
                ? $"chat_{userA}_{userB}"
                : $"chat_{userB}_{userA}";
        }
    }
}