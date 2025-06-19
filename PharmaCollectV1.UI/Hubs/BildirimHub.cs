using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using System.Collections.Concurrent;

namespace PharmaCollectV1.UI.Hubs
{
    public class BildirimHub : Hub
    {
        // Kullanıcı bağlantılarını takip etmek için
        private static readonly ConcurrentDictionary<string, string> _userConnections = new();

        // Bağlantı kurulduğunda
        public override async Task OnConnectedAsync()
        {
            // Gerçek uygulamada burası HttpContext.User.Identity.Name veya UserId olacak
            string userId = Context.ConnectionId; // Şimdilik ConnectionId kullanıyoruz
            _userConnections.TryAdd(userId, Context.ConnectionId);
            
            await base.OnConnectedAsync();
        }

        // Bağlantı koparıldığında
        public override async Task OnDisconnectedAsync(Exception exception)
        {
            string userId = Context.ConnectionId;
            _userConnections.TryRemove(userId, out _);
            
            await base.OnDisconnectedAsync(exception);
        }

        // Tüm istemcilere mesaj gönderme
        public async Task BildirimGonder(string mesaj)
        {
            await Clients.All.SendAsync("BildirimAl", mesaj);
        }

        // Belirli bir kullanıcıya mesaj gönderme
        public async Task YeniBildirimGonder(string kullaniciId, string mesaj)
        {
            if (_userConnections.TryGetValue(kullaniciId, out string connectionId))
            {
                await Clients.Client(connectionId).SendAsync("YeniBildirim", mesaj);
            }
        }

        // Eczane grubuna mesaj gönderme (gelecekte role-based için)
        public async Task EczaneyeBildirimGonder(string mesaj)
        {
            await Clients.Group("Eczane").SendAsync("YeniBildirim", mesaj);
        }
    }
}
