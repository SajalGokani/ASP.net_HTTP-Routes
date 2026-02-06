using Library_Management_System.Controllers;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//CRUD api's for books
//"/api/books/{id}"
app.MapGet("/api/books", () => BookController.GetAllBooks());
app.MapPost("/api/books", () => BookController.CreateBook());
app.MapDelete("/api/books", () => BookController.DeleteBook());
app.MapPut("/api/books", () => BookController.EditBooks());

//CRUD api's for reader
app.MapGet("/api/reader", () => ReaderController.GetReaders());
app.MapPost("/api/reader", () => ReaderController.AddReader());
app.MapDelete("/api/reader", () => ReaderController.DeleteReader());
app.MapPut("/api/reader", () => ReaderController.EditReader());

//CRUD api's for borrowing books
app.MapGet("/api/borrow", () => BorrowingController.GetListOfBorrowedBooks());
app.MapPost("/api/borrow", () => BorrowingController.BookBorrowed());
app.MapDelete("/api/borrow", () => BorrowingController.DeleteBorrower());
app.MapPut("/api/borrow", () => BorrowingController.EditBorrowing());


app.Run();
