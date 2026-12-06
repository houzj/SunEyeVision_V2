// rea decompile_all
// name: FUN_180007c80
// address: 0x180007c80
// body: available
// range: 0x180007c80-0x180007e0d inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_180007c80(longlong param_1,char *param_2)

{
  char cVar1;
  int iVar2;
  undefined8 *puVar3;
  undefined8 in_stack_ffffffffffffffd8;
  uint uVar4;
  undefined8 uVar5;
  
  uVar4 = (uint)((ulonglong)in_stack_ffffffffffffffd8 >> 0x20);
  uVar5 = 0xfffffffffffffffe;
  if (param_2 != (char *)0x0) {
    iVar2 = sscanf_s(param_2,"%d");
    if (iVar2 != 0) {
      if (*(int *)(param_1 + 8) < 0) {
        *(undefined4 *)(param_1 + 8) = 0;
        cVar1 = HSlog_ShouldLog();
        if (cVar1 != '\0') {
          puVar3 = FUN_180001320();
          if (0xf < (ulonglong)puVar3[3]) {
            puVar3 = (undefined8 *)*puVar3;
          }
          HSlog_LogPrint(3,"[%s] [ModuId:%d] [%s@%d] Set node num [%d]",puVar3,0xffffffff,
                         "CModuleSharedMemoryBase::SetNodeNum",0xee,(ulonglong)uVar4 << 0x20);
        }
      }
      else {
        cVar1 = HSlog_ShouldLog(3);
        if (cVar1 != '\0') {
          puVar3 = FUN_180001320();
          if (0xf < (ulonglong)puVar3[3]) {
            puVar3 = (undefined8 *)*puVar3;
          }
          HSlog_LogPrint(3,
                         "[%s] [ModuId:%d] [%s@%d] The current num of nodes [%d] exceeds the set num [%d]"
                         ,puVar3,0xffffffff,"CModuleSharedMemoryBase::SetNodeNum",0xf2,
                         CONCAT44(uVar4,*(undefined4 *)(param_1 + 8)),0,uVar5);
        }
      }
      return 0;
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
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Parse node num fail ,data[%s]",puVar3,0xffffffff,
                     "CModuleSharedMemoryBase::SetNodeNum",0xe7,param_2);
    }
  }
  return 0xe0000001;
}

