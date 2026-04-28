using Application.Dtos.Table;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Applications.Tables;

public interface ITableApplication
{
    public Task CreateTable(CreateUpdateTableDto input);
    public Task UpdateTable(int id, CreateUpdateTableDto input);
    public Task DeleteTable(int id);
    public Task<TableDto> GetTableById(int id);
    public Task<List<TableDto>> GetAllTables();
}
