.class Lcom/applovin/impl/adview/k$22$2;
.super Ljava/lang/Object;

# interfaces
.implements Landroid/media/MediaPlayer$OnInfoListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/applovin/impl/adview/k$22;->onPrepared(Landroid/media/MediaPlayer;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic a:Lcom/applovin/impl/adview/k$22;


# direct methods
.method constructor <init>(Lcom/applovin/impl/adview/k$22;)V
    .locals 0

    iput-object p1, p0, Lcom/applovin/impl/adview/k$22$2;->a:Lcom/applovin/impl/adview/k$22;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onInfo(Landroid/media/MediaPlayer;II)Z
    .locals 1

    const/4 v0, 0x3

    if-ne p2, v0, :cond_1

    iget-object v0, p0, Lcom/applovin/impl/adview/k$22$2;->a:Lcom/applovin/impl/adview/k$22;

    iget-object v0, v0, Lcom/applovin/impl/adview/k$22;->a:Lcom/applovin/impl/adview/k;

    invoke-static {v0}, Lcom/applovin/impl/adview/k;->e(Lcom/applovin/impl/adview/k;)V

    :cond_0
    :goto_0
    const/4 v0, 0x0

    return v0

    :cond_1
    const/16 v0, 0x2bd

    if-ne p2, v0, :cond_2

    iget-object v0, p0, Lcom/applovin/impl/adview/k$22$2;->a:Lcom/applovin/impl/adview/k$22;

    iget-object v0, v0, Lcom/applovin/impl/adview/k$22;->a:Lcom/applovin/impl/adview/k;

    invoke-static {v0}, Lcom/applovin/impl/adview/k;->f(Lcom/applovin/impl/adview/k;)V

    goto :goto_0

    :cond_2
    const/16 v0, 0x2be

    if-ne p2, v0, :cond_0

    iget-object v0, p0, Lcom/applovin/impl/adview/k$22$2;->a:Lcom/applovin/impl/adview/k$22;

    iget-object v0, v0, Lcom/applovin/impl/adview/k$22;->a:Lcom/applovin/impl/adview/k;

    invoke-static {v0}, Lcom/applovin/impl/adview/k;->e(Lcom/applovin/impl/adview/k;)V

    goto :goto_0
.end method
