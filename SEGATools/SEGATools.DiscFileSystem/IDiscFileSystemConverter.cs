namespace SEGATools.DiscFileSystem;

public interface IDiscFileSystemConverter
{
	IDiscFileSystem ToDiscFileSystem(string imageFileName);
}
