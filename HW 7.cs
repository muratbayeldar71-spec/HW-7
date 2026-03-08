using System;
using System.Collections.Generic;

//////////////////// COMMAND ////////////////////

interface ICommand
{
    void Execute();
    void Undo();
}

class Light
{
    public void On() => Console.WriteLine("Свет включен");
    public void Off() => Console.WriteLine("Свет выключен");
}

class Door
{
    public void Open() => Console.WriteLine("Дверь открыта");
    public void Close() => Console.WriteLine("Дверь закрыта");
}

class Thermostat
{
    public void Increase() => Console.WriteLine("Температура увеличена");
    public void Decrease() => Console.WriteLine("Температура уменьшена");
}

class LightOnCommand : ICommand
{
    private Light light;
    public LightOnCommand(Light light) { this.light = light; }
    public void Execute() => light.On();
    public void Undo() => light.Off();
}

class DoorOpenCommand : ICommand
{
    private Door door;
    public DoorOpenCommand(Door door) { this.door = door; }
    public void Execute() => door.Open();
    public void Undo() => door.Close();
}

class TempUpCommand : ICommand
{
    private Thermostat thermostat;
    public TempUpCommand(Thermostat thermostat) { this.thermostat = thermostat; }
    public void Execute() => thermostat.Increase();
    public void Undo() => thermostat.Decrease();
}

class RemoteControl
{
    private Stack<ICommand> history = new Stack<ICommand>();

    public void Press(ICommand command)
    {
        command.Execute();
        history.Push(command);
    }

    public void Undo()
    {
        if (history.Count > 0)
            history.Pop().Undo();
        else
            Console.WriteLine("Нет команд для отмены");
    }
}

//////////////////// TEMPLATE METHOD ////////////////////

abstract class Beverage
{
    public void PrepareRecipe()
    {
        BoilWater();
        Brew();
        PourInCup();
        if (CustomerWantsCondiments())
            AddCondiments();
    }

    void BoilWater() => Console.WriteLine("Кипячение воды");
    void PourInCup() => Console.WriteLine("Наливание в чашку");

    protected abstract void Brew();
    protected abstract void AddCondiments();

    protected virtual bool CustomerWantsCondiments()
    {
        return true;
    }
}

class Tea : Beverage
{
    protected override void Brew()
    {
        Console.WriteLine("Заваривание чая");
    }

    protected override void AddCondiments()
    {
        Console.WriteLine("Добавление лимона");
    }
}

class Coffee : Beverage
{
    protected override void Brew()
    {
        Console.WriteLine("Заваривание кофе");
    }

    protected override void AddCondiments()
    {
        Console.WriteLine("Добавление сахара и молока");
    }

    protected override bool CustomerWantsCondiments()
    {
        Console.Write("Добавить сахар и молоко? (y/n): ");
        string input = Console.ReadLine();
        return input.ToLower() == "y";
    }
}

//////////////////// MEDIATOR ////////////////////

interface IMediator
{
    void SendMessage(string message, User user);
    void Register(User user);
}

class ChatRoom : IMediator
{
    private List<User> users = new List<User>();

    public void Register(User user)
    {
        users.Add(user);
    }

    public void SendMessage(string message, User sender)
    {
        foreach (var user in users)
        {
            if (user != sender)
                user.Receive(message);
        }
    }
}

class User
{
    private IMediator mediator;
    public string Name { get; }

    public User(string name, IMediator mediator)
    {
        Name = name;
        this.mediator = mediator;
    }

    public void Send(string message)
    {
        Console.WriteLine(Name + " отправляет: " + message);
        mediator.SendMessage(message, this);
    }

    public void Receive(string message)
    {
        Console.WriteLine(Name + " получил сообщение: " + message);
    }
}

//////////////////// MAIN ////////////////////

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Command Pattern ===");

        var light = new Light();
        var door = new Door();
        var thermostat = new Thermostat();

        var remote = new RemoteControl();

        remote.Press(new LightOnCommand(light));
        remote.Press(new DoorOpenCommand(door));
        remote.Press(new TempUpCommand(thermostat));

        remote.Undo();

        Console.WriteLine("\n=== Template Method Pattern ===");

        Beverage tea = new Tea();
        tea.PrepareRecipe();

        Console.WriteLine();

        Beverage coffee = new Coffee();
        coffee.PrepareRecipe();

        Console.WriteLine("\n=== Mediator Pattern ===");

        ChatRoom chat = new ChatRoom();

        User u1 = new User("Али", chat);
        User u2 = new User("Бек", chat);
        User u3 = new User("Дана", chat);

        chat.Register(u1);
        chat.Register(u2);
        chat.Register(u3);

        u1.Send("Привет всем!");
        u2.Send("Здравствуйте!");
    }
}