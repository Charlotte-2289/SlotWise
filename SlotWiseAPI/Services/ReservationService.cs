using SlotWiseAPI.Data;
using SlotWiseAPI.Dtos;

namespace SlotWiseAPI.Services
{
    public class ReservationService : IReservationService
    {
        public readonly ApplicationContext _context;

        public ReservationService(ApplicationContext context)
        {
            _context = context;
        }

        Task<bool> IReservationService.CancelReservationAsync(Guid reservationId, Guid userId)
        {
            throw new NotImplementedException();
        }

        Task<ReservationResponse> IReservationService.CreateReservationAsync(Guid userId, CreateReservation dto)
        {
            throw new NotImplementedException();
        }

        Task<ReservationResponse> IReservationService.GetReservationById(Guid reservationId, Guid userId)
        {
            throw new NotImplementedException();
        }

        Task<List<ReservationResponse>> IReservationService.GetUserReservationsAsync(Guid userId)
        {
            throw new NotImplementedException();
        }

        Task<ReservationResponse> IReservationService.UpdateReservationAsync(Guid reservationId, Guid userId, UpdateReservation dto)
        {
            throw new NotImplementedException();
        }
    }
}
