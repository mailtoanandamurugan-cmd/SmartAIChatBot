using Microsoft.EntityFrameworkCore;
using SmartAIChatBot.Data;
using SmartAIChatBot.Interfaces;
using SmartAIChatBot.Models;

namespace SmartAIChatBot.Repositories
{
    public class StructuredKnowledgeRepository : IStructuredKnowledgeRepository
    {
        private readonly AppDbContext _db;

        public StructuredKnowledgeRepository(AppDbContext db) => _db = db;

        public async Task<string?> GetAnswerAsync(string question, string role)
        {
            return await _db.Policies
                .Where(p => p.Category == role && EF.Functions.Like(p.Question, $"%{question}%"))
                .Select(p => p.Answer)
                .FirstOrDefaultAsync();
        }
    }
}