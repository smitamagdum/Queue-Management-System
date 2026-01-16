using System;
using System.Threading.Tasks;
using Microsoft.AspNet.SignalR;

namespace HospitalQueueSystemAPI.Hubs
{
    public class NotificationHub : Hub
    {
        // ====================================================
        // 1️⃣ CLIENT CONNECTED → AUTO JOIN GROUP(S)
        // ====================================================
        public override Task OnConnected()
        {
            string subCategoryId = Context.QueryString["subCategoryId"];
            string counterId = Context.QueryString["counterId"];

            if (!string.IsNullOrEmpty(subCategoryId))
            {
                string group = $"SubCategory_{subCategoryId}";
                Groups.Add(Context.ConnectionId, group);
                System.Diagnostics.Debug.WriteLine($"[JOIN] {Context.ConnectionId} → {group}");
            }

            if (!string.IsNullOrEmpty(counterId))
            {
                string group = $"Counter_{counterId}";
                Groups.Add(Context.ConnectionId, group);
                System.Diagnostics.Debug.WriteLine($"[JOIN] {Context.ConnectionId} → {group}");
            }

            return base.OnConnected();
        }

        // ====================================================
        // 2️⃣ CLIENT DISCONNECTED
        // ====================================================
        public override Task OnDisconnected(bool stopCalled)
        {
            string subCategoryId = Context.QueryString["subCategoryId"];
            string counterId = Context.QueryString["counterId"];

            if (!string.IsNullOrEmpty(subCategoryId))
            {
                string group = $"SubCategory_{subCategoryId}";
                Groups.Remove(Context.ConnectionId, group);
                System.Diagnostics.Debug.WriteLine($"[LEAVE] {Context.ConnectionId} → {group}");
            }

            if (!string.IsNullOrEmpty(counterId))
            {
                string group = $"Counter_{counterId}";
                Groups.Remove(Context.ConnectionId, group);
                System.Diagnostics.Debug.WriteLine($"[LEAVE] {Context.ConnectionId} → {group}");
            }

            return base.OnDisconnected(stopCalled);
        }

        // ====================================================
        // 3️⃣ MANUAL JOIN / LEAVE (OPTIONAL FROM FRONTEND)
        // ====================================================
        public Task JoinSubCategoryGroup(int subCategoryId)
        {
            return Groups.Add(Context.ConnectionId, $"SubCategory_{subCategoryId}");
        }

        public Task LeaveSubCategoryGroup(int subCategoryId)
        {
            return Groups.Remove(Context.ConnectionId, $"SubCategory_{subCategoryId}");
        }

        public Task JoinCounterGroup(int counterId)
        {
            return Groups.Add(Context.ConnectionId, $"Counter_{counterId}");
        }

        public Task LeaveCounterGroup(int counterId)
        {
            return Groups.Remove(Context.ConnectionId, $"Counter_{counterId}");
        }

        // ====================================================
        // 4️⃣ BROADCAST METHODS (USED BY CONTROLLERS)
        // ====================================================

        // 🔥 A. When new token is generated
        public static void BroadcastTokenGenerated(int subCategoryId, object data)
        {
            var hub = GlobalHost.ConnectionManager.GetHubContext<NotificationHub>();

            hub.Clients.Group($"SubCategory_{subCategoryId}")
                .receiveToken(data);

            System.Diagnostics.Debug.WriteLine($"[PUSH] New Token → SubCategory_{subCategoryId}");
        }

        // 🔥 B. When token status changes (CALL/HOLD/DONE)
        public static void BroadcastStatusChanged(int subCategoryId, object data)
        {
            var hub = GlobalHost.ConnectionManager.GetHubContext<NotificationHub>();

            hub.Clients.Group($"SubCategory_{subCategoryId}")
                .receiveTokenStatus(data);

            System.Diagnostics.Debug.WriteLine($"[PUSH] Status Update → SubCategory_{subCategoryId}");
        }

        // 🔥 C. Push to SPECIFIC COUNTER only
        public static void BroadcastToCounter(int counterId, object data)
        {
            var hub = GlobalHost.ConnectionManager.GetHubContext<NotificationHub>();

            hub.Clients.Group($"Counter_{counterId}")
                .receiveCounterUpdate(data);

            System.Diagnostics.Debug.WriteLine($"[PUSH] Counter Update → Counter_{counterId}");
        }

        // 🔥 D. DISPLAY REFRESH EVENT (TV screen)
        public static void BroadcastDisplayRefresh(int subCategoryId)
        {
            var hub = GlobalHost.ConnectionManager.GetHubContext<NotificationHub>();

            hub.Clients.Group($"SubCategory_{subCategoryId}")
                .refreshDisplay(new
                {
                    Refresh = true,
                    SubCategoryId = subCategoryId
                });

            System.Diagnostics.Debug.WriteLine($"[PUSH] Display Refresh → SubCategory_{subCategoryId}");
        }
    }
}
