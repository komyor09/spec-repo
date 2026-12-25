using System.Text;

var card = new StringBuilder();
card.AppendLine("ЧИТАТЕЛЬСКИЙ БИЛЕТ");
card.AppendLine("Номер: 101");
card.Append("Книги: ").Append(string.Join(", ", "Идиот", "Шахнаме"));
Console.WriteLine(card.ToString());
