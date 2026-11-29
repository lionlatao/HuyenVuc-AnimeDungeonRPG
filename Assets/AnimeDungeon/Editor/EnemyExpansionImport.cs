using UnityEditor;
namespace AnimeDungeon {
public class EnemyExpansionImport:AssetPostprocessor {
 void OnPreprocessModel(){if(!assetPath.StartsWith("Assets/AnimeDungeon/Resources/EnemyExpansion/"))return;var importer=(ModelImporter)assetImporter;importer.isReadable=true;importer.importAnimation=false;importer.materialImportMode=ModelImporterMaterialImportMode.None;}
}
}
