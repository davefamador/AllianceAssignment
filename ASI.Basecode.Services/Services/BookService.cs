using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.ServiceModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ASI.Basecode.Services.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        public BookService(IBookRepository bookRepository) 
        {
            _bookRepository = bookRepository;
        }

        private static void ValidateBookModel(BookModel book)
        {
            if (book == null)
            {
                throw new ArgumentNullException(nameof(book));
            }

            if (string.IsNullOrWhiteSpace(book.Title) ||
                string.IsNullOrWhiteSpace(book.Description) ||
                string.IsNullOrWhiteSpace(book.Author))
            {
                throw new ArgumentException("Book information is incomplete.");
            }
        }

        private static BookModel MapToModel(Book entity)
        {
            if (entity == null)
            {
                return null;
            }

            return new BookModel
            {
                Id = entity.Id,
                Title = entity.Title,
                Description = entity.Description,
                Author = entity.Author,
                CreatedBy = entity.CreatedBy,
                CreatedTime = entity.CreatedTime
            };
        }

        public List<BookModel> ViewBooks()
        {
            var books = _bookRepository.ViewBooks() ?? new List<Book>();

            return books
                .Select(MapToModel)
                .ToList();
        }

        public BookModel GetBook(int id)
        {
            var book = _bookRepository.GetBook(id);
            return MapToModel(book);
        }

        public void AddBook(BookModel book)
        {
            ValidateBookModel(book);

            var newBook = new Book
            {
                Title = book.Title.Trim(),
                Description = book.Description.Trim(),
                Author = book.Author.Trim(),
                CreatedBy = string.IsNullOrWhiteSpace(book.CreatedBy)
                    ? Environment.UserName
                    : book.CreatedBy,
                CreatedTime = DateTime.UtcNow
            };

            _bookRepository.AddBook(newBook);
        }

        public void UpdateBook(BookModel book)
        {
            ValidateBookModel(book);

            var existingBook = _bookRepository.GetBook(book.Id);
            if (existingBook == null)
            {
                throw new InvalidOperationException("Book not found.");
            }

            existingBook.Title = book.Title.Trim();
            existingBook.Description = book.Description.Trim();
            existingBook.Author = book.Author.Trim();
            existingBook.CreatedBy = string.IsNullOrWhiteSpace(book.CreatedBy)
                ? existingBook.CreatedBy
                : book.CreatedBy;

            _bookRepository.UpdateBook(existingBook);
        }

        public void DeleteBook(int id)
        {
            var existingBook = _bookRepository.GetBook(id);
            if (existingBook == null)
            {
                throw new InvalidOperationException("Book not found.");
            }

            _bookRepository.DeleteBook(id);
        }
    }
}
