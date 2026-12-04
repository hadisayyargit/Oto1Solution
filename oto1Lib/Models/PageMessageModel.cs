using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.Messaging.Messages;

namespace oto1.Models
{
    public class PageMessageModel : ValueChangedMessage<bool>
    {
        public PageMessageModel() : base(true) 
        { 
        }
    }


}
