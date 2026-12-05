// rea decompile_all
// name: FUN_180036e80
// address: 0x180036e80
// body: available
// range: 0x180036e80-0x180036fef inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined4 FUN_180036e80(longlong param_1,undefined8 param_2,undefined4 param_3,undefined4 param_4)

{
  int *piVar1;
  LPCRITICAL_SECTION lpCriticalSection;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined8 in_stack_ffffffffffffff98;
  undefined4 uVar5;
  undefined8 local_38;
  undefined8 local_30;
  undefined2 local_28;
  undefined2 local_26;
  undefined4 local_24;
  
  uVar5 = (undefined4)((ulonglong)in_stack_ffffffffffffff98 >> 0x20);
  LOCK();
  piVar1 = (int *)(param_1 + 0x200);
  iVar3 = *piVar1;
  *piVar1 = *piVar1;
  UNLOCK();
  if (iVar3 == 2) {
    lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x208);
    local_38 = 0x686b726d;
    local_30 = 0;
    local_24 = 0;
    local_28 = 10;
    if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(lpCriticalSection);
    }
    local_26 = *(undefined2 *)(param_1 + 0x238);
    iVar3 = FUN_180032870(param_1,&local_38,param_2,param_3,*(undefined8 *)(param_1 + 0x230),param_4
                         );
    if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
      LeaveCriticalSection(lpCriticalSection);
    }
    uVar5 = 0;
    if (iVar3 != 0) {
      uVar5 = 8;
    }
    *(undefined4 *)(param_1 + 0x23c) = 0;
    LOCK();
    *(undefined4 *)(param_1 + 0x200) = 1;
    UNLOCK();
  }
  else {
    if (*(uint *)(param_1 + 0x23c) == (*(uint *)(param_1 + 0x23c) / 0x32) * 0x32) {
      cVar2 = FUN_180002bf0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_180002910();
        FUN_180002af0(uVar4,4,
                      "[%s@%d] current run status is [%d],this[%p],socket[%d],listen socket[%d]",
                      "CMQCommResponse::SendData",CONCAT44(uVar5,0x33),iVar3,param_1,
                      *(undefined8 *)(param_1 + 0x230),*(undefined8 *)(param_1 + 0x18));
      }
    }
    *(int *)(param_1 + 0x23c) = *(int *)(param_1 + 0x23c) + 1;
    uVar5 = 0xb;
  }
  return uVar5;
}

