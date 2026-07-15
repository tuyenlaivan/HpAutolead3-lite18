using System;
using System.Collections.Generic;
using System.Threading;

namespace AutoLead;

internal class ThreadManager
{
	private static ThreadManager Instance;

	private Dictionary<string, Thread> threadMap;

	private Dictionary<string, ThreadStart> delegateMap;

	static ThreadManager()
	{
		Instance = null;
	}

	private ThreadManager()
	{
	}

	public void disableAllThead()
	{
		if (threadMap == null)
		{
			return;
		}
		foreach (string key in threadMap.Keys)
		{
			try
			{
				threadMap[key].Abort();
			}
			catch
			{
			}
		}
		threadMap.Clear();
	}

	public static ThreadManager getInstance()
	{
		if (Instance == null)
		{
			Instance = new ThreadManager();
		}
		return Instance;
	}

	public void init(Dictionary<string, ThreadStart> delegateMap)
	{
		this.delegateMap = delegateMap;
		threadMap = new Dictionary<string, Thread>();
	}

	public void tryStartOrResumeThread(string threadName)
	{
		try
		{
			if (!delegateMap.ContainsKey(threadName))
			{
				return;
			}
			if (threadMap.ContainsKey(threadName))
			{
				Thread thread = threadMap[threadName];
				if ((thread.ThreadState & ThreadState.Suspended) == ThreadState.Suspended)
				{
					try
					{
						thread.Resume();
					}
					catch
					{
					}
					Console.WriteLine("[ThreadManager] Resume thread: " + threadName);
					return;
				}
				thread.Abort();
				threadMap.Remove(threadName);
			}
			Thread value = new Thread(delegateMap[threadName]);
			threadMap[threadName] = value;
			threadMap[threadName].Start();
		}
		catch
		{
		}
	}

	public void tryStopThread(string threadName)
	{
		if (!threadMap.ContainsKey(threadName))
		{
			return;
		}
		Thread thread = threadMap[threadName];
		if ((thread.ThreadState & ThreadState.Running) == 0)
		{
			try
			{
				thread.Abort();
			}
			catch
			{
			}
			threadMap.Remove(threadName);
			Console.WriteLine("[ThreadManager] Abort thread: " + threadName);
		}
	}

	public void trySuspendThread(string threadName)
	{
		if (!threadMap.ContainsKey(threadName))
		{
			return;
		}
		Thread thread = threadMap[threadName];
		if ((thread.ThreadState & ThreadState.Running) == 0)
		{
			try
			{
				thread.Suspend();
			}
			catch
			{
			}
			Console.WriteLine("[ThreadManager] suspend thread: " + threadName);
		}
	}
}
