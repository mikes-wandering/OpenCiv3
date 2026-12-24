using C7Engine;
using Godot;

public partial class Leaders : Node2D {

	[Export] GridContainer gridContainer;

   	public override void _Ready() {
		var global = GetNode<GlobalSingleton>("/root/GlobalSingleton");
		var civilizations = global.GameMode.GetSave().Civilizations;
		EngineStorage.ReadGameData(gameData => {
			if (civilizations == null) {
				System.Console.WriteLine("no data");
			}
			else {
				System.Console.WriteLine($"civ count {civilizations.Count} file {civilizations[1].leaderArtFile}");
			}
			for (int i = 1; i < civilizations.Count; i++) {
				gridContainer.AddChild(new TextureRect() { Texture = TextureLoader.Load("leader_heads", civilizations[i]) });
			}
		});
		System.Console.WriteLine("ready");
	}
}
