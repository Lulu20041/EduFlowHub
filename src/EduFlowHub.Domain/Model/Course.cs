using EduFlowHub.Domain;
using EduFlowHub.Domain.Model;
using EduFlowHub.Domain.Model.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Model
{
    public class Course
    {
        public int Id { get; private set; }

        public string Title { get; private set; } = string.Empty;

        public int AuthorId { get; private set; }

        public string Description { get; private set;  } = string.Empty;

        public Category Category { get; private set; } 

        public double Price { get; private set; }

        public List<User> Users { get; private set; } = new();

        public List<LessonMaterial> Materials { get; private set; } = new();

        private Course() { }

        public Course(string title, int authorId, string description,
            Category category, double price)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("Course title is required");

            if (title.Length > 250)
                throw new DomainException("Course title is too long");

            if (authorId <= 0)
                throw new DomainException("Course author is required");

            if (!Enum.IsDefined(category))
                throw new DomainException("Unsupported category");

            if (price < 0)
                throw new DomainException("Price cannot be less than 0");

            Title = title;
            AuthorId = authorId;
            Description = description ?? string.Empty;
            Category = category;
            Price = price;
        }

        public void Enroll(User user)
        {
            if (user is null)
                throw new DomainException("User is required");

            if (Users.Any(u => u.UserId == user.UserId))
                return;

            Users.Add(user);
        }

        public void Unenroll(int userId)
        {
            var user = Users.FirstOrDefault(u => u.UserId == userId);
            if (user is not null)
                Users.Remove(user);
        }

        public void AddMaterial(LessonMaterial material)
        {
            if (Materials.Any(m => m.OrderNumber == material.OrderNumber))
                throw new DomainException($"Material with {material.OrderNumber} already exists");

            Materials.Add(material);
        }

        public void RemoveMaterial(int materialId)
        {
            var material = Materials.FirstOrDefault(m => m.Id == materialId)
                ?? throw new DomainException("Material not found in this course");

            Materials.Remove(material);
        }

        public void ChangePrice(double newPrice)
        {
            if (newPrice < 0)
                throw new DomainException("Price cannot be less than 0");

            Price = newPrice;
        }

        public void Rename(string newTitle)
        {
            if (string.IsNullOrWhiteSpace(newTitle))
                throw new DomainException("Course title is required");

            if (newTitle.Length > 250)
                throw new DomainException("Course title is too long");

            Title = newTitle;
        }

        public void ChangeDescription(string newDescription)
        {
            if (newDescription is not null && newDescription.Length > 2000)
                throw new DomainException("Course description is too long");

            Description = newDescription ?? string.Empty;
        }

        public void ChangeCategory(Category newCategory)
        {
            if (!Enum.IsDefined(newCategory))
                throw new DomainException("Unsupported category");

            Category = newCategory;
        }


    }
}
