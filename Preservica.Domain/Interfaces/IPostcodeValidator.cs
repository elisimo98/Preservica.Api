namespace Preservica.Domain.Interfaces
{
    public interface IPostcodeValidator
    {
        /// <summary>
        /// Determine whether or not the provided postcode is valid.
        /// </summary>
        /// <param name="postcode">A postcode string</param>
        /// <returns>true or false</returns>
        public bool IsValid(string postcode);
    }
}
