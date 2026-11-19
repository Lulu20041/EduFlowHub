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

        public void ChangePrice(double newPrice)
        {
            if (newPrice < 0)
                throw new DomainException("Price cannot be less than 0");

            Price = newPrice;
        }

        public Course() { }
    }
}
