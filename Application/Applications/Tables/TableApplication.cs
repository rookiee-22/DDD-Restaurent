using Application.Dtos.Table;
using AutoMapper;
using Domain;
using Infrastructure.Repositories.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Applications.Tables;

public class TableApplication : ITableApplication
{
    private readonly ITableRepository _tableRepository;
    private readonly IMapper _mapper;
    public TableApplication(ITableRepository tableRepository,IMapper mapper)
    {
        _mapper = mapper;
        _tableRepository = tableRepository;
    }
    public async Task CreateTable(CreateUpdateTableDto input)
    {
       var table = _mapper.Map<Table>(input);
        await _tableRepository.CreateTable(table);
    }

    public async Task DeleteTable(int id)
    {
        var table = await _tableRepository.GetTableById(id);
        if(table == null)
            throw new Exception("Table not found");
        await _tableRepository.DeleteTable(table);
    }

    public async Task<List<TableDto>> GetAllTables()
    {
        var tables = await _tableRepository.GetTables();
       return _mapper.Map<List<TableDto>>(tables);

    }

    public async Task<TableDto> GetTableById(int id)
    {
        var table = await _tableRepository.GetTableById(id);
        if(table == null)
            throw new Exception("Table not found");
        return _mapper.Map<TableDto>(table);
    }

    public async Task UpdateTable(int id, CreateUpdateTableDto input)
    {
        var table = await _tableRepository.GetTableById(id);
        if(table == null)
            throw new Exception("Table not found");
        _mapper.Map(input, table);
        await _tableRepository.UpdateTable(table);
    }
}
