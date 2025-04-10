using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAlong.Logic.IRepositories
{
    public interface IFileService
    {
        Task<string> SaveImageAsync(IFormFile file, string folderName);
        Task DeleteImageAsync(string imagePath);
    }
}
