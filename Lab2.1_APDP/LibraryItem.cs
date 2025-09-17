using System;

namespace Lab2._1_APDP
{
    public abstract class LibraryItem
    {
        public string Title;
        public string Author;
        public DateTime PublicationDate;
        public bool Available;

        public LibraryItem(string title, string author, DateTime publicationDate)
        {
            Title = title;
            Author = author;
            PublicationDate = publicationDate;
            Available = true;
        }

        public abstract void Checkout();
        public abstract void ReturnItem();
    }
}