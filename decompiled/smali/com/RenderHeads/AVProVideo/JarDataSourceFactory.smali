.class public final Lcom/RenderHeads/AVProVideo/JarDataSourceFactory;
.super Ljava/lang/Object;
.source "JarDataSourceFactory.java"

# interfaces
.implements Lcom/google/android/exoplayer2/upstream/DataSource$Factory;


# instance fields
.field private m_Path:Ljava/lang/String;


# direct methods
.method public constructor <init>(Ljava/lang/String;)V
    .locals 0
    .param p1, "path"    # Ljava/lang/String;

    .prologue
    .line 11
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 12
    iput-object p1, p0, Lcom/RenderHeads/AVProVideo/JarDataSourceFactory;->m_Path:Ljava/lang/String;

    .line 13
    return-void
.end method


# virtual methods
.method public final createDataSource()Lcom/google/android/exoplayer2/upstream/DataSource;
    .locals 2

    .prologue
    .line 17
    new-instance v0, Lcom/RenderHeads/AVProVideo/JarDataSource;

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/JarDataSourceFactory;->m_Path:Ljava/lang/String;

    invoke-direct {v0, v1}, Lcom/RenderHeads/AVProVideo/JarDataSource;-><init>(Ljava/lang/String;)V

    return-object v0
.end method
