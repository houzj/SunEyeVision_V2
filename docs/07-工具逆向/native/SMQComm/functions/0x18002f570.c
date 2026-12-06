// rea decompile_all
// name: FUN_18002f570
// address: 0x18002f570
// body: available
// range: 0x18002f570-0x18002f7b8 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18002f6d5 with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_18002f570(longlong param_1,longlong param_2,longlong param_3)

{
  LPCRITICAL_SECTION lpCriticalSection;
  undefined2 uVar1;
  uint uVar2;
  longlong lVar3;
  code *pcVar4;
  char cVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  longlong lVar8;
  ulonglong in_stack_ffffffffffffff90;
  
  if (param_3 == 0) {
    cVar5 = FUN_180002bf0(4);
    if (cVar5 != '\0') {
      uVar6 = FUN_180002910();
      FUN_180002af0(uVar6,4,"[%s@%d] pIocp is null","CMQCommBase::PushTotalPackageModeBufToList",
                    0x25f);
    }
    return 0xffffffff;
  }
  uVar2 = *(uint *)(param_3 + 0x24);
  lVar3 = *(longlong *)(param_3 + 0x18);
  if ((lVar3 == 0) || (uVar2 == 0)) {
    cVar5 = FUN_180002bf0(4);
    if (cVar5 != '\0') {
      uVar6 = FUN_180002910();
      FUN_180002af0(uVar6,4,"[%s@%d] pRecvData[%p],dwDataLen[%d]",
                    "CMQCommBase::PushTotalPackageModeBufToList",0x26f,lVar3,uVar2);
    }
    uVar6 = 0xffffffff;
  }
  else {
    *(undefined1 *)((ulonglong)uVar2 + lVar3) = 0;
    FUN_1800393c0();
    cVar5 = FUN_180002bf0(1);
    if (cVar5 != '\0') {
      uVar6 = *(undefined8 *)(param_3 + 0x40);
      uVar1 = *(undefined2 *)(param_2 + 0x12);
      uVar7 = FUN_180002910();
      FUN_180002af0(uVar7,1,"[%s@%d] cur package type is [%d]---seqNo[%d],socketid[%d]",
                    "CMQCommBase::PushTotalPackageModeBufToList",0x27b,
                    in_stack_ffffffffffffff90 & 0xffffffff00000000,uVar1,uVar6);
    }
    FUN_18002f0b0(param_1);
    lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x30);
    if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(lpCriticalSection);
    }
    lVar3 = *(longlong *)(param_1 + 0x58);
    lVar8 = FUN_180030510();
    if (*(longlong *)(param_1 + 0x60) == 0x492492492492491) {
      std::_Xlength_error("list<T> too long");
      pcVar4 = (code *)swi(3);
      uVar6 = (*pcVar4)();
      return uVar6;
    }
    *(longlong *)(param_1 + 0x60) = *(longlong *)(param_1 + 0x60) + 1;
    *(longlong *)(lVar3 + 8) = lVar8;
    **(longlong **)(lVar8 + 8) = lVar8;
    if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
      LeaveCriticalSection(lpCriticalSection);
    }
    *(undefined8 *)(param_3 + 0x18) = 0;
    *(undefined4 *)(param_3 + 0x20) = 0;
    if ((undefined8 *)(param_1 + 0x28) != (undefined8 *)0x0) {
      ReleaseSemaphore(*(HANDLE *)(param_1 + 0x28),1,(LPLONG)0x0);
    }
    cVar5 = FUN_180002bf0(1);
    if (cVar5 != '\0') {
      uVar6 = FUN_180002910();
      FUN_180002af0(uVar6,1,"[%s@%d] post sem finish socketid[%d]",
                    "CMQCommBase::PushTotalPackageModeBufToList",0x288,
                    *(undefined8 *)(param_1 + 0x10));
    }
    uVar6 = 0;
  }
  return uVar6;
}

