// rea decompile_all
// name: FUN_180007e10
// address: 0x180007e10
// body: available
// range: 0x180007e10-0x180007f23 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8
FUN_180007e10(longlong param_1,undefined8 *param_2,undefined4 *param_3,undefined8 param_4)

{
  uint uVar1;
  char cVar2;
  int iVar3;
  longlong lVar4;
  char *pcVar5;
  undefined8 *puVar6;
  uint local_res10 [2];
  undefined8 uVar7;
  
  uVar7 = 0xfffffffffffffffe;
  if (param_2 == (undefined8 *)0x0) {
    uVar7 = 0xe0000001;
  }
  else {
    local_res10[0] = 0;
    iVar3 = VM_M_GetBufferNodeNum(local_res10);
    lVar4 = -1;
    if (iVar3 != 0) {
      cVar2 = HSlog_ShouldLog(4);
      if (cVar2 != '\0') {
        if ((DAT_18003cf00 & 1) == 0) {
          DAT_18003cf00 = DAT_18003cf00 | 1;
          FUN_180001360();
          atexit(FUN_18002cbc0);
        }
        puVar6 = &DAT_18003cee0;
        if (0xf < DAT_18003cef8) {
          puVar6 = DAT_18003cee0;
        }
        param_4 = 0xffffffff;
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Get global node num fail",puVar6,0xffffffff,
                       "CModuleSharedMemoryBase::GetNodeNum",0x102,uVar7);
      }
    }
    uVar1 = *(uint *)(param_1 + 8);
    if ((int)*(uint *)(param_1 + 8) < (int)local_res10[0]) {
      uVar1 = local_res10[0];
    }
    pcVar5 = (char *)(param_1 + 0x4c);
    FUN_1800098f0(pcVar5,"%d",(ulonglong)uVar1,param_4);
    *param_2 = pcVar5;
    if (param_3 != (undefined4 *)0x0) {
      do {
        lVar4 = lVar4 + 1;
      } while (pcVar5[lVar4] != '\0');
      *param_3 = (int)lVar4;
    }
    uVar7 = 0;
  }
  return uVar7;
}

