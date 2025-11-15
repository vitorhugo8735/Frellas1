using Frellas1.Data;
using Frellas1.Models;
using Frellas1.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Frellas1.Services
{
    public interface IEventoService
    {
        Task<Evento> CreateEventoAsync(CreateEventoRequest request);
        Task<Evento?> GetEventoByIdAsync(int id);
        Task<IEnumerable<EventoResponse>> GetEventosByEmpresaIdAsync(int id);
        Task<IEnumerable<EventoResponse>> GetAllEventosAsync();
        Task<IEnumerable<EventoSimpleResponse>> GetAllEventoByEmpresaIdAsync(int id);
        Task<bool> UpdateEventoAsync(int id, UpdateEventoRequest request);
        Task<bool> DeleteEventoAsync(int id);
    }

    public class EventoService : IEventoService
    {
        private readonly AppDBContext _context;

        public EventoService(AppDBContext context)
        {
            _context = context;
        }

        //Metodo para criar evento
        public async Task<Evento> CreateEventoAsync(CreateEventoRequest request)
        {
            var evento = new Evento
            {
                id_empresa = request.id_empresa,
                nome_evento = request.nome_evento,
                descricao_evento = request.descricao_evento,
                responsavel_nome = request.responsavel_nome,
                responsavel_tel = request.responsavel_tel,
                responsavel_email = request.responsavel_email,
                valor_total = request.valor_total,
                data_evento = request.data_evento,
                hora_inicio = request.hora_inicio,
                hora_fim = request.hora_fim,
                status = request.status,
                cidade = request.cidade,
                estado = request.estado,
                valor = request.valor
            };

            _context.Eventos.Add(evento);
            await _context.SaveChangesAsync();
            return evento;
        }

        //Metodo para buscar evento por ID
        public async Task<Evento?> GetEventoByIdAsync(int id)
        {
            var evento = await _context.Eventos.FindAsync(id);
            if (evento == null)
            {
                return null;
            }
            return evento;
        }

        // Metodo para buscar todos os eventos de uma empresa (retorna lista)
        public async Task<IEnumerable<EventoResponse>> GetEventosByEmpresaIdAsync(int id)
        {
            return await _context.Eventos
                .Where(e => e.id_empresa == id)
                .Select(e => new EventoResponse
                {
                    id_evento = e.id_evento,
                    id_empresa = e.id_empresa,
                    nome_evento = e.nome_evento,
                    descricao_evento = e.descricao_evento,
                    responsavel_nome = e.responsavel_nome,
                    responsavel_tel = e.responsavel_tel,
                    responsavel_email = e.responsavel_email,
                    valor_total = e.valor_total,
                    data_evento = e.data_evento,
                    hora_inicio = e.hora_inicio,
                    hora_fim = e.hora_fim,
                    status = e.status,
                    cidade = e.cidade,
                    estado = e.estado,
                    valor = e.valor
                })
                .ToListAsync();
        }

        //Metodo para buscar todos os eventos
        public async Task<IEnumerable<EventoResponse>> GetAllEventosAsync()
        {
            return await _context.Eventos.Select(e => new EventoResponse
            {
                id_evento = e.id_evento,
                id_empresa = e.id_empresa,
                nome_evento = e.nome_evento,
                descricao_evento = e.descricao_evento,
                responsavel_nome = e.responsavel_nome,
                responsavel_tel = e.responsavel_tel,
                responsavel_email = e.responsavel_email,
                valor_total = e.valor_total,
                data_evento = e.data_evento,
                hora_inicio = e.hora_inicio,
                hora_fim = e.hora_fim,
                status = e.status,
                cidade = e.cidade,
                estado = e.estado,
                valor = e.valor
            }).ToListAsync();
        }

        // Metodo para buscar todos os eventos simples de uma empresa (retorna lista)
        public async Task<IEnumerable<EventoSimpleResponse>> GetAllEventoByEmpresaIdAsync(int id)
        {
            return await _context.Eventos
                .Where(e => e.id_empresa == id)
                .Select(e => new EventoSimpleResponse
                {
                    id_evento = e.id_evento,
                    id_empresa = e.id_empresa,
                    nome_evento = e.nome_evento,
                    data_evento = e.data_evento,
                    status = e.status
                })
                .ToListAsync();
        }

        //Metodo para atualizar evento por ID
        public async Task<bool> UpdateEventoAsync(int id, UpdateEventoRequest request)
        {
            var evento = await _context.Eventos.FindAsync(id);
            if (evento == null)
            {
                return false;
            }

            // Atualiza apenas os campos que não são nulos no request por meio de verificações lambda's
            if (request.id_empresa.HasValue) evento.id_empresa = request.id_empresa.Value;
            if (!string.IsNullOrEmpty(request.nome_evento)) evento.nome_evento = request.nome_evento ?? evento.nome_evento;
            if (!string.IsNullOrEmpty(request.descricao_evento)) evento.descricao_evento = request.descricao_evento ?? evento.descricao_evento;
            if (!string.IsNullOrEmpty(request.responsavel_nome)) evento.responsavel_nome = request.responsavel_nome ?? evento.responsavel_nome;
            if (!string.IsNullOrEmpty(request.responsavel_tel)) evento.responsavel_tel = request.responsavel_tel ?? evento.responsavel_tel;
            if (!string.IsNullOrEmpty(request.responsavel_email)) evento.responsavel_email = request.responsavel_email ?? evento.responsavel_email;
            if (request.valor_total.HasValue) evento.valor_total = request.valor_total.Value;
            if (request.data_evento.HasValue) evento.data_evento = request.data_evento.Value;
            if (request.hora_inicio.HasValue) evento.hora_inicio = request.hora_inicio.Value;
            if (request.hora_fim.HasValue) evento.hora_fim = request.hora_fim.Value;
            if (request.status.HasValue) evento.status = request.status.Value;
            if (!string.IsNullOrEmpty(request.cidade)) evento.cidade = request.cidade ?? evento.cidade;
            if (!string.IsNullOrEmpty(request.estado)) evento.estado = request.estado ?? evento.estado;
            if (request.valor.HasValue) evento.valor = request.valor.Value;
            await _context.SaveChangesAsync();
            return true;
        }

        //Metodo para deletar evento por ID
        public async Task<bool> DeleteEventoAsync(int id)
        {
            var evento = await _context.Eventos.FindAsync(id);
            if (evento == null)
            {
                return false;
            }

            _context.Eventos.Remove(evento);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}