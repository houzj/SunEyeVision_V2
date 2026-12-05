// rea decompile_all
// name: CMyAlgorithmManager::MonitoringSubFolderInit
// address: 0x18000d480
// body: available
// range: 0x18000d480-0x18000d609 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: int __cdecl CMyAlgorithmManager::MonitoringSubFolderInit(void) __ptr64 */

int __thiscall CMyAlgorithmManager::MonitoringSubFolderInit(CMyAlgorithmManager *this)

{
  char cVar1;
  int iVar2;
  HANDLE pvVar3;
  uintptr_t uVar4;
  undefined8 *puVar5;
  undefined8 in_stack_ffffffffffffffe0;
  undefined4 uVar6;
  undefined8 uVar7;
  
                    /* 0xd480  29  ?MonitoringSubFolderInit@CMyAlgorithmManager@@QEAAHXZ */
  uVar6 = (undefined4)((ulonglong)in_stack_ffffffffffffffe0 >> 0x20);
  uVar7 = 0xfffffffffffffffe;
  *(undefined4 *)(this + 0x25c98) = 0x10100;
  FUN_180001aa0((ulonglong *)(this + 0x25ca0),&DAT_18002d7f2,0);
  *(undefined4 *)(this + 0x25cc0) = 0;
  this[0x25cc4] = (CMyAlgorithmManager)0x0;
  *(undefined8 *)(this + 0x25cf8) = 0xffffffffffffffff;
  pvVar3 = CreateIoCompletionPort((HANDLE)0xffffffffffffffff,(HANDLE)0x0,0,0);
  *(HANDLE *)(this + 0x25cf8) = pvVar3;
  if (pvVar3 == (HANDLE)0x0) {
    cVar1 = HSlog_ShouldLog(4);
    if (cVar1 != '\0') {
      if ((DAT_18003cf00 & 1) == 0) {
        DAT_18003cf00 = DAT_18003cf00 | 1;
        FUN_180001360();
        atexit(FUN_18002cbc0);
      }
      puVar5 = &DAT_18003cee0;
      if (0xf < DAT_18003cef8) {
        puVar5 = DAT_18003cee0;
      }
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] ImageSourceModule Create IO Completion Port Fail",
                     puVar5,*(undefined4 *)(this + 0x24938),
                     "CMyAlgorithmManager::MonitoringSubFolderInit",CONCAT44(uVar6,0xe5),uVar7);
    }
    iVar2 = -0x1ffffffe;
  }
  else {
    if (*(longlong *)(this + 0x25cf0) == 0) {
      uVar4 = _beginthreadex((void *)0x0,0,FUN_18000ca10,this,0,(uint *)0x0);
      *(uintptr_t *)(this + 0x25cf0) = uVar4;
      if (uVar4 == 0) {
        cVar1 = HSlog_ShouldLog(4);
        if (cVar1 != '\0') {
          puVar5 = FUN_180001320();
          if (0xf < (ulonglong)puVar5[3]) {
            puVar5 = (undefined8 *)*puVar5;
          }
          HSlog_LogPrint(4,
                         "[%s] [ModuId:%d] [%s@%d] ImageSourceModule Create MonitoringSubFolder thread failed"
                         ,puVar5,*(undefined4 *)(this + 0x24938),
                         "CMyAlgorithmManager::MonitoringSubFolderInit",0xf0);
        }
        return -0x1fffffea;
      }
    }
    iVar2 = 0;
  }
  return iVar2;
}

