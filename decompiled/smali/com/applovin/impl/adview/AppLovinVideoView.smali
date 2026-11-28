.class public Lcom/applovin/impl/adview/AppLovinVideoView;
.super Landroid/widget/VideoView;

# interfaces
.implements Lcom/applovin/impl/adview/r;


# instance fields
.field private final a:Lcom/applovin/impl/sdk/j;

.field private b:I

.field private c:I

.field private d:F


# direct methods
.method public constructor <init>(Landroid/content/Context;Lcom/applovin/impl/sdk/j;)V
    .locals 2

    const/4 v1, 0x0

    const/4 v0, 0x0

    invoke-direct {p0, p1, v0, v1}, Landroid/widget/VideoView;-><init>(Landroid/content/Context;Landroid/util/AttributeSet;I)V

    iput v1, p0, Lcom/applovin/impl/adview/AppLovinVideoView;->b:I

    iput v1, p0, Lcom/applovin/impl/adview/AppLovinVideoView;->c:I

    const/4 v0, 0x0

    iput v0, p0, Lcom/applovin/impl/adview/AppLovinVideoView;->d:F

    iput-object p2, p0, Lcom/applovin/impl/adview/AppLovinVideoView;->a:Lcom/applovin/impl/sdk/j;

    return-void
.end method


# virtual methods
.method protected onMeasure(II)V
    .locals 4

    iget v0, p0, Lcom/applovin/impl/adview/AppLovinVideoView;->b:I

    if-lez v0, :cond_1

    iget v0, p0, Lcom/applovin/impl/adview/AppLovinVideoView;->c:I

    if-lez v0, :cond_1

    iget-object v0, p0, Lcom/applovin/impl/adview/AppLovinVideoView;->a:Lcom/applovin/impl/sdk/j;

    sget-object v1, Lcom/applovin/impl/sdk/b/b;->ff:Lcom/applovin/impl/sdk/b/b;

    invoke-virtual {v0, v1}, Lcom/applovin/impl/sdk/j;->a(Lcom/applovin/impl/sdk/b/b;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Boolean;

    invoke-virtual {v0}, Ljava/lang/Boolean;->booleanValue()Z

    move-result v0

    if-eqz v0, :cond_0

    invoke-super {p0, p1, p2}, Landroid/widget/VideoView;->onMeasure(II)V

    :goto_0
    return-void

    :cond_0
    iget v0, p0, Lcom/applovin/impl/adview/AppLovinVideoView;->b:I

    invoke-static {v0, p1}, Lcom/applovin/impl/adview/AppLovinVideoView;->getDefaultSize(II)I

    move-result v2

    iget v0, p0, Lcom/applovin/impl/adview/AppLovinVideoView;->c:I

    invoke-static {v0, p2}, Lcom/applovin/impl/adview/AppLovinVideoView;->getDefaultSize(II)I

    move-result v1

    int-to-float v0, v2

    iget v3, p0, Lcom/applovin/impl/adview/AppLovinVideoView;->d:F

    div-float/2addr v0, v3

    float-to-int v0, v0

    if-le v1, v0, :cond_3

    :goto_1
    int-to-float v1, v0

    iget v3, p0, Lcom/applovin/impl/adview/AppLovinVideoView;->d:F

    mul-float/2addr v1, v3

    float-to-int v1, v1

    if-le v2, v1, :cond_2

    :goto_2
    invoke-virtual {p0, v1, v0}, Lcom/applovin/impl/adview/AppLovinVideoView;->setMeasuredDimension(II)V

    goto :goto_0

    :cond_1
    invoke-super {p0, p1, p2}, Landroid/widget/VideoView;->onMeasure(II)V

    goto :goto_0

    :cond_2
    move v1, v2

    goto :goto_2

    :cond_3
    move v0, v1

    goto :goto_1
.end method

.method public setVideoSize(II)V
    .locals 2

    iput p1, p0, Lcom/applovin/impl/adview/AppLovinVideoView;->b:I

    iput p2, p0, Lcom/applovin/impl/adview/AppLovinVideoView;->c:I

    iget v0, p0, Lcom/applovin/impl/adview/AppLovinVideoView;->b:I

    int-to-float v0, v0

    iget v1, p0, Lcom/applovin/impl/adview/AppLovinVideoView;->c:I

    int-to-float v1, v1

    div-float/2addr v0, v1

    iput v0, p0, Lcom/applovin/impl/adview/AppLovinVideoView;->d:F

    :try_start_0
    invoke-virtual {p0}, Lcom/applovin/impl/adview/AppLovinVideoView;->getHolder()Landroid/view/SurfaceHolder;

    move-result-object v0

    invoke-interface {v0, p1, p2}, Landroid/view/SurfaceHolder;->setFixedSize(II)V

    invoke-virtual {p0}, Lcom/applovin/impl/adview/AppLovinVideoView;->requestLayout()V

    invoke-virtual {p0}, Lcom/applovin/impl/adview/AppLovinVideoView;->invalidate()V
    :try_end_0
    .catch Ljava/lang/Exception; {:try_start_0 .. :try_end_0} :catch_0

    :goto_0
    return-void

    :catch_0
    move-exception v0

    goto :goto_0
.end method
