using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;


namespace wcf_chat
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.
    [ServiceContract (CallbackContract = typeof(IServerChatCallback))]
    public interface IServiceChat
    {
        [OperationContract]

        int Connect(string Name);

        [OperationContract]
        void Disconnect(int id);

        [OperationContract(IsOneWay = true)]
        void SendMsg(string message, int id);

        [OperationContract(IsOneWay = true)]
        void Ping();
        [OperationContract(IsOneWay = true)]
        void GetUserServer(string name_userб, int id);
        [OperationContract(IsOneWay = true)]
        void SendMessageToUser(string message, int id_sender, int id_receiver);
        [OperationContract]
        ServerUser GetUserFromID(int id);
    }
    public interface IServerChatCallback
    {
        [OperationContract (IsOneWay = true)]
        void MsgCallback(string message);
        [OperationContract(IsOneWay = true)]
        void ErrorMessage(string message);
        [OperationContract(IsOneWay = true)]
        void GetUserCallBack(ServerUser user);
        [OperationContract(IsOneWay = true)]
        void MsgCallBackToUser(string message, string header_sender, string header_receiver);
        [OperationContract(IsOneWay = true)]
        void CreateChatToReceiver(ServerUser user_sender);
        [OperationContract(IsOneWay = true)]
        void ChangeColorToMessage(string solidColor);
        [OperationContract]
        string GetColorFromSender();
        
        
    }
    public interface IServerKeepAlive
    {
        [OperationContract(IsOneWay = true)]
        void KeepConnectionAlive(ServiceHost host);    
    }
    
}
