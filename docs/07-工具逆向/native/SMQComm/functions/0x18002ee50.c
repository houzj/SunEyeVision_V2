// rea decompile_all
// name: FUN_18002ee50
// address: 0x18002ee50
// body: available
// range: 0x18002ee50-0x18002ef94 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_18002ee50(longlong param_1,int param_2)

{
  LPCRITICAL_SECTION lpCriticalSection;
  undefined8 *puVar1;
  longlong lVar2;
  char cVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  ulonglong uVar7;
  undefined8 in_stack_ffffffffffffffd0;
  undefined4 uVar8;
  undefined8 *local_28 [2];
  
  uVar8 = (undefined4)((ulonglong)in_stack_ffffffffffffffd0 >> 0x20);
  uVar7 = (ulonglong)param_2;
  cVar3 = FUN_180002bf0(0);
  if (cVar3 != '\0') {
    uVar4 = FUN_180002910();
    FUN_180002af0(uVar4,0,"[%s@%d] want Push Data to Pool,nThreadID[%d]",
                  "CMQCommBase::ReleaseRecvMem",0x1c2,CONCAT44(uVar8,param_2));
  }
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0xa8);
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  puVar1 = *(undefined8 **)(param_1 + 0xd0);
  cVar3 = *(char *)((longlong)puVar1[1] + 0x19);
  local_28[0] = puVar1;
  puVar6 = (undefined8 *)puVar1[1];
  while (cVar3 == '\0') {
    if ((ulonglong)puVar6[4] < uVar7) {
      puVar5 = (undefined8 *)puVar6[2];
      puVar6 = local_28[0];
    }
    else {
      puVar5 = (undefined8 *)*puVar6;
    }
    local_28[0] = puVar6;
    puVar6 = puVar5;
    cVar3 = *(char *)((longlong)puVar5 + 0x19);
  }
  if ((local_28[0] == puVar1) || (uVar7 < (ulonglong)local_28[0][4])) {
    local_28[0] = puVar1;
  }
  puVar6 = local_28[0];
  if (local_28[0] != puVar1) {
    lVar2 = local_28[0][5];
    if (lVar2 != 0) {
      uVar4 = FUN_180005ca0();
      FUN_18002d0b0(uVar4,lVar2,*(undefined4 *)(puVar6 + 6));
      cVar3 = FUN_180002bf0(1);
      if (cVar3 != '\0') {
        uVar4 = FUN_180002910();
        FUN_180002af0(uVar4,1,"[%s@%d] ------Push Data to Pool,thread id[%p]",
                      "CMQCommBase::ReleaseRecvMem",0x1cd,uVar7);
      }
    }
    FUN_180029030((longlong *)(param_1 + 0xd0),local_28,puVar6);
  }
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  return 0;
}

