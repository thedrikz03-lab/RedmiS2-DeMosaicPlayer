.class Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;
.super Ljava/lang/Object;
.source "SourceFile"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/vr/cardboard/PpiOverrides;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = "PpiOverride"
.end annotation


# instance fields
.field device:Ljava/lang/String;

.field hardware:Ljava/lang/String;

.field manufacturer:Ljava/lang/String;

.field model:Ljava/lang/String;

.field xPpi:F

.field yPpi:F


# direct methods
.method constructor <init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V
    .locals 0

    .prologue
    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 2
    iput-object p1, p0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->manufacturer:Ljava/lang/String;

    .line 3
    iput-object p2, p0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->device:Ljava/lang/String;

    .line 4
    iput-object p3, p0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->model:Ljava/lang/String;

    .line 5
    iput-object p4, p0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->hardware:Ljava/lang/String;

    .line 6
    iput p5, p0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->xPpi:F

    .line 7
    iput p6, p0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->yPpi:F

    .line 8
    return-void
.end method


# virtual methods
.method isMatching(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)Z
    .locals 1

    .prologue
    .line 9
    iget-object v0, p0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->manufacturer:Ljava/lang/String;

    if-eqz v0, :cond_0

    iget-object v0, p0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->manufacturer:Ljava/lang/String;

    invoke-virtual {v0, p1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_4

    :cond_0
    iget-object v0, p0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->device:Ljava/lang/String;

    if-eqz v0, :cond_1

    iget-object v0, p0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->device:Ljava/lang/String;

    .line 10
    invoke-virtual {v0, p2}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_4

    :cond_1
    iget-object v0, p0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->model:Ljava/lang/String;

    if-eqz v0, :cond_2

    iget-object v0, p0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->model:Ljava/lang/String;

    .line 11
    invoke-virtual {v0, p3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_4

    :cond_2
    iget-object v0, p0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->hardware:Ljava/lang/String;

    if-eqz v0, :cond_3

    iget-object v0, p0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->hardware:Ljava/lang/String;

    .line 12
    invoke-virtual {v0, p4}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_4

    :cond_3
    const/4 v0, 0x1

    .line 13
    :goto_0
    return v0

    .line 12
    :cond_4
    const/4 v0, 0x0

    .line 13
    goto :goto_0
.end method
