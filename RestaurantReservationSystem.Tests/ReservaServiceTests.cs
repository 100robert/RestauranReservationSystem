using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using RestaurantReservationSystem.Domain.Repositories;
using RestaurantReservationSystem.Domain.Services;
using RestaurantReservationSystem.Infrastructure.Services;

namespace RestaurantReservationSystem.Tests
{
 [TestClass]
 public class ReservaServiceTests
 {
 private Mock<IUnitOfWork> _uow = null!;
 private Mock<IMesaRepository> _mesas = null!;
 private Mock<IClienteRepository> _clientes = null!;
 private Mock<IReservaRepository> _reservas = null!;
 private Mock<IUsuarioRepository> _usuarios = null!;
 private Mock<IHorarioService> _horario = null!;
 private IReservaService _svc = null!;

 [TestInitialize]
 public void Init()
 {
 _uow = new Mock<IUnitOfWork>();
 _mesas = new Mock<IMesaRepository>();
 _clientes = new Mock<IClienteRepository>();
 _reservas = new Mock<IReservaRepository>();
 _usuarios = new Mock<IUsuarioRepository>();
 _horario = new Mock<IHorarioService>();
 _uow.SetupGet(u => u.Mesas).Returns(_mesas.Object);
 _uow.SetupGet(u => u.Clientes).Returns(_clientes.Object);
 _uow.SetupGet(u => u.Reservas).Returns(_reservas.Object);
 _uow.SetupGet(u => u.Usuarios).Returns(_usuarios.Object);
 _svc = new ReservaService(_uow.Object, _horario.Object);
 }

 [TestMethod]
 public async Task CrearReserva_Falla_SiFechaPasada()
 {
 var (ok,msg,id) = await _svc.CrearReservaAsync(1,1,DateTime.Today.AddDays(-1),new TimeSpan(12,0,0),2,"", "user@mail.com","Mesero");
 Assert.IsFalse(ok);
 StringAssert.Contains(msg, "futuro");
 Assert.IsNull(id);
 }
 }
}
