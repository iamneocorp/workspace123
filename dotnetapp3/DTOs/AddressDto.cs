using System;
using System.ComponentModel.DataAnnotations;
using CommonLibrary.Models;

namespace dotnetapp3.DTOs
{
    public class AddressDto
    {
        public long? Id { get; set; }

        public long? UserId { get; set; }

        [Required(ErrorMessage = "Street address is required")]
        public string StreetAddress { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string PostalCode { get; set; }

        public string Country { get; set; }

        public bool? IsDefault { get; set; }

        public AddressType? AddressType { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
