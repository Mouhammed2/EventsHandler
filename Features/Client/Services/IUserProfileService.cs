using Eventhandler.Models.Shared;
using Eventhandler.Features.Client.DTOs.User;

namespace Eventhandler.Features.Client.Services;

public interface IUserProfileService
{
        Task<bool> ProfileExistsAsync(string userId);  
        Task<UserProfileDto?> GetProfileAsync(string userId); 
        Task<UserProfileDto> CompleteProfileAsync(string userId, CompleteProfileDto dto);  
        Task<UserProfileDto> UpdateProfileAsync(string userId, UpdateProfileDto dto);
   
}
