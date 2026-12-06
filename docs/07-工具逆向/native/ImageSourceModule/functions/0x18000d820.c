// rea decompile_all
// name: CMyAlgorithmManager::Process
// address: 0x18000d820
// body: available
// range: 0x18000d820-0x180010b77 inclusive
// range: 0x180010bd5-0x180012165 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18000e615 with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __chkstk replaced with injection: alloca_probe */
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Type propagation algorithm not settling */
/* public: virtual int __cdecl CMyAlgorithmManager::Process(void * __ptr64,void * __ptr64) __ptr64
    */

int __thiscall CMyAlgorithmManager::Process(CMyAlgorithmManager *this,void *param_1,void *param_2)

{
  char cVar1;
  uint uVar2;
  code *pcVar3;
  double dVar4;
  double dVar5;
  double dVar6;
  double dVar7;
  double dVar8;
  double dVar9;
  char cVar10;
  int iVar11;
  int iVar12;
  undefined4 uVar13;
  DWORD DVar14;
  undefined8 *puVar15;
  char *pcVar16;
  longlong lVar17;
  ulonglong *puVar18;
  longlong *plVar19;
  longlong lVar20;
  ulonglong uVar21;
  void *pvVar22;
  longlong lVar23;
  undefined8 uVar24;
  longlong lVar25;
  LARGE_INTEGER LVar26;
  LARGE_INTEGER LVar27;
  LPCRITICAL_SECTION p_Var28;
  ulonglong uVar29;
  CMyAlgorithmManager *pCVar30;
  CAMERA_IMAGE_DATA *pCVar31;
  ulonglong uVar32;
  ulonglong uVar33;
  double *pdVar34;
  CMyAlgorithmManager *pCVar35;
  undefined4 uVar36;
  undefined4 uVar37;
  undefined4 uVar38;
  float fVar39;
  undefined4 uVar40;
  undefined4 uVar41;
  LONG LVar42;
  undefined4 uVar43;
  undefined4 uVar44;
  undefined1 auStack_25de8 [32];
  CMyAlgorithmManager *pCStack_25dc8;
  char *pcStack_25dc0;
  LARGE_INTEGER LStack_25db8;
  double dStack_25db0;
  LARGE_INTEGER LStack_25da8;
  LARGE_INTEGER LStack_25da0;
  LARGE_INTEGER LStack_25d98;
  double dStack_25d90;
  double dStack_25d88;
  double dStack_25d80;
  double dStack_25d78;
  double dStack_25d70;
  double dStack_25d68;
  double dStack_25d60;
  double dStack_25d58;
  double dStack_25d50;
  LARGE_INTEGER LStack_25d48;
  LARGE_INTEGER LStack_25d40;
  LARGE_INTEGER LStack_25d38;
  double dStack_25d30;
  double dStack_25d28;
  double dStack_25d20;
  double dStack_25d18;
  double dStack_25d10;
  LARGE_INTEGER LStack_25d08;
  double dStack_25d00;
  double dStack_25cf8;
  CMyAlgorithmManager *pCStack_25cf0;
  double dStack_25ce8;
  double dStack_25ce0;
  double dStack_25cd8;
  double dStack_25cd0;
  double dStack_25cc8;
  double dStack_25cc0;
  double dStack_25cb8;
  double dStack_25cb0;
  double dStack_25ca8;
  double dStack_25ca0;
  double dStack_25c98;
  double dStack_25c90;
  double dStack_25c88;
  double dStack_25c80;
  double dStack_25c78;
  double dStack_25c70;
  double dStack_25c68;
  double dStack_25c60;
  double dStack_25c58;
  double dStack_25c50;
  double dStack_25c48;
  double dStack_25c40;
  double dStack_25c38;
  double dStack_25c30;
  double dStack_25c28;
  double dStack_25c20;
  double dStack_25c18;
  double dStack_25c10;
  double dStack_25c08;
  double dStack_25c00;
  LARGE_INTEGER LStack_25bf8;
  LARGE_INTEGER LStack_25bf0;
  LARGE_INTEGER LStack_25be8;
  LARGE_INTEGER LStack_25be0;
  LARGE_INTEGER LStack_25bd8;
  LARGE_INTEGER LStack_25bd0;
  LARGE_INTEGER LStack_25bc8;
  LARGE_INTEGER LStack_25bc0;
  LARGE_INTEGER LStack_25bb8;
  LARGE_INTEGER LStack_25bb0;
  LARGE_INTEGER LStack_25ba8;
  LARGE_INTEGER LStack_25b98;
  LARGE_INTEGER LStack_25b90;
  double dStack_25b88;
  char cStack_25b80;
  char cStack_25b7f;
  LARGE_INTEGER LStack_25b78;
  CMyAlgorithmManager *pCStack_25b70;
  LARGE_INTEGER LStack_25b68;
  undefined8 uStack_25b60;
  LARGE_INTEGER LStack_25b58;
  LARGE_INTEGER LStack_25b50;
  LARGE_INTEGER LStack_25b48;
  char acStack_25b40 [8];
  double dStack_25b38;
  LARGE_INTEGER LStack_25b30;
  LARGE_INTEGER LStack_25b28;
  char acStack_25b20 [8];
  void *pvStack_25b18;
  LARGE_INTEGER LStack_25b10;
  double dStack_25b08;
  LARGE_INTEGER LStack_25b00;
  LARGE_INTEGER LStack_25af8;
  LARGE_INTEGER LStack_25af0;
  LARGE_INTEGER LStack_25ae8;
  uint uStack_25ad8;
  undefined4 uStack_25ad4;
  int iStack_25ad0;
  undefined4 uStack_25acc;
  undefined4 uStack_25ac8;
  undefined4 uStack_25ac4;
  undefined4 uStack_25ac0;
  undefined4 uStack_25abc;
  undefined4 uStack_25ab8;
  undefined4 uStack_25ab4;
  undefined4 uStack_25ab0;
  undefined4 uStack_25aac;
  undefined4 uStack_25aa8;
  undefined4 uStack_25aa4;
  undefined4 uStack_25aa0;
  undefined4 uStack_25a9c;
  undefined8 uStack_25a98;
  LARGE_INTEGER aLStack_25a80 [2];
  LPCRITICAL_SECTION p_Stack_25a70;
  undefined8 uStack_25a68;
  double dStack_25a60;
  double dStack_25a58;
  double dStack_25a50;
  double dStack_25a48;
  double dStack_25a40;
  double dStack_25a38;
  double dStack_25a30;
  double dStack_25a28;
  double dStack_25a20;
  double dStack_25a18;
  double dStack_25a10;
  double dStack_25a08;
  double dStack_25a00;
  double dStack_259f8;
  double dStack_259f0;
  double dStack_259e8;
  double dStack_259e0;
  double dStack_259d8;
  double dStack_259c8;
  double dStack_259c0;
  double dStack_259b8;
  double dStack_259b0;
  double dStack_259a8;
  double dStack_259a0;
  double dStack_25998;
  double dStack_25990;
  double dStack_25988;
  double dStack_25980;
  double dStack_25978;
  double dStack_25970;
  double dStack_25968;
  double dStack_25960;
  double dStack_25958;
  undefined8 uStack_25950;
  char acStack_25948 [784];
  undefined4 uStack_25638;
  undefined4 uStack_25634;
  undefined4 uStack_25630;
  undefined4 uStack_2562c;
  void *apvStack_25620 [2];
  char acStack_25610 [24];
  undefined4 uStack_255f8;
  undefined4 uStack_255f4;
  undefined4 uStack_255f0;
  undefined4 uStack_255ec;
  void *apvStack_255e0 [2];
  char acStack_255d0 [40];
  undefined8 uStack_255a8;
  int iStack_255a0;
  undefined4 uStack_2559c;
  undefined4 uStack_25598;
  undefined4 uStack_25594;
  undefined4 uStack_25590;
  undefined4 uStack_2558c;
  undefined4 uStack_25588;
  undefined8 uStack_25584;
  undefined8 uStack_2557c;
  undefined8 uStack_25574;
  undefined4 uStack_2556c;
  uint uStack_25568;
  undefined4 uStack_25564;
  int iStack_25560;
  undefined4 uStack_2555c;
  undefined4 uStack_25558;
  undefined4 uStack_25554;
  undefined4 uStack_25550;
  undefined4 uStack_2554c;
  undefined4 uStack_25548;
  undefined4 uStack_25544;
  undefined4 uStack_25540;
  undefined4 uStack_2553c;
  undefined4 uStack_25538;
  undefined4 uStack_25534;
  undefined4 uStack_25530;
  undefined4 uStack_2552c;
  LARGE_INTEGER LStack_25528;
  undefined8 uStack_25520;
  ulonglong uStack_25510;
  undefined8 uStack_25508;
  double dStack_25500;
  double dStack_254f8;
  double dStack_254f0;
  double dStack_254e8;
  double dStack_254e0;
  double dStack_254d8;
  double dStack_254d0;
  double dStack_254c8;
  double dStack_254c0;
  double dStack_254b8;
  double dStack_254b0;
  double dStack_254a8;
  double dStack_254a0;
  double dStack_25498;
  double dStack_25490;
  double dStack_25488;
  double dStack_25480;
  double dStack_25478;
  double dStack_25470;
  double dStack_25468;
  double dStack_25460;
  LARGE_INTEGER LStack_25458;
  double dStack_25450;
  double dStack_25448;
  CMyAlgorithmManager *pCStack_25440;
  double dStack_25438;
  double dStack_25430;
  double dStack_25428;
  double dStack_25420;
  double dStack_25418;
  double dStack_25410;
  double dStack_25408;
  double dStack_25400;
  double dStack_253f8;
  double dStack_253f0;
  double dStack_253e8;
  double dStack_253e0;
  double dStack_253d8;
  double dStack_253d0;
  double dStack_253c8;
  double dStack_253c0;
  double dStack_253b8;
  double dStack_253b0;
  double dStack_253a8;
  undefined8 uStack_253a0;
  double dStack_25398;
  double dStack_25390;
  double dStack_25388;
  double dStack_25380;
  double dStack_25378;
  double dStack_25370;
  double dStack_25368;
  double dStack_25360;
  double dStack_25358;
  double dStack_25350;
  double dStack_25348;
  double dStack_25340;
  double dStack_25338;
  double dStack_25330;
  double dStack_25328;
  double dStack_25320;
  double dStack_25318;
  double dStack_25310;
  double dStack_25308;
  double dStack_25300;
  undefined4 uStack_25258;
  char acStack_25254 [4];
  undefined1 auStack_25250 [88];
  double dStack_251f8;
  double dStack_251f0;
  LARGE_INTEGER LStack_251e8;
  LARGE_INTEGER LStack_251e0;
  LARGE_INTEGER LStack_251d8;
  double dStack_251d0;
  CMyAlgorithmManager *pCStack_251c8;
  undefined8 uStack_251c0;
  undefined8 uStack_251b8;
  float fStack_25048;
  undefined1 auStack_25044 [684];
  undefined4 uStack_24d98;
  undefined1 auStack_24d94 [148620];
  CMyAlgorithmManager local_908;
  undefined7 uStack_907;
  undefined1 uStack_900;
  undefined7 uStack_8ff;
  undefined1 local_8f8;
  undefined7 uStack_8f7;
  undefined1 local_8f0;
  undefined4 uStack_8ef;
  undefined2 uStack_8eb;
  undefined1 uStack_8e9;
  char local_8e8 [1024];
  char local_4e8 [1024];
  ulonglong local_e8;
  
                    /* 0xd820  33  ?Process@CMyAlgorithmManager@@UEAAHPEAX0@Z */
  uStack_25950 = 0xfffffffffffffffe;
  local_e8 = DAT_18003c000 ^ (ulonglong)auStack_25de8;
  pCStack_25b70 = this;
  LStack_25b58 = (LARGE_INTEGER)param_2;
  LStack_25b50 = (LARGE_INTEGER)param_1;
  pvStack_25b18 = param_1;
  VM_M_SetInt(param_2,"ModuStatus",0,0);
  if (((this[0x25c98] != (CMyAlgorithmManager)0x0) && (*(int *)(this + 0x259a8) == 1)) &&
     (*(int *)(this + 0x25cc0) != 0)) {
    cVar10 = HSlog_ShouldLog(2);
    if (cVar10 != '\0') {
      puVar15 = FUN_180001320();
      if (0xf < (ulonglong)puVar15[3]) {
        puVar15 = (undefined8 *)*puVar15;
      }
      pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x12a);
      pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
      HSlog_LogPrint(2,"[%s] [ModuId:%d] [%s@%d] Process: refresh image",puVar15,
                     *(undefined4 *)(this + 0x24938));
    }
    uStack_25590 = 0xf;
    uStack_2558c = 0;
    uStack_25598 = 0;
    uStack_25594 = 0;
    uStack_255a8._0_4_ = (uint)uStack_255a8 & 0xffffff00;
    FUN_180001ce0(&uStack_255a8,(longlong *)(this + 0x25ca0),0,0xffffffffffffffff);
    iVar11 = UpdateImageFilesListFromDir(this);
    if (iVar11 != 0) {
      cVar10 = HSlog_ShouldLog(4);
      if (cVar10 != '\0') {
        puVar15 = FUN_180001320();
        if (0xf < (ulonglong)puVar15[3]) {
          puVar15 = (undefined8 *)*puVar15;
        }
        pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x12f);
        pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] UpdateImageFilesListFromDir failed",puVar15,
                       *(undefined4 *)(this + 0x24938));
        return iVar11;
      }
      return iVar11;
    }
    *(undefined4 *)(this + 0x25cc0) = 0;
    if (((this[0x25c99] != (CMyAlgorithmManager)0x0) &&
        (iVar11 = VM_M_ReportData(*(undefined8 *)(this + 8),0x10001000,&DAT_18002ee34,1),
        iVar11 != 0)) && (cVar10 = HSlog_ShouldLog(4), cVar10 != '\0')) {
      puVar15 = FUN_180001320();
      if (0xf < (ulonglong)puVar15[3]) {
        puVar15 = (undefined8 *)*puVar15;
      }
      LStack_25db8.s.LowPart = iVar11;
      pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x13a);
      pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] VM_M_ReportData return [%x]",puVar15,
                     *(undefined4 *)(this + 0x24938));
    }
  }
  uVar32 = 0;
  uVar33 = 0xffffffffffffffff;
  if (((this[0x25c9a] == (CMyAlgorithmManager)0x0) && (this[0x25c99] == (CMyAlgorithmManager)0x1))
     && ((iVar11 = VM_M_ReportData(*(undefined8 *)(this + 8),0x10001000,&DAT_18002ee34,1),
         iVar11 != 0 && (cVar10 = HSlog_ShouldLog(4), cVar10 != '\0')))) {
    puVar15 = FUN_180001320();
    if (0xf < (ulonglong)puVar15[3]) {
      puVar15 = (undefined8 *)*puVar15;
    }
    LStack_25db8.s.LowPart = iVar11;
    pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x145);
    pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
    HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] VM_M_ReportData return [%x]",puVar15,
                   *(undefined4 *)(this + 0x24938));
  }
  this[0x25c9a] = this[0x25c99];
  local_8e8[0] = '\0';
  memset(local_8e8 + 1,0,0x3ff);
  acStack_25b20[0] = '\0';
  acStack_25b20[1] = '\0';
  acStack_25b20[2] = '\0';
  acStack_25b20[3] = '\0';
  acStack_25b40[0] = '\0';
  acStack_25b40[1] = '\0';
  acStack_25b40[2] = '\0';
  acStack_25b40[3] = '\0';
  LStack_25db8.QuadPart = (LONGLONG)acStack_25b20;
  pcStack_25dc0 = acStack_25b40;
  pCStack_25dc8._0_4_ = 0x400;
  VM_M_GetString(param_1,"TriggerString",0,local_8e8);
  local_4e8[0] = '\0';
  memset(local_4e8 + 1,0,0x3ff);
  LStack_25db8.QuadPart = (LONGLONG)acStack_25b20;
  pcStack_25dc0 = acStack_25b40;
  pCStack_25dc8 = (CMyAlgorithmManager *)CONCAT44(pCStack_25dc8._4_4_,0x400);
  iVar11 = VM_M_GetString(param_1,"TriggerFilter",0,local_4e8);
  if (this[0x25c18] != (CMyAlgorithmManager)0x0) {
    if (this[0x25c71] != (CMyAlgorithmManager)0x0) {
      dStack_25b88 = (double)((ulonglong)dStack_25b88 & 0xffffffff00000000);
      pCStack_25dc8 = (CMyAlgorithmManager *)acStack_25b20;
      iVar11 = VM_M_GetInt(param_1,"ClearTriggerValue",0,&dStack_25b88);
      if (iVar11 == 0) {
        if (dStack_25b88._0_4_ != 0.0) {
          this[0x25c70] = (CMyAlgorithmManager)0x1;
          goto LAB_18000dcab;
        }
      }
      else {
        cVar10 = HSlog_ShouldLog(4);
        if (cVar10 != '\0') {
          puVar15 = FUN_180001320();
          if (0xf < (ulonglong)puVar15[3]) {
            puVar15 = (undefined8 *)*puVar15;
          }
          LStack_25db8.s.LowPart = iVar11;
          pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x163);
          pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
          HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Get clear trigger value error, return [%x]",
                         puVar15,*(undefined4 *)(this + 0x24938));
        }
      }
    }
    this[0x25c70] = (CMyAlgorithmManager)0x0;
  }
