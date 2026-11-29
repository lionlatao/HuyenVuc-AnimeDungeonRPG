namespace AnimeDungeon {
public static class ExpansionPipeline {
 public static void Prepare(){ExpansionBuilder.Run();ExpansionNavigationAudit.Run();ExpansionReview.Run();}
 public static void RefreshArt(){ExpansionBuilder.Run();ExpansionNavigationAudit.Run();ChapterPreviewBaker.Run();ExpansionVisual.Run();}
}
}
