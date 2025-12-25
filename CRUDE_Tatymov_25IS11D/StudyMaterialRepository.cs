using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace StudyMaterialsExchange
{
    public class StudyMaterialRepository : IDisposable
    {
        private readonly AppDbContext _context;

        public StudyMaterialRepository()
        {
            _context = new AppDbContext();
        }

        // Получение всех материалов
        public List<StudyMaterial> GetAll()
        {
            return _context.StudyMaterials.ToList();
        }

        // Получение материала по ID
        public StudyMaterial GetById(int id)
        {
            return _context.StudyMaterials.Find(id);
        }

        // Создание нового материала
        public StudyMaterial Create(StudyMaterial material)
        {
            material.CreatedDate = DateTime.Now;
            material.DownloadsCount = 0;

            _context.StudyMaterials.Add(material);
            _context.SaveChanges();

            return material;
        }

        // Обновление материала
        public StudyMaterial Update(StudyMaterial material)
        {
            var existingMaterial = _context.StudyMaterials.Find(material.Id);
            if (existingMaterial == null)
                return null;

            existingMaterial.Title = material.Title;
            existingMaterial.Subject = material.Subject;
            existingMaterial.Content = material.Content;
            existingMaterial.Author = material.Author;
            existingMaterial.UpdatedDate = DateTime.Now;
            existingMaterial.FileType = material.FileType;

            _context.SaveChanges();

            return existingMaterial;
        }

        // Удаление материала
        public bool Delete(int id)
        {
            var material = _context.StudyMaterials.Find(id);
            if (material == null)
                return false;

            _context.StudyMaterials.Remove(material);
            _context.SaveChanges();

            return true;
        }

        // Получение статистики
        public (int totalMaterials, int totalDownloads) GetStatistics()
        {
            int totalMaterials = _context.StudyMaterials.Count();
            int totalDownloads = _context.StudyMaterials.Sum(m => m.DownloadsCount);

            return (totalMaterials, totalDownloads);
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}