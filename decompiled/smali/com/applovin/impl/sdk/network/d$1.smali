.class Lcom/applovin/impl/sdk/network/d$1;
.super Ljava/lang/Object;

# interfaces
.implements Lcom/applovin/sdk/AppLovinPostbackListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/applovin/impl/sdk/network/d;->c(Lcom/applovin/impl/sdk/network/e;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic a:Lcom/applovin/impl/sdk/network/e;

.field final synthetic b:Lcom/applovin/impl/sdk/network/d;


# direct methods
.method constructor <init>(Lcom/applovin/impl/sdk/network/d;Lcom/applovin/impl/sdk/network/e;)V
    .locals 0

    iput-object p1, p0, Lcom/applovin/impl/sdk/network/d$1;->b:Lcom/applovin/impl/sdk/network/d;

    iput-object p2, p0, Lcom/applovin/impl/sdk/network/d$1;->a:Lcom/applovin/impl/sdk/network/e;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onPostbackFailure(Ljava/lang/String;I)V
    .locals 4

    iget-object v0, p0, Lcom/applovin/impl/sdk/network/d$1;->b:Lcom/applovin/impl/sdk/network/d;

    invoke-static {v0}, Lcom/applovin/impl/sdk/network/d;->a(Lcom/applovin/impl/sdk/network/d;)Lcom/applovin/impl/sdk/p;

    move-result-object v0

    const-string v1, "PersistentPostbackManager"

    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, "Failed to submit postback with errorCode "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, ". Will retry later...  Postback: "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    iget-object v3, p0, Lcom/applovin/impl/sdk/network/d$1;->a:Lcom/applovin/impl/sdk/network/e;

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Lcom/applovin/impl/sdk/p;->b(Ljava/lang/String;Ljava/lang/String;)V

    iget-object v0, p0, Lcom/applovin/impl/sdk/network/d$1;->b:Lcom/applovin/impl/sdk/network/d;

    iget-object v1, p0, Lcom/applovin/impl/sdk/network/d$1;->a:Lcom/applovin/impl/sdk/network/e;

    invoke-static {v0, v1}, Lcom/applovin/impl/sdk/network/d;->b(Lcom/applovin/impl/sdk/network/d;Lcom/applovin/impl/sdk/network/e;)V

    return-void
.end method

.method public onPostbackSuccess(Ljava/lang/String;)V
    .locals 4

    iget-object v0, p0, Lcom/applovin/impl/sdk/network/d$1;->b:Lcom/applovin/impl/sdk/network/d;

    iget-object v1, p0, Lcom/applovin/impl/sdk/network/d$1;->a:Lcom/applovin/impl/sdk/network/e;

    invoke-static {v0, v1}, Lcom/applovin/impl/sdk/network/d;->a(Lcom/applovin/impl/sdk/network/d;Lcom/applovin/impl/sdk/network/e;)V

    iget-object v0, p0, Lcom/applovin/impl/sdk/network/d$1;->b:Lcom/applovin/impl/sdk/network/d;

    invoke-static {v0}, Lcom/applovin/impl/sdk/network/d;->a(Lcom/applovin/impl/sdk/network/d;)Lcom/applovin/impl/sdk/p;

    move-result-object v0

    const-string v1, "PersistentPostbackManager"

    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, "Successfully submitted postback: "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    iget-object v3, p0, Lcom/applovin/impl/sdk/network/d$1;->a:Lcom/applovin/impl/sdk/network/e;

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Lcom/applovin/impl/sdk/p;->a(Ljava/lang/String;Ljava/lang/String;)V

    iget-object v0, p0, Lcom/applovin/impl/sdk/network/d$1;->b:Lcom/applovin/impl/sdk/network/d;

    invoke-virtual {v0}, Lcom/applovin/impl/sdk/network/d;->b()V

    return-void
.end method
