using System;
using API.Entities;
using API.Helpers;

namespace API.Interfaces;

public interface IMemberRepository
{
    void Update (Members member);

    Task<bool> SaveAllAsync();

    Task<PaginatedResult<Members>> GetMembersAsync(MemberParams memberParams);

    Task<Members?> GetMemberByIdAsync(string id);

    Task<Members?> GetMemberForUpdate(string id);

}
