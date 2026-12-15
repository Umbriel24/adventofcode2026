namespace dotnetsolution;

internal class Light(int id){
    private int _id = id;
    public int[] idNeighbors;
    public int numOfNeighbors;
    
    public int GetId() {
        return _id;
    }

    public void ReduceNumOfNeighbors() {
        numOfNeighbors--;
    }
}

public class Day6 {
    public static void SolutionPart1() {

        List<Light> lights = new List<Light>();
        
        //Leggiamo dal .txt
        var reader =
            new StreamReader(
                Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Day6", "day6input.txt"));

        while (!reader.EndOfStream) {
            var line = reader.ReadLine();
            if (line != null) lights.Add(ReadRowAndCreateLight(line));
        }

        while (lights.Count > 1) {
            int removed = 0;
            foreach (var light in lights.ToList()) {
                if (light.numOfNeighbors >= 4) continue;
                
                var id = light.GetId();
                var numOfNeighbors = light.numOfNeighbors;
                //Vicini della luce t allNeighbors = light.idNeighbors select light) {
                //Rimuovi dalla lista
                    lights.Remove(light);
                    removed++;
                
                
                //Si ottiene chi era suo vicino
                foreach (var survivor in lights) {

                    if (Intersects(light.idNeighbors, survivor.GetId())) {
                        survivor.ReduceNumOfNeighbors();
                    }
                }
                
                if (lights.Count == 1) break;
            }
            
            if (removed == 0) break;
        }
        
        Console.WriteLine(lights.FirstOrDefault()!.GetId());
    }

    private static bool Intersects(int[] a, int b) {
        return a.Contains(b);
    }
    private static Light ReadRowAndCreateLight(string inputString) {
        //1306-991,218,1107,940
        var split = inputString.Split('-');
        
        //Candidato num1
        var light = new Light( int.Parse(split[0]));
        
        var splitNeighbors = split[1].Split(',');
        
        light.idNeighbors = new int[splitNeighbors.Length];
        for (int i = 0; i < splitNeighbors.Length; i++) {
            light.idNeighbors[i] = int.Parse(splitNeighbors[i]);
        }
        
        light.numOfNeighbors = splitNeighbors.Length;
        
        return light;
    }
}