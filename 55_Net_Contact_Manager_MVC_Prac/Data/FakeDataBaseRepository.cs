using ContactManager.Models;

namespace ContactManager.Data
{
	public class FakeDataBaseRepository: IContactRepository
	{
		private List<Contact> MyContacts = new List<Contact>()
		{
			new Contact{Id=1, Name="Player1", Email="shahzadgull001@gmail.com", Address="City1", Phone="03122894471"},
			new Contact{Id=2, Name="Player2", Email="shahzadgull002@gmail.com", Address="City2", Phone="03121234567"}
		};

		public List<Contact> GetAll() => MyContacts.OrderBy(cont => cont.Id).ToList();

		public Contact? GetById(int id) => MyContacts.FirstOrDefault(cont => cont.Id == id);

		public void Add (Contact contact)
		{
			if (MyContacts.Count == 0)
			{
				contact.Id = 1;
			}
			else
			{
				contact.Id = MyContacts.Max(cont => cont.Id) + 1;
			}
			MyContacts.Add(contact);
		}

		public void Update (Contact contact)
		{
			var existing = GetById(contact.Id);
			if (existing == null)
			{
				return;
			}
			else
			{
				existing.Name = contact.Name;
				existing.Email = contact.Email;
				existing.Address = contact.Address;
				existing.Phone = contact.Phone;
			}
		}

		public void Delete (int id)
		{
			var delete = GetById(id);
			if (delete != null)
			{
				MyContacts.Remove(delete);
			}
		}
	}
}