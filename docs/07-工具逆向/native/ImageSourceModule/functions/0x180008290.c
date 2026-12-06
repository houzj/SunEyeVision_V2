// rea decompile_all
// name: FUN_180008290
// address: 0x180008290
// body: available
// range: 0x180008290-0x1800083fc inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


DWORD FUN_180008290(undefined8 param_1,undefined4 param_2,undefined8 *param_3)

{
  char cVar1;
  BOOL BVar2;
  DWORD DVar3;
  DWORD DVar4;
  undefined8 *puVar5;
  
  if (param_3 == (undefined8 *)0x0) {
    return 0xe0000001;
  }
  DVar4 = 0;
  if (*(int *)(param_3 + 2) == 0) {
    return 0xe0000001;
  }
  DVar3 = 0;
  if ((LPCVOID)*param_3 != (LPCVOID)0x0) {
    BVar2 = UnmapViewOfFile((LPCVOID)*param_3);
    DVar3 = 0;
    if (BVar2 == 0) {
      DVar3 = GetLastError();
    }
    if (DVar3 != 0) {
      cVar1 = HSlog_ShouldLog(4);
      if (cVar1 != '\0') {
        puVar5 = FUN_180001320();
        if (0xf < (ulonglong)puVar5[3]) {
          puVar5 = (undefined8 *)*puVar5;
        }
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Unmap view of file failed, name=%s, sys error=%d"
                       ,puVar5,param_2,"CModuleSharedMemoryBase::CloseMapping",0x155,
                       (longlong)param_3 + 0x14,DVar3);
      }
    }
  }
  if ((HANDLE)param_3[1] != (HANDLE)0x0) {
    BVar2 = CloseHandle((HANDLE)param_3[1]);
    if (BVar2 == 0) {
      DVar4 = GetLastError();
    }
    if (DVar4 != 0) {
      cVar1 = HSlog_ShouldLog(4);
      if (cVar1 != '\0') {
        puVar5 = FUN_180001320();
        if (0xf < (ulonglong)puVar5[3]) {
          puVar5 = (undefined8 *)*puVar5;
        }
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Close file mapping failed, name=%s, sys error=%d"
                       ,puVar5,param_2,"CModuleSharedMemoryBase::CloseMapping",0x15d,
                       (longlong)param_3 + 0x14,DVar4);
      }
    }
  }
  param_3[1] = 0;
  if (DVar4 == 0) {
    DVar4 = DVar3;
  }
  *param_3 = 0;
  *(undefined4 *)(param_3 + 2) = 0;
  return DVar4;
}

