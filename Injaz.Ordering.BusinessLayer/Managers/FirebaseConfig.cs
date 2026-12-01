using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using System;
using System.IO;
using System.Linq;

namespace Injaz.Ordering.BusinessLayer.Managers
{
    public static class FirebaseConfig
    {
        private const string ServiceAccountFileName = "ellista-448aa-firebase-adminsdk-3ayhn-c64bea9f21.json";

        public static void Initialize()
        {
            if (FirebaseApp.DefaultInstance != null)
            {
                return;
            }

            string keyPath = FindServiceAccountKey();
            if (keyPath == null)
            {
                throw new FileNotFoundException(
                    "Firebase service account key was not found. Place " + ServiceAccountFileName + " next to the application or in the site root. This file is not stored in source control.");
            }

            FirebaseApp.Create(new AppOptions()
            {
                Credential = GoogleCredential.FromFile(keyPath),
                ProjectId = "ellista-448aa",
            });
        }

        private static string FindServiceAccountKey()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates =
            {
                Path.Combine(baseDir, ServiceAccountFileName),
                Path.Combine(baseDir, "..", ServiceAccountFileName),
                Path.Combine(baseDir, "..", "..", ServiceAccountFileName),
                Path.GetFullPath(Path.Combine(baseDir, "..", "..", "Injaz.Ordering.Portal", ServiceAccountFileName))
            };

            return candidates.FirstOrDefault(File.Exists);
        }
    }
}
