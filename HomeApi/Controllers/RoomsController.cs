using System.Threading.Tasks;
using AutoMapper;
using HomeApi.Contracts.Models.Rooms;
using HomeApi.Data.Models;
using HomeApi.Data.Repos;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System;

namespace HomeApi.Controllers
{
    /// <summary>
    /// Контроллер комнат
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public class RoomsController : ControllerBase
    {
        private IRoomRepository _repository;
        private IMapper _mapper;
        
        public RoomsController(IRoomRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        //TODO: Задание - добавить метод на получение всех существующих комнат

        /// <summary>
        /// Получение всех комнат
        /// </summary>
        [HttpGet]
        [Route("")]
        public async Task<IActionResult> GetAllRooms()
        {
            var rooms = await _repository.GetAllRooms();
            var resp = new GetRoomsResponse
            {
                RoomAmount = rooms.Length,
                Rooms = rooms.Select(r => new RoomView
                {
                    Name = r.Name,
                    Area = r.Area.ToString(),
                    GasConnected = r.GasConnected,
                    Voltage = r.Voltage
                }).ToArray()
            };

            return StatusCode(200, resp);
        }

        /// <summary>
        /// Полное обновление комнаты
        /// </summary>
        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateRoom([FromRoute] Guid id, [FromBody] AddRoomRequest request)
        {
            var room = await _repository.GetRoomById(id);
            if (room == null)
                return StatusCode(400, $"Комната с идентификатором {id} не найдена.");

            // Перезаписываем все свойства комнаты
            room.Name = request.Name;
            room.Area = request.Area;
            room.GasConnected = request.GasConnected;
            room.Voltage = request.Voltage;

            await _repository.UpdateRoom(room);

            return StatusCode(200, $"Комната {room.Name} успешно обновлена!");
        }



        /// <summary>
        /// Добавление комнаты
        /// </summary>
        [HttpPost] 
        [Route("")] 
        public async Task<IActionResult> Add([FromBody] AddRoomRequest request)
        {
            var existingRoom = await _repository.GetRoomByName(request.Name);
            if (existingRoom == null)
            {
                var newRoom = _mapper.Map<AddRoomRequest, Room>(request);
                await _repository.AddRoom(newRoom);
                return StatusCode(201, $"Комната {request.Name} добавлена!");
            }
            
            return StatusCode(409, $"Ошибка: Комната {request.Name} уже существует.");
        }
    }
}