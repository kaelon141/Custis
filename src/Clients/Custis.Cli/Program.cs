using System.CommandLine;

var root = new RootCommand("Manage Custis projects and proxy sessions.");
return root.Parse(args.Length == 0 ? ["--help"] : args).Invoke();
