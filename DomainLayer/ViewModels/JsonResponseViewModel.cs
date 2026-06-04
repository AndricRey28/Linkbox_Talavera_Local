using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.ViewModels
{
    public class Link
    {
        public string Rel { get; set; }
        public string Href { get; set; }
    }

    public class Item
    {
        public string id { get; set; }
        public string Trandisplayname { get; set; }
        public string date {  get; set; }

        public string recordtype {  get; set; }
        public string fullname {  get; set; }
    }

    public class Data
    {
        public List<Link> Links { get; set; }
        public int Count { get; set; }
        public bool HasMore { get; set; }
        public List<Item> Items { get; set; }
        public int Offset { get; set; }
        public int TotalResults { get; set; }
    }

    public class JsonResponseViewModel
    {
        public bool Error { get; set; }
        public string Message { get; set; }
        public Data Data { get; set; }
        public string ResponseError { get; set; }
    }
}
