using System.Text.RegularExpressions;

namespace SEGATools.Scanner;

public interface IFileScannerResultConverter<T>
{
	T ToResult(Match MatchResults);
}
