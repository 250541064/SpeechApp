using System;

namespace SpeechApp.Services
{
    /// <summary>
    /// Konuşma servisleriyle ilgili, kullanıcıya doğrudan gösterilebilecek hata.
    /// </summary>
    public class SpeechServiceException : Exception
    {
        public SpeechServiceException(string message) : base(message) { }

        public SpeechServiceException(string message, Exception inner) : base(message, inner) { }
    }
}
