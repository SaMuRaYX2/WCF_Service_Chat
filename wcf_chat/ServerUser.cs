using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.ServiceModel;

namespace wcf_chat
{
    [DataContract]
    public class ServerUser
    {
        [DataMember]
        private int _id;
        [DataMember]
        private string _name;

        private OperationContext _operationContext;
        [DataMember]
        
        private string _remoteEndpointProperty;
        
        [DataMember]

        public string remoteEndpointProperty
        {
            get { return _remoteEndpointProperty; }
            set 
            { 
                _remoteEndpointProperty = value;
                OnPropertyChanged();
            }
        }
        [DataMember]
        public int ID {
            get
            {
                return _id;
            }
            set
            {
                _id = value;
                OnPropertyChanged();
            }
        }
        [DataMember]
        public string Name {
            get
            {
                return _name;
            }
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }
        [DataMember]
        public List<string> Options { get; set; } = new List<string> { "Delete user", "Add to chat" };
        [DataMember]
        public string SelectedOption { get; set; } = "Add to chat";

        public OperationContext operationContext {
            get
            {
                return _operationContext;
            }
            set
            {
                _operationContext = value;
            }
        }
        
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
