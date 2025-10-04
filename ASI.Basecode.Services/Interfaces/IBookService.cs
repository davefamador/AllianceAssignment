using ASI.Basecode.Services.ServiceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Services.Interfaces
{
    public interface IBookService
    {
        List<BookModel> ViewBooks();

        BookModel GetBook(int id);

        void AddBook(BookModel book);

        void UpdateBook(BookModel book);

        void DeleteBook(int id);
    }
}
