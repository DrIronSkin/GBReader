
using System.Text.Json;


namespace GBReaderTrolioA.Infrastructure
{
    public class SaveSession
    {

       private List<SessionDTO> sessions = new();

		private static string _path = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.UserProfile), "UE36");
		private static  string _paths = Path.Combine(_path, "e200869-session.json");

		public void CreateFiles()
        {
           
            System.IO.Directory.CreateDirectory(_path);
            if (!File.Exists(_paths))
            {

                using FileStream fs = File.Create(_paths);
                using var sr = new StreamWriter(fs);

                sr.WriteLine("[]");
            }
        }

		public void CreateFiles(string path, string paths)
		{
			_path = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.UserProfile), path);
			_paths = Path.Combine(_path, paths);

			System.IO.Directory.CreateDirectory(_path);
			if (!File.Exists(_paths))
			{

				using FileStream fs = File.Create(_paths);
				using var sr = new StreamWriter(fs);

				sr.WriteLine("[]");
			}
		}



		public void Save(SessionDTO session)
        {
            int i = -1;
            foreach(var sess in sessions)
            {
                if(sess.Isbn == session.Isbn)
                {
                    i = 0;
                    sess.LastRead = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                    sess.Page = session.Page;
                }
            }
            if(i == -1 && session.Page > 1)
            {
                sessions.Add(session);
            }   
            var json = System.Text.Json.JsonSerializer.Serialize(sessions);
            File.WriteAllText(_paths, json);
        }


        public void Read()
        {
            try
            {
                using (StreamReader r = new(_paths))
                {
                    string json = r.ReadToEnd();
                    sessions = JsonSerializer.Deserialize<List<SessionDTO>>(json);
                }
            }
			catch
			{
				File.WriteAllText(_paths, "[]");
			}

		}

        public int isBookStarted(string isbn)
        {
            if (new FileInfo(_paths).Length > 0)
            {
                foreach (var session in sessions)
                {
                    if (session.Isbn == isbn)
                    {
                        Save(session);
                        return session.Page - 1;
                    }
                }
            }
            return 0;
        }

        public void RemoveBook(string isbn)
        {
            int index = -1;  
            foreach(var session in sessions)
            {
                if(session.Isbn == isbn)
                {
                   index = sessions.IndexOf(session);
                }
            }
            if(index > -1)
            {
                sessions.RemoveAt(index);
            }

            var json = System.Text.Json.JsonSerializer.Serialize(sessions);
            File.WriteAllText(_paths, json);
        }


        public List<SessionDTO> Sessions => sessions;

        public int GetNbBooks()
        {
            if (new FileInfo(_paths).Length > 0)
            {
                return sessions.Count;
            }
            return 0;
        }
    }

    
}
