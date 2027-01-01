using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace TheDragonsPuzzleSeals.Core.Events
{
	public partial class GameEventBus : Node
	{
		public static GameEventBus Instance { get; private set; } = null;
		private readonly Dictionary<Type, List<Delegate>> _subscribers = [];
		
		// Called when the node enters the scene tree for the first time.
		public override void _Ready()
		{
			Instance = this;
		}

		public void Subscribe<T>(Action<T> handler) where T : class
		{
			if(handler == null) return;

			var type = typeof(T);
			if(!_subscribers.TryGetValue(type, out var list))
			{
				list = [];
				_subscribers[type] = list;
			}
			list.Add(handler);
		}

		public void Unsubscribe<T>(Action<T> handler) where T : class
		{
			if(handler == null) return;

			var type = typeof(T);
			if(_subscribers.TryGetValue(type, out var list))
			{
				list.Remove(handler);
			}
		}

		public void Publish<T>(T @event) where T : class
		{
			if(@event == null) return;

			var type = typeof(T);
			if(_subscribers.TryGetValue(type, out var list))
			{
				foreach(var handler in list.ToArray())
				{
					(handler as Action<T>)?.Invoke(@event);
				}
			}
		}
	}

}
