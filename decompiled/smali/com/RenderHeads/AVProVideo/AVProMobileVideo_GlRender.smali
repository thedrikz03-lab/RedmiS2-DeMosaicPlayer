.class public Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;
.super Ljava/lang/Object;
.source "AVProMobileVideo_GlRender.java"


# instance fields
.field private m_FragmentShaderHandle:I

.field private m_FragmentShaderSource:Ljava/lang/String;

.field private m_FrameBufferHandle:I

.field private m_FrameBufferTextureHandle:I

.field private m_FramebufferHeight:I

.field private m_FramebufferWidth:I

.field private m_HasImageData:Z

.field private m_Height:I

.field private m_ImageData:Ljava/nio/ByteBuffer;

.field private m_MatrixFloatBuffer:Ljava/nio/FloatBuffer;

.field private m_MatrixHandle:I

.field private m_ProgramHandle:I

.field private m_QuadPositions:Ljava/nio/FloatBuffer;

.field private m_QuadUVs:Ljava/nio/FloatBuffer;

.field private m_TextureHandle:I

.field private m_UseFastOesPath:Z

.field private m_VertexAttribHandle:I

.field private m_VertexShaderHandle:I

.field private m_VertexShaderSource:Ljava/lang/String;

.field private m_Width:I

.field private m_aiVertexBufferObjects:[I

.field private m_bBlendEnabled:Z

.field private m_bCanUseGLBindVertexArray:Z

.field private m_bCullFace:Z

.field private m_bDepthTest:Z

.field private m_bStencilEnabled:Z

.field private m_bTextureFormat_EOS:Z

.field private m_iCurrentProgram:I

.field private m_iFrameBufferBinding:I

.field private m_iRenderBufferBinding:I

.field private m_iVertexArrayObject:I

.field private m_uvAttribHandle:I


# direct methods
.method public constructor <init>()V
    .locals 1

    .prologue
    .line 14
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 34
    const/4 v0, 0x2

    new-array v0, v0, [I

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_aiVertexBufferObjects:[I

    return-void
.end method

.method private static CreateFloatBuffer([F)Ljava/nio/FloatBuffer;
    .locals 3
    .param p0, "values"    # [F

    .prologue
    .line 594
    array-length v2, p0

    mul-int/lit8 v2, v2, 0x4

    invoke-static {v2}, Ljava/nio/ByteBuffer;->allocateDirect(I)Ljava/nio/ByteBuffer;

    move-result-object v0

    .line 595
    .local v0, "bytes":Ljava/nio/ByteBuffer;
    invoke-static {}, Ljava/nio/ByteOrder;->nativeOrder()Ljava/nio/ByteOrder;

    move-result-object v2

    invoke-virtual {v0, v2}, Ljava/nio/ByteBuffer;->order(Ljava/nio/ByteOrder;)Ljava/nio/ByteBuffer;

    .line 596
    invoke-virtual {v0}, Ljava/nio/ByteBuffer;->asFloatBuffer()Ljava/nio/FloatBuffer;

    move-result-object v1

    .line 597
    .local v1, "result":Ljava/nio/FloatBuffer;
    invoke-virtual {v1, p0}, Ljava/nio/FloatBuffer;->put([F)Ljava/nio/FloatBuffer;

    .line 598
    const/4 v2, 0x0

    invoke-virtual {v1, v2}, Ljava/nio/FloatBuffer;->position(I)Ljava/nio/Buffer;

    .line 599
    return-object v1
.end method

.method private CreateGlQuadGeometry()V
    .locals 13

    .prologue
    const/16 v2, 0x1406

    const/4 v12, 0x2

    const v11, 0x8892

    const/4 v10, 0x1

    const/4 v3, 0x0

    .line 531
    const/16 v0, 0xc

    new-array v6, v0, [F

    fill-array-data v6, :array_0

    .line 539
    .local v6, "TriangleVerticesData":[F
    const/16 v0, 0x8

    new-array v7, v0, [F

    fill-array-data v7, :array_1

    .line 547
    .local v7, "UVData":[F
    invoke-static {v6}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->CreateFloatBuffer([F)Ljava/nio/FloatBuffer;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_QuadPositions:Ljava/nio/FloatBuffer;

    .line 548
    invoke-static {v7}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->CreateFloatBuffer([F)Ljava/nio/FloatBuffer;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_QuadUVs:Ljava/nio/FloatBuffer;

    .line 550
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_bCanUseGLBindVertexArray:Z

    if-eqz v0, :cond_0

    .line 554
    invoke-static {v10}, Ljava/nio/IntBuffer;->allocate(I)Ljava/nio/IntBuffer;

    move-result-object v8

    .line 555
    .local v8, "intVertexArrayBuffer":Ljava/nio/IntBuffer;
    invoke-static {v10, v8}, Landroid/opengl/GLES30;->glGenVertexArrays(ILjava/nio/IntBuffer;)V

    .line 556
    invoke-virtual {v8, v3}, Ljava/nio/IntBuffer;->get(I)I

    move-result v0

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_iVertexArrayObject:I

    .line 558
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_iVertexArrayObject:I

    invoke-static {v0}, Landroid/opengl/GLES30;->glBindVertexArray(I)V

    .line 560
    invoke-static {v12}, Ljava/nio/IntBuffer;->allocate(I)Ljava/nio/IntBuffer;

    move-result-object v9

    .line 561
    .local v9, "intVertexBuffersBuffer":Ljava/nio/IntBuffer;
    invoke-static {v12, v9}, Landroid/opengl/GLES30;->glGenBuffers(ILjava/nio/IntBuffer;)V

    .line 562
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_aiVertexBufferObjects:[I

    invoke-virtual {v9, v3}, Ljava/nio/IntBuffer;->get(I)I

    move-result v1

    aput v1, v0, v3

    .line 563
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_aiVertexBufferObjects:[I

    invoke-virtual {v9, v10}, Ljava/nio/IntBuffer;->get(I)I

    move-result v1

    aput v1, v0, v10

    .line 565
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_aiVertexBufferObjects:[I

    aget v0, v0, v3

    invoke-static {v11, v0}, Landroid/opengl/GLES30;->glBindBuffer(II)V

    .line 566
    const/16 v0, 0x30

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_QuadPositions:Ljava/nio/FloatBuffer;

    const v4, 0x88e4

    invoke-static {v11, v0, v1, v4}, Landroid/opengl/GLES30;->glBufferData(IILjava/nio/Buffer;I)V

    .line 567
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexAttribHandle:I

    const/4 v1, 0x3

    move v4, v3

    move v5, v3

    invoke-static/range {v0 .. v5}, Landroid/opengl/GLES30;->glVertexAttribPointer(IIIZII)V

    .line 568
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexAttribHandle:I

    invoke-static {v0}, Landroid/opengl/GLES30;->glEnableVertexAttribArray(I)V

    .line 570
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_aiVertexBufferObjects:[I

    aget v0, v0, v10

    invoke-static {v11, v0}, Landroid/opengl/GLES30;->glBindBuffer(II)V

    .line 571
    const/16 v0, 0x20

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_QuadUVs:Ljava/nio/FloatBuffer;

    const v4, 0x88e4

    invoke-static {v11, v0, v1, v4}, Landroid/opengl/GLES30;->glBufferData(IILjava/nio/Buffer;I)V

    .line 572
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_uvAttribHandle:I

    move v1, v12

    move v4, v3

    move v5, v3

    invoke-static/range {v0 .. v5}, Landroid/opengl/GLES30;->glVertexAttribPointer(IIIZII)V

    .line 573
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_uvAttribHandle:I

    invoke-static {v0}, Landroid/opengl/GLES30;->glEnableVertexAttribArray(I)V

    .line 575
    invoke-static {v3}, Landroid/opengl/GLES30;->glBindVertexArray(I)V

    .line 577
    .end local v8    # "intVertexArrayBuffer":Ljava/nio/IntBuffer;
    .end local v9    # "intVertexBuffersBuffer":Ljava/nio/IntBuffer;
    :cond_0
    return-void

    .line 531
    nop

    :array_0
    .array-data 4
        -0x40800000    # -1.0f
        -0x40800000    # -1.0f
        0x0
        -0x40800000    # -1.0f
        0x3f800000    # 1.0f
        0x0
        0x3f800000    # 1.0f
        -0x40800000    # -1.0f
        0x0
        0x3f800000    # 1.0f
        0x3f800000    # 1.0f
        0x0
    .end array-data

    .line 539
    :array_1
    .array-data 4
        0x0
        0x0
        0x0
        0x3f800000    # 1.0f
        0x3f800000    # 1.0f
        0x0
        0x3f800000    # 1.0f
        0x3f800000    # 1.0f
    .end array-data
.end method

.method private CreateGlShaderProgram()V
    .locals 3

    .prologue
    .line 496
    const v1, 0x8b31

    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-direct {p0, v1, v2}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->LoadGlShader(ILjava/lang/String;)I

    move-result v1

    iput v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderHandle:I

    .line 497
    const v1, 0x8b30

    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    invoke-direct {p0, v1, v2}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->LoadGlShader(ILjava/lang/String;)I

    move-result v1

    iput v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderHandle:I

    .line 499
    invoke-static {}, Landroid/opengl/GLES20;->glCreateProgram()I

    move-result v0

    .line 500
    .local v0, "handle":I
    if-lez v0, :cond_0

    .line 502
    iget v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderHandle:I

    invoke-static {v0, v1}, Landroid/opengl/GLES20;->glAttachShader(II)V

    .line 503
    iget v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderHandle:I

    invoke-static {v0, v1}, Landroid/opengl/GLES20;->glAttachShader(II)V

    .line 504
    invoke-static {v0}, Landroid/opengl/GLES20;->glLinkProgram(I)V

    .line 507
    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_ProgramHandle:I

    .line 510
    iget v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_ProgramHandle:I

    iget v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderHandle:I

    invoke-static {v1, v2}, Landroid/opengl/GLES20;->glDetachShader(II)V

    .line 511
    iget v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_ProgramHandle:I

    iget v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderHandle:I

    invoke-static {v1, v2}, Landroid/opengl/GLES20;->glDetachShader(II)V

    .line 513
    iget v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderHandle:I

    invoke-static {v1}, Landroid/opengl/GLES20;->glDeleteShader(I)V

    .line 514
    iget v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderHandle:I

    invoke-static {v1}, Landroid/opengl/GLES20;->glDeleteShader(I)V

    .line 516
    :cond_0
    return-void
.end method

.method private CreateGlTexture()V
    .locals 12

    .prologue
    const v11, 0x812f

    const/16 v10, 0x2601

    const/16 v2, 0x1908

    const/4 v3, 0x1

    const/4 v1, 0x0

    .line 447
    invoke-static {v3}, Ljava/nio/IntBuffer;->allocate(I)Ljava/nio/IntBuffer;

    move-result-object v9

    .line 452
    .local v9, "intBuffer":Ljava/nio/IntBuffer;
    invoke-static {v3, v9}, Landroid/opengl/GLES20;->glGenTextures(ILjava/nio/IntBuffer;)V

    .line 453
    invoke-virtual {v9, v1}, Ljava/nio/IntBuffer;->get(I)I

    move-result v3

    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_TextureHandle:I

    .line 455
    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_TextureHandle:I

    if-lez v3, :cond_2

    .line 457
    new-instance v3, Ljava/lang/StringBuilder;

    const-string v4, "CreateGlTexture m_TextureHandle: "

    invoke-direct {v3, v4}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget v4, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_TextureHandle:I

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    .line 459
    iget-boolean v3, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_bTextureFormat_EOS:Z

    if-eqz v3, :cond_1

    const v0, 0x8d65

    .line 461
    .local v0, "textureFormat":I
    :goto_0
    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_TextureHandle:I

    invoke-static {v0, v3}, Landroid/opengl/GLES20;->glBindTexture(II)V

    .line 462
    iget-boolean v3, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_HasImageData:Z

    if-eqz v3, :cond_0

    .line 464
    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_Width:I

    iget v4, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_Height:I

    const/16 v7, 0x1401

    iget-object v8, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_ImageData:Ljava/nio/ByteBuffer;

    move v5, v1

    move v6, v2

    invoke-static/range {v0 .. v8}, Landroid/opengl/GLES20;->glTexImage2D(IIIIIIIILjava/nio/Buffer;)V

    .line 466
    :cond_0
    const/16 v2, 0x2801

    invoke-static {v0, v2, v10}, Landroid/opengl/GLES20;->glTexParameteri(III)V

    .line 467
    const/16 v2, 0x2800

    invoke-static {v0, v2, v10}, Landroid/opengl/GLES20;->glTexParameteri(III)V

    .line 468
    const/16 v2, 0x2802

    invoke-static {v0, v2, v11}, Landroid/opengl/GLES20;->glTexParameteri(III)V

    .line 469
    const/16 v2, 0x2803

    invoke-static {v0, v2, v11}, Landroid/opengl/GLES20;->glTexParameteri(III)V

    .line 471
    invoke-static {v0, v1}, Landroid/opengl/GLES20;->glBindTexture(II)V

    .line 477
    .end local v0    # "textureFormat":I
    :goto_1
    return-void

    .line 459
    :cond_1
    const/16 v0, 0xde1

    goto :goto_0

    .line 475
    :cond_2
    new-instance v1, Ljava/lang/StringBuilder;

    const-string v2, "Error allocating texture handle "

    invoke-direct {v1, v2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_TextureHandle:I

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    goto :goto_1
.end method

.method private DestroyGlTexture()V
    .locals 4

    .prologue
    const/4 v3, 0x1

    const/4 v2, 0x0

    .line 481
    iget v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_TextureHandle:I

    if-lez v1, :cond_0

    .line 483
    new-array v0, v3, [I

    iget v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_TextureHandle:I

    aput v1, v0, v2

    .line 484
    .local v0, "handle":[I
    invoke-static {v3, v0, v2}, Landroid/opengl/GLES20;->glDeleteTextures(I[II)V

    .line 485
    invoke-static {}, Landroid/opengl/GLES20;->glGetError()I

    .line 488
    iput v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_TextureHandle:I

    .line 490
    .end local v0    # "handle":[I
    :cond_0
    return-void
.end method

.method private LoadGlShader(ILjava/lang/String;)I
    .locals 1
    .param p1, "type"    # I
    .param p2, "source"    # Ljava/lang/String;

    .prologue
    .line 581
    invoke-static {p1}, Landroid/opengl/GLES20;->glCreateShader(I)I

    move-result v0

    .line 582
    .local v0, "handle":I
    if-lez v0, :cond_0

    .line 584
    invoke-static {v0, p2}, Landroid/opengl/GLES20;->glShaderSource(ILjava/lang/String;)V

    .line 585
    invoke-static {v0}, Landroid/opengl/GLES20;->glCompileShader(I)V

    .line 588
    :cond_0
    return v0
.end method

.method private LoadGlShaders_Texture2D()V
    .locals 2

    .prologue
    .line 420
    const-string v0, "#version 100\n"

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 421
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "precision mediump float;\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 422
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "attribute vec4 vertexPosition;\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 423
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "attribute vec4 vertexUV;\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 424
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "uniform mat4 textureMat;\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 425
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "varying highp vec2 out_uv;\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 426
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 427
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "void main()\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 428
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "{\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 429
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "\tgl_Position = vec4(vertexPosition.xy, 0.0, 1.0);\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 430
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "\tout_uv = (textureMat * vertexUV).xy;\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 431
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "}\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 433
    const-string v0, "#version 100\n"

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    .line 434
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "uniform sampler2D texture;\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    .line 435
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "varying highp vec2 out_uv;\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    .line 436
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    .line 437
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "void main()\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    .line 438
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "{\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    .line 439
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "\tgl_FragColor = texture2D(texture, out_uv);\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    .line 440
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "}\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    .line 441
    return-void
.end method

.method private LoadGlShaders_TextureOES()V
    .locals 2

    .prologue
    .line 391
    const-string v0, "#version 100\n"

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 392
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "precision mediump float;\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 393
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "attribute vec4 vertexPosition;\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 394
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "attribute vec4 vertexUV;\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 395
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "uniform mat4 textureMat;\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 396
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "varying highp vec2 out_uv;\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 397
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 398
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "void main()\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 399
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "{\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 400
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "\tgl_Position = vec4(vertexPosition.xy, 0.0, 1.0);\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 401
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "\tout_uv = (textureMat * vertexUV).xy;\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 402
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "}\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexShaderSource:Ljava/lang/String;

    .line 404
    const-string v0, "#version 100\n"

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    .line 405
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "#extension GL_OES_EGL_image_external : require\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    .line 406
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "uniform samplerExternalOES texture;\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    .line 407
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "varying highp vec2 out_uv;\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    .line 408
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    .line 409
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "void main()\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    .line 410
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "{\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    .line 411
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "\tgl_FragColor = texture2D(texture, out_uv);\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    .line 412
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "}\n"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FragmentShaderSource:Ljava/lang/String;

    .line 413
    return-void
.end method

.method private SetupGlShaderProgram()V
    .locals 2

    .prologue
    .line 522
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_ProgramHandle:I

    const-string v1, "vertexPosition"

    invoke-static {v0, v1}, Landroid/opengl/GLES20;->glGetAttribLocation(ILjava/lang/String;)I

    move-result v0

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexAttribHandle:I

    .line 523
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_ProgramHandle:I

    const-string v1, "vertexUV"

    invoke-static {v0, v1}, Landroid/opengl/GLES20;->glGetAttribLocation(ILjava/lang/String;)I

    move-result v0

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_uvAttribHandle:I

    .line 524
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_ProgramHandle:I

    const-string v1, "textureMat"

    invoke-static {v0, v1}, Landroid/opengl/GLES20;->glGetUniformLocation(ILjava/lang/String;)I

    move-result v0

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_MatrixHandle:I

    .line 525
    return-void
.end method


# virtual methods
.method public Blit(Landroid/graphics/SurfaceTexture;I[F)J
    .locals 11
    .param p1, "surfaceTexture"    # Landroid/graphics/SurfaceTexture;
    .param p2, "iNumberFramesAvailable"    # I
    .param p3, "matrix"    # [F

    .prologue
    .line 275
    const-wide/16 v8, 0x0

    .line 278
    .local v8, "result":J
    const v0, 0x8893

    const/4 v1, 0x0

    invoke-static {v0, v1}, Landroid/opengl/GLES20;->glBindBuffer(II)V

    .line 279
    const v0, 0x8892

    const/4 v1, 0x0

    invoke-static {v0, v1}, Landroid/opengl/GLES20;->glBindBuffer(II)V

    .line 280
    const/16 v0, 0xb90

    invoke-static {v0}, Landroid/opengl/GLES20;->glDisable(I)V

    .line 281
    const/16 v0, 0xb71

    invoke-static {v0}, Landroid/opengl/GLES20;->glDisable(I)V

    .line 282
    const/16 v0, 0xb44

    invoke-static {v0}, Landroid/opengl/GLES20;->glDisable(I)V

    .line 283
    const/16 v0, 0xbe2

    invoke-static {v0}, Landroid/opengl/GLES20;->glDisable(I)V

    .line 284
    const/4 v0, 0x1

    const/4 v1, 0x1

    const/4 v2, 0x1

    const/4 v3, 0x1

    invoke-static {v0, v1, v2, v3}, Landroid/opengl/GLES20;->glColorMask(ZZZZ)V

    .line 285
    const/4 v0, 0x0

    invoke-static {v0}, Landroid/opengl/GLES20;->glDepthMask(Z)V

    .line 288
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_bTextureFormat_EOS:Z

    if-nez v0, :cond_0

    if-nez p1, :cond_0

    .line 290
    const/16 v0, 0xbe2

    invoke-static {v0}, Landroid/opengl/GLES20;->glEnable(I)V

    .line 291
    const/16 v0, 0x302

    const/16 v1, 0x303

    invoke-static {v0, v1}, Landroid/opengl/GLES20;->glBlendFunc(II)V

    .line 295
    :cond_0
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_ProgramHandle:I

    invoke-static {v0}, Landroid/opengl/GLES20;->glUseProgram(I)V

    .line 297
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_bCanUseGLBindVertexArray:Z

    if-nez v0, :cond_1

    .line 299
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexAttribHandle:I

    const/4 v1, 0x3

    const/16 v2, 0x1406

    const/4 v3, 0x0

    const/16 v4, 0xc

    iget-object v5, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_QuadPositions:Ljava/nio/FloatBuffer;

    invoke-static/range {v0 .. v5}, Landroid/opengl/GLES20;->glVertexAttribPointer(IIIZILjava/nio/Buffer;)V

    .line 300
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexAttribHandle:I

    invoke-static {v0}, Landroid/opengl/GLES20;->glEnableVertexAttribArray(I)V

    .line 302
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_uvAttribHandle:I

    const/4 v1, 0x2

    const/16 v2, 0x1406

    const/4 v3, 0x0

    const/16 v4, 0x8

    iget-object v5, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_QuadUVs:Ljava/nio/FloatBuffer;

    invoke-static/range {v0 .. v5}, Landroid/opengl/GLES20;->glVertexAttribPointer(IIIZILjava/nio/Buffer;)V

    .line 303
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_uvAttribHandle:I

    invoke-static {v0}, Landroid/opengl/GLES20;->glEnableVertexAttribArray(I)V

    .line 306
    :cond_1
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_bTextureFormat_EOS:Z

    if-eqz v0, :cond_2

    const v10, 0x8d65

    .line 307
    .local v10, "textureFormat":I
    :goto_0
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_bTextureFormat_EOS:Z

    if-eqz v0, :cond_6

    .line 309
    if-eqz p1, :cond_4

    .line 313
    const/4 v0, 0x1

    invoke-static {v0}, Ljava/nio/IntBuffer;->allocate(I)Ljava/nio/IntBuffer;

    move-result-object v7

    .line 314
    .local v7, "requiredTextureUnitsResultBuffer":Ljava/nio/IntBuffer;
    const v0, 0x8d65

    const v1, 0x8d68

    invoke-static {v0, v1, v7}, Landroid/opengl/GLES20;->glGetTexParameteriv(IILjava/nio/IntBuffer;)V

    .line 316
    const/4 v0, 0x0

    invoke-virtual {v7, v0}, Ljava/nio/IntBuffer;->get(I)I

    move-result v0

    .line 317
    packed-switch v0, :pswitch_data_0

    .line 321
    :goto_1
    const v0, 0x84c0

    invoke-static {v0}, Landroid/opengl/GLES20;->glActiveTexture(I)V

    .line 326
    :goto_2
    if-lez p2, :cond_3

    .line 329
    :try_start_0
    invoke-virtual {p1}, Landroid/graphics/SurfaceTexture;->updateTexImage()V

    .line 330
    invoke-virtual {p1}, Landroid/graphics/SurfaceTexture;->getTimestamp()J
    :try_end_0
    .catch Ljava/lang/IllegalStateException; {:try_start_0 .. :try_end_0} :catch_0

    move-result-wide v8

    .line 333
    add-int/lit8 p2, p2, -0x1

    goto :goto_2

    .line 306
    .end local v7    # "requiredTextureUnitsResultBuffer":Ljava/nio/IntBuffer;
    .end local v10    # "textureFormat":I
    :cond_2
    const/16 v10, 0xde1

    goto :goto_0

    .line 319
    .restart local v7    # "requiredTextureUnitsResultBuffer":Ljava/nio/IntBuffer;
    .restart local v10    # "textureFormat":I
    :pswitch_0
    const v0, 0x84c2

    invoke-static {v0}, Landroid/opengl/GLES20;->glActiveTexture(I)V

    .line 320
    :pswitch_1
    const v0, 0x84c1

    invoke-static {v0}, Landroid/opengl/GLES20;->glActiveTexture(I)V

    goto :goto_1

    .line 336
    :catch_0
    move-exception v6

    .line 338
    .local v6, "e":Ljava/lang/IllegalStateException;
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "Failed to updateTexImage in Blit: "

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    .line 341
    .end local v6    # "e":Ljava/lang/IllegalStateException;
    :cond_3
    if-nez p3, :cond_4

    .line 343
    const/16 v0, 0x10

    new-array p3, v0, [F

    .line 344
    invoke-virtual {p1, p3}, Landroid/graphics/SurfaceTexture;->getTransformMatrix([F)V

    .line 355
    .end local v7    # "requiredTextureUnitsResultBuffer":Ljava/nio/IntBuffer;
    :cond_4
    :goto_3
    if-eqz p3, :cond_5

    .line 358
    invoke-static {p3}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->CreateFloatBuffer([F)Ljava/nio/FloatBuffer;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_MatrixFloatBuffer:Ljava/nio/FloatBuffer;

    .line 359
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_MatrixHandle:I

    const/4 v1, 0x1

    const/4 v2, 0x0

    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_MatrixFloatBuffer:Ljava/nio/FloatBuffer;

    invoke-static {v0, v1, v2, v3}, Landroid/opengl/GLES20;->glUniformMatrix4fv(IIZLjava/nio/FloatBuffer;)V

    .line 363
    :cond_5
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_bCanUseGLBindVertexArray:Z

    if-eqz v0, :cond_7

    .line 366
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_iVertexArrayObject:I

    invoke-static {v0}, Landroid/opengl/GLES30;->glBindVertexArray(I)V

    .line 367
    const/4 v0, 0x5

    const/4 v1, 0x0

    const/4 v2, 0x4

    invoke-static {v0, v1, v2}, Landroid/opengl/GLES20;->glDrawArrays(III)V

    .line 368
    const/4 v0, 0x0

    invoke-static {v0}, Landroid/opengl/GLES30;->glBindVertexArray(I)V

    .line 376
    :goto_4
    const/4 v0, 0x0

    invoke-static {v10, v0}, Landroid/opengl/GLES20;->glBindTexture(II)V

    .line 377
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_uvAttribHandle:I

    invoke-static {v0}, Landroid/opengl/GLES20;->glDisableVertexAttribArray(I)V

    .line 378
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_VertexAttribHandle:I

    invoke-static {v0}, Landroid/opengl/GLES20;->glDisableVertexAttribArray(I)V

    .line 379
    const/4 v0, 0x0

    invoke-static {v0}, Landroid/opengl/GLES20;->glUseProgram(I)V

    .line 381
    return-wide v8

    .line 350
    :cond_6
    const v0, 0x84c0

    invoke-static {v0}, Landroid/opengl/GLES20;->glActiveTexture(I)V

    .line 351
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_TextureHandle:I

    invoke-static {v10, v0}, Landroid/opengl/GLES20;->glBindTexture(II)V

    goto :goto_3

    .line 372
    :cond_7
    const/4 v0, 0x5

    const/4 v1, 0x0

    const/4 v2, 0x4

    invoke-static {v0, v1, v2}, Landroid/opengl/GLES20;->glDrawArrays(III)V

    goto :goto_4

    .line 317
    nop

    :pswitch_data_0
    .packed-switch 0x2
        :pswitch_1
        :pswitch_0
    .end packed-switch
.end method

.method public CreateRenderTarget(II)V
    .locals 12
    .param p1, "width"    # I
    .param p2, "height"    # I

    .prologue
    const v11, 0x8d40

    const/4 v4, 0x1

    const/4 v10, 0x0

    const/4 v1, 0x0

    const/16 v0, 0xde1

    .line 149
    new-instance v2, Ljava/lang/StringBuilder;

    const-string v3, "CreateRenderTarget() called ("

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v2, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, " x "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, ")"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 151
    invoke-static {}, Landroid/opengl/GLES20;->glGetError()I

    .line 154
    iput p1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FramebufferWidth:I

    .line 155
    iput p2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FramebufferHeight:I

    .line 157
    invoke-static {v4}, Ljava/nio/IntBuffer;->allocate(I)Ljava/nio/IntBuffer;

    move-result-object v9

    .line 160
    .local v9, "intBuffer":Ljava/nio/IntBuffer;
    invoke-static {v4, v9}, Landroid/opengl/GLES20;->glGenFramebuffers(ILjava/nio/IntBuffer;)V

    .line 161
    invoke-virtual {v9, v1}, Ljava/nio/IntBuffer;->get(I)I

    move-result v2

    iput v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FrameBufferHandle:I

    .line 162
    new-instance v2, Ljava/lang/StringBuilder;

    const-string v3, "CreateRenderTarget m_FrameBufferHandle: "

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FrameBufferHandle:I

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    .line 165
    invoke-static {v4, v9}, Landroid/opengl/GLES20;->glGenTextures(ILjava/nio/IntBuffer;)V

    .line 166
    invoke-virtual {v9, v1}, Ljava/nio/IntBuffer;->get(I)I

    move-result v2

    iput v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FrameBufferTextureHandle:I

    .line 167
    new-instance v2, Ljava/lang/StringBuilder;

    const-string v3, "CreateRenderTarget m_FrameBufferTextureHandle: "

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FrameBufferTextureHandle:I

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    .line 170
    iget v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FrameBufferHandle:I

    invoke-static {v11, v2}, Landroid/opengl/GLES20;->glBindFramebuffer(II)V

    .line 173
    iget v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FrameBufferTextureHandle:I

    invoke-static {v0, v2}, Landroid/opengl/GLES20;->glBindTexture(II)V

    .line 176
    const/16 v2, 0x1908

    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FramebufferWidth:I

    iget v4, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FramebufferHeight:I

    const/16 v6, 0x1908

    const/16 v7, 0x1401

    const/4 v8, 0x0

    move v5, v1

    invoke-static/range {v0 .. v8}, Landroid/opengl/GLES20;->glTexImage2D(IIIIIIIILjava/nio/Buffer;)V

    .line 177
    const/16 v2, 0x2801

    const/16 v3, 0x2601

    invoke-static {v0, v2, v3}, Landroid/opengl/GLES20;->glTexParameteri(III)V

    .line 178
    const/16 v2, 0x2800

    const/16 v3, 0x2601

    invoke-static {v0, v2, v3}, Landroid/opengl/GLES20;->glTexParameteri(III)V

    .line 179
    const/16 v2, 0x2802

    const v3, 0x812f

    invoke-static {v0, v2, v3}, Landroid/opengl/GLES20;->glTexParameteri(III)V

    .line 180
    const/16 v2, 0x2803

    const v3, 0x812f

    invoke-static {v0, v2, v3}, Landroid/opengl/GLES20;->glTexParameteri(III)V

    .line 183
    const v2, 0x8ce0

    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FrameBufferTextureHandle:I

    invoke-static {v11, v2, v0, v3, v1}, Landroid/opengl/GLES20;->glFramebufferTexture2D(IIIII)V

    .line 185
    const/high16 v2, 0x3f800000    # 1.0f

    invoke-static {v10, v10, v10, v2}, Landroid/opengl/GLES20;->glClearColor(FFFF)V

    .line 186
    const/16 v2, 0x4500

    invoke-static {v2}, Landroid/opengl/GLES20;->glClear(I)V

    .line 189
    invoke-static {v0, v1}, Landroid/opengl/GLES20;->glBindTexture(II)V

    .line 190
    invoke-static {v11, v1}, Landroid/opengl/GLES20;->glBindFramebuffer(II)V

    .line 192
    invoke-static {}, Landroid/opengl/GLES20;->glGetError()I

    .line 194
    return-void
.end method

.method public Destroy()V
    .locals 7

    .prologue
    const/4 v6, 0x2

    const/4 v5, 0x0

    const/4 v4, 0x1

    const/4 v3, 0x0

    .line 95
    invoke-direct {p0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->DestroyGlTexture()V

    .line 97
    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->DestroyRenderTarget()V

    .line 99
    iget v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_ProgramHandle:I

    if-lez v2, :cond_0

    .line 101
    iget v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_ProgramHandle:I

    invoke-static {v2}, Landroid/opengl/GLES20;->glDeleteProgram(I)V

    .line 102
    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_ProgramHandle:I

    .line 105
    :cond_0
    iget-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_bCanUseGLBindVertexArray:Z

    if-eqz v2, :cond_2

    .line 107
    iget v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_iVertexArrayObject:I

    if-lez v2, :cond_1

    .line 109
    new-array v0, v4, [I

    iget v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_iVertexArrayObject:I

    aput v2, v0, v3

    .line 110
    .local v0, "handle":[I
    invoke-static {v4, v0, v3}, Landroid/opengl/GLES30;->glDeleteVertexArrays(I[II)V

    .line 112
    invoke-static {}, Landroid/opengl/GLES30;->glGetError()I

    .line 115
    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_iVertexArrayObject:I

    .line 118
    .end local v0    # "handle":[I
    :cond_1
    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_aiVertexBufferObjects:[I

    aget v2, v2, v3

    if-lez v2, :cond_2

    .line 120
    new-array v1, v6, [I

    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_aiVertexBufferObjects:[I

    aget v2, v2, v3

    aput v2, v1, v3

    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_aiVertexBufferObjects:[I

    aget v2, v2, v4

    aput v2, v1, v4

    .line 121
    .local v1, "handles":[I
    invoke-static {v6, v1, v3}, Landroid/opengl/GLES30;->glDeleteBuffers(I[II)V

    .line 123
    invoke-static {}, Landroid/opengl/GLES30;->glGetError()I

    .line 126
    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_aiVertexBufferObjects:[I

    aput v3, v2, v3

    .line 127
    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_aiVertexBufferObjects:[I

    aput v3, v2, v4

    .line 131
    .end local v1    # "handles":[I
    :cond_2
    iput-object v5, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_QuadPositions:Ljava/nio/FloatBuffer;

    .line 132
    iput-object v5, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_QuadUVs:Ljava/nio/FloatBuffer;

    .line 133
    iput-object v5, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_aiVertexBufferObjects:[I

    .line 134
    iput-object v5, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_MatrixFloatBuffer:Ljava/nio/FloatBuffer;

    .line 135
    return-void
.end method

.method public DestroyRenderTarget()V
    .locals 6

    .prologue
    const v5, 0x8d40

    const/4 v4, 0x1

    const/4 v3, 0x0

    .line 203
    new-instance v1, Ljava/lang/StringBuilder;

    const-string v2, "DestroyRenderTarget m_FrameBufferHandle: "

    invoke-direct {v1, v2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FrameBufferHandle:I

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    .line 204
    iget v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FrameBufferHandle:I

    if-eqz v1, :cond_0

    .line 206
    iget v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FrameBufferHandle:I

    invoke-static {v5, v1}, Landroid/opengl/GLES20;->glBindFramebuffer(II)V

    .line 207
    const v1, 0x8ce0

    const/16 v2, 0xde1

    invoke-static {v5, v1, v2, v3, v3}, Landroid/opengl/GLES20;->glFramebufferTexture2D(IIIII)V

    .line 209
    new-array v0, v4, [I

    iget v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FrameBufferHandle:I

    aput v1, v0, v3

    .line 210
    .local v0, "handle":[I
    invoke-static {v4, v0, v3}, Landroid/opengl/GLES20;->glDeleteFramebuffers(I[II)V

    .line 211
    invoke-static {}, Landroid/opengl/GLES20;->glGetError()I

    .line 214
    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FrameBufferHandle:I

    .line 216
    invoke-static {v5, v3}, Landroid/opengl/GLES20;->glBindFramebuffer(II)V

    .line 217
    invoke-static {}, Landroid/opengl/GLES20;->glGetError()I

    .line 221
    .end local v0    # "handle":[I
    :cond_0
    new-instance v1, Ljava/lang/StringBuilder;

    const-string v2, "DestroyRenderTarget m_FrameBufferTextureHandle: "

    invoke-direct {v1, v2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FrameBufferTextureHandle:I

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    .line 222
    iget v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FrameBufferTextureHandle:I

    if-eqz v1, :cond_1

    .line 225
    new-array v0, v4, [I

    iget v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FrameBufferTextureHandle:I

    aput v1, v0, v3

    .line 226
    .restart local v0    # "handle":[I
    invoke-static {v4, v0, v3}, Landroid/opengl/GLES20;->glDeleteTextures(I[II)V

    .line 227
    invoke-static {}, Landroid/opengl/GLES20;->glGetError()I

    .line 230
    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FrameBufferTextureHandle:I

    .line 232
    .end local v0    # "handle":[I
    :cond_1
    return-void
.end method

.method public EndRender()V
    .locals 5

    .prologue
    const/16 v4, 0xbe2

    const/16 v3, 0xb90

    const/16 v2, 0xb71

    const/16 v1, 0xb44

    .line 259
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FrameBufferHandle:I

    if-eqz v0, :cond_0

    .line 262
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_bBlendEnabled:Z

    if-eqz v0, :cond_1

    invoke-static {v4}, Landroid/opengl/GLES20;->glEnable(I)V

    .line 263
    :goto_0
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_bDepthTest:Z

    if-eqz v0, :cond_2

    invoke-static {v2}, Landroid/opengl/GLES20;->glEnable(I)V

    .line 264
    :goto_1
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_bCullFace:Z

    if-eqz v0, :cond_3

    invoke-static {v1}, Landroid/opengl/GLES20;->glEnable(I)V

    .line 265
    :goto_2
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_bStencilEnabled:Z

    if-eqz v0, :cond_4

    invoke-static {v3}, Landroid/opengl/GLES20;->glEnable(I)V

    .line 267
    :goto_3
    const v0, 0x8d40

    iget v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_iFrameBufferBinding:I

    invoke-static {v0, v1}, Landroid/opengl/GLES20;->glBindFramebuffer(II)V

    .line 268
    const v0, 0x8d41

    iget v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_iRenderBufferBinding:I

    invoke-static {v0, v1}, Landroid/opengl/GLES20;->glBindRenderbuffer(II)V

    .line 269
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_iCurrentProgram:I

    invoke-static {v0}, Landroid/opengl/GLES20;->glUseProgram(I)V

    .line 271
    :cond_0
    return-void

    .line 262
    :cond_1
    invoke-static {v4}, Landroid/opengl/GLES20;->glDisable(I)V

    goto :goto_0

    .line 263
    :cond_2
    invoke-static {v2}, Landroid/opengl/GLES20;->glDisable(I)V

    goto :goto_1

    .line 264
    :cond_3
    invoke-static {v1}, Landroid/opengl/GLES20;->glDisable(I)V

    goto :goto_2

    .line 265
    :cond_4
    invoke-static {v3}, Landroid/opengl/GLES20;->glDisable(I)V

    goto :goto_3
.end method

.method public GetGlTextureHandle(Z)I
    .locals 1
    .param p1, "actualTexture"    # Z

    .prologue
    .line 140
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_UseFastOesPath:Z

    if-nez v0, :cond_0

    if-nez p1, :cond_0

    .line 142
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FrameBufferTextureHandle:I

    .line 144
    :goto_0
    return v0

    :cond_0
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_TextureHandle:I

    goto :goto_0
.end method

.method public Setup(II[BZZZ)V
    .locals 2
    .param p1, "width"    # I
    .param p2, "height"    # I
    .param p3, "data"    # [B
    .param p4, "bTextureFormat_EOS"    # Z
    .param p5, "bCanUseGLBindVertexArray"    # Z
    .param p6, "useFastOesPath"    # Z

    .prologue
    .line 56
    iput p1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_Width:I

    .line 57
    iput p2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_Height:I

    .line 59
    iput-boolean p4, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_bTextureFormat_EOS:Z

    .line 60
    iput-boolean p5, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_bCanUseGLBindVertexArray:Z

    .line 61
    iput-boolean p6, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_UseFastOesPath:Z

    .line 63
    if-eqz p3, :cond_0

    .line 65
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_Width:I

    iget v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_Height:I

    mul-int/2addr v0, v1

    mul-int/lit8 v0, v0, 0x4

    invoke-static {v0}, Ljava/nio/ByteBuffer;->allocate(I)Ljava/nio/ByteBuffer;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_ImageData:Ljava/nio/ByteBuffer;

    .line 66
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_ImageData:Ljava/nio/ByteBuffer;

    invoke-virtual {v0, p3}, Ljava/nio/ByteBuffer;->put([B)Ljava/nio/ByteBuffer;

    .line 67
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "CreateGlTexture image size: "

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_ImageData:Ljava/nio/ByteBuffer;

    invoke-virtual {v1}, Ljava/nio/ByteBuffer;->position()I

    move-result v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    .line 68
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_ImageData:Ljava/nio/ByteBuffer;

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Ljava/nio/ByteBuffer;->position(I)Ljava/nio/Buffer;

    .line 70
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_HasImageData:Z

    .line 73
    :cond_0
    if-nez p6, :cond_1

    .line 75
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_bTextureFormat_EOS:Z

    if-eqz v0, :cond_3

    .line 77
    invoke-direct {p0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->LoadGlShaders_TextureOES()V

    .line 84
    :cond_1
    :goto_0
    invoke-direct {p0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->CreateGlTexture()V

    .line 85
    if-nez p6, :cond_2

    .line 87
    invoke-direct {p0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->CreateGlShaderProgram()V

    .line 88
    invoke-direct {p0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->SetupGlShaderProgram()V

    .line 89
    invoke-direct {p0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->CreateGlQuadGeometry()V

    .line 91
    :cond_2
    return-void

    .line 80
    :cond_3
    invoke-direct {p0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->LoadGlShaders_Texture2D()V

    goto :goto_0
.end method

.method public StartRender()V
    .locals 4

    .prologue
    const/4 v2, 0x1

    const/4 v3, 0x0

    .line 236
    iget v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FrameBufferHandle:I

    if-eqz v1, :cond_0

    .line 239
    const/16 v1, 0x8

    invoke-static {v1}, Ljava/nio/IntBuffer;->allocate(I)Ljava/nio/IntBuffer;

    move-result-object v0

    .line 240
    .local v0, "resultBuffer":Ljava/nio/IntBuffer;
    const/16 v1, 0xbe2

    invoke-static {v1, v0}, Landroid/opengl/GLES20;->glGetBooleanv(ILjava/nio/IntBuffer;)V

    invoke-virtual {v0, v3}, Ljava/nio/IntBuffer;->get(I)I

    move-result v1

    if-ne v1, v2, :cond_1

    move v1, v2

    :goto_0
    iput-boolean v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_bBlendEnabled:Z

    .line 241
    const/16 v1, 0xb71

    invoke-static {v1, v0}, Landroid/opengl/GLES20;->glGetBooleanv(ILjava/nio/IntBuffer;)V

    invoke-virtual {v0, v3}, Ljava/nio/IntBuffer;->get(I)I

    move-result v1

    if-ne v1, v2, :cond_2

    move v1, v2

    :goto_1
    iput-boolean v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_bDepthTest:Z

    .line 242
    const/16 v1, 0xb44

    invoke-static {v1, v0}, Landroid/opengl/GLES20;->glGetBooleanv(ILjava/nio/IntBuffer;)V

    invoke-virtual {v0, v3}, Ljava/nio/IntBuffer;->get(I)I

    move-result v1

    if-ne v1, v2, :cond_3

    move v1, v2

    :goto_2
    iput-boolean v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_bCullFace:Z

    .line 243
    const v1, 0x8b8d

    invoke-static {v1, v0}, Landroid/opengl/GLES20;->glGetIntegerv(ILjava/nio/IntBuffer;)V

    invoke-virtual {v0, v3}, Ljava/nio/IntBuffer;->get(I)I

    move-result v1

    iput v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_iCurrentProgram:I

    .line 244
    const v1, 0x8ca6

    invoke-static {v1, v0}, Landroid/opengl/GLES20;->glGetIntegerv(ILjava/nio/IntBuffer;)V

    invoke-virtual {v0, v3}, Ljava/nio/IntBuffer;->get(I)I

    move-result v1

    iput v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_iFrameBufferBinding:I

    .line 245
    const v1, 0x8ca7

    invoke-static {v1, v0}, Landroid/opengl/GLES20;->glGetIntegerv(ILjava/nio/IntBuffer;)V

    invoke-virtual {v0, v3}, Ljava/nio/IntBuffer;->get(I)I

    move-result v1

    iput v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_iRenderBufferBinding:I

    .line 246
    const/16 v1, 0xb90

    invoke-static {v1, v0}, Landroid/opengl/GLES20;->glGetBooleanv(ILjava/nio/IntBuffer;)V

    invoke-virtual {v0, v3}, Ljava/nio/IntBuffer;->get(I)I

    move-result v1

    if-ne v1, v2, :cond_4

    :goto_3
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_bStencilEnabled:Z

    .line 249
    const v1, 0x8d40

    iget v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FrameBufferHandle:I

    invoke-static {v1, v2}, Landroid/opengl/GLES20;->glBindFramebuffer(II)V

    .line 250
    const v1, 0x8d41

    invoke-static {v1, v3}, Landroid/opengl/GLES20;->glBindRenderbuffer(II)V

    .line 251
    const/16 v1, 0xc11

    invoke-static {v1}, Landroid/opengl/GLES20;->glDisable(I)V

    .line 252
    iget v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FramebufferWidth:I

    iget v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->m_FramebufferHeight:I

    invoke-static {v3, v3, v1, v2}, Landroid/opengl/GLES20;->glViewport(IIII)V

    .line 253
    const/16 v1, 0x4000

    invoke-static {v1}, Landroid/opengl/GLES20;->glClear(I)V

    .line 255
    .end local v0    # "resultBuffer":Ljava/nio/IntBuffer;
    :cond_0
    return-void

    .restart local v0    # "resultBuffer":Ljava/nio/IntBuffer;
    :cond_1
    move v1, v3

    .line 240
    goto :goto_0

    :cond_2
    move v1, v3

    .line 241
    goto :goto_1

    :cond_3
    move v1, v3

    .line 242
    goto :goto_2

    :cond_4
    move v2, v3

    .line 246
    goto :goto_3
.end method
