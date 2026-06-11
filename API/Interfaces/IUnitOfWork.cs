using System;

namespace API.Interfaces;

public interface IUnitOfWork
{
    IMemberRepository MemberRepository { get; }

    Task<bool> Complete();

    bool HasChanges();
}
