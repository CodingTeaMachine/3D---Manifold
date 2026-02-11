using System.Collections.ObjectModel;
using Backend.Parts;
using Backend.Parts.Reservoir;
using Backend.Parts.SystemInput;
using Backend.Parts.SystemOutput;
using Backend.Parts.ThreeOnTwoPneumaticMirroredValve;
using Backend.Parts.ThreeOnTwoPneumaticValve;
using Backend.Parts.TwoOnTwoPneumaticValve;
using Backend.Resources;
using Frontend.ComponentFactories.Pipe;
using Frontend.ComponentFactories.Reservoir;
using Frontend.ComponentFactories.SystemInput;
using Frontend.ComponentFactories.SystemOutput;
using Frontend.ComponentFactories.Valve;
using Frontend.ComponentRegistry;
using Frontend.Constants;
using Frontend.EventBus;
using Frontend.Renderables;
using Frontend.ViewModels.BaseViewModels;
using ThreeOnTwoChamberPortId = Backend.Parts.ThreeOnTwoPneumaticValve.ThreeOnTwoChamberPortId;

namespace Frontend.ViewModels;

public class MainViewModel
{
    public ObservableCollection<IRenderableViewModel> Components { get; }
    
    private readonly IComponentRegistry _componentRegistry;
    
    private readonly IValveComponentFactory _valveComponentFactory;
    private readonly IValveConfigurationProvider _valveConfigurationProvider;
    
    private readonly IReservoirComponentFactory _reservoirComponentFactory;
    private readonly IReservoirConfigurationProvider _reservoirConfigurationProvider;
    
    private readonly ISystemInputComponentFactory _systemInputComponentFactory;
    private readonly ISystemInputConfigurationProvider _systemInputConfigurationProvider;
    
    private readonly ISystemOutputComponentFactory _systemOutputComponentFactory;
    private readonly ISystemOutputConfigurationProvider _systemOutputConfigurationProvider;
    
    private readonly IPipeComponentFactory _pipeComponentFactory;
    private readonly IPipeConfigurationProvider _pipeConfigurationProvider;
    
    
    public MainViewModel(
        IComponentRegistry componentRegistry,
        IValveComponentFactory valveComponentFactory,
        IValveConfigurationProvider valveConfigurationProvider,
        IReservoirComponentFactory reservoirComponentFactory, 
        IReservoirConfigurationProvider reservoirConfigurationProvider,
        ISystemInputComponentFactory systemInputComponentFactory,
        ISystemInputConfigurationProvider systemInputConfigurationProvider,
        ISystemOutputComponentFactory systemOutputComponentFactory,
        ISystemOutputConfigurationProvider systemOutputConfigurationProvider,
        IPipeComponentFactory pipeComponentFactory,
        IPipeConfigurationProvider pipeConfigurationProvider
        )
    {
        _componentRegistry = componentRegistry;
        
        _valveComponentFactory = valveComponentFactory;
        _valveConfigurationProvider = valveConfigurationProvider;
        
        _reservoirComponentFactory = reservoirComponentFactory;
        _reservoirConfigurationProvider = reservoirConfigurationProvider;
        
        _systemInputComponentFactory = systemInputComponentFactory;
        _systemInputConfigurationProvider = systemInputConfigurationProvider;
        
        _systemOutputComponentFactory = systemOutputComponentFactory;
        _systemOutputConfigurationProvider = systemOutputConfigurationProvider;
        
        _pipeComponentFactory = pipeComponentFactory;
        _pipeConfigurationProvider = pipeConfigurationProvider;
        
        Components = [];
        
        InitComponents();
        
    }

    private void InitComponents()
    {
        InitValveComponents();
        InitReservoirComponents();
        InitSystemInputComponents();
        InitSystemOutputComponents();

        RenderAddedParts();

        InitPipeComponents();
    }

    private void InitValveComponents()
    {
        var valveConfigs = _valveConfigurationProvider.GetConfigurations();
        foreach (var valveConfig in valveConfigs)
        {
            var viewModel = _valveComponentFactory.Create(valveConfig);
            _componentRegistry.Register(valveConfig.Id, viewModel);
            Components.Add(viewModel);
        }
    }

    private void InitReservoirComponents()
    {
        var reservoirConfigs = _reservoirConfigurationProvider.GetConfigurations();
        foreach (var reservoirConfig in reservoirConfigs)
        {
            var viewModel = _reservoirComponentFactory.Create(reservoirConfig);
            _componentRegistry.Register(reservoirConfig.Id, viewModel);
            Components.Add(viewModel);
        }
    }
    
    private void InitSystemInputComponents()
    {
        var inputConfigs = _systemInputConfigurationProvider.GetConfigurations();
        foreach (var inputConfig in inputConfigs)
        {
            var viewModel = _systemInputComponentFactory.Create(inputConfig);
            _componentRegistry.Register(inputConfig.Id, viewModel);
            Components.Add(viewModel);
        }
    }

    private void InitSystemOutputComponents()
    {
        var outputConfigs = _systemOutputConfigurationProvider.GetConfigurations();
        foreach (var outputConfig in outputConfigs)
        {
            var viewModel = _systemOutputComponentFactory.Create(outputConfig);
            _componentRegistry.Register(outputConfig.Id, viewModel);
            Components.Add(viewModel);
        }
    }

    private void InitPipeComponents()
    {
        var pipeConfigs = _pipeConfigurationProvider.GetConfigurations();
        foreach (var pipeConfig in pipeConfigs)
        {
           var viewModel = _pipeComponentFactory.Create(pipeConfig);
           Components.Add(viewModel);
        }
    }

    private void RenderAddedParts()
    {
        foreach (var v in Components)
        {
            v.AddToRender();
        }
    }
}