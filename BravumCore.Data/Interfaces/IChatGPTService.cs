using System;
using System.Threading.Tasks;

namespace BravumCore.Data.Interfaces
{
	public interface IChatGPTService
	{
		Task<string> Execute(string text);
	}
}

