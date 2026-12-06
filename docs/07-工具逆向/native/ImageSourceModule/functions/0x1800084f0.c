// rea decompile_all
// name: FUN_1800084f0
// address: 0x1800084f0
// body: available
// range: 0x1800084f0-0x180008630 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


int FUN_1800084f0(longlong param_1,char *param_2)

{
  char cVar1;
  int iVar2;
  DWORD DVar3;
  int iVar4;
  undefined8 *puVar5;
  char *in_stack_ffffffffffffffa8;
  undefined8 in_stack_ffffffffffffffb8;
  char *pcVar6;
  undefined4 uVar7;
  
  uVar7 = (undefined4)((ulonglong)in_stack_ffffffffffffffb8 >> 0x20);
  iVar4 = 0;
  if (param_2 == (char *)0x0) {
    iVar4 = -0x1fffffff;
  }
  else {
    iVar2 = sscanf_s(param_2,"{%d-%d-*}");
    if (iVar2 != 2) {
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
        in_stack_ffffffffffffffa8 = "CModuleSharedMemoryBase::ParseSharedName";
        pcVar6 = param_2;
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] %s parse fail",puVar5,0xffffffff,
                       "CModuleSharedMemoryBase::ParseSharedName",0x17c,param_2);
        uVar7 = (undefined4)((ulonglong)pcVar6 >> 0x20);
      }
      iVar4 = -0x1fffffe8;
    }
    if (iVar4 == 0) {
      iVar2 = FUN_180008640(param_1,0);
      DVar3 = GetCurrentProcessId();
      _snprintf_s(param_2,0x3f,0xffffffffffffffff,"{%d-%d-%d-%s-%d}",
                  (ulonglong)in_stack_ffffffffffffffa8 & 0xffffffff00000000,0,CONCAT44(uVar7,DVar3),
                  param_1 + 0xc,iVar2);
    }
  }
  return iVar4;
}

