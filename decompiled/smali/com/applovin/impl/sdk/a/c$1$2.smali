.class Lcom/applovin/impl/sdk/a/c$1$2;
.super Ljava/lang/Object;

# interfaces
.implements Landroid/content/DialogInterface$OnClickListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/applovin/impl/sdk/a/c$1;->run()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic a:Lcom/applovin/impl/sdk/a/c$1;


# direct methods
.method constructor <init>(Lcom/applovin/impl/sdk/a/c$1;)V
    .locals 0

    iput-object p1, p0, Lcom/applovin/impl/sdk/a/c$1$2;->a:Lcom/applovin/impl/sdk/a/c$1;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onClick(Landroid/content/DialogInterface;I)V
    .locals 3

    invoke-interface {p1}, Landroid/content/DialogInterface;->dismiss()V

    iget-object v0, p0, Lcom/applovin/impl/sdk/a/c$1$2;->a:Lcom/applovin/impl/sdk/a/c$1;

    iget-object v0, v0, Lcom/applovin/impl/sdk/a/c$1;->b:Lcom/applovin/impl/sdk/a/c;

    invoke-static {v0}, Lcom/applovin/impl/sdk/a/c;->b(Lcom/applovin/impl/sdk/a/c;)Lcom/applovin/impl/sdk/j;

    move-result-object v0

    invoke-virtual {v0}, Lcom/applovin/impl/sdk/j;->D()Lcom/applovin/impl/sdk/c/h;

    move-result-object v0

    sget-object v1, Lcom/applovin/impl/sdk/c/g;->l:Lcom/applovin/impl/sdk/c/g;

    invoke-virtual {v0, v1}, Lcom/applovin/impl/sdk/c/h;->a(Lcom/applovin/impl/sdk/c/g;)J

    iget-object v0, p0, Lcom/applovin/impl/sdk/a/c$1$2;->a:Lcom/applovin/impl/sdk/a/c$1;

    iget-object v0, v0, Lcom/applovin/impl/sdk/a/c$1;->b:Lcom/applovin/impl/sdk/a/c;

    invoke-static {v0}, Lcom/applovin/impl/sdk/a/c;->f(Lcom/applovin/impl/sdk/a/c;)Lcom/applovin/impl/sdk/a/a;

    move-result-object v0

    iget-object v1, p0, Lcom/applovin/impl/sdk/a/c$1$2;->a:Lcom/applovin/impl/sdk/a/c$1;

    iget-object v1, v1, Lcom/applovin/impl/sdk/a/c$1;->a:Lcom/applovin/sdk/AppLovinAd;

    iget-object v2, p0, Lcom/applovin/impl/sdk/a/c$1$2;->a:Lcom/applovin/impl/sdk/a/c$1;

    iget-object v2, v2, Lcom/applovin/impl/sdk/a/c$1;->b:Lcom/applovin/impl/sdk/a/c;

    invoke-static {v2}, Lcom/applovin/impl/sdk/a/c;->e(Lcom/applovin/impl/sdk/a/c;)Lcom/applovin/sdk/AppLovinAdRewardListener;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Lcom/applovin/impl/sdk/a/a;->a(Lcom/applovin/sdk/AppLovinAd;Lcom/applovin/sdk/AppLovinAdRewardListener;)V

    return-void
.end method
