using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

using ServiceManager.ViewModels;

namespace ServiceManager.Models.Service;

public class ServiceInfo : PropertyChangeNotifier, ICloneable
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    private ServiceControllerStatus? _status;
    public ServiceControllerStatus? Status
    {
        get => _status;
        set => SetField(ref _status, value);
    }
    public string? StartOption { get; set; }
    public string? ExePath { get; set; }
    public string? ServiceName { get; set; }

    public void Init(string Name, string Description, ServiceControllerStatus Status, string StartOption, string ExePath, string ServiceName)
    {
        this.Name = Name;
        this.Description = Description;
        this.Status = Status;
        this.StartOption = StartOption;
        this.ExePath = ExePath;
        this.ServiceName = ServiceName;
    }

    public void Clear()
    {
        this.Name = null;
        this.Description = null;
        this.Status = ServiceControllerStatus.Stopped;
        this.StartOption = null;
        this.ExePath = null;
        this.ServiceName = null;
    }

    public object Clone()
    {
        return new ServiceInfo()
        {
            Name = this.Name,
            Description = this.Description,
            Status = this.Status,
            StartOption = this.StartOption,
            ExePath = this.ExePath,
            ServiceName = this.ServiceName
        };
    }
}
