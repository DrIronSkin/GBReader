using GBReaderTrolioA.Infrastructure;

namespace GBReaderTrolioA.Tests
{
	public class SessionTest
	{
		private static readonly string path = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.UserProfile), "Tests");
		private static readonly string paths = Path.Combine(path, "test.json");

		private SaveSession session;

		[SetUp]
		public void SetUp()
		{
			session = new SaveSession();
			session.CreateFiles("Tests","test.json");
		}

		[TearDown]
		public void TearDown()
			=> Directory.Delete(path, true);


		[Test]
		public void isFileCreate()
		{
			var json = File.ReadAllText(paths);
			Assert.That(json, Is.EqualTo("[]\r\n"));

		}

		[Test] 
		public void hasFileErrors() {
			File.WriteAllText(paths, @"[{""Isbn"":""2-200869-01-0"",""Page"":2,""DateDebut"":""16-08-2023 21:31:15"",""Titre"":""La suite des aventures "",""LastRead"":""16-08-2023 21:31:15"",""ReadPages"":[1,2],}]");

			session.Read();
			var text = File.ReadAllText(paths);
			Assert.That(text, Is.EqualTo("[]"));
		}


		[Test]
		public void TestSaveSession()
		{
			SessionDTO sessionDTO = new SessionDTO("Book Title", "e200869", 3, DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), new List<int> { 1, 2, 3 });

			session.Save(sessionDTO);
			session.Read();
			Assert.That(session.Sessions.Count, Is.EqualTo(1));
		}


		[Test]
		public void TestIsBookStarted()
		{
			SessionDTO sessionDTO = new SessionDTO("Book Title", "e200869", 3, DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), new List<int> { 1, 2, 3 });
			session.Sessions.Add(sessionDTO);

			int page = session.isBookStarted("e200869");
			Assert.That(page, Is.EqualTo(2));
		}


		[Test]
		public void TestRemoveBook()
		{
			SessionDTO sessionDTO = new SessionDTO("Book Title", "e200869", 5, DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), new List<int> { 1, 2, 3 });
			session.Sessions.Add(sessionDTO);

			session.RemoveBook("e200869");
			session.Read();
			Assert.That(session.Sessions.Count, Is.EqualTo(0));
		}

		[Test]
		public void TestGetNbBooks()
		{
			int nbBooks = session.GetNbBooks();
			Assert.That(nbBooks, Is.EqualTo(0));
		}

	}
}
