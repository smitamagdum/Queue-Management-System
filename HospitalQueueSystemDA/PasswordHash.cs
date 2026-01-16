using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace HospitalQueueSystemDA
{
    public class PasswordHash
    {
        #region Class members

        /// <summary>
        /// Byte array containing a randomizing value for passwords to
        /// ensure that two identical passwords do not come out to 
        /// the same key
        /// </summary>
        private byte[] m_salt;

        /// <summary>
        /// A byte array containing the hash of the password including
        /// the salt
        /// </summary>
        private byte[] m_passwordKey;

        #endregion

        #region Constructor

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="salt">String containing the password salt</param>
        /// <param name="passwordKey">String containing the hash of the password</param>
        public PasswordHash(string salt, string passwordKey)
        {
            if (salt == null)
                throw new ArgumentNullException("salt");

            if (passwordKey == null)
                throw new ArgumentNullException("passwordKey");

            m_salt = Convert.FromBase64String(salt); ;
            m_passwordKey = Convert.FromBase64String(passwordKey);
        }

        /// <summary>
        /// Internal constructor
        /// </summary>
        /// <param name="salt">Byte array containing the salt value</param>
        /// <param name="key">Byte array containing the password hash</param>
        protected PasswordHash(byte[] salt, byte[] key)
        {
            m_salt = salt;
            m_passwordKey = key;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Get or set the password salt string. 
        /// </summary>
        /// <remarks>The default length of the salt is 28 characters.</remarks>
        public string Salt
        {
            get { return (Convert.ToBase64String(m_salt)); }
            set
            {
                if (value == null)
                    throw new ArgumentNullException();

                m_salt = Convert.FromBase64String(value);
            }
        }

        /// <summary>
        /// Get or set the password key string
        /// </summary>
        /// <remarks>The default length of the password key is 28 characters.</remarks>
        public string PasswordKey
        {
            get { return (Convert.ToBase64String(m_passwordKey)); }
            set
            {
                if (value == null)
                    throw new ArgumentNullException();

                m_passwordKey = Convert.FromBase64String(value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Creates a password hash and as well as initializing the salt
        /// to a new random value
        /// </summary>
        /// <param name="password">Password to create a new password hash</param>
        /// <returns>Returns a PasswordHash object</returns>
        static public PasswordHash CreatePasswordHash(string password)
        {
            byte[] salt = new byte[20];
            RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
            rng.GetBytes(salt);

            byte[] key = _GeneratePwdKey(salt, password);

            return (new PasswordHash(salt, key));
        }

        /// <summary>
        /// Creates a password hash with a specific salt. Used to compare existing password hashes.
        /// </summary>
        /// <param name="saltString">Password salt used to create hash.</param>
        /// <param name="password">Password to create a password hash.</param>
        /// <returns>Returns a PasswordHash object</returns>
        static public PasswordHash CreatePasswordHashWithSalt(string saltString, string password)
        {
            byte[] salt = Convert.FromBase64String(saltString);

            byte[] key = _GeneratePwdKey(salt, password);

            return (new PasswordHash(salt, key));
        }

        /// <summary>
        /// For the current password has, is the password supplied correct
        /// </summary>
        /// <param name="password">Password to check</param>
        /// <returns>True if the password matches the password used for the password hash</returns>
        public bool IsPasswordValid(string password)
        {
            if (password == null)
                throw new ArgumentNullException("password");

            byte[] pwdKey = _GeneratePwdKey(m_salt, password);

            if (pwdKey.Length != m_passwordKey.Length)
                return (false);

            for (int i = 0; i < pwdKey.Length; ++i)
            {
                if (pwdKey[i] != m_passwordKey[i])
                    return (false);
            }

            return (true);
        }

        #endregion

        #region Implementation

        /// <summary>
        /// Generates the password hash for the specified salt and password
        /// </summary>
        /// <param name="salt">Salt value to initialize the hash calculation</param>
        /// <param name="password">Password to get hash value</param>
        /// <returns>Returns a byte array containing the password hash</returns>
        static private byte[] _GeneratePwdKey(byte[] salt, string password)
        {
            byte[] pwdBytes = Encoding.UTF8.GetBytes(password);
            HMACSHA1 hash = new HMACSHA1(salt);

            byte[] key = hash.ComputeHash(pwdBytes);
            hash.Clear();

            return (key);
        }

        #endregion
    }
}
