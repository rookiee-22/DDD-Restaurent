using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories.Tables;

public interface ITableRepository
{
    public Task CreateTable(Table table);
    public Task UpdateTable(Table table);
    public Task DeleteTable(Table table);
    public Task<Table> GetTableById(int id);
    public Task<List<Table>> GetTables();

}
