using System;

namespace SMIUCarpool.Models
{
    public class Message
    {
        public string MessageID { get; set; }
        public string RideID { get; set; }
        public string SenderID { get; set; }
        public string ReceiverID { get; set; }
        public string MessageText { get; set; }
        public string SentAt { get; set; }
        public bool IsRead { get; set; }

        public Message(string rideID, string senderID, string receiverID, string text)
        {
            MessageID = Guid.NewGuid().ToString(); 
            RideID = rideID;
            SenderID = senderID;
            ReceiverID = receiverID;
            MessageText = text;
            SentAt = DateTime.Now.ToString(); 
            IsRead = false;
        }
    }
}