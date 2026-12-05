// rea decompile_all
// name: FUN_18000d9d0
// address: 0x18000d9d0
// body: available
// range: 0x18000d9d0-0x18000dbf4 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18000db36 with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_18000d9d0(longlong param_1,void *param_2,int param_3)

{
  int *piVar1;
  LPCRITICAL_SECTION lpCriticalSection;
  int iVar2;
  undefined1 uVar3;
  code *pcVar4;
  char cVar5;
  undefined8 uVar6;
  void *_Dst;
  longlong lVar7;
  undefined8 in_stack_ffffffffffffffb0;
  longlong lVar8;
  undefined4 uVar9;
  undefined8 local_20;
  
  uVar9 = (undefined4)((ulonglong)in_stack_ffffffffffffffb0 >> 0x20);
  cVar5 = FUN_180002bf0();
  if (cVar5 != '\0') {
    uVar3 = *(undefined1 *)(param_1 + 0x108);
    uVar6 = FUN_180002910();
    lVar8 = param_1;
    FUN_180002af0(uVar6,1,
                  "[%s@%d] call pair clent send data,CMQCommPairClient[%p],m_bCallConn[%d],pSendBuf[%p],DataLen[%d]"
                  ,"CMQCommPairClient::SendData",0xa4,param_1,uVar3,param_2,param_3);
    uVar9 = (undefined4)((ulonglong)lVar8 >> 0x20);
  }
  LOCK();
  piVar1 = (int *)(param_1 + 0x1b0);
  iVar2 = *piVar1;
  *piVar1 = *piVar1;
  UNLOCK();
  if ((iVar2 == 0) && (*(longlong *)(param_1 + 0x1f8) == 0)) {
    LOCK();
    piVar1 = (int *)(param_1 + 0x1b0);
    iVar2 = *piVar1;
    *piVar1 = *piVar1;
    UNLOCK();
    if (iVar2 != 0) {
      return 0xe;
    }
    uVar6 = FUN_180004230(param_1,param_2,param_3,10);
    return uVar6;
  }
  local_20 = 0;
  uVar6 = FUN_180005ca0();
  _Dst = (void *)FUN_18002cc70(uVar6,param_3,(longlong)&local_20 + 4);
  if ((_Dst == (void *)0x0) || (local_20._4_4_ == 0)) {
    cVar5 = FUN_180002bf0(4);
    if (cVar5 != '\0') {
      uVar6 = FUN_180002910();
      FUN_180002af0(uVar6,4,"[%s@%d] get buffer len[%d] from memory pools failed",
                    "CMQCommPairClient::SendData",0xac,CONCAT44(uVar9,param_3));
    }
    return 3;
  }
  memcpy_s(_Dst,(ulonglong)local_20._4_4_,param_2,(longlong)param_3);
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x1c8);
  local_20 = CONCAT44(local_20._4_4_,param_3);
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  lVar8 = *(longlong *)(param_1 + 0x1f0);
  lVar7 = FUN_18000dfb0();
  if (*(longlong *)(param_1 + 0x1f8) == 0x7fffffffffffffe) {
    std::_Xlength_error("list<T> too long");
    pcVar4 = (code *)swi(3);
    uVar6 = (*pcVar4)();
    return uVar6;
  }
  *(longlong *)(param_1 + 0x1f8) = *(longlong *)(param_1 + 0x1f8) + 1;
  *(longlong *)(lVar8 + 8) = lVar7;
  **(longlong **)(lVar7 + 8) = lVar7;
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  cVar5 = FUN_180002bf0(1);
  if (cVar5 != '\0') {
    uVar6 = FUN_180002910();
    FUN_180002af0(uVar6,1,"[%s@%d] Send data push to list first!!!,DataLen[%d]",
                  "CMQCommPairClient::SendData",0xb6,CONCAT44(uVar9,param_3));
  }
  return 0;
}

