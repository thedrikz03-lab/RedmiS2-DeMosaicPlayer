.class Lcom/applovin/mediation/AppLovinNativeAdMapper;
.super Lcom/google/android/gms/ads/mediation/NativeAppInstallAdMapper;
.source "AppLovinNativeAdMapper.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/applovin/mediation/AppLovinNativeAdMapper$AppLovinNativeAdImage;
    }
.end annotation


# instance fields
.field private mNativeAd:Lcom/applovin/nativeAds/AppLovinNativeAd;


# direct methods
.method constructor <init>(Lcom/applovin/nativeAds/AppLovinNativeAd;Landroid/content/Context;)V
    .locals 16
    .param p1, "nativeAd"    # Lcom/applovin/nativeAds/AppLovinNativeAd;
    .param p2, "context"    # Landroid/content/Context;

    .prologue
    .line 21
    invoke-direct/range {p0 .. p0}, Lcom/google/android/gms/ads/mediation/NativeAppInstallAdMapper;-><init>()V

    .line 22
    move-object/from16 v0, p1

    move-object/from16 v1, p0

    iput-object v0, v1, Lcom/applovin/mediation/AppLovinNativeAdMapper;->mNativeAd:Lcom/applovin/nativeAds/AppLovinNativeAd;

    .line 23
    invoke-interface/range {p1 .. p1}, Lcom/applovin/nativeAds/AppLovinNativeAd;->getTitle()Ljava/lang/String;

    move-result-object v12

    move-object/from16 v0, p0

    invoke-virtual {v0, v12}, Lcom/applovin/mediation/AppLovinNativeAdMapper;->setHeadline(Ljava/lang/String;)V

    .line 24
    invoke-interface/range {p1 .. p1}, Lcom/applovin/nativeAds/AppLovinNativeAd;->getDescriptionText()Ljava/lang/String;

    move-result-object v12

    move-object/from16 v0, p0

    invoke-virtual {v0, v12}, Lcom/applovin/mediation/AppLovinNativeAdMapper;->setBody(Ljava/lang/String;)V

    .line 25
    invoke-interface/range {p1 .. p1}, Lcom/applovin/nativeAds/AppLovinNativeAd;->getCtaText()Ljava/lang/String;

    move-result-object v12

    move-object/from16 v0, p0

    invoke-virtual {v0, v12}, Lcom/applovin/mediation/AppLovinNativeAdMapper;->setCallToAction(Ljava/lang/String;)V

    .line 27
    new-instance v11, Landroid/widget/ImageView;

    move-object/from16 v0, p2

    invoke-direct {v11, v0}, Landroid/widget/ImageView;-><init>(Landroid/content/Context;)V

    .line 28
    .local v11, "mediaView":Landroid/widget/ImageView;
    new-instance v10, Landroid/view/ViewGroup$LayoutParams;

    const/4 v12, -0x1

    const/4 v13, -0x1

    invoke-direct {v10, v12, v13}, Landroid/view/ViewGroup$LayoutParams;-><init>(II)V

    .line 31
    .local v10, "layoutParams":Landroid/view/ViewGroup$LayoutParams;
    invoke-virtual {v11, v10}, Landroid/widget/ImageView;->setLayoutParams(Landroid/view/ViewGroup$LayoutParams;)V

    .line 33
    new-instance v9, Ljava/util/ArrayList;

    const/4 v12, 0x1

    invoke-direct {v9, v12}, Ljava/util/ArrayList;-><init>(I)V

    .line 34
    .local v9, "images":Ljava/util/ArrayList;, "Ljava/util/ArrayList<Lcom/google/android/gms/ads/formats/NativeAd$Image;>;"
    invoke-interface/range {p1 .. p1}, Lcom/applovin/nativeAds/AppLovinNativeAd;->getImageUrl()Ljava/lang/String;

    move-result-object v12

    invoke-static {v12}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v8

    .line 35
    .local v8, "imageUri":Landroid/net/Uri;
    invoke-virtual {v8}, Landroid/net/Uri;->getPath()Ljava/lang/String;

    move-result-object v12

    invoke-static {v12}, Landroid/graphics/drawable/Drawable;->createFromPath(Ljava/lang/String;)Landroid/graphics/drawable/Drawable;

    move-result-object v7

    .line 37
    .local v7, "imageDrawable":Landroid/graphics/drawable/Drawable;
    invoke-interface/range {p1 .. p1}, Lcom/applovin/nativeAds/AppLovinNativeAd;->getIconUrl()Ljava/lang/String;

    move-result-object v12

    invoke-static {v12}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v5

    .line 38
    .local v5, "iconUri":Landroid/net/Uri;
    invoke-virtual {v5}, Landroid/net/Uri;->getPath()Ljava/lang/String;

    move-result-object v12

    invoke-static {v12}, Landroid/graphics/drawable/Drawable;->createFromPath(Ljava/lang/String;)Landroid/graphics/drawable/Drawable;

    move-result-object v4

    .line 40
    .local v4, "iconDrawable":Landroid/graphics/drawable/Drawable;
    new-instance v6, Lcom/applovin/mediation/AppLovinNativeAdMapper$AppLovinNativeAdImage;

    invoke-direct {v6, v8, v7}, Lcom/applovin/mediation/AppLovinNativeAdMapper$AppLovinNativeAdImage;-><init>(Landroid/net/Uri;Landroid/graphics/drawable/Drawable;)V

    .line 41
    .local v6, "image":Lcom/applovin/mediation/AppLovinNativeAdMapper$AppLovinNativeAdImage;
    new-instance v3, Lcom/applovin/mediation/AppLovinNativeAdMapper$AppLovinNativeAdImage;

    invoke-direct {v3, v5, v4}, Lcom/applovin/mediation/AppLovinNativeAdMapper$AppLovinNativeAdImage;-><init>(Landroid/net/Uri;Landroid/graphics/drawable/Drawable;)V

    .line 43
    .local v3, "icon":Lcom/applovin/mediation/AppLovinNativeAdMapper$AppLovinNativeAdImage;
    invoke-virtual {v9, v6}, Ljava/util/ArrayList;->add(Ljava/lang/Object;)Z

    .line 44
    move-object/from16 v0, p0

    invoke-virtual {v0, v9}, Lcom/applovin/mediation/AppLovinNativeAdMapper;->setImages(Ljava/util/List;)V

    .line 45
    move-object/from16 v0, p0

    invoke-virtual {v0, v3}, Lcom/applovin/mediation/AppLovinNativeAdMapper;->setIcon(Lcom/google/android/gms/ads/formats/NativeAd$Image;)V

    .line 47
    invoke-virtual {v11, v7}, Landroid/widget/ImageView;->setImageDrawable(Landroid/graphics/drawable/Drawable;)V

    .line 48
    move-object/from16 v0, p0

    invoke-virtual {v0, v11}, Lcom/applovin/mediation/AppLovinNativeAdMapper;->setMediaView(Landroid/view/View;)V

    .line 49
    invoke-interface/range {p1 .. p1}, Lcom/applovin/nativeAds/AppLovinNativeAd;->getStarRating()F

    move-result v12

    float-to-double v12, v12

    move-object/from16 v0, p0

    invoke-virtual {v0, v12, v13}, Lcom/applovin/mediation/AppLovinNativeAdMapper;->setStarRating(D)V

    .line 51
    new-instance v2, Landroid/os/Bundle;

    invoke-direct {v2}, Landroid/os/Bundle;-><init>()V

    .line 52
    .local v2, "extraAssets":Landroid/os/Bundle;
    const-string v12, "ad_id"

    invoke-interface/range {p1 .. p1}, Lcom/applovin/nativeAds/AppLovinNativeAd;->getAdId()J

    move-result-wide v14

    invoke-virtual {v2, v12, v14, v15}, Landroid/os/Bundle;->putLong(Ljava/lang/String;J)V

    .line 53
    const-string v12, "caption_text"

    .line 54
    invoke-interface/range {p1 .. p1}, Lcom/applovin/nativeAds/AppLovinNativeAd;->getCaptionText()Ljava/lang/String;

    move-result-object v13

    .line 53
    invoke-virtual {v2, v12, v13}, Landroid/os/Bundle;->putString(Ljava/lang/String;Ljava/lang/String;)V

    .line 55
    move-object/from16 v0, p0

    invoke-virtual {v0, v2}, Lcom/applovin/mediation/AppLovinNativeAdMapper;->setExtras(Landroid/os/Bundle;)V

    .line 57
    const/4 v12, 0x0

    move-object/from16 v0, p0

    invoke-virtual {v0, v12}, Lcom/applovin/mediation/AppLovinNativeAdMapper;->setOverrideClickHandling(Z)V

    .line 58
    const/4 v12, 0x0

    move-object/from16 v0, p0

    invoke-virtual {v0, v12}, Lcom/applovin/mediation/AppLovinNativeAdMapper;->setOverrideImpressionRecording(Z)V

    .line 59
    return-void
.end method


# virtual methods
.method public handleClick(Landroid/view/View;)V
    .locals 2
    .param p1, "view"    # Landroid/view/View;

    .prologue
    .line 68
    iget-object v0, p0, Lcom/applovin/mediation/AppLovinNativeAdMapper;->mNativeAd:Lcom/applovin/nativeAds/AppLovinNativeAd;

    invoke-virtual {p1}, Landroid/view/View;->getContext()Landroid/content/Context;

    move-result-object v1

    invoke-interface {v0, v1}, Lcom/applovin/nativeAds/AppLovinNativeAd;->launchClickTarget(Landroid/content/Context;)V

    .line 69
    return-void
.end method

.method public recordImpression()V
    .locals 1

    .prologue
    .line 63
    iget-object v0, p0, Lcom/applovin/mediation/AppLovinNativeAdMapper;->mNativeAd:Lcom/applovin/nativeAds/AppLovinNativeAd;

    invoke-interface {v0}, Lcom/applovin/nativeAds/AppLovinNativeAd;->trackImpression()V

    .line 64
    return-void
.end method