LAB_18000dcab:
  pcVar16 = local_8e8;
  lVar20 = -(longlong)pcVar16;
  do {
    cVar10 = *pcVar16;
    cVar1 = pcVar16[(longlong)(local_4e8 + lVar20)];
    if (cVar10 != cVar1) break;
    pcVar16 = pcVar16 + 1;
  } while (cVar1 != '\0');
  if (cVar10 != cVar1) {
    lVar20 = -1;
    do {
      lVar17 = lVar20 + 1;
      lVar23 = lVar20 + 1;
      lVar20 = lVar17;
    } while (local_4e8[lVar23] != '\0');
    if (lVar17 != 0) {
      lVar20 = -1;
      do {
        lVar17 = lVar20 + 1;
        lVar23 = lVar20 + 1;
        lVar20 = lVar17;
      } while (local_8e8[lVar23] != '\0');
      if ((((lVar17 != 0) && (this[1000] != (CMyAlgorithmManager)0x0)) &&
          (iVar12 = strcmp(local_8e8,"##RunProcedureSilently##"), iVar12 != 0)) &&
         (iVar12 = strcmp(local_4e8,"##RunProcedureSilently##"), iVar12 != 0)) {
        memset(auStack_24d94,0,0x24480);
        uStack_24d98 = 0;
        VM_M_SetNextModuleListEx(*(undefined8 *)(this + 8));
        memset((void *)((longlong)&uStack_25508 + 4),0,0x2ac);
        uStack_25508 = (double)((ulonglong)uStack_25508._4_4_ << 0x20);
        VM_M_SetModuleRuntimeInfo(*(undefined8 *)(this + 8),&uStack_25508);
        return -0x1fffffe5;
      }
    }
  }
  cVar10 = VM_M_IsUploadRstEnabled();
  if ((cVar10 == '\0') && (*(int *)(this + 0x259a8) != 1)) {
    if (*(longlong *)(this + 0x248d0) == *(longlong *)(this + 0x248d8)) {
      if ((*(int *)(this + 0x259a8) == 2) && (*(int *)(this + 0x259ac) != -1)) {
        uStack_25568 = 0;
        uStack_25564 = 0;
        iStack_25560 = 0;
        uStack_2555c = 0;
        uStack_25558 = 0;
        uStack_25554 = 0;
        uStack_25550 = 0;
        uStack_2554c = 0;
        uStack_25548 = 0;
        uStack_25544 = 0;
        uStack_25540 = 0;
        uStack_2553c = 0;
        uStack_25538 = 0;
        uStack_25534 = 0;
        uStack_25530 = 0;
        uStack_2552c = 0;
        pCStack_25dc8 = (CMyAlgorithmManager *)acStack_25b40;
        iVar11 = VM_M_GetBinayData(*(int *)(this + 0x259ac),"CameraImage",&uStack_25568,0x40);
        if (iVar11 == 0) {
          VM_M_SetBinayData(*(undefined4 *)(this + 0x259ac),"FreeBuf",&uStack_25568,0x40);
        }
        else {
          DAT_18003cf58 = '\x01';
        }
      }
    }
    else {
      FUN_180001aa0((ulonglong *)(this + 0x25988),&DAT_18002d7f2,0);
      DAT_18003cf58 = '\x01';
    }
  }
  cVar10 = DAT_18003cf58;
  iVar12 = *(int *)(this + 0x259a8);
  if ((iVar12 != 1) && (DAT_18003cf58 == '\0')) {
    if (iVar12 != 2) {
      if (iVar12 == 3) {
        if (this[0x25d40] == (CMyAlgorithmManager)0x0) {
          cVar10 = HSlog_ShouldLog(4);
          if (cVar10 != '\0') {
            puVar15 = FUN_180001320();
            if (0xf < (ulonglong)puVar15[3]) {
              puVar15 = (undefined8 *)*puVar15;
            }
            pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x4e9);
            pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
            HSlog_LogPrint(4,
                           "[%s] [ModuId:%d] [%s@%d] The interface for setting the image was not called."
                           ,puVar15,*(undefined4 *)(this + 0x24938));
          }
          return -0x1ffffff1;
        }
        this[0x25d40] = (CMyAlgorithmManager)0x0;
        if ((*(HANDLE *)(this + 0x25d48) != (HANDLE)0x0) &&
           (DVar14 = WaitForSingleObject(*(HANDLE *)(this + 0x25d48),3000), DVar14 != 0)) {
          cVar10 = HSlog_ShouldLog(4);
          if (cVar10 != '\0') {
            puVar15 = FUN_180001320();
            if (0xf < (ulonglong)puVar15[3]) {
              puVar15 = (undefined8 *)*puVar15;
            }
            pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x4f3);
            pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
            HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Wait thread timeout",puVar15,
                           *(undefined4 *)(this + 0x24938));
          }
          return -0x1ffffff7;
        }
        uStack_255a8._0_4_ = 0;
        uStack_255a8._4_4_ = 0;
        iStack_255a0 = 0;
        uStack_2559c = 0;
        uStack_25598 = 0;
        uStack_25594 = 0;
        uStack_25590 = 0;
        uStack_2558c = 0;
        uStack_25588 = 0;
        uStack_25584 = 0;
        uStack_2557c = 0;
        uStack_25574 = 0;
        uStack_2556c = 0;
        if (*(longlong *)(this + 0x25a38) != 0) {
          if ((this[0x25c18] == (CMyAlgorithmManager)0x1) && (0 < *(int *)(this + 0x25c64))) {
            uStack_25ad8 = (uint)*(undefined8 *)(this + 0x25a20);
            uStack_25ad4 = (undefined4)((ulonglong)*(undefined8 *)(this + 0x25a20) >> 0x20);
            iStack_25ad0 = (int)*(undefined8 *)(this + 0x25a28);
            uStack_25acc = (undefined4)((ulonglong)*(undefined8 *)(this + 0x25a28) >> 0x20);
            uStack_25ac8 = (undefined4)*(undefined8 *)(this + 0x25a30);
            uStack_25ac4 = (undefined4)((ulonglong)*(undefined8 *)(this + 0x25a30) >> 0x20);
            uStack_25ac0 = (undefined4)*(undefined8 *)(this + 0x25a38);
            uStack_25abc = (undefined4)((ulonglong)*(undefined8 *)(this + 0x25a38) >> 0x20);
            uStack_25ab8 = *(undefined4 *)(this + 0x25a40);
            uStack_25ab4 = *(undefined4 *)(this + 0x25a44);
            uStack_25ab0 = *(undefined4 *)(this + 0x25a48);
            uStack_25aac = *(undefined4 *)(this + 0x25a4c);
            uStack_25aa8 = *(undefined4 *)(this + 0x25a50);
            uStack_25aa4 = *(undefined4 *)(this + 0x25a54);
            uStack_25aa0 = *(undefined4 *)(this + 0x25a58);
            uStack_25a9c = *(undefined4 *)(this + 0x25a5c);
            iVar12 = StitchImageOutput(this,param_2,&uStack_25ad8,&uStack_255a8);
            iVar11 = 0;
            if (iVar12 != 0) {
              cVar10 = HSlog_ShouldLog(4);
              if (cVar10 == '\0') {
                return iVar12;
              }
              puVar15 = FUN_180001320();
              if (0xf < (ulonglong)puVar15[3]) {
                puVar15 = (undefined8 *)*puVar15;
              }
              LStack_25db8.s.LowPart = iVar12;
              pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x507);
              goto LAB_18000e9d7;
            }
          }
          else {
            iVar11 = SetImageOutput(this,param_2,(CAMERA_IMAGE_DATA *)(this + 0x25a20));
          }
          if ((this[0x25a65] != (CMyAlgorithmManager)0x0) && (*(int *)(this + 0x25a28) == 0x2180014)
             ) {
            uStack_25568 = 0;
            uStack_25564 = 0;
            iStack_25560 = 0;
            uStack_2555c = 0;
            uStack_25558 = 0;
            uStack_25554 = 0;
            uStack_25550 = 0;
            uStack_2554c = 0;
            uStack_25548 = 0;
            uStack_25544 = 0;
            uStack_25540 = 0;
            uStack_2553c = 0;
            uStack_25538 = 0;
            uStack_25534 = 0;
            uStack_25530 = 0;
            uStack_2552c = 0;
            pCVar31 = (CAMERA_IMAGE_DATA *)&uStack_255a8;
            if (this[0x25c18] == (CMyAlgorithmManager)0x0) {
              pCVar31 = (CAMERA_IMAGE_DATA *)(this + 0x25a20);
            }
            iVar11 = ConvertRgbToMono8(this,pCVar31,(CAMERA_IMAGE_DATA *)&uStack_25568);
            if (iVar11 == 0) {
              iVar11 = SetImageOutputMono8(this,param_2,(CAMERA_IMAGE_DATA *)&uStack_25568);
            }
          }
        }
      }
      goto LAB_1800120dc;
    }
    memset(auStack_25250,0,0xe8);
    if (*(int *)(this + 0x259ac) == -1) {
      iVar11 = -0x1ffffcf7;
      goto LAB_1800120dc;
    }
    QueryPerformanceCounter(&LStack_25b28);
    QueryPerformanceFrequency(&LStack_25b50);
    LStack_25b98 = (LARGE_INTEGER)
                   (((double)LStack_25b28.QuadPart / (double)LStack_25b50.QuadPart) * 1000.0);
    QueryPerformanceCounter(&LStack_25b58);
    QueryPerformanceFrequency(&LStack_25b28);
    LStack_25b28 = (LARGE_INTEGER)
                   (((double)LStack_25b58.QuadPart / (double)LStack_25b28.QuadPart) * 1000.0);
    uVar32 = (ulonglong)*(uint *)(this + 0x259ac);
    puVar18 = FUN_18000c940(&uStack_255a8);
    FUN_180026a00(&LStack_25528,uVar32,(longlong *)puVar18);
    if (0xf < CONCAT44(uStack_2558c,uStack_25590)) {
      operator_delete((void *)CONCAT44(uStack_255a8._4_4_,(uint)uStack_255a8));
    }
    uStack_25590 = 0xf;
    uStack_2558c = 0;
    uStack_25598 = 0;
    uStack_25594 = 0;
    uStack_255a8._0_4_ = (uint)uStack_255a8 & 0xffffff00;
    QueryPerformanceCounter(&LStack_25b50);
    QueryPerformanceFrequency(&LStack_25b58);
    LStack_25b90 = (LARGE_INTEGER)
                   (((double)LStack_25b50.QuadPart / (double)LStack_25b58.QuadPart) * 1000.0);
    LVar26.QuadPart = (LONGLONG)&LStack_25528;
    if (0xf < uStack_25510) {
      LVar26 = LStack_25528;
    }
    plVar19 = FUN_180023d20((longlong *)&p_Stack_25a70,(LPCSTR)LVar26);
    FUN_18000c710(&LStack_25af0,plVar19);
    QueryPerformanceCounter(&LStack_25b78);
    QueryPerformanceFrequency(&LStack_25b50);
    LStack_25b50 = (LARGE_INTEGER)
                   (((double)LStack_25b78.QuadPart / (double)LStack_25b50.QuadPart) * 1000.0);
    dStack_25b88 = (double)((ulonglong)dStack_25b88 & 0xffffffff00000000);
    uStack_25b60 = (double)((ulonglong)uStack_25b60._4_4_ << 0x20);
    pCStack_25b70 = (CMyAlgorithmManager *)((ulonglong)pCStack_25b70 & 0xffffffff00000000);
    pCStack_25dc8 = (CMyAlgorithmManager *)&pCStack_25b70;
    pdVar34 = &dStack_25b88;
    iVar11 = VM_M_GetFloat(param_1,"ExposureTimeInput",0);
    QueryPerformanceCounter(&LStack_25b68);
    QueryPerformanceFrequency(&LStack_25b58);
    LStack_25b30 = (LARGE_INTEGER)
                   (((double)LStack_25b68.QuadPart / (double)LStack_25b58.QuadPart) * 1000.0);
    if (iVar11 == 0) {
      local_908 = (CMyAlgorithmManager)0x0;
      uStack_907 = 0;
      uStack_900 = 0;
      uStack_8ff = 0;
      local_8f8 = 0;
      uStack_8f7 = 0;
      local_8f0 = 0;
      uStack_8ef = 0;
      uStack_8eb = 0;
      uStack_8e9 = 0;
      FUN_180026a40((char *)&local_908,"%.3f",(double)dStack_25b88._0_4_,pdVar34);
      lVar20 = -1;
      do {
        pcVar16 = (char *)((longlong)&uStack_907 + lVar20);
        lVar20 = lVar20 + 1;
      } while (*pcVar16 != '\0');
      iVar11 = VM_M_SetBinayData(*(undefined4 *)(this + 0x259ac),"ExposureTime",&local_908);
      if (iVar11 != 0) {
        lVar20 = -1;
        do {
          pcVar16 = (char *)((longlong)&uStack_907 + lVar20);
          lVar20 = lVar20 + 1;
        } while (*pcVar16 != '\0');
        VM_M_SetBinayData(*(undefined4 *)(this + 0x259ac),"ExposureTimeAbs",&local_908);
      }
    }
    if (0 < (int)*(DWORD *)(this + 0x25d18)) {
      Sleep(*(DWORD *)(this + 0x25d18));
    }
    QueryPerformanceCounter(&LStack_25b58);
    QueryPerformanceFrequency(&LStack_25b78);
    LStack_25b58 = (LARGE_INTEGER)
                   (((double)LStack_25b58.QuadPart / (double)LStack_25b78.QuadPart) * 1000.0);
    pCStack_25dc8 = (CMyAlgorithmManager *)&pCStack_25b70;
    iVar11 = VM_M_GetFloat(param_1,"GainInput",0,&uStack_25b60);
    QueryPerformanceCounter(&LStack_25b68);
    QueryPerformanceFrequency(&LStack_25b78);
    dStack_25b08 = ((double)LStack_25b68.QuadPart / (double)LStack_25b78.QuadPart) * 1000.0;
    if (iVar11 == 0) {
      local_908 = (CMyAlgorithmManager)0x0;
      uStack_907 = 0;
      uStack_900 = 0;
      uStack_8ff = 0;
      local_8f8 = 0;
      uStack_8f7 = 0;
      local_8f0 = 0;
      uStack_8ef = 0;
      uStack_8eb = 0;
      uStack_8e9 = 0;
      sprintf((char *)&local_908,"%.3f");
      lVar20 = -1;
      do {
        pcVar16 = (char *)((longlong)&uStack_907 + lVar20);
        lVar20 = lVar20 + 1;
      } while (*pcVar16 != '\0');
      iVar11 = VM_M_SetBinayData(*(undefined4 *)(this + 0x259ac),&DAT_18002f3ac,&local_908);
      if (iVar11 != 0) {
        do {
          uVar32 = uVar33 + 1;
          pcVar16 = (char *)((longlong)&uStack_907 + uVar33);
          uVar33 = uVar32;
        } while (*pcVar16 != '\0');
        VM_M_SetBinayData(*(undefined4 *)(this + 0x259ac),"GainRaw",&local_908,uVar32);
      }
    }
    if (0 < (int)*(DWORD *)(this + 0x25d18)) {
      Sleep(*(DWORD *)(this + 0x25d18));
    }
    QueryPerformanceCounter(&LStack_25b78);
    QueryPerformanceFrequency(&LStack_25b68);
    LStack_25b10 = (LARGE_INTEGER)
                   (((double)LStack_25b78.QuadPart / (double)LStack_25b68.QuadPart) * 1000.0);
    uVar2 = *(uint *)(this + 0x259ac);
    pCVar31 = (CAMERA_IMAGE_DATA *)(this + 0x259e0);
    pCStack_25dc8 = (CMyAlgorithmManager *)acStack_25b40;
    uVar13 = VM_M_GetBinayData(uVar2,"CameraImage",pCVar31,0x40);
    dStack_25b38 = (double)CONCAT44(dStack_25b38._4_4_,uVar13);
    cVar10 = HSlog_ShouldLog(4);
    if (cVar10 != '\0') {
      puVar15 = FUN_180001320();
      if (0xf < (ulonglong)puVar15[3]) {
        puVar15 = (undefined8 *)*puVar15;
      }
      LStack_25db8 = *(LARGE_INTEGER *)(this + 0x25a08);
      pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x42b);
      pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] GetImage,%s",puVar15,
                     *(undefined4 *)(this + 0x24938));
    }
    QueryPerformanceCounter(&LStack_25b78);
    QueryPerformanceFrequency(&LStack_25b68);
    dVar9 = ((double)LStack_25b78.QuadPart / (double)LStack_25b68.QuadPart) * 1000.0;
    LVar26 = LStack_25af0;
    if ((LARGE_INTEGER *)LStack_25af0.QuadPart != (LARGE_INTEGER *)0x0) {
      LeaveCriticalSection((LPCRITICAL_SECTION)LStack_25af0);
    }
    LVar27 = LStack_25ae8;
    if ((LARGE_INTEGER *)LStack_25ae8.QuadPart != (LARGE_INTEGER *)0x0) {
      ReleaseMutex((HANDLE)LStack_25ae8);
      CloseHandle((HANDLE)LVar27);
      LVar26 = LVar27;
    }
    if (0xf < uStack_25510) {
      LVar26 = LStack_25528;
      operator_delete((void *)LStack_25528);
    }
    if (dStack_25b38._0_4_ != 0) {
      VM_M_SetInt(param_2,"ModuStatus",0,0);
      *(int *)(this + 0x25a60) = *(int *)(this + 0x25a60) + 1;
      iVar11 = VM_M_SetInt(param_2,"GetCameraFailCount",0,*(undefined4 *)(this + 0x25a60));
      param_1 = pvStack_25b18;
      goto LAB_1800120dc;
    }
    if (*(longlong *)(this + 0x259f8) != 0) {
      iStack_25ad0 = (int)*(undefined8 *)pCVar31;
      uStack_25acc = (undefined4)((ulonglong)*(undefined8 *)pCVar31 >> 0x20);
      uStack_25ac8 = (undefined4)*(undefined8 *)(this + 0x259e8);
      uStack_25ac4 = (undefined4)((ulonglong)*(undefined8 *)(this + 0x259e8) >> 0x20);
      uStack_25ac0 = (undefined4)*(undefined8 *)(this + 0x259f0);
      uStack_25abc = (undefined4)((ulonglong)*(undefined8 *)(this + 0x259f0) >> 0x20);
      uStack_25ab8 = (undefined4)*(undefined8 *)(this + 0x259f8);
      uStack_25ab4 = (undefined4)((ulonglong)*(undefined8 *)(this + 0x259f8) >> 0x20);
      uStack_25ab0 = (undefined4)*(undefined8 *)(this + 0x25a00);
      uStack_25aac = (undefined4)((ulonglong)*(undefined8 *)(this + 0x25a00) >> 0x20);
      uStack_25aa8 = (undefined4)*(undefined8 *)(this + 0x25a08);
      uStack_25aa4 = (undefined4)((ulonglong)*(undefined8 *)(this + 0x25a08) >> 0x20);
      uStack_25a98 = *(undefined8 *)(this + 0x25a18);
      uStack_25aa0 = (undefined4)*(undefined8 *)(this + 0x25a10);
      uStack_25a9c = (undefined4)((ulonglong)*(undefined8 *)(this + 0x25a10) >> 0x20);
      puVar15 = *(undefined8 **)(this + 0x25c88);
      uStack_25ad8 = uVar2;
      lVar20 = FUN_1800273c0(LVar26,puVar15,(undefined8 *)puVar15[1],&uStack_25ad8);
      if (*(longlong *)(this + 0x25c90) == 0x2e8ba2e8ba2e8b9) {
        std::_Xlength_error("list<T> too long");
        pcVar3 = (code *)swi(3);
        iVar11 = (*pcVar3)();
        return iVar11;
      }
      *(longlong *)(this + 0x25c90) = *(longlong *)(this + 0x25c90) + 1;
      puVar15[1] = lVar20;
      **(longlong **)(lVar20 + 8) = lVar20;
    }
    QueryPerformanceCounter(&LStack_25b78);
    QueryPerformanceFrequency(&LStack_25b68);
    dVar8 = ((double)LStack_25b78.QuadPart / (double)LStack_25b68.QuadPart) * 1000.0;
    if ((ulonglong)(longlong)*(int *)(this + 0x25c80) <= *(ulonglong *)(this + 0x25c90)) {
      do {
        lVar20 = **(longlong **)(this + 0x25c88);
        if (*(longlong *)(lVar20 + 0x30) != 0) {
          VM_M_SetBinayData(*(undefined4 *)(lVar20 + 0x10),"FreeBuf",lVar20 + 0x18,0x40);
          cVar10 = HSlog_ShouldLog(1);
          if (cVar10 != '\0') {
            if ((DAT_18003cf00 & 1) == 0) {
              DAT_18003cf00 = DAT_18003cf00 | 1;
              FUN_180001360();
              atexit(FUN_18002cbc0);
            }
            puVar15 = &DAT_18003cee0;
            if (0xf < DAT_18003cef8) {
              puVar15 = DAT_18003cee0;
            }
            LStack_25db8 = *(LARGE_INTEGER *)(lVar20 + 0x40);
            pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x44a);
            pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
            HSlog_LogPrint(1,"[%s] [ModuId:%d] [%s@%d] FreeBuf,%s",puVar15,
                           *(undefined4 *)(this + 0x24938));
          }
        }
        plVar19 = (longlong *)**(undefined8 **)(this + 0x25c88);
        *(longlong *)plVar19[1] = *plVar19;
        *(longlong *)(*plVar19 + 8) = plVar19[1];
        *(longlong *)(this + 0x25c90) = *(longlong *)(this + 0x25c90) + -1;
        operator_delete(plVar19);
      } while ((ulonglong)(longlong)*(int *)(this + 0x25c80) <= *(ulonglong *)(this + 0x25c90));
    }
    QueryPerformanceCounter(&LStack_25b78);
    QueryPerformanceFrequency(&LStack_25b68);
    dVar5 = ((double)LStack_25b78.QuadPart / (double)LStack_25b68.QuadPart) * 1000.0;
    cVar10 = HSlog_ShouldLog(4);
    if (cVar10 != '\0') {
      puVar15 = FUN_180001320();
      if (0xf < (ulonglong)puVar15[3]) {
        puVar15 = (undefined8 *)*puVar15;
      }
      LStack_25db8.s.LowPart = *(undefined4 *)(this + 0x259f0);
      pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x450);
      pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Received camera image, frame number: %d",puVar15,
                     *(undefined4 *)(this + 0x24938));
    }
    *(int *)(this + 0x3b0) = *(int *)(this + 0x3b0) + 1;
    QueryPerformanceCounter(&LStack_25b78);
    QueryPerformanceFrequency(&LStack_25b68);
    dVar6 = ((double)LStack_25b78.QuadPart / (double)LStack_25b68.QuadPart) * 1000.0;
    VM_M_SetInt(param_2,"GetCameraFailCount",0,*(undefined4 *)(this + 0x25a60));
    VM_M_SetInt(param_2,"FrameNum",0,*(undefined4 *)(this + 0x259f0));
    VM_M_SetInt(param_2,"SNCode",0,*(undefined4 *)(this + 0x3b0));
    QueryPerformanceCounter(&LStack_25b48);
    QueryPerformanceFrequency(&LStack_25b78);
    dVar7 = ((double)LStack_25b48.QuadPart / (double)LStack_25b78.QuadPart) * 1000.0;
    uStack_255a8._0_4_ = 0;
    uStack_255a8._4_4_ = 0;
    iStack_255a0 = 0;
    uStack_2559c = 0;
    uStack_25598 = 0;
    uStack_25594 = 0;
    uStack_25590 = 0;
    uStack_2558c = 0;
    uStack_25588 = 0;
    uStack_25584 = 0;
    uStack_2557c = 0;
    uStack_25574 = 0;
    uStack_2556c = 0;
    if ((this[0x25c18] == (CMyAlgorithmManager)0x1) && (0 < *(int *)(this + 0x25c64))) {
      uStack_25ad8 = (uint)*(undefined8 *)pCVar31;
      uStack_25ad4 = (undefined4)((ulonglong)*(undefined8 *)pCVar31 >> 0x20);
      iStack_25ad0 = (int)*(undefined8 *)(this + 0x259e8);
      uStack_25acc = (undefined4)((ulonglong)*(undefined8 *)(this + 0x259e8) >> 0x20);
      uStack_25ac8 = (undefined4)*(undefined8 *)(this + 0x259f0);
      uStack_25ac4 = (undefined4)((ulonglong)*(undefined8 *)(this + 0x259f0) >> 0x20);
      uStack_25ac0 = (undefined4)*(undefined8 *)(this + 0x259f8);
      uStack_25abc = (undefined4)((ulonglong)*(undefined8 *)(this + 0x259f8) >> 0x20);
      uStack_25ab8 = *(undefined4 *)(this + 0x25a00);
      uStack_25ab4 = *(undefined4 *)(this + 0x25a04);
      uStack_25ab0 = *(undefined4 *)(this + 0x25a08);
      uStack_25aac = *(undefined4 *)(this + 0x25a0c);
      uStack_25aa8 = *(undefined4 *)(this + 0x25a10);
      uStack_25aa4 = *(undefined4 *)(this + 0x25a14);
      uStack_25aa0 = *(undefined4 *)(this + 0x25a18);
      uStack_25a9c = *(undefined4 *)(this + 0x25a1c);
      iVar12 = StitchImageOutput(this,param_2,&uStack_25ad8,&uStack_255a8);
      uStack_25b60 = FUN_18000c900();
      if (iVar12 != 0) {
        cVar10 = HSlog_ShouldLog(4);
        if (cVar10 == '\0') {
          return iVar12;
        }
        puVar15 = FUN_180001320();
        if (0xf < (ulonglong)puVar15[3]) {
          puVar15 = (undefined8 *)*puVar15;
        }
        LStack_25db8.s.LowPart = iVar12;
        pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x469);
LAB_18000e9d7:
        pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Output stitch image error, nRet = [%x]",puVar15,
                       *(undefined4 *)(this + 0x24938));
        return iVar12;
      }
      LStack_25b48 = LStack_251e8;
      dStack_25b38 = dStack_251f0;
    }
    else {
      dStack_25b38 = FUN_18000c900();
      SetImageOutput(this,param_2,pCVar31);
      LStack_25b48 = (LARGE_INTEGER)FUN_18000c900();
      uStack_25b60 = dStack_251f8;
    }
    if ((this[0x25a65] == (CMyAlgorithmManager)0x0) || (*(int *)(this + 0x259e8) != 0x2180014)) {
      pCStack_25b70 = pCStack_251c8;
      dStack_25b88 = dStack_251d0;
      LStack_25b68 = LStack_251d8;
      LStack_25b78 = LStack_251e0;
LAB_18000ebf4:
      uVar13 = (undefined4)uStack_251c0;
      uVar37 = (undefined4)((ulonglong)uStack_251c0 >> 0x20);
      uVar36 = (undefined4)uStack_251b8;
      uVar38 = (undefined4)((ulonglong)uStack_251b8 >> 0x20);
    }
    else {
      uStack_25568 = 0;
      uStack_25564 = 0;
      iStack_25560 = 0;
      uStack_2555c = 0;
      uStack_25558 = 0;
      uStack_25554 = 0;
      uStack_25550 = 0;
      uStack_2554c = 0;
      uStack_25548 = 0;
      uStack_25544 = 0;
      uStack_25540 = 0;
      uStack_2553c = 0;
      uStack_25538 = 0;
      uStack_25534 = 0;
      uStack_25530 = 0;
      uStack_2552c = 0;
      if (this[0x25c18] == (CMyAlgorithmManager)0x0) {
        dStack_25b88 = FUN_18000c900();
        iVar11 = ConvertRgbToMono8(this,pCVar31,(CAMERA_IMAGE_DATA *)&uStack_25568);
        pCStack_25b70 = (CMyAlgorithmManager *)FUN_18000c900();
        LStack_25b68 = LStack_251d8;
        LStack_25b78 = LStack_251e0;
      }
      else {
        LStack_25b78 = (LARGE_INTEGER)FUN_18000c900();
        iVar11 = ConvertRgbToMono8(this,(CAMERA_IMAGE_DATA *)&uStack_255a8,
                                   (CAMERA_IMAGE_DATA *)&uStack_25568);
        LStack_25b68 = (LARGE_INTEGER)FUN_18000c900();
        pCStack_25b70 = pCStack_251c8;
        dStack_25b88 = dStack_251d0;
      }
      if (iVar11 != 0) goto LAB_18000ebf4;
      dVar4 = FUN_18000c900();
      uVar13 = SUB84(dVar4,0);
      uVar37 = (undefined4)((ulonglong)dVar4 >> 0x20);
      SetImageOutputMono8(this,param_2,(CAMERA_IMAGE_DATA *)&uStack_25568);
      dVar4 = FUN_18000c900();
      uVar36 = SUB84(dVar4,0);
      uVar38 = (undefined4)((ulonglong)dVar4 >> 0x20);
    }
    QueryPerformanceCounter(aLStack_25a80);
    QueryPerformanceFrequency(&LStack_25af8);
    dVar4 = ((double)aLStack_25a80[0].QuadPart / (double)LStack_25af8.QuadPart) * 1000.0;
    iVar11 = VM_M_SetInt(param_2,"LostPacketCount",0,*(undefined4 *)(this + 0x25a10));
    QueryPerformanceCounter(&LStack_25b00);
    QueryPerformanceFrequency(&LStack_25af8);
    LVar26 = (LARGE_INTEGER)
             (((double)LStack_25b00.QuadPart / (double)LStack_25af8.QuadPart) * 1000.0);
    LStack_25b00 = LVar26;
    cVar10 = HSlog_ShouldLog(1);
    if (cVar10 != '\0') {
      puVar15 = FUN_180001320();
      if (0xf < (ulonglong)puVar15[3]) {
        puVar15 = (undefined8 *)*puVar15;
      }
      LStack_25d08 = (LARGE_INTEGER)((double)LVar26 - dVar4);
      dStack_25d10 = dVar4 - (double)CONCAT44(uVar38,uVar36);
      dStack_25d18 = (double)CONCAT44(uVar38,uVar36) - (double)CONCAT44(uVar37,uVar13);
      dStack_25d20 = (double)CONCAT44(uVar37,uVar13) - (double)pCStack_25b70;
      dStack_25d28 = (double)pCStack_25b70 - dStack_25b88;
      dStack_25d30 = dStack_25b88 - (double)LStack_25b68;
      LStack_25d38.s = (_struct_19)(LStack_25b68.s - LStack_25b78.s);
      LStack_25d40.s = (_struct_19)(LStack_25b78.s - LStack_25b48.s);
      LStack_25d48.s = (_struct_19)(LStack_25b48.s - dStack_25b38);
      dStack_25d50 = dStack_25b38 - uStack_25b60;
      dStack_25d58 = uStack_25b60 - dVar7;
      dStack_25d60 = dVar7 - dVar6;
      dStack_25d68 = dVar6 - dVar5;
      dStack_25d70 = dVar5 - dVar8;
      dStack_25d78 = dVar8 - dVar9;
      dStack_25d80 = dVar9 - (double)LStack_25b10;
      dStack_25d88 = (double)LStack_25b10 - dStack_25b08;
      dStack_25d90 = dStack_25b08 - (double)LStack_25b58;
      LStack_25d98.s = (_struct_19)(LStack_25b58.s - LStack_25b30.s);
      LStack_25da0.s = (_struct_19)(LStack_25b30.s - LStack_25b50.s);
      LStack_25da8.s = (_struct_19)(LStack_25b50.s - LStack_25b90.s);
      dStack_25db0 = (double)LStack_25b90 - (double)LStack_25b28;
      LStack_25db8.s = (_struct_19)(LStack_25b00.s - LStack_25b28.s);
      pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x4db);
      pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
      uStack_25b60 = dStack_25d58;
      LStack_25b58 = LStack_25d98;
      LStack_25b50 = LStack_25da8;
      LStack_25b48 = LStack_25d48;
      dStack_25b38 = dStack_25d50;
      LStack_25b30 = LStack_25da0;
      dStack_25b08 = dStack_25d90;
      HSlog_LogPrint(1,
                     "[%s] [ModuId:%d] [%s@%d] [hftest] ProcessCamera %f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f"
                     ,puVar15,*(undefined4 *)(this + 0x24938));
    }
    QueryPerformanceCounter(&LStack_25b90);
    QueryPerformanceFrequency(&LStack_25b10);
    fVar39 = (float)(((double)LStack_25b90.QuadPart / (double)LStack_25b10.QuadPart) * 1000.0 -
                    (double)LStack_25b98);
    *(float *)(this + 0x2493c) = fVar39;
    memset((void *)((longlong)&uStack_25508 + 4),0,0x2ac);
    uStack_25508 = (double)CONCAT44(uStack_25508._4_4_,fVar39);
    VM_M_SetModuleRuntimeInfo(*(undefined8 *)(this + 8),&uStack_25508);
    param_1 = pvStack_25b18;
    goto LAB_1800120dc;
  }
  DAT_18003cf58 = '\0';
  LVar26.QuadPart = (longlong)this + 0x24910;
  uStack_25520 = 0;
  cStack_25b7f = cVar10;
  LStack_25b30.QuadPart = LVar26.QuadPart;
  LStack_25528.QuadPart = LVar26.QuadPart;
  if ((LARGE_INTEGER *)LVar26.QuadPart != (LARGE_INTEGER *)0x0) {
    EnterCriticalSection((LPCRITICAL_SECTION)LVar26);
  }
  uStack_25a68 = 0;
  if (*(int *)(this + 0x25ad0) == 1) {
    p_Stack_25a70 = (LPCRITICAL_SECTION)(this + 0x248e8);
    if (p_Stack_25a70 != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(p_Stack_25a70);
    }
    p_Var28 = (LPCRITICAL_SECTION)(this + 0x248e8);
    if ((*(longlong *)(this + 0x248d0) != *(longlong *)(this + 0x248d8)) ||
       (*(longlong *)(this + 0x25998) != 0)) {
LAB_18000f3f7:
      if (p_Var28 != (LPCRITICAL_SECTION)0x0) {
        LeaveCriticalSection(p_Var28);
      }
      uVar21 = uVar32;
      if (*(int *)(this + 0x25ad0) == 1) {
        do {
          uVar29 = uVar21 + 1;
          if (*(CMyAlgorithmManager *)((longlong)&DAT_18002dacc + uVar21) != this[uVar21 + 0xa4])
          goto LAB_18000f448;
          uVar21 = uVar29;
        } while (uVar29 != 5);
        if (this[0x25a66] != (CMyAlgorithmManager)0x0) {
LAB_18000f448:
          lVar20 = FUN_18000b430((longlong)(this + 0x248c0),*(int *)(this + 0x248c8));
          if (lVar20 != 0) goto LAB_18000f512;
        }
        if ((LPCRITICAL_SECTION)(this + 0x248e8) != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection((LPCRITICAL_SECTION)(this + 0x248e8));
        }
        p_Var28 = (LPCRITICAL_SECTION)(this + 0x248e8);
        pCVar30 = this + 0x248c0;
LAB_18000f4ff:
        FUN_18000b4c0((longlong)pCVar30);
        if (p_Var28 != (LPCRITICAL_SECTION)0x0) {
          LeaveCriticalSection(p_Var28);
        }
      }
      else if (*(int *)(this + 0x25ad0) == 2) {
        do {
          uVar29 = uVar21 + 1;
          if (*(CMyAlgorithmManager *)((longlong)&DAT_18002dacc + uVar21) != this[uVar21 + 0xa4])
          goto LAB_18000f4c8;
          uVar21 = uVar29;
        } while (uVar29 != 5);
        if (this[0x25a66] != (CMyAlgorithmManager)0x0) {
LAB_18000f4c8:
          lVar20 = FUN_18000b430((longlong)(this + 0x24870),*(int *)(this + 0x24878));
          if (lVar20 != 0) goto LAB_18000f512;
        }
        if ((LPCRITICAL_SECTION)(this + 0x24898) != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection((LPCRITICAL_SECTION)(this + 0x24898));
        }
        p_Var28 = (LPCRITICAL_SECTION)(this + 0x24898);
        pCVar30 = this + 0x24870;
        goto LAB_18000f4ff;
      }
LAB_18000f512:
      this[0x25a66] = (CMyAlgorithmManager)0x0;
      Sleep(*(DWORD *)(this + 0x3ac));
      uStack_25568 = 0;
      uStack_25564 = 0;
      iStack_25560 = 0;
      uStack_2555c = 0;
      uStack_25558 = 0;
      uStack_25554 = 0;
      uStack_25550 = 0;
      uStack_2554c = 0;
      uStack_25548 = 0;
      uStack_25544 = 0;
      uStack_25540 = 0;
      uStack_2553c = 0;
      uStack_25538 = 0;
      uStack_25534 = 0;
      uStack_25530 = 0;
      uStack_2552c = 0;
      QueryPerformanceCounter(&LStack_25b98);
      QueryPerformanceFrequency(&LStack_25b90);
      p_Stack_25a70 =
           (LPCRITICAL_SECTION)
           (((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0);
      memset(&dStack_25500,0,0x228);
      QueryPerformanceCounter(&LStack_25b98);
      QueryPerformanceFrequency(&LStack_25b90);
      uStack_25508 = ((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0;
      local_8f0 = 0xf;
      uStack_8ef = 0;
      uStack_8eb = 0;
      uStack_8e9 = 0;
      local_8f8 = 0;
      uStack_8f7 = 0;
      local_908 = (CMyAlgorithmManager)0x0;
      FUN_180001aa0((ulonglong *)&local_908,&DAT_18002d7f2,0);
      if (*(int *)(this + 0x25ad0) == 1) {
        if (*(longlong *)(this + 0x248d0) == *(longlong *)(this + 0x248d8)) {
          if (*(longlong *)(this + 0x25998) == 0) goto LAB_18000f9dc;
          dStack_254c8 = FUN_18000c900();
          pCVar30 = this + 0x25988;
          pCVar35 = pCVar30;
          if (0xf < *(ulonglong *)(this + 0x259a0)) {
            pCVar35 = *(CMyAlgorithmManager **)pCVar30;
          }
          VM_M_SetString(param_2,"CurImagePath",0,pCVar35);
          if (&local_908 != pCVar30) {
            FUN_180001ce0((longlong *)&local_908,(longlong *)pCVar30,0,0xffffffffffffffff);
          }
          GetFileName(this,(char *)&uStack_255a8);
          puVar15 = &uStack_255a8;
          if (0xf < CONCAT44(uStack_2558c,uStack_25590)) {
            puVar15 = (undefined8 *)CONCAT44(uStack_255a8._4_4_,(uint)uStack_255a8);
          }
          iVar11 = VM_M_SetString(param_2,"CurImageName",0,puVar15);
          dStack_254c0 = FUN_18000c900();
          FUN_180001aa0((ulonglong *)(this + 0x25988),&DAT_18002d7f2,0);
        }
        else {
          pCStack_25dc8 = (CMyAlgorithmManager *)acStack_25b40;
          (**(code **)(*(longlong *)this + 0x10))(this,"CurrentImagePath",acStack_25948,0x30c);
          VM_M_SetString(param_2,"CurImagePath",0,acStack_25948);
          QueryPerformanceCounter(&LStack_25b98);
          QueryPerformanceFrequency(&LStack_25b90);
          dStack_25500 = ((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0;
          GetFileName(this,(char *)&uStack_255a8);
          puVar15 = &uStack_255a8;
          if (0xf < CONCAT44(uStack_2558c,uStack_25590)) {
            puVar15 = (undefined8 *)CONCAT44(uStack_255a8._4_4_,(uint)uStack_255a8);
          }
          iVar11 = VM_M_SetString(param_2,"CurImageName",0,puVar15);
          QueryPerformanceCounter(&LStack_25b98);
          QueryPerformanceFrequency(&LStack_25b90);
          dStack_254f8 = ((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0;
          uVar21 = uVar32;
          if (this[0x25a64] != (CMyAlgorithmManager)0x0) {
            do {
              uVar29 = uVar21 + 1;
              if (*(CMyAlgorithmManager *)((longlong)&DAT_18002dacc + uVar21) != this[uVar21 + 0xa4]
                 ) goto LAB_18000f881;
              uVar21 = uVar29;
            } while (uVar29 != 5);
            uStack_25258 = 0;
            memset(acStack_25254,0,0x204);
            iVar12 = VM_M_GetOwnerProcedureRunningParam(param_2,&uStack_25258);
            if (((iVar12 == 0) && (dStack_254f0 = FUN_18000c900(), acStack_25254[0] != '\0')) &&
               (uVar21 = FUN_18000b8e0((longlong)(this + 0x248c0)), (char)uVar21 != '\0')) {
              iVar11 = VM_M_StopOwnerProcedure(param_2);
              dStack_254e8 = FUN_18000c900();
              if ((iVar11 != 0) && (cVar10 = HSlog_ShouldLog(4), cVar10 != '\0')) {
                puVar15 = FUN_180001320();
                if (0xf < (ulonglong)puVar15[3]) {
                  puVar15 = (undefined8 *)*puVar15;
                }
                LStack_25db8.s.LowPart = iVar11;
                pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x1f6);
                pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
                HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] VM_M_StopOwnerProcedure error [%x]",
                               puVar15,*(undefined4 *)(this + 0x24938));
              }
            }
          }
LAB_18000f881:
          QueryPerformanceCounter(&LStack_25b98);
          QueryPerformanceFrequency(&LStack_25b90);
          dStack_254e0 = ((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0;
          LStack_25b10.QuadPart = (longlong)this + 0x248e8;
          LStack_25ae8.QuadPart = 0;
          LStack_25af0.QuadPart = LStack_25b10.QuadPart;
          if ((LARGE_INTEGER *)LStack_25b10.QuadPart != (LARGE_INTEGER *)0x0) {
            EnterCriticalSection((LPCRITICAL_SECTION)LStack_25b10);
          }
          QueryPerformanceCounter(&LStack_25b98);
          QueryPerformanceFrequency(&LStack_25b90);
          dStack_254d8 = ((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0;
          pvVar22 = (void *)FUN_18000b430((longlong)(this + 0x248c0),*(int *)(this + 0x248c8));
          if (pvVar22 == (void *)0x0) {
            if ((LARGE_INTEGER *)LStack_25b10.QuadPart != (LARGE_INTEGER *)0x0) {
              LeaveCriticalSection((LPCRITICAL_SECTION)LStack_25b10);
            }
LAB_18000f9a7:
            if (0xf < CONCAT44(uStack_2558c,uStack_25590)) {
              operator_delete((void *)CONCAT44(uStack_255a8._4_4_,(uint)uStack_255a8));
            }
            uStack_25590 = 0xf;
            uStack_2558c = 0;
            uStack_25598 = 0;
            uStack_25594 = 0;
            uStack_255a8._0_4_ = (uint)uStack_255a8 & 0xffffff00;
LAB_18000f9dc:
            if (0xf < CONCAT17(uStack_8e9,CONCAT25(uStack_8eb,CONCAT41(uStack_8ef,local_8f0)))) {
              operator_delete((void *)CONCAT71(uStack_907,local_908));
            }
            local_8f0 = 0xf;
            uStack_8ef = 0;
            uStack_8eb = 0;
            uStack_8e9 = 0;
            local_8f8 = 0;
            uStack_8f7 = 0;
            local_908 = (CMyAlgorithmManager)0x0;
            goto LAB_18000f34b;
          }
          do {
            uVar33 = uVar33 + 1;
          } while (*(char *)((longlong)pvVar22 + uVar33) != '\0');
          FUN_180001aa0((ulonglong *)&local_908,pvVar22,uVar33);
          dStack_254d0 = FUN_18000c900();
          if ((LPCRITICAL_SECTION)(this + 0x248e8) != (LPCRITICAL_SECTION)0x0) {
            LeaveCriticalSection((LPCRITICAL_SECTION)(this + 0x248e8));
          }
        }
LAB_18000fe94:
        if (0xf < CONCAT44(uStack_2558c,uStack_25590)) {
          operator_delete((void *)CONCAT44(uStack_255a8._4_4_,(uint)uStack_255a8));
        }
      }
      else if (*(int *)(this + 0x25ad0) == 2) {
        QueryPerformanceCounter(&LStack_25b98);
        QueryPerformanceFrequency(&LStack_25b90);
        dStack_254b8 = ((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0;
        if (*(longlong *)(this + 0x24880) == *(longlong *)(this + 0x24888)) {
          if (*(longlong *)(this + 0x25998) == 0) goto LAB_18000f9dc;
          dStack_25478 = FUN_18000c900();
          pCVar30 = this + 0x25988;
          pCVar35 = pCVar30;
          if (0xf < *(ulonglong *)(this + 0x259a0)) {
            pCVar35 = *(CMyAlgorithmManager **)pCVar30;
          }
          VM_M_SetString(param_2,"CurImagePath",0,pCVar35);
          if (&local_908 != pCVar30) {
            FUN_180001ce0((longlong *)&local_908,(longlong *)pCVar30,0,0xffffffffffffffff);
          }
          GetFileName(this,(char *)&uStack_255a8);
          puVar15 = &uStack_255a8;
          if (0xf < CONCAT44(uStack_2558c,uStack_25590)) {
            puVar15 = (undefined8 *)CONCAT44(uStack_255a8._4_4_,(uint)uStack_255a8);
          }
          iVar11 = VM_M_SetString(param_2,"CurImageName",0,puVar15);
          FUN_180001aa0((ulonglong *)(this + 0x25988),&DAT_18002d7f2,0);
          dStack_25470 = FUN_18000c900();
        }
        else {
          pCStack_25dc8 = (CMyAlgorithmManager *)acStack_25b40;
          (**(code **)(*(longlong *)this + 0x10))(this,"CurrentImagePath",&uStack_25258,0x104);
          VM_M_SetString(param_2,"CurImagePath",0,&uStack_25258);
          dStack_254b0 = FUN_18000c900();
          GetFileName(this,(char *)&uStack_255a8);
          puVar15 = &uStack_255a8;
          if (0xf < CONCAT44(uStack_2558c,uStack_25590)) {
            puVar15 = (undefined8 *)CONCAT44(uStack_255a8._4_4_,(uint)uStack_255a8);
          }
          iVar11 = VM_M_SetString(param_2,"CurImageName",0,puVar15);
          dStack_254a8 = FUN_18000c900();
          uVar21 = uVar32;
          if (this[0x25a64] != (CMyAlgorithmManager)0x0) {
            do {
              uVar29 = uVar21 + 1;
              if (*(CMyAlgorithmManager *)((longlong)&DAT_18002dacc + uVar21) != this[uVar21 + 0xa4]
                 ) goto LAB_18000fd01;
              uVar21 = uVar29;
            } while (uVar29 != 5);
            acStack_25948[0] = '\0';
            acStack_25948[1] = '\0';
            acStack_25948[2] = '\0';
            acStack_25948[3] = '\0';
            memset(acStack_25948 + 4,0,0x204);
            iVar12 = VM_M_GetOwnerProcedureRunningParam(param_2,acStack_25948);
            if (((iVar12 == 0) && (dStack_254a0 = FUN_18000c900(), acStack_25948[4] != '\0')) &&
               (uVar21 = FUN_18000b8e0((longlong)(this + 0x24870)), (char)uVar21 != '\0')) {
              iVar11 = VM_M_StopOwnerProcedure(param_2);
              dStack_25498 = FUN_18000c900();
              if ((iVar11 != 0) && (cVar10 = HSlog_ShouldLog(4), cVar10 != '\0')) {
                puVar15 = FUN_180001320();
                if (0xf < (ulonglong)puVar15[3]) {
                  puVar15 = (undefined8 *)*puVar15;
                }
                LStack_25db8.s.LowPart = iVar11;
                pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x237);
                pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
                HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] VM_M_StopOwnerProcedure error [%x]",
                               puVar15,*(undefined4 *)(this + 0x24938));
              }
            }
          }
LAB_18000fd01:
          dStack_25490 = FUN_18000c900();
          LStack_25b98.QuadPart = (longlong)this + 0x24898;
          LStack_25ae8.QuadPart = 0;
          LStack_25af0.QuadPart = LStack_25b98.QuadPart;
          if ((LARGE_INTEGER *)LStack_25b98.QuadPart != (LARGE_INTEGER *)0x0) {
            EnterCriticalSection((LPCRITICAL_SECTION)LStack_25b98);
          }
          dStack_25488 = FUN_18000c900();
          pvVar22 = (void *)FUN_18000b430((longlong)(this + 0x24870),*(int *)(this + 0x24878));
          if (pvVar22 == (void *)0x0) {
            if ((LARGE_INTEGER *)LStack_25b98.QuadPart != (LARGE_INTEGER *)0x0) {
              LeaveCriticalSection((LPCRITICAL_SECTION)LStack_25b98);
            }
            goto LAB_18000f9a7;
          }
          do {
            uVar33 = uVar33 + 1;
          } while (*(char *)((longlong)pvVar22 + uVar33) != '\0');
          FUN_180001aa0((ulonglong *)&local_908,pvVar22,uVar33);
          dStack_25480 = FUN_18000c900();
          if ((LPCRITICAL_SECTION)(this + 0x24898) != (LPCRITICAL_SECTION)0x0) {
            LeaveCriticalSection((LPCRITICAL_SECTION)(this + 0x24898));
          }
        }
        goto LAB_18000fe94;
      }
      QueryPerformanceCounter(&LStack_25b98);
      QueryPerformanceFrequency(&LStack_25b90);
      dStack_25468 = ((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0;
      cStack_25b80 = '\0';
      uStack_25b60 = (double)((ulonglong)uStack_25b60._4_4_ << 0x20);
      lVar20 = *(longlong *)(this + 0x25d58) - *(longlong *)(this + 0x25d50) >> 0x3f;
      iVar12 = 0;
      if ((*(longlong *)(this + 0x25d58) - *(longlong *)(this + 0x25d50)) / 0x3a0 + lVar20 != lVar20
         ) {
        LStack_25b98 = (LARGE_INTEGER)FUN_180001bd0((undefined8 *)&local_908);
        uVar33 = uVar32;
        uVar21 = uVar32;
        do {
          pcVar16 = (char *)(uVar33 * 0x3a0 + *(longlong *)(this + 0x25d50));
          lVar20 = LStack_25b98.QuadPart - (longlong)pcVar16;
          do {
            cVar10 = *pcVar16;
            cVar1 = pcVar16[lVar20];
            if (cVar10 != cVar1) break;
            pcVar16 = pcVar16 + 1;
          } while (cVar1 != '\0');
          iVar12 = (int)uVar21;
          if (cVar10 == cVar1) {
            cStack_25b80 = '\x01';
            goto LAB_18000ffe0;
          }
          uVar21 = (ulonglong)(iVar12 + 1U);
          uVar33 = (ulonglong)(int)(iVar12 + 1U);
        } while (uVar33 < (ulonglong)
                          ((*(longlong *)(this + 0x25d58) - *(longlong *)(this + 0x25d50)) / 0x3a0))
        ;
        iVar12 = (int)uStack_25b60;
      }
LAB_18000ffe0:
      QueryPerformanceCounter(&LStack_25b98);
      QueryPerformanceFrequency(&LStack_25b90);
      dStack_25460 = ((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0;
      uVar33 = uVar32;
      if (cStack_25b80 == '\0') {
        do {
          uVar21 = uVar33 + 1;
          if (this[uVar33 + 0x2a4] != *(CMyAlgorithmManager *)(&DAT_18002ec9c + uVar33))
          goto LAB_180010890;
          uVar33 = uVar21;
        } while (uVar21 != 6);
        QueryPerformanceCounter(&LStack_25b98);
        QueryPerformanceFrequency(&LStack_25b90);
        dStack_25408 = ((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0;
        pCVar30 = &local_908;
        if (0xf < CONCAT17(uStack_8e9,CONCAT25(uStack_8eb,CONCAT41(uStack_8ef,local_8f0)))) {
          pCVar30 = (CMyAlgorithmManager *)CONCAT71(uStack_907,local_908);
        }
        (**(code **)(**(longlong **)(this + 0x25ab0) + 0x38))
                  (*(longlong **)(this + 0x25ab0),pCVar30,0);
        QueryPerformanceCounter(&LStack_25b98);
        QueryPerformanceFrequency(&LStack_25b90);
        dStack_25400 = ((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0;
        iVar12 = (**(code **)(**(longlong **)(this + 0x25ab0) + 0x20))();
        if ((iVar12 == 0xcb) ||
           (iVar12 = (**(code **)(**(longlong **)(this + 0x25ab0) + 0x20))(), iVar12 == 0xcd)) {
          (**(code **)(**(longlong **)(this + 0x25ab0) + 0x78))(*(longlong **)(this + 0x25ab0),0xc9)
          ;
        }
        QueryPerformanceCounter(&LStack_25b98);
        QueryPerformanceFrequency(&LStack_25b90);
        dStack_253f8 = ((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0;
        (**(code **)(**(longlong **)(this + 0x25ab0) + 0x78))(*(longlong **)(this + 0x25ab0),1);
        QueryPerformanceCounter(&LStack_25b98);
        QueryPerformanceFrequency(&LStack_25b90);
        dStack_253f0 = ((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0;
        iStack_25560 = 0x1080001;
        goto LAB_180010b76;
      }
      lVar17 = (longlong)iVar12 * 0x3a0;
      lVar20 = *(longlong *)(this + 0x25d50);
      lVar23 = *(longlong *)(lVar20 + 0x328 + lVar17);
      uStack_25550 = (undefined4)lVar23;
      uStack_2554c = (undefined4)((ulonglong)lVar23 >> 0x20);
      uStack_25564 = *(undefined4 *)(lVar20 + 0x314 + lVar17);
      uStack_25568 = *(uint *)(lVar20 + 0x310 + lVar17);
      uStack_2555c = *(undefined4 *)(lVar20 + 0x31c + lVar17);
      iStack_25560 = *(int *)(lVar20 + 0x318 + lVar17);
      dStack_25b38 = (double)CONCAT44(dStack_25b38._4_4_,iStack_25560);
      uVar24 = *(undefined8 *)(lVar20 + 0x338 + lVar17);
      uStack_25540 = (undefined4)uVar24;
      uStack_2553c = (undefined4)((ulonglong)uVar24 >> 0x20);
      if (lVar23 == 0) {
        cVar10 = HSlog_ShouldLog(4);
        if (cVar10 != '\0') {
          if ((DAT_18003cf00 & 1) == 0) {
            DAT_18003cf00 = DAT_18003cf00 | 1;
            FUN_180001360();
            atexit(FUN_18002cbc0);
          }
          puVar15 = &DAT_18003cee0;
          if (0xf < DAT_18003cef8) {
            puVar15 = DAT_18003cee0;
          }
          pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x284);
          pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
          HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] pImageData is null",puVar15,
                         *(undefined4 *)(this + 0x24938));
        }
        goto LAB_18001011e;
      }
      uStack_255a8._0_4_ = 0;
      uStack_255a8._4_4_ = 0;
      iStack_255a0 = 0;
      uStack_2559c = 0;
      uStack_25598 = 0;
      uStack_25594 = 0;
      uStack_25590 = 0;
      uStack_2558c = 0;
      uStack_25588 = 0;
      uStack_25584 = 0;
      uStack_2557c = 0;
      uStack_25574 = 0;
      uStack_2556c = 0;
      if (((this[0x25c18] == (CMyAlgorithmManager)0x1) && (0 < *(int *)(this + 0x25c64))) &&
         (cStack_25b7f == '\0')) {
        LStack_25b48 = (LARGE_INTEGER)FUN_18000c900();
        uStack_25ad8 = uStack_25568;
        uStack_25ad4 = uStack_25564;
        iStack_25ad0 = iStack_25560;
        uStack_25acc = uStack_2555c;
        uStack_25ac8 = uStack_25558;
        uStack_25ac4 = uStack_25554;
        uStack_25ac0 = uStack_25550;
        uStack_25abc = uStack_2554c;
        uStack_25ab8 = uStack_25548;
        uStack_25ab4 = uStack_25544;
        uStack_25ab0 = uStack_25540;
        uStack_25aac = uStack_2553c;
        uStack_25aa8 = uStack_25538;
        uStack_25aa4 = uStack_25534;
        uStack_25aa0 = uStack_25530;
        uStack_25a9c = uStack_2552c;
        iVar11 = StitchImageOutput(this,param_2,&uStack_25ad8,&uStack_255a8);
        uStack_25b60 = FUN_18000c900();
        if (iVar11 != 0) {
          cVar10 = HSlog_ShouldLog(4);
          if (cVar10 != '\0') {
            puVar15 = FUN_180001320();
            if (0xf < (ulonglong)puVar15[3]) {
              puVar15 = (undefined8 *)*puVar15;
            }
            LStack_25db8.s.LowPart = iVar11;
            pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x291);
            pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
            HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Output stitch image error, nRet = [%x]",
                           puVar15,*(undefined4 *)(this + 0x24938));
          }
LAB_1800102a9:
          if (0xf < CONCAT17(uStack_8e9,CONCAT25(uStack_8eb,CONCAT41(uStack_8ef,local_8f0)))) {
            operator_delete((void *)CONCAT71(uStack_907,local_908));
          }
          local_8f0 = 0xf;
          uStack_8ef = 0;
          uStack_8eb = 0;
          uStack_8e9 = 0;
          local_8f8 = 0;
          uStack_8f7 = 0;
          local_908 = (CMyAlgorithmManager)0x0;
          if ((LARGE_INTEGER *)LVar26.QuadPart != (LARGE_INTEGER *)0x0) {
            LeaveCriticalSection((LPCRITICAL_SECTION)LVar26);
            return iVar11;
          }
          return iVar11;
        }
        pCStack_25b70 = pCStack_25440;
        dStack_25b88 = dStack_25448;
        iVar11 = dStack_25b38._0_4_;
      }
      else {
        QueryPerformanceCounter(&LStack_25b98);
        QueryPerformanceFrequency(&LStack_25b90);
        dStack_25b88 = ((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0;
        iVar11 = SetImageOutput(this,param_2,(CAMERA_IMAGE_DATA *)&uStack_25568);
        uStack_25b60 = (double)CONCAT44(uStack_25b60._4_4_,iVar11);
        QueryPerformanceCounter(&LStack_25b98);
        QueryPerformanceFrequency(&LStack_25b90);
        pCStack_25b70 =
             (CMyAlgorithmManager *)
             (((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0);
        if (iVar11 != 0) {
          cVar10 = HSlog_ShouldLog(4);
          if (cVar10 != '\0') {
            if ((DAT_18003cf00 & 1) == 0) {
              DAT_18003cf00 = DAT_18003cf00 | 1;
              FUN_180001360();
              atexit(FUN_18002cbc0);
            }
            puVar15 = &DAT_18003cee0;
            if (0xf < DAT_18003cef8) {
              puVar15 = DAT_18003cee0;
            }
            LStack_25db8.s.LowPart = (int)uStack_25b60;
            pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x29c);
            pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
            HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Set Image Output error, nRet = [%x]",puVar15,
                           *(undefined4 *)(this + 0x24938));
            iVar11 = (int)uStack_25b60;
          }
          goto LAB_1800102a9;
        }
        uStack_25b60 = dStack_25450;
        LStack_25b48 = LStack_25458;
        iVar11 = iStack_25560;
      }
      QueryPerformanceCounter(&LStack_25b98);
      QueryPerformanceFrequency(&LStack_25b90);
      dVar8 = ((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0;
      if ((this[0x25a65] != (CMyAlgorithmManager)0x0) && (iVar11 == 0x2180014)) {
        if (this[0x25c18] != (CMyAlgorithmManager)0x0) {
          uStack_25ad8 = 0;
          uStack_25ad4 = 0;
          iStack_25ad0 = 0;
          uStack_25acc = 0;
          uStack_25ac8 = 0;
          uStack_25ac4 = 0;
          uStack_25ac0 = 0;
          uStack_25abc = 0;
          uStack_25ab8 = 0;
          uStack_25ab4 = 0;
          uStack_25ab0 = 0;
          uStack_25aac = 0;
          uStack_25aa8 = 0;
          uStack_25aa4 = 0;
          uStack_25aa0 = 0;
          uStack_25a9c = 0;
          dStack_25430 = FUN_18000c900();
          iVar11 = ConvertRgbToMono8(this,(CAMERA_IMAGE_DATA *)&uStack_255a8,
                                     (CAMERA_IMAGE_DATA *)&uStack_25ad8);
          dStack_25428 = FUN_18000c900();
          if (iVar11 == 0) {
            SetImageOutputMono8(this,param_2,(CAMERA_IMAGE_DATA *)&uStack_25ad8);
          }
          dStack_25420 = FUN_18000c900();
          uVar13 = (undefined4)uStack_253a0;
          uVar36 = (undefined4)((ulonglong)uStack_253a0 >> 0x20);
          uVar37 = SUB84(pCStack_25b70,0);
          uVar38 = (undefined4)((ulonglong)pCStack_25b70 >> 0x20);
          uVar40 = SUB84(dStack_25b88,0);
          uVar41 = (undefined4)((ulonglong)dStack_25b88 >> 0x20);
          DVar14 = LStack_25b48.s.LowPart;
          LVar42 = LStack_25b48.s.HighPart;
          uVar43 = SUB84(uStack_25b60,0);
          uVar44 = (undefined4)((ulonglong)uStack_25b60 >> 0x20);
          dVar9 = dStack_253a8;
          goto LAB_180011651;
        }
        dStack_25418 = FUN_18000c900();
        lVar20 = *(longlong *)(this + 0x25d50);
        lVar23 = *(longlong *)(lVar20 + 0x368 + lVar17);
        uStack_25550 = (undefined4)lVar23;
        uStack_2554c = (undefined4)((ulonglong)lVar23 >> 0x20);
        uStack_25564 = *(undefined4 *)(lVar20 + 0x354 + lVar17);
        uStack_25568 = *(uint *)(lVar20 + 0x350 + lVar17);
        uStack_2555c = *(undefined4 *)(lVar20 + 0x35c + lVar17);
        iStack_25560 = *(int *)(lVar20 + 0x358 + lVar17);
        uVar24 = *(undefined8 *)(lVar20 + 0x378 + lVar17);
        uStack_25540 = (undefined4)uVar24;
        uStack_2553c = (undefined4)((ulonglong)uVar24 >> 0x20);
        if (lVar23 == 0) goto LAB_18001011e;
        SetImageOutputMono8(this,param_2,(CAMERA_IMAGE_DATA *)&uStack_25568);
        dStack_25410 = FUN_18000c900();
      }
      uVar13 = (undefined4)uStack_253a0;
      uVar36 = (undefined4)((ulonglong)uStack_253a0 >> 0x20);
      uVar37 = SUB84(pCStack_25b70,0);
      uVar38 = (undefined4)((ulonglong)pCStack_25b70 >> 0x20);
      uVar40 = SUB84(dStack_25b88,0);
      uVar41 = (undefined4)((ulonglong)dStack_25b88 >> 0x20);
      DVar14 = LStack_25b48.s.LowPart;
      LVar42 = LStack_25b48.s.HighPart;
      uVar43 = SUB84(uStack_25b60,0);
      uVar44 = (undefined4)((ulonglong)uStack_25b60 >> 0x20);
      dVar9 = dStack_253a8;
      goto LAB_180011651;
    }
    cVar10 = HSlog_ShouldLog(4);
    if (cVar10 != '\0') {
      puVar15 = FUN_180001320();
      if (0xf < (ulonglong)puVar15[3]) {
        puVar15 = (undefined8 *)*puVar15;
      }
      pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x1ae);
      pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] local image path is empty",puVar15,
                     *(undefined4 *)(this + 0x24938));
    }
    p_Var28 = (LPCRITICAL_SECTION)(this + 0x248e8);
  }
  else {
    p_Stack_25a70 = (LPCRITICAL_SECTION)(this + 0x24898);
    if (p_Stack_25a70 != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(p_Stack_25a70);
    }
    p_Var28 = (LPCRITICAL_SECTION)(this + 0x24898);
    if ((*(longlong *)(this + 0x24880) != *(longlong *)(this + 0x24888)) ||
       (*(longlong *)(this + 0x25998) != 0)) goto LAB_18000f3f7;
    cVar10 = HSlog_ShouldLog(4);
    if (cVar10 != '\0') {
      puVar15 = FUN_180001320();
      if (0xf < (ulonglong)puVar15[3]) {
        puVar15 = (undefined8 *)*puVar15;
      }
      pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x1b7);
      pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] local image path is empty",puVar15,
                     *(undefined4 *)(this + 0x24938));
    }
    p_Var28 = (LPCRITICAL_SECTION)(this + 0x24898);
  }
  if (p_Var28 != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(p_Var28);
  }
LAB_18000f34b:
  if ((LARGE_INTEGER *)LVar26.QuadPart != (LARGE_INTEGER *)0x0) {
    LeaveCriticalSection((LPCRITICAL_SECTION)LVar26);
  }
  return -0x1ffffdfd;
  while (uVar32 = uVar33, uVar33 != 6) {
LAB_180010890:
    uVar33 = uVar32 + 1;
    if (this[uVar32 + 0x2a4] != *(CMyAlgorithmManager *)(&DAT_18002f090 + uVar32))
    goto LAB_180010b76;
  }
  QueryPerformanceCounter(&LStack_25b98);
  QueryPerformanceFrequency(&LStack_25b90);
  dStack_253e8 = ((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0;
  pCVar30 = &local_908;
  if (0xf < CONCAT17(uStack_8e9,CONCAT25(uStack_8eb,CONCAT41(uStack_8ef,local_8f0)))) {
    pCVar30 = (CMyAlgorithmManager *)CONCAT71(uStack_907,local_908);
  }
  (**(code **)(**(longlong **)(this + 0x25ab0) + 0x38))(*(longlong **)(this + 0x25ab0),pCVar30,0);
  QueryPerformanceCounter(&LStack_25b98);
  QueryPerformanceFrequency(&LStack_25b90);
  dStack_253e0 = ((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0;
  (**(code **)(**(longlong **)(this + 0x25ab0) + 0x78))(*(longlong **)(this + 0x25ab0),0xc9);
  QueryPerformanceCounter(&LStack_25b98);
  QueryPerformanceFrequency(&LStack_25b90);
  dStack_253d8 = ((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0;
  iStack_25560 = 0x2180014;
  if (this[0x25a65] != (CMyAlgorithmManager)0x0) {
    QueryPerformanceCounter(&LStack_25b98);
    QueryPerformanceFrequency(&LStack_25b90);
    dStack_253d0 = ((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0;
    pCVar30 = &local_908;
    if (0xf < CONCAT17(uStack_8e9,CONCAT25(uStack_8eb,CONCAT41(uStack_8ef,local_8f0)))) {
      pCVar30 = (CMyAlgorithmManager *)CONCAT71(uStack_907,local_908);
    }
    (**(code **)(**(longlong **)(this + 0x25ab8) + 0x38))(*(longlong **)(this + 0x25ab8),pCVar30,0);
    QueryPerformanceCounter(&LStack_25b98);
    QueryPerformanceFrequency(&LStack_25b90);
    dStack_253c8 = ((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0;
    iVar12 = (**(code **)(**(longlong **)(this + 0x25ab8) + 0x20))();
    if ((iVar12 == 0xcb) ||
       (iVar12 = (**(code **)(**(longlong **)(this + 0x25ab8) + 0x20))(), iVar12 == 0xcd)) {
      (**(code **)(**(longlong **)(this + 0x25ab8) + 0x78))(*(longlong **)(this + 0x25ab8),0xc9);
      dStack_253c0 = FUN_18000c900();
    }
    QueryPerformanceCounter(&LStack_25b98);
    QueryPerformanceFrequency(&LStack_25b90);
    dStack_253b8 = ((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0;
    (**(code **)(**(longlong **)(this + 0x25ab8) + 0x78))(*(longlong **)(this + 0x25ab8),1);
    QueryPerformanceCounter(&LStack_25b98);
    QueryPerformanceFrequency(&LStack_25b90);
    dStack_253b0 = ((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0;
  }
LAB_180010b76:
  if (iVar11 != 0) {
    *(undefined4 *)(this + 0x24940) = 0;
    if (0xf < CONCAT17(uStack_8e9,CONCAT25(uStack_8eb,CONCAT41(uStack_8ef,local_8f0)))) {
      operator_delete((void *)CONCAT71(uStack_907,local_908));
    }
    local_8f0 = 0xf;
    uStack_8ef = 0;
    uStack_8eb = 0;
    uStack_8e9 = 0;
    local_8f8 = 0;
    uStack_8f7 = 0;
    local_908 = (CMyAlgorithmManager)0x0;
    if ((LARGE_INTEGER *)LVar26.QuadPart != (LARGE_INTEGER *)0x0) {
      LeaveCriticalSection((LPCRITICAL_SECTION)LVar26);
      return iVar11;
    }
    return iVar11;
  }
  QueryPerformanceCounter(&LStack_25b98);
  QueryPerformanceFrequency(&LStack_25b90);
  dVar9 = ((double)LStack_25b98.QuadPart / (double)LStack_25b90.QuadPart) * 1000.0;
  uStack_25ad8 = 0;
  uStack_25ad4 = 0;
  iStack_25ad0 = 0;
  uStack_25acc = 0;
  uStack_25ac8 = 0;
  uStack_25ac4 = 0;
  uStack_25ac0 = 0;
  uStack_25abc = 0;
  uStack_25ab8 = 0;
  uStack_25ab4 = 0;
  uStack_25ab0 = 0;
  uStack_25aac = 0;
  uStack_25aa8 = 0;
  uStack_25aa4 = 0;
  uStack_25aa0 = 0;
  uStack_25a9c = 0;
  plVar19 = (longlong *)(**(code **)(**(longlong **)(this + 0x25ab0) + 0x28))();
  lVar20 = *plVar19;
  uStack_25550 = (undefined4)lVar20;
  uStack_2554c = (undefined4)((ulonglong)lVar20 >> 0x20);
  uStack_25564 = (**(code **)(**(longlong **)(this + 0x25ab0) + 0x18))();
  uStack_25568 = (**(code **)(**(longlong **)(this + 0x25ab0) + 0x10))();
  lVar23 = (**(code **)(**(longlong **)(this + 0x25ab0) + 0x28))();
  uStack_2555c = *(undefined4 *)(lVar23 + 0xc);
  uVar24 = (**(code **)(**(longlong **)(this + 0x25ab0) + 0xb8))
                     (*(longlong **)(this + 0x25ab0),"SharedMemName");
  uStack_25540 = (undefined4)uVar24;
  uStack_2553c = (undefined4)((ulonglong)uVar24 >> 0x20);
  if (lVar20 == 0) {
LAB_18001011e:
    if (0xf < CONCAT17(uStack_8e9,CONCAT25(uStack_8eb,CONCAT41(uStack_8ef,local_8f0)))) {
      operator_delete((void *)CONCAT71(uStack_907,local_908));
    }
    local_8f0 = 0xf;
    uStack_8ef = 0;
    uStack_8eb = 0;
    uStack_8e9 = 0;
    local_8f8 = 0;
    uStack_8f7 = 0;
    local_908 = (CMyAlgorithmManager)0x0;
    if ((LARGE_INTEGER *)LVar26.QuadPart != (LARGE_INTEGER *)0x0) {
      LeaveCriticalSection((LPCRITICAL_SECTION)LVar26);
    }
    return -0x1ffffafe;
  }
  dVar8 = FUN_18000c900();
  uVar13 = SUB84(dVar8,0);
  uVar36 = (undefined4)((ulonglong)dVar8 >> 0x20);
  if (((this[0x25c18] == (CMyAlgorithmManager)0x1) && (0 < *(int *)(this + 0x25c64))) &&
     (cStack_25b7f == '\0')) {
    dStack_25398 = FUN_18000c900();
    uStack_255a8._0_4_ = uStack_25568;
    uStack_255a8._4_4_ = uStack_25564;
    iStack_255a0 = iStack_25560;
    uStack_2559c = uStack_2555c;
    uStack_25598 = uStack_25558;
    uStack_25594 = uStack_25554;
    uStack_25590 = uStack_25550;
    uStack_2558c = uStack_2554c;
    uStack_25588 = uStack_25548;
    uStack_25584 = CONCAT44(uStack_25540,uStack_25544);
    uStack_2557c = CONCAT44(uStack_25538,uStack_2553c);
    uStack_25574 = CONCAT44(uStack_25530,uStack_25534);
    uStack_2556c = uStack_2552c;
    iVar11 = StitchImageOutput(this,param_2,&uStack_255a8,&uStack_25ad8);
    dStack_25390 = FUN_18000c900();
    if (iVar11 != 0) {
      cVar10 = HSlog_ShouldLog(4);
      if (cVar10 != '\0') {
        puVar15 = FUN_180001320();
        if (0xf < (ulonglong)puVar15[3]) {
          puVar15 = (undefined8 *)*puVar15;
        }
        LStack_25db8.s.LowPart = iVar11;
        pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x314);
        pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Output stitch image error, nRet = [%x]",puVar15,
                       *(undefined4 *)(this + 0x24938));
      }
      if (0xf < CONCAT17(uStack_8e9,CONCAT25(uStack_8eb,CONCAT41(uStack_8ef,local_8f0)))) {
        operator_delete((void *)CONCAT71(uStack_907,local_908));
      }
      local_8f0 = 0xf;
      uStack_8ef = 0;
      uStack_8eb = 0;
      uStack_8e9 = 0;
      local_8f8 = 0;
      uStack_8f7 = 0;
      local_908 = (CMyAlgorithmManager)0x0;
      FUN_18000c790(&LStack_25528);
      return iVar11;
    }
  }
  else {
    dStack_25388 = FUN_18000c900();
    SetImageOutput(this,param_2,(CAMERA_IMAGE_DATA *)&uStack_25568);
    dStack_25380 = FUN_18000c900();
  }
  if ((this[0x25a65] != (CMyAlgorithmManager)0x0) && (iStack_25560 == 0x2180014)) {
    if (this[0x25c18] == (CMyAlgorithmManager)0x0) {
      plVar19 = (longlong *)(**(code **)(**(longlong **)(this + 0x25ab8) + 0x28))();
      lVar20 = *plVar19;
      uStack_25550 = (undefined4)lVar20;
      uStack_2554c = (undefined4)((ulonglong)lVar20 >> 0x20);
      uStack_25564 = (**(code **)(**(longlong **)(this + 0x25ab8) + 0x18))();
      uStack_25568 = (**(code **)(**(longlong **)(this + 0x25ab8) + 0x10))();
      lVar23 = (**(code **)(**(longlong **)(this + 0x25ab8) + 0x28))();
      uStack_2555c = *(undefined4 *)(lVar23 + 0xc);
      iStack_25560 = 0x1080001;
      uVar24 = (**(code **)(**(longlong **)(this + 0x25ab8) + 0xb8))
                         (*(longlong **)(this + 0x25ab8),"SharedMemName");
      uStack_25540 = (undefined4)uVar24;
      uStack_2553c = (undefined4)((ulonglong)uVar24 >> 0x20);
      if (lVar20 == 0) {
        if (0xf < CONCAT17(uStack_8e9,CONCAT25(uStack_8eb,CONCAT41(uStack_8ef,local_8f0)))) {
          operator_delete((void *)CONCAT71(uStack_907,local_908));
        }
        local_8f0 = 0xf;
        uStack_8ef = 0;
        uStack_8eb = 0;
        uStack_8e9 = 0;
        local_8f8 = 0;
        uStack_8f7 = 0;
        local_908 = (CMyAlgorithmManager)0x0;
        FUN_18000c790(&LStack_25528);
        return -0x1ffffafe;
      }
      dStack_25368 = FUN_18000c900();
      SetImageOutputMono8(this,param_2,(CAMERA_IMAGE_DATA *)&uStack_25568);
      dStack_25360 = FUN_18000c900();
    }
    else {
      uStack_255a8._0_4_ = 0;
      uStack_255a8._4_4_ = 0;
      iStack_255a0 = 0;
      uStack_2559c = 0;
      uStack_25598 = 0;
      uStack_25594 = 0;
      uStack_25590 = 0;
      uStack_2558c = 0;
      uStack_25588 = 0;
      uStack_25584 = 0;
      uStack_2557c = 0;
      uStack_25574 = 0;
      uStack_2556c = 0;
      dStack_25378 = FUN_18000c900();
      iVar11 = ConvertRgbToMono8(this,(CAMERA_IMAGE_DATA *)&uStack_25ad8,
                                 (CAMERA_IMAGE_DATA *)&uStack_255a8);
      dStack_25370 = FUN_18000c900();
      if (iVar11 == 0) {
        SetImageOutputMono8(this,param_2,(CAMERA_IMAGE_DATA *)&uStack_255a8);
      }
    }
  }
  if ((ulonglong)((*(longlong *)(this + 0x25d58) - *(longlong *)(this + 0x25d50)) / 0x3a0) <
      (ulonglong)(longlong)*(int *)(this + 0x25d68)) {
    dStack_25358 = FUN_18000c900();
    memset(acStack_25948,0,0x3a0);
    dStack_25350 = FUN_18000c900();
    pCStack_25dc8 = &local_908;
    if (0xf < CONCAT17(uStack_8e9,CONCAT25(uStack_8eb,CONCAT41(uStack_8ef,local_8f0)))) {
      pCStack_25dc8 = (CMyAlgorithmManager *)CONCAT71(uStack_907,local_908);
    }
    _snprintf_s(acStack_25948,0x30c,0x30b,"%s");
    lVar20 = *(longlong *)(this + 0x25d58);
    lVar23 = *(longlong *)(this + 0x25d50);
    lVar17 = *(longlong *)(this + 0x10);
    lVar25 = (**(code **)(**(longlong **)(this + 0x25ab0) + 0x30))(*(longlong **)(this + 0x25ab0),0)
    ;
    pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,(int)((lVar20 - lVar23) / 0x3a0) + 100);
    pCStack_25dc8 = (CMyAlgorithmManager *)acStack_25610;
    iVar11 = (**(code **)(lVar17 + 8))
                       (this + 0x10,*(undefined4 *)(this + 0x24938),*(undefined4 *)(lVar25 + 0xc),
                        apvStack_25620);
    dStack_25348 = FUN_18000c900();
    if ((iVar11 != 0) || (apvStack_25620[0] == (void *)0x0)) {
      cVar10 = HSlog_ShouldLog(4);
      if (cVar10 != '\0') {
        puVar15 = FUN_180001320();
        if (0xf < (ulonglong)puVar15[3]) {
          puVar15 = (undefined8 *)*puVar15;
        }
        LStack_25db8.s.LowPart = iVar11;
        pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x354);
        pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] AllocateSharedMemory is error:[%x]",puVar15,
                       *(undefined4 *)(this + 0x24938));
      }
      if (0xf < CONCAT17(uStack_8e9,CONCAT25(uStack_8eb,CONCAT41(uStack_8ef,local_8f0)))) {
        operator_delete((void *)CONCAT71(uStack_907,local_908));
      }
      local_8f0 = 0xf;
      uStack_8ef = 0;
      uStack_8eb = 0;
      uStack_8e9 = 0;
      local_8f8 = 0;
      uStack_8f7 = 0;
      local_908 = (CMyAlgorithmManager)0x0;
      if ((LARGE_INTEGER *)LVar26.QuadPart != (LARGE_INTEGER *)0x0) {
        LeaveCriticalSection((LPCRITICAL_SECTION)LVar26);
      }
      return -0x1ffffffe;
    }
    puVar15 = (undefined8 *)
              (**(code **)(**(longlong **)(this + 0x25ab0) + 0x30))
                        (*(longlong **)(this + 0x25ab0),0);
    plVar19 = *(longlong **)(this + 0x25ab0);
    lVar20 = (**(code **)(*plVar19 + 0x30))(plVar19,0);
    uVar2 = *(uint *)(lVar20 + 0xc);
    lVar20 = (**(code **)(*plVar19 + 0x30))(plVar19,0);
    memcpy_s(apvStack_25620[0],(ulonglong)*(uint *)(lVar20 + 0xc),(void *)*puVar15,(ulonglong)uVar2)
    ;
    dStack_25340 = FUN_18000c900();
    uStack_25638 = (**(code **)(**(longlong **)(this + 0x25ab0) + 0x10))();
    uStack_25634 = (**(code **)(**(longlong **)(this + 0x25ab0) + 0x18))();
    lVar20 = (**(code **)(**(longlong **)(this + 0x25ab0) + 0x30))(*(longlong **)(this + 0x25ab0),0)
    ;
    uStack_2562c = *(undefined4 *)(lVar20 + 0xc);
    iVar11 = (**(code **)(**(longlong **)(this + 0x25ab0) + 0x20))();
    if (iVar11 == 1) {
      uStack_25630 = 0x1080001;
    }
    else {
      iVar11 = (**(code **)(**(longlong **)(this + 0x25ab0) + 0x20))();
      if (iVar11 == 0xc9) {
        uStack_25630 = 0x2180014;
      }
      else {
        iVar11 = (**(code **)(**(longlong **)(this + 0x25ab0) + 0x20))();
        if (iVar11 == 200) {
          uStack_25630 = 0x2180021;
        }
      }
    }
    dStack_25338 = FUN_18000c900();
    iVar11 = (**(code **)(**(longlong **)(this + 0x25ab0) + 0x20))();
    if (iVar11 == 0xc9) {
      dStack_25330 = FUN_18000c900();
      pCVar30 = &local_908;
      if (0xf < CONCAT17(uStack_8e9,CONCAT25(uStack_8eb,CONCAT41(uStack_8ef,local_8f0)))) {
        pCVar30 = (CMyAlgorithmManager *)CONCAT71(uStack_907,local_908);
      }
      (**(code **)(**(longlong **)(this + 0x25ab8) + 0x38))
                (*(longlong **)(this + 0x25ab8),pCVar30,0);
      dStack_25328 = FUN_18000c900();
      iVar11 = (**(code **)(**(longlong **)(this + 0x25ab8) + 0x20))();
      if ((iVar11 == 0xcb) ||
         (iVar11 = (**(code **)(**(longlong **)(this + 0x25ab8) + 0x20))(), iVar11 == 0xcd)) {
        (**(code **)(**(longlong **)(this + 0x25ab8) + 0x78))(*(longlong **)(this + 0x25ab8),0xc9);
        dStack_25320 = FUN_18000c900();
      }
      dStack_25318 = FUN_18000c900();
      (**(code **)(**(longlong **)(this + 0x25ab8) + 0x78))(*(longlong **)(this + 0x25ab8),1);
      dStack_25310 = FUN_18000c900();
      lVar20 = *(longlong *)(this + 0x25d58);
      lVar23 = *(longlong *)(this + 0x25d50);
      lVar17 = *(longlong *)(this + 0x10);
      lVar25 = (**(code **)(**(longlong **)(this + 0x25ab8) + 0x30))
                         (*(longlong **)(this + 0x25ab8),0);
      pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,(int)((lVar20 - lVar23) / 0x3a0) + 200);
      pCStack_25dc8 = (CMyAlgorithmManager *)acStack_255d0;
      iVar11 = (**(code **)(lVar17 + 8))
                         (this + 0x10,*(undefined4 *)(this + 0x24938),*(undefined4 *)(lVar25 + 0xc),
                          apvStack_255e0);
      dStack_25308 = FUN_18000c900();
      if ((iVar11 != 0) || (apvStack_255e0[0] == (void *)0x0)) {
        cVar10 = HSlog_ShouldLog(4);
        if (cVar10 != '\0') {
          puVar15 = FUN_180001320();
          if (0xf < (ulonglong)puVar15[3]) {
            puVar15 = (undefined8 *)*puVar15;
          }
          LStack_25db8.s.LowPart = iVar11;
          pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,899);
          pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
          HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] AllocateSharedMemory is error:[%x]",puVar15,
                         *(undefined4 *)(this + 0x24938));
        }
        if (0xf < CONCAT17(uStack_8e9,CONCAT25(uStack_8eb,CONCAT41(uStack_8ef,local_8f0)))) {
          operator_delete((void *)CONCAT71(uStack_907,local_908));
        }
        local_8f0 = 0xf;
        uStack_8ef = 0;
        uStack_8eb = 0;
        uStack_8e9 = 0;
        local_8f8 = 0;
        uStack_8f7 = 0;
        local_908 = (CMyAlgorithmManager)0x0;
        FUN_18000c790(&LStack_25528);
        return -0x1ffffffe;
      }
      puVar15 = (undefined8 *)
                (**(code **)(**(longlong **)(this + 0x25ab8) + 0x30))
                          (*(longlong **)(this + 0x25ab8),0);
      plVar19 = *(longlong **)(this + 0x25ab8);
      lVar20 = (**(code **)(*plVar19 + 0x30))(plVar19,0);
      uVar2 = *(uint *)(lVar20 + 0xc);
      lVar20 = (**(code **)(*plVar19 + 0x30))(plVar19,0);
      memcpy_s(apvStack_255e0[0],(ulonglong)*(uint *)(lVar20 + 0xc),(void *)*puVar15,
               (ulonglong)uVar2);
      dStack_25300 = FUN_18000c900();
      uStack_255f8 = (**(code **)(**(longlong **)(this + 0x25ab8) + 0x10))();
      uStack_255f4 = (**(code **)(**(longlong **)(this + 0x25ab8) + 0x18))();
      lVar20 = (**(code **)(**(longlong **)(this + 0x25ab8) + 0x30))
                         (*(longlong **)(this + 0x25ab8),0);
      uStack_255ec = *(undefined4 *)(lVar20 + 0xc);
      uStack_255f0 = 0x1080001;
    }
    FUN_1800243b0((ulonglong *)(this + 0x25d50),(undefined8 *)acStack_25948);
  }
  DVar14 = LStack_25458.s.LowPart;
  LVar42 = LStack_25458.s.HighPart;
  uVar43 = SUB84(dStack_25450,0);
  uVar44 = (undefined4)((ulonglong)dStack_25450 >> 0x20);
  uVar40 = SUB84(dStack_25448,0);
  uVar41 = (undefined4)((ulonglong)dStack_25448 >> 0x20);
  uVar37 = SUB84(pCStack_25440,0);
  uVar38 = (undefined4)((ulonglong)pCStack_25440 >> 0x20);
  dVar8 = dStack_25438;
LAB_180011651:
  LVar27 = (LARGE_INTEGER)FUN_18000c900();
  LStack_25b50 = LVar27;
  cVar10 = HSlog_ShouldLog(1);
  if (cVar10 != '\0') {
    puVar15 = FUN_180001320();
    if (0xf < (ulonglong)puVar15[3]) {
      puVar15 = (undefined8 *)*puVar15;
    }
    LStack_25ba8 = (LARGE_INTEGER)((double)LVar27 - dStack_25300);
    LStack_25bb0 = (LARGE_INTEGER)(dStack_25300 - dStack_25308);
    LStack_25bb8 = (LARGE_INTEGER)(dStack_25308 - dStack_25310);
    LStack_25bc0 = (LARGE_INTEGER)(dStack_25310 - dStack_25318);
    LStack_25bc8 = (LARGE_INTEGER)(dStack_25318 - dStack_25320);
    LStack_25bd0 = (LARGE_INTEGER)(dStack_25320 - dStack_25328);
    LStack_25bd8 = (LARGE_INTEGER)(dStack_25328 - dStack_25330);
    LStack_25be0 = (LARGE_INTEGER)(dStack_25330 - dStack_25338);
    LStack_25be8 = (LARGE_INTEGER)(dStack_25338 - dStack_25340);
    LStack_25bf0 = (LARGE_INTEGER)(dStack_25340 - dStack_25348);
    LStack_25bf8 = (LARGE_INTEGER)(dStack_25348 - dStack_25350);
    dStack_25c00 = dStack_25350 - dStack_25358;
    dStack_25c08 = dStack_25358 - dStack_25360;
    dStack_25c10 = dStack_25360 - dStack_25368;
    dStack_25c18 = dStack_25368 - dStack_25370;
    dStack_25c20 = dStack_25370 - dStack_25378;
    dStack_25c28 = dStack_25378 - dStack_25380;
    dStack_25c30 = dStack_25380 - dStack_25388;
    dStack_25c38 = dStack_25388 - dStack_25390;
    dStack_25c40 = dStack_25390 - dStack_25398;
    dStack_25c48 = dStack_25398 - (double)CONCAT44(uVar36,uVar13);
    dStack_25c50 = (double)CONCAT44(uVar36,uVar13) - dVar9;
    dStack_25c58 = dVar9 - dStack_253b0;
    dStack_25c60 = dStack_253b0 - dStack_253b8;
    dStack_25c68 = dStack_253b8 - dStack_253c0;
    dStack_25c70 = dStack_253c0 - dStack_253c8;
    dStack_25c78 = dStack_253c8 - dStack_253d0;
    dStack_25c80 = dStack_253d0 - dStack_253d8;
    dStack_25c88 = dStack_253d8 - dStack_253e0;
    dStack_25c90 = dStack_253e0 - dStack_253e8;
    dStack_25c98 = dStack_253e8 - dStack_253f0;
    dStack_25ca0 = dStack_253f0 - dStack_253f8;
    dStack_25ca8 = dStack_253f8 - dStack_25400;
    dStack_25cb0 = dStack_25400 - dStack_25408;
    dStack_25cb8 = dStack_25408 - dStack_25410;
    dStack_25cc0 = dStack_25410 - dStack_25418;
    dStack_25cc8 = dStack_25418 - dStack_25420;
    dStack_25cd0 = dStack_25420 - dStack_25428;
    dStack_25cd8 = dStack_25428 - dStack_25430;
    dStack_25ce0 = dStack_25430 - dVar8;
    dStack_25ce8 = dVar8 - (double)CONCAT44(uVar38,uVar37);
    pCStack_25cf0 =
         (CMyAlgorithmManager *)((double)CONCAT44(uVar38,uVar37) - (double)CONCAT44(uVar41,uVar40));
    dStack_25cf8 = (double)CONCAT44(uVar41,uVar40) - (double)CONCAT44(uVar44,uVar43);
    dStack_25d00 = (double)CONCAT44(uVar44,uVar43) - (double)CONCAT44(LVar42,DVar14);
    LStack_25d08 = (LARGE_INTEGER)((double)CONCAT44(LVar42,DVar14) - dStack_25460);
    dStack_25d10 = dStack_25460 - dStack_25468;
    dStack_25d18 = dStack_25468 - dStack_25470;
    dStack_25d20 = dStack_25470 - dStack_25478;
    dStack_25d28 = dStack_25478 - dStack_25480;
    dStack_25d30 = dStack_25480 - dStack_25488;
    LStack_25d38 = (LARGE_INTEGER)(dStack_25488 - dStack_25490);
    LStack_25d40 = (LARGE_INTEGER)(dStack_25490 - dStack_25498);
    LStack_25d48 = (LARGE_INTEGER)(dStack_25498 - dStack_254a0);
    dStack_25d50 = dStack_254a0 - dStack_254a8;
    dStack_25d58 = dStack_254a8 - dStack_254b0;
    dStack_25d60 = dStack_254b0 - dStack_254b8;
    dStack_25d68 = dStack_254b8 - dStack_254c0;
    dStack_25d70 = dStack_254c0 - dStack_254c8;
    dStack_25d78 = dStack_254c8 - dStack_254d0;
    dStack_25d80 = dStack_254d0 - dStack_254d8;
    dStack_25d88 = dStack_254d8 - dStack_254e0;
    dStack_25d90 = dStack_254e0 - dStack_254e8;
    LStack_25d98 = (LARGE_INTEGER)(dStack_254e8 - dStack_254f0);
    LStack_25da0 = (LARGE_INTEGER)(dStack_254f0 - dStack_254f8);
    LStack_25da8 = (LARGE_INTEGER)(dStack_254f8 - dStack_25500);
    dStack_25db0 = dStack_25500 - uStack_25508;
    LStack_25db8.s = (_struct_19)(LStack_25b50.s - uStack_25508);
    pcStack_25dc0 = (char *)CONCAT44(pcStack_25dc0._4_4_,0x3d5);
    pCStack_25dc8 = (CMyAlgorithmManager *)0x18002eda8;
    LStack_25b98 = LStack_25ba8;
    LStack_25b90 = LStack_25bb0;
    dStack_25b88 = dStack_25cf8;
    LStack_25b78 = LStack_25be8;
    pCStack_25b70 = pCStack_25cf0;
    LStack_25b68 = LStack_25bf0;
    uStack_25b60 = dStack_25d00;
    LStack_25b58 = LStack_25be0;
    LStack_25b50 = LStack_25db8;
    LStack_25b48 = LStack_25d08;
    dStack_25b38 = dStack_25c08;
    LStack_25b30 = LStack_25bf8;
    LStack_25b28 = LStack_25bd8;
    LStack_25b10 = LStack_25bb8;
    dStack_25b08 = dStack_25c00;
    LStack_25b00 = LStack_25bc0;
    LStack_25af8 = LStack_25bc8;
    LStack_25af0 = LStack_25d40;
    aLStack_25a80[0] = LStack_25bd0;
    dStack_25a60 = dStack_25c60;
    dStack_25a58 = dStack_25cd8;
    dStack_25a50 = dStack_25c28;
    dStack_25a48 = dStack_25ce0;
    dStack_25a40 = dStack_25c38;
    dStack_25a38 = dStack_25ce8;
    dStack_25a30 = dStack_25c48;
    dStack_25a28 = dStack_25d10;
    dStack_25a20 = dStack_25c58;
    dStack_25a18 = dStack_25d18;
    dStack_25a10 = dStack_25c68;
    dStack_25a08 = dStack_25d20;
    dStack_25a00 = dStack_25c78;
    dStack_259f8 = dStack_25d28;
    dStack_259f0 = dStack_25c88;
    dStack_259e8 = dStack_25d30;
    dStack_259e0 = dStack_25c98;
    dStack_259d8 = dStack_25c70;
    dStack_259c8 = dStack_25c20;
    dStack_259c0 = dStack_25cb0;
    dStack_259b8 = dStack_25cc0;
    dStack_259b0 = dStack_25c80;
    dStack_259a8 = dStack_25cd0;
    dStack_259a0 = dStack_25c90;
    dStack_25998 = dStack_25c40;
    dStack_25990 = dStack_25ca0;
    dStack_25988 = dStack_25cb8;
    dStack_25980 = dStack_25ca8;
    dStack_25978 = dStack_25c30;
    dStack_25970 = dStack_25c10;
    dStack_25968 = dStack_25cc8;
    dStack_25960 = dStack_25c18;
    dStack_25958 = dStack_25c50;
    LStack_25528 = LStack_25d38;
    HSlog_LogPrint(1,
                   "[%s] [ModuId:%d] [%s@%d] [hftest] ProcessLocal %f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f,%f"
                   ,puVar15,*(undefined4 *)(this + 0x24938));
  }
  dVar9 = FUN_18000c900();
  dVar9 = dVar9 - (double)p_Stack_25a70;
  *(float *)(this + 0x2493c) = (float)dVar9;
  memset(auStack_25044,0,0x2ac);
  fStack_25048 = (float)dVar9;
  VM_M_SetModuleRuntimeInfo(*(undefined8 *)(this + 8),&fStack_25048);
  *(uint *)(this + 0x3a4) = uStack_25568;
  *(undefined4 *)(this + 0x3a8) = uStack_25564;
  *(int *)(this + 0x3b0) = *(int *)(this + 0x3b0) + 1;
  iVar11 = VM_M_SetInt(param_2,"SNCode",0,*(undefined4 *)(this + 0x3b0));
  if (0xf < CONCAT17(uStack_8e9,CONCAT25(uStack_8eb,CONCAT41(uStack_8ef,local_8f0)))) {
    operator_delete((void *)CONCAT71(uStack_907,local_908));
  }
  local_8f0 = 0xf;
  uStack_8ef = 0;
  uStack_8eb = 0;
  uStack_8e9 = 0;
  local_8f8 = 0;
  uStack_8f7 = 0;
  local_908 = (CMyAlgorithmManager)0x0;
  param_1 = pvStack_25b18;
  if ((LARGE_INTEGER *)LVar26.QuadPart != (LARGE_INTEGER *)0x0) {
    LeaveCriticalSection((LPCRITICAL_SECTION)LVar26);
    param_1 = pvStack_25b18;
  }
LAB_1800120dc:
  OutputExtra(this,param_1,param_2);
  if (iVar11 == 0) {
    VM_M_SetInt(param_2,"ModuStatus",0,1);
  }
  return iVar11;
}

