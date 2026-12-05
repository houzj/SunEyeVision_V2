// rea decompile_all
// name: FUN_18000d650
// address: 0x18000d650
// body: available
// range: 0x18000d650-0x18000d808 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_18000d650(longlong param_1,longlong *param_2)

{
  LPCRITICAL_SECTION lpCriticalSection;
  HANDLE hHandle;
  longlong lVar1;
  ulonglong uVar2;
  char cVar3;
  DWORD DVar4;
  undefined8 uVar5;
  longlong *plVar6;
  longlong *plVar7;
  char *pcVar8;
  undefined4 uVar9;
  
  if ((undefined8 *)(param_1 + 0x208) != (undefined8 *)0x0) {
    ReleaseSemaphore(*(HANDLE *)(param_1 + 0x208),1,(LPLONG)0x0);
  }
  hHandle = *(HANDLE *)(param_1 + 0x200);
  if (hHandle != (HANDLE)0x0) {
    DVar4 = WaitForSingleObject(hHandle,0xffffffff);
    if (DVar4 == 0) {
      CloseHandle(hHandle);
    }
    *(undefined8 *)(param_1 + 0x200) = 0;
  }
  if (param_2 == (longlong *)0x0) {
    param_2 = (longlong *)(param_1 + 0x110);
    if (0xf < *(ulonglong *)(param_1 + 0x128)) {
      param_2 = (longlong *)*param_2;
    }
    cVar3 = FUN_180002bf0(2);
    if (cVar3 == '\0') goto LAB_18000d72e;
    uVar5 = FUN_180002910();
    uVar9 = 0x74;
    pcVar8 = "[%s@%d] call pair client disconnect to server [%s]";
  }
  else {
    cVar3 = FUN_180002bf0(2);
    if (cVar3 == '\0') goto LAB_18000d72e;
    uVar5 = FUN_180002910();
    uVar9 = 0x6e;
    pcVar8 = "[%s@%d] call pair client disconnect to server [%s]--in param";
  }
  FUN_180002af0(uVar5,2,pcVar8,"CMQCommPairClient::Disconnect",uVar9,param_2);
LAB_18000d72e:
  FUN_180003c70(param_1,param_2);
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x1c8);
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  plVar7 = (longlong *)**(longlong **)(param_1 + 0x1f0);
  if (plVar7 != *(longlong **)(param_1 + 0x1f0)) {
    do {
      lVar1 = plVar7[2];
      uVar2 = plVar7[3];
      if (lVar1 != 0) {
        uVar5 = FUN_180005ca0();
        FUN_18002d0b0(uVar5,lVar1,uVar2 >> 0x20);
      }
      plVar7 = (longlong *)*plVar7;
    } while (plVar7 != (longlong *)*(longlong *)(param_1 + 0x1f0));
  }
  plVar7 = *(longlong **)(param_1 + 0x1f0);
  plVar6 = (longlong *)*plVar7;
  *plVar7 = (longlong)plVar7;
  *(longlong *)(*(longlong *)(param_1 + 0x1f0) + 8) = *(longlong *)(param_1 + 0x1f0);
  *(undefined8 *)(param_1 + 0x1f8) = 0;
  if (plVar6 != *(longlong **)(param_1 + 0x1f0)) {
    do {
      plVar7 = (longlong *)*plVar6;
      operator_delete(plVar6);
      plVar6 = plVar7;
    } while (plVar7 != (longlong *)*(longlong *)(param_1 + 0x1f0));
  }
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  return 0;
}

