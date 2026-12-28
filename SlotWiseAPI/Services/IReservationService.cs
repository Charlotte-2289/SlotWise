using SlotWiseAPI.Dtos;

namespace SlotWiseAPI.Services
{
    public interface IReservationService
    {
        Task<ReservationResponse> CreateReservationAsync(Guid userId,  CreateReservation dto);
        Task<List<ReservationResponse>> GetUserReservationsAsync(Guid userId);
        Task<ReservationResponse> UpdateReservationAsync(Guid reservationId, Guid userId, UpdateReservation dto);
        Task<ReservationResponse>GetReservationById(Guid reservationId,Guid userId);
        Task<bool>CancelReservationAsync(Guid reservationId, Guid userId);
    }
}
