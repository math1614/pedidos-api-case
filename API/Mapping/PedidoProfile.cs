using API.DTOs;
using AutoMapper;
using Domain.Entities;

namespace API.Mapping;

public class PedidoProfile : Profile
{
    public PedidoProfile()
    {
        CreateMap<CreatePedidoDto, Pedido>();
        CreateMap<CreateItemPedidoDto, ItemPedido>();

        CreateMap<Pedido, PedidoResponseDto>();
        CreateMap<ItemPedido, ItemPedidoResponseDto>();
    }
}