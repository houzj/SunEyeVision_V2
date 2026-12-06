// rea decompile_all
// name: CMyAlgorithmManager::Init
// address: 0x180012170
// body: available
// range: 0x180012170-0x18001246b inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __chkstk replaced with injection: alloca_probe */
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* public: virtual int __cdecl CMyAlgorithmManager::Init(void) __ptr64 */

int __thiscall CMyAlgorithmManager::Init(CMyAlgorithmManager *this)

{
  char cVar1;
  int iVar2;
  undefined8 *puVar3;
  int iVar4;
  longlong lVar5;
  undefined4 uStack_58748;
  undefined1 auStack_58744 [652];
  int iStack_584b8;
  undefined1 auStack_584b4 [261];
  char acStack_583af [361367];
  
                    /* 0x12170  25  ?Init@CMyAlgorithmManager@@UEAAHXZ */
  iVar2 = VM_M_GetModuleId(*(undefined8 *)(this + 8));
  if (iVar2 == 0) {
    iVar4 = 0;
    uStack_58748 = 0;
    memset(auStack_58744,0,0x284);
    VM_M_GetModuleNodeInfo(*(undefined4 *)(this + 0x24938),&uStack_58748);
    *(undefined4 *)(this + 0x259b0) = uStack_58748;
    iVar2 = VM_M_GetCreateModuleCause(*(undefined8 *)(this + 8));
    if ((iVar2 != 0) && (cVar1 = HSlog_ShouldLog(4), cVar1 != '\0')) {
      if ((DAT_18003cf00 & 1) == 0) {
        DAT_18003cf00 = DAT_18003cf00 | 1;
        FUN_180001360();
        atexit(FUN_18002cbc0);
      }
      puVar3 = &DAT_18003cee0;
      if (0xf < DAT_18003cef8) {
        puVar3 = DAT_18003cee0;
      }
      HSlog_LogPrint(4,&DAT_18002f5c0,puVar3);
    }
    iStack_584b8 = 0;
    memset(auStack_584b4,0,0x58480);
    iVar2 = VM_M_GetDefaultConfigByFile
                      (*(undefined8 *)(this + 8),"ImageSourceModuleAlgorithm.xml",&iStack_584b8);
    if ((iVar2 == 0) && (0 < iStack_584b8)) {
      do {
        lVar5 = -1;
        do {
          lVar5 = lVar5 + 1;
        } while (acStack_583af[lVar5 + (longlong)iVar4 * 0x584 + -1] != '\0');
        (**(code **)(*(longlong *)this + 0x18))(this,auStack_584b4 + (longlong)iVar4 * 0x584);
        iVar4 = iVar4 + 1;
      } while (iVar4 < iStack_584b8);
    }
    SetImageBuffNum(this,(IMvdImage **)(this + 0x25aa8));
    SetImageBuffNum(this,(IMvdImage **)(this + 0x25ab0));
    SetImageBuffNum(this,(IMvdImage **)(this + 0x25ab8));
    cVar1 = HSlog_ShouldLog(1);
    if (cVar1 != '\0') {
      if ((DAT_18003cf00 & 1) == 0) {
        DAT_18003cf00 = DAT_18003cf00 | 1;
        FUN_180001360();
        atexit(FUN_18002cbc0);
      }
      puVar3 = &DAT_18003cee0;
      if (0xf < DAT_18003cef8) {
        puVar3 = DAT_18003cee0;
      }
      HSlog_LogPrint(1,"[%s] [ModuId:%d] [%s@%d] Init250805d",puVar3,*(undefined4 *)(this + 0x24938)
                    );
    }
    cVar1 = HSlog_ShouldLog(4);
    if (cVar1 != '\0') {
      if ((DAT_18003cf00 & 1) == 0) {
        DAT_18003cf00 = DAT_18003cf00 | 1;
        FUN_180001360();
        atexit(FUN_18002cbc0);
      }
      puVar3 = &DAT_18003cee0;
      if (0xf < DAT_18003cef8) {
        puVar3 = DAT_18003cee0;
      }
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Init250805",puVar3,*(undefined4 *)(this + 0x24938))
      ;
    }
    iVar2 = 0;
  }
  return iVar2;
}

