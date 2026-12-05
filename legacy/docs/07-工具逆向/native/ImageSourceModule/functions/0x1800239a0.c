// rea decompile_all
// name: CreateModule
// address: 0x1800239a0
// body: available
// range: 0x1800239a0-0x180023b11 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


longlong * CreateModule(longlong param_1)

{
  char cVar1;
  int iVar2;
  CMyAlgorithmManager *this;
  longlong *plVar3;
  undefined8 *puVar4;
  
                    /* 0x239a0  50  CreateModule */
  this = (CMyAlgorithmManager *)FUN_180029140(0x25d70);
  if (this != (CMyAlgorithmManager *)0x0) {
    plVar3 = (longlong *)CMyAlgorithmManager::CMyAlgorithmManager(this);
    if (plVar3 != (longlong *)0x0) {
      plVar3[1] = param_1;
      iVar2 = (**(code **)(*plVar3 + 0x38))(plVar3);
      if (iVar2 == 0) {
        cVar1 = HSlog_ShouldLog(1);
        if (cVar1 != '\0') {
          if ((DAT_18003cf00 & 1) == 0) {
            DAT_18003cf00 = DAT_18003cf00 | 1;
            FUN_180001360();
            atexit(FUN_18002cbc0);
          }
          puVar4 = &DAT_18003cee0;
          if (0xf < DAT_18003cef8) {
            puVar4 = DAT_18003cee0;
          }
          HSlog_LogPrint(1,
                         "[%s] [ModuId:%d] [%s@%d] CameraModuleDebug:VM_M_SetNotifyEventCallback start"
                         ,puVar4,0xffffffff,"CreateModule",0x1833);
        }
        VM_M_SetNotifyEventCallback(param_1,&LAB_180023980,plVar3);
        cVar1 = HSlog_ShouldLog(1);
        if (cVar1 != '\0') {
          if ((DAT_18003cf00 & 1) == 0) {
            DAT_18003cf00 = DAT_18003cf00 | 1;
            FUN_180001360();
            atexit(FUN_18002cbc0);
          }
          puVar4 = &DAT_18003cee0;
          if (0xf < DAT_18003cef8) {
            puVar4 = DAT_18003cee0;
          }
          HSlog_LogPrint(1,
                         "[%s] [ModuId:%d] [%s@%d] CameraModuleDebug:VM_M_SetNotifyEventCallback end"
                         ,puVar4,0xffffffff,"CreateModule",0x1835);
        }
        return plVar3;
      }
      (**(code **)*plVar3)(plVar3,1);
    }
  }
  return (longlong *)0x0;
}

