using System.Reflection;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Repositories;

public class TransformersRepository : ITransformersRepository
{
    public List<AbstractTransformer> GetAvailableTransformers()
    {
        List<AbstractTransformer> availableTransformers = [];
        var pluginsPath = "./Plugins";
        var filePaths = Directory.GetFiles(pluginsPath);

        foreach(var filePath in filePaths)
        {
            if(filePath.EndsWith(".dll"))
            {
                var fileInfo = new FileInfo(filePath);
                var assembly = Assembly.LoadFile(fileInfo.FullName);

                foreach(Type type in assembly.GetTypes())
                {
                    if(typeof(AbstractTransformer).IsAssignableFrom(type) && !type.IsInterface && !type.IsAbstract)
                    {
                        var transformer = (AbstractTransformer?)Activator.CreateInstance(type);

                        if(transformer != null)
                        {
                            availableTransformers.Add(transformer);
                        }
                    }
                }
            }
        }

        return availableTransformers;
    }

    public AbstractTransformer? GetTransformerByName(string? transformerName)
        => GetAvailableTransformers().FirstOrDefault(x =>
            x.GetName().Equals(transformerName, StringComparison.InvariantCultureIgnoreCase)) ??
           GetAvailableTransformers().FirstOrDefault(x =>
            x.GetName().Equals("String Transformer", StringComparison.InvariantCultureIgnoreCase));
}
