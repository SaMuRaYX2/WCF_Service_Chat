using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mime;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.Text;
using System.Threading;
using System.ServiceModel.Channels;
using System.ComponentModel.Design;

namespace wcf_chat
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in both code and config file together.
    [ServiceBehavior (InstanceContextMode = InstanceContextMode.Single,ConcurrencyMode = ConcurrencyMode.Multiple)]
    public class ServiceChat : IServiceChat
    {
        List<ServerUser> users = new List<ServerUser>();
        int NextId = 1;
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"History_of_users","all_users.txt");
        bool first_connection = false;
        //public SemaphoreSlim semaphoreSlim = new SemaphoreSlim(1,1);
        
        public List<ServerUser> GetUsers()
        {
            try
            {
                List<ServerUser> all_users = new List<ServerUser>();
                using (StreamReader reader = new StreamReader(path))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        all_users.Add(CreateUserFromFile(line));
                    }
                }
                return all_users;
            }
            catch (Exception ex)
            {
                int id_user = Return_ID_of_CurrentUser();
                if (id_user != -1)
                {
                    SendErrorMessage(ex.Message, id_user);
                }
                return new List<ServerUser>();
            }
        }
        public int Find_Last_Index_User()
        {
            int index = 0;
            using (StreamReader reader = new StreamReader(path))
            { 
                string line;
                while((line = reader.ReadLine()) != null)
                {
                    index++;
                }
            }
            return index;
        }
        public void GetUserServer(string name, int id)
        {
            ServerUser user = GetUser(name);
            ServerUser client = users.FirstOrDefault(x => x.ID == id);
            if (client != null)
            {
                client.operationContext.GetCallbackChannel<IServerChatCallback>().GetUserCallBack(user);
            }
        }
        public ServerUser GetUser(string name)
        {
            try
            {   
                ServerUser user = new ServerUser();
                
                using (StreamReader reader = new StreamReader(path))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        user = CreateUserFromFile(line);
                        if (user.Name == name)
                        {
                            
                            return user;
                            
                        }
                    }
                }


                return user = new ServerUser
                {
                    Name = "",
                    ID = -1
                };
                
            }
            catch (Exception ex)
            {
                int id_user = Return_ID_of_CurrentUser();
                if (id_user != -1)
                {
                    SendErrorMessage(ex.Message, id_user);
                }
                return new ServerUser
                {
                    Name = "",
                    ID = -1
                };
            }
        }
        public ServerUser GetUserFromID(int id)
        {
            try
            {
                foreach (ServerUser user in users)
                {
                    if (user.ID == id)
                    {
                        return user;
                    }

                }
                return new ServerUser
                {
                    ID = -1,
                    Name = ""
                };
            }
            catch(Exception ex)
            {
                int id_user = Return_ID_of_CurrentUser();
                if (id_user != -1)
                {
                    SendErrorMessage(ex.Message, id_user);
                }
                return null;
            }
        }
        public ServerUser CreateUserFromFile(string line)
        {
            try
            {
                ServerUser user = new ServerUser();
                string[] parts = line.Split('#');
                user.ID = int.Parse(parts[0]);
                user.Name = parts[1];
                return user;
            }
            catch(Exception ex)
            {
                int id_user = Return_ID_of_CurrentUser();
                if(id_user != -1)
                {
                    SendErrorMessage(ex.Message, id_user);
                }
                return null;
            }
        }
        private void Write_UserToFile(ServerUser user)
        {
            try
            {
                using (FileStream fs = new FileStream(path, FileMode.Append, FileAccess.Write))
                {
                    byte[] content = new UTF8Encoding(true).GetBytes(user.ID + "#" + user.Name + "#" + "\n");
                    fs.Write(content, 0, content.Length);
                }
            }
            catch (Exception ex)
            {
                int id_user = Return_ID_of_CurrentUser();
                if (id_user != -1)
                {
                    SendErrorMessage(ex.Message, id_user);
                }
            }
        }
        private void Delete_UserFromFile(ServerUser user)
        {
            try
            {
                List<string> all_line = new List<string>();
                using (StreamReader reader = new StreamReader(path))
                {
                    string line;

                    while ((line = reader.ReadLine()) != null)
                    {
                        if (!line.Contains(user.Name) && !line.Contains(user.ID.ToString()))
                        {
                            all_line.Add(line + "\n");
                        }
                    }
                }
                using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    foreach (var line in all_line)
                    {
                        byte[] content = new UTF8Encoding(true).GetBytes(line);
                        fs.Write(content, 0, content.Length);
                    }
                }
            }
            catch (Exception ex)
            {
                int id_user = Return_ID_of_CurrentUser();
                if (id_user != -1)
                {
                    SendErrorMessage(ex.Message, id_user);
                }
            }
        }
        public int Connect(string Name)
        {
            try
            {
                if (!first_connection)
                {
                    NextId = Find_Last_Index_User();
                    NextId += 1;
                    first_connection = true;
                }
                ServerUser user = GetUser(Name);
                if (user.ID == -1)
                {
                    user = new ServerUser
                    {
                        Name = Name,
                        ID = NextId,
                        operationContext = OperationContext.Current,
                        remoteEndpointProperty = GetClientIdentifier()
                    };
                    NextId++;
                    Write_UserToFile(user);
                }
                else
                {
                    user.remoteEndpointProperty = GetClientIdentifier();
                    user.operationContext = OperationContext.Current;
                }



                //SendMsg(" - " + $"{user.Name}" + " підключився до чату!!!", 0);
                users.Add(user);
                return user.ID;

            }
            catch (Exception ex)
            {
                int id_user = Return_ID_of_CurrentUser();
                if (id_user != -1)
                {
                    SendErrorMessage(ex.Message, id_user);
                }
                return -1;
            }
        }

        public void Disconnect(int id)
        {
            try
            {
                var user = users.FirstOrDefault(x => x.ID == id);
                if (user != null)
                {
                    users.Remove(user);
                    //SendMsg(" - " + $"{user.Name}" + " покинув чат!!!", 0);
                }
            }
            catch (Exception ex)
            {
                int id_user = Return_ID_of_CurrentUser();
                if (id_user != -1)
                {
                    SendErrorMessage(ex.Message, id_user);
                }
                
            }
        }

        private int Return_ID_of_CurrentUser()
        {
            int id_user = -1;
            var current_endpoint_of_user = GetClientIdentifier();
            if (string.IsNullOrEmpty(current_endpoint_of_user))
                return id_user;
            foreach (var user in users)
            {
                if (user.remoteEndpointProperty == current_endpoint_of_user)
                {
                    id_user = user.ID;
                    break;
                }
                else
                {
                    continue;
                }
            }
            return id_user;
        }
        private string GetClientIdentifier()
        {
            var context = OperationContext.Current;
            var endpoint = context.IncomingMessageProperties[RemoteEndpointMessageProperty.Name] as RemoteEndpointMessageProperty;
            return endpoint != null ? $"{endpoint.Address}:{endpoint.Port}" : null;
        }
        public void Ping()
        {

        }
        public void SendErrorMessage(string message, int id)
        {
            string answer = DateTime.Now.ToShortTimeString();
            var user = users.FirstOrDefault(x => x.ID == id);
            if(user != null)
            {
                answer += $" => {message}";
                user.operationContext.GetCallbackChannel<IServerChatCallback>().ErrorMessage(answer);
            }
        }
        public void SendMsg(string message, int id)
        {
            try
            {
                var user = users.FirstOrDefault(x => x.ID == id);
                string brush = user.operationContext.GetCallbackChannel<IServerChatCallback>().GetColorFromSender();
                foreach (var item in users)
                {
                    string answer = DateTime.Now.ToShortTimeString();                     
                    answer += " - " + user.Name + " <--> ";
                    answer += message;
                    item.operationContext.GetCallbackChannel<IServerChatCallback>().ChangeColorToMessage(brush);
                    item.operationContext.GetCallbackChannel<IServerChatCallback>().MsgCallback(answer);

                }
            }
            catch (Exception ex)
            {
                int id_user = Return_ID_of_CurrentUser();
                if (id_user != -1)
                {
                    SendErrorMessage(ex.Message, id_user);
                }
            }
        }

        public void SendMessageToUser(string message, int id_sender, int id_receiver)
        {
            try
            {
                string answer = DateTime.Now.ToShortTimeString();
                var user_receiver = users.FirstOrDefault(x => x.ID == id_receiver);
                var user_sender = users.FirstOrDefault(x => x.ID == id_sender);
                if (user_receiver != null)
                {
                    answer += " - " + user_sender.Name + " <--> ";
                    answer += message;
                    user_receiver.operationContext.GetCallbackChannel<IServerChatCallback>().CreateChatToReceiver(user_sender);
                    string color = user_sender.operationContext.GetCallbackChannel<IServerChatCallback>().GetColorFromSender();
                    user_receiver.operationContext.GetCallbackChannel<IServerChatCallback>().ChangeColorToMessage(color);
                    user_receiver.operationContext.GetCallbackChannel<IServerChatCallback>().MsgCallBackToUser(answer, user_sender.Name, user_receiver.Name);
                    user_sender.operationContext.GetCallbackChannel<IServerChatCallback>().MsgCallBackToUser(answer, user_sender.Name, user_receiver.Name);
                }
                else
                {
                    answer += " - " + user_sender.Name + " <--> ";
                    answer += "User is offline!!!";
                    user_sender.operationContext.GetCallbackChannel<IServerChatCallback>().MsgCallBackToUser(answer, user_sender.Name, user_receiver.Name);
                }
            }
            catch (Exception ex)
            {
                int id_user = Return_ID_of_CurrentUser();
                if (id_user != -1)
                {
                    SendErrorMessage(ex.Message, id_user);
                }
            }
        }
    }
}
