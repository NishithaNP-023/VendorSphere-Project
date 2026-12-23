using VendorSphere.Api.Domain;
using VendorSphere.Api.Exceptions;
using VendorSphere.Api.Infrastructure;
using VendorSphere.Api.Models;
using VendorSphere.Api.Dtos;

namespace VendorSphere.Api.Services
{
    public class DeliveryValidator(IClock clock)
    {
        public void Validate(PurchaseOrder order, Poline line, RecordDeliveryRequest request)
        {
            RequireOrderIsOpen(order);
            RequireReceivedAtLeastOne(request);
            RequireRejectedNotAboveInspected(request);
            RequireInspectedNotAboveReceived(request);
            RequireDateInValidRange(order, request);
            RequireAcceptedWithinPending(line, request);
        }

        private static void RequireOrderIsOpen(PurchaseOrder order)
        {
            if (!OrderRules.IsOpen(order.Status))
                throw new BusinessRuleException($"Order is {order.Status} and cannot receive deliveries.");
        }

        private static void RequireReceivedAtLeastOne(RecordDeliveryRequest request)
        {
            if (request.ReceivedQty < 1)
                throw new BusinessRuleException("Received quantity must be at least 1.");
        }

        private static void RequireInspectedNotAboveReceived(RecordDeliveryRequest request)
        {
            if (request.InspectedQty > request.ReceivedQty)
                throw new BusinessRuleException("Inspected quantity cannot exceed received quantity.");
        }

        private static void RequireRejectedNotAboveInspected(RecordDeliveryRequest request)
        {
            if (request.RejectedQty > request.InspectedQty)
                throw new BusinessRuleException("Rejected quantity cannot exceed inspected quantity.");
        }

        private void RequireDateInValidRange(PurchaseOrder order, RecordDeliveryRequest request)
        {
            if (request.DeliveryDate > clock.Today)
                throw new BusinessRuleException("Delivery date cannot be in the future.");
            if (request.DeliveryDate < order.OrderDate)
                throw new BusinessRuleException("Delivery date cannot be before the order date.");
        }

        private static void RequireAcceptedWithinPending(Poline line, RecordDeliveryRequest request)
        {
            var accepted = request.ReceivedQty - request.RejectedQty;
            if (accepted > line.PendingQty)
                throw new BusinessRuleException($"Only {line.PendingQty} units are still pending on this line.");
        }
    }
}
