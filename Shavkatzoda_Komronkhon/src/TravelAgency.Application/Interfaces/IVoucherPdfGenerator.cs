using TravelAgency.Domain.Entities;

namespace TravelAgency.Application.Interfaces;

public interface IVoucherPdfGenerator
{
    byte[] GenerateVoucherPdf(Booking booking, Tour tour);
}
