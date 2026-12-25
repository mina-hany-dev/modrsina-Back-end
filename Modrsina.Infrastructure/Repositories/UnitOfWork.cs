using Microsoft.EntityFrameworkCore.Storage;
using Modrsina.Domain.Interfaces;
using Modrsina.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ModrsinadbContext _context;
        private IDbContextTransaction? _transaction;

        public IUserRepo Users { get; }

        public UnitOfWork(
            ModrsinadbContext context,
            IUserRepo users)
        {
            _context = context;
            Users = users;
        }

        public async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task BeginTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            if (_transaction is not null)
            {
                throw new InvalidOperationException(
                    "A transaction is already active.");
            }

            _transaction =
                await _context.Database.BeginTransactionAsync(
                    cancellationToken);
        }

        public async Task CommitTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            if (_transaction is null)
            {
                throw new InvalidOperationException(
                    "No active transaction to commit.");
            }

            try
            {
                await _context.SaveChangesAsync(cancellationToken);

                await _transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await _transaction.RollbackAsync(
                    CancellationToken.None);

                throw;
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            if (_transaction is null)
            {
                return;
            }

            try
            {
                await _transaction.RollbackAsync(cancellationToken);
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_transaction is not null)
            {
                try
                {
                    await _transaction.RollbackAsync(
                        CancellationToken.None);
                }
                finally
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
        }
    }
}
