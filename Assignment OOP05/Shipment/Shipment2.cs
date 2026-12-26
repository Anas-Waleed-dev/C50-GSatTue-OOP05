using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP05.Shipment
{
    
        public partial class Shipment
        {
            private string _trackingStatus = "In Transit";

            public string GetTrackingStatus()
            {
                return _trackingStatus;
            }

            public void UpdateTrackingStatus(string newStatus)
            {
                if (!string.IsNullOrWhiteSpace(newStatus))
                {
                    _trackingStatus = newStatus;
                }
            OnTrackingStatusChanged(newStatus);
            }
            //partial method
            partial void OnTrackingStatusChanged(string newStatus);
        }
    }

