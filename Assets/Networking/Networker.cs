using REP2P;
using REP2P.Facepunch.Steamworks;
using Steamworks;
using System.Collections.Generic;
using UnityEngine;

namespace Networking
{
    public class Networker : MonoBehaviour
    {
        public enum MessageIds : int
        {
            Movement = 0,
        }
        public static Networker Instance;
        public Dictionary<string, PlayerNetwork> networkPlayers = new();
        public PlayerNetwork networkPlayerPrefab;
        public Transform localPlayerTransform;
        public P2PClient Client { get; set; }
        public SteamP2PClient SteamP2PClient { get; set; } = new SteamP2PClient();
        private void Start() {
            Client = new P2PClient(SteamP2PClient);
            if (Instance) {
                Destroy(gameObject);
                return;
            }
            SteamClient.Init(480);
            P2PLogger.Initialize(Debug.Log, Debug.LogWarning, Debug.LogError, Debug.LogException);
            SteamMatchmaking.OnLobbyEntered += SteamMatchmaking_OnLobbyEntered;
            Client.ClientConnected += (_, connection) =>
            {
                if (!networkPlayers.ContainsKey(connection.Connection.Address))
                {
                    var player = Instantiate(networkPlayerPrefab);
                    networkPlayers.Add(connection.Connection.Address, player);
                }
            };
            Client.ClientDisconnected += P2PNetwork_clientDisconnected;
            //P2PNetwork.
            Client.MessageReceived += Client_MessageReceived;
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Client_MessageReceived(object sender, P2PMessageReceivedEventArgs e)
        {
            switch (e.MessageId)
            {
                case (int)MessageIds.Movement:
                    HandleMovePacket(e.FromConnection, e.Message);
                    break;
            }
        }

        private void P2PNetwork_clientDisconnected(object sender, P2PClientDisconnectedEventArgs obj)
        {
            if (networkPlayers.ContainsKey(obj.Address))
            {
                Destroy(networkPlayers[obj.Address].gameObject);
                networkPlayers.Remove(obj.Address);
            }
        }

        private void SteamMatchmaking_OnLobbyEntered(Steamworks.Data.Lobby obj)
        {
            lobbyId = obj.Id.Value.ToString();
        }

        string address = "";
        string lobbyId;

        private void OnGUI()
        {
            if(GUILayout.Button("Host")) HostGame();
            address = GUILayout.TextField(address);
            if (GUILayout.Button("Connect")) Client.Connect(address);

            GUILayout.TextField(lobbyId);
            GUILayout.Label("NetId" + netInstanceId);
            //P2PNetwork.debug = GUILayout.Toggle(P2PNetwork.debug, "Debug");

            if (GUILayout.Button("Disconnect")) Client.Disconnect();
        }

        private void OnApplicationQuit() {
            Client.Disconnect();
        }

        public void HostGame() {
            Client.CreateSession();
        }
        private string netInstanceId;
        private void FixedUpdate() {
            if (Client.IsMasterClient)
            {
                netInstanceId = GetInstanceID().ToString();
                Client.SetSessionData("net", netInstanceId);
            }
            else
            {
                netInstanceId = Client.GetSessionData("net");
            }
            if (Client.IsConnected) {
                Client.Update();
                using(P2PMessage message = new P2PMessage((int)MessageIds.Movement))
                {
                    message.Write(localPlayerTransform.position);

                    Client.SendToAll(message, new string[] {Client.Connection.Address}, P2PSendMode.Unreliable);
                }
            }
        }

        private void HandleMovePacket(P2PConnection sender, P2PMessage message) {
            if (!networkPlayers.ContainsKey(sender.Address))
            {
                return;
            }
            var pos = message.ReadVector3();
            var player = networkPlayers[sender.Address];
            player.transform.position = pos;
        }
    }
}