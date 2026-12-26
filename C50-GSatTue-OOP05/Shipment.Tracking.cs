using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP05
{
    internal abstract partial class Shipment
    {
        public string TrackingStatus { get; set; } = "In Transit";

        public string GetStatus()
        {
            return TrackingStatus;
        }

        partial void OnTrackingStatusChanged(string newStatus);

        public void UpdateTrackingStatus(string newStatus)
        {
            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }
    }
}
