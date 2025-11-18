using AutoMapper;
using RestaurantReservationSystem.Domain.Entities;
using RestaurantReservationSystem.Web.DTOs;

namespace RestaurantReservationSystem.Web.Mappings
{
    /// <summary>
    /// Perfil de mapeo de AutoMapper para las entidades y DTOs
    /// </summary>
    public class MappingProfile : Profile
    {
   public MappingProfile()
     {
    // Cliente Mappings
        CreateMap<Cliente, ClienteDto>().ReverseMap();
         CreateMap<Cliente, ClienteCreateDto>().ReverseMap();

       // Mesa Mappings
       CreateMap<Mesa, MesaDto>().ReverseMap();

   // Reserva Mappings
   CreateMap<Reserva, ReservaDto>()
.ForMember(dest => dest.ClienteNombre, 
  opt => opt.MapFrom(src => src.Cliente.Nombre))
       .ForMember(dest => dest.MesaNumero, 
      opt => opt.MapFrom(src => src.Mesa.Numero));

   CreateMap<Reserva, ReservaCreateDto>().ReverseMap();

     // Usuario Mappings
     CreateMap<Usuario, UsuarioDto>()
    .ForMember(dest => dest.RolNombre, 
       opt => opt.MapFrom(src => src.Rol.Nombre));

   // Horario Mappings
      CreateMap<Horario, HorarioDto>()
       .ForMember(dest => dest.Dia, 
    opt => opt.MapFrom(src => src.Dia.ToString()));
     }
    }
}
