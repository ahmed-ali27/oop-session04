
using OopS1.Practical;
using System;

namespace OopS1
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments = new Shipment[20]; // أقصى حاجة 20

        public string CenterName { get; private set; }

        #region CTOR
        public DeliveryCenter(string name)
        {
            this.CenterName = name;
        }
        #endregion

        #region Indexer
        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= shipments.Length)
                    return default!;

                return shipments[index];
            }
            set
            {
                if (index < 0 || index >= shipments.Length)
                    return;

                shipments[index] = value;
            }
        }
        #endregion

        #region IndexerWithTrackingCode
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null &&
                        trackingCode == shipments[i].TrackingCode)
                    {
                        return shipments[i];
                    }
                }

                return null!;
            }
        }
        #endregion

        #region AddShipment
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }
        #endregion

        #region RemoveShipment
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null &&
                    trackingCode == shipments[i].TrackingCode)
                {
                    shipments[i] = default;
                    return true;
                }
            }

            return false;
        }
        #endregion

        #region PrintShipment
        public void PrintAllShipments()
        {
            foreach (var item in shipments)
            {
                if (item != null)
                {
                    item.PrintShipment();
                }
            }
        }
        #endregion

        #region PrintTrackingStatuses
        public void PrintTrackingStatuses()
        {
            foreach (var item in shipments)
            {
                if (item != null)
                {
                    ITrackable trackable = (ITrackable)item;
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }

        internal void AddShipment(object standard)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
