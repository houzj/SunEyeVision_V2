// rea decompile_all
// name: FUN_180031ce0
// address: 0x180031ce0
// body: available
// range: 0x180031ce0-0x18003200e inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18003200a to 0x18002e840 FUN_18002e840 (external=false, thunk=false, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180031ce0(undefined8 *param_1)

{
  undefined8 *puVar1;
  LPCRITICAL_SECTION lpCriticalSection;
  longlong *plVar2;
  char cVar3;
  undefined8 uVar4;
  longlong *plVar5;
  undefined8 *puVar6;
  undefined8 *local_res8;
  
  *param_1 = CMQCommBaseServer::vftable;
  local_res8 = param_1;
  cVar3 = FUN_180002bf0(2);
  if (cVar3 != '\0') {
    uVar4 = FUN_180002910();
    FUN_180002af0(uVar4,2,"[%s@%d] call ~CMQCommBaseServer() this[%p],mqType[%d]--inter",
                  "CMQCommBaseServer::~CMQCommBaseServer",0x91,param_1,
                  *(undefined4 *)((longlong)param_1 + 0x7c));
  }
  plVar2 = param_1 + 5;
  if (*plVar2 != 0) {
    if (plVar2 != (longlong *)0x0) {
      CloseHandle((HANDLE)*plVar2);
    }
    *plVar2 = 0;
  }
  uVar4 = FUN_180005e30();
  FUN_1800287d0(uVar4,*(undefined4 *)(param_1 + 0x1c));
  *(undefined4 *)(param_1 + 0x1c) = 0xffffffff;
  puVar1 = param_1 + 0x24;
  puVar6 = puVar1;
  if (0xf < (ulonglong)param_1[0x27]) {
    puVar6 = (undefined8 *)*puVar1;
  }
  FUN_1800324a0(param_1,puVar6);
  plVar2 = param_1 + 0x30;
  if (*plVar2 != 0) {
    if (plVar2 != (longlong *)0x0) {
      CloseHandle((HANDLE)*plVar2);
    }
    *plVar2 = 0;
  }
  FUN_180033090(param_1);
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x1d);
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  plVar2 = (longlong *)param_1[0x22];
  plVar5 = (longlong *)*plVar2;
  *plVar2 = (longlong)plVar2;
  *(undefined8 *)(param_1[0x22] + 8) = param_1[0x22];
  param_1[0x23] = 0;
  if (plVar5 != (longlong *)param_1[0x22]) {
    do {
      plVar2 = (longlong *)*plVar5;
      operator_delete(plVar5);
      plVar5 = plVar2;
    } while (plVar2 != (longlong *)param_1[0x22]);
  }
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  plVar2 = param_1 + 0x3e;
  if (*plVar2 != 0) {
    if (plVar2 != (longlong *)0x0) {
      CloseHandle((HANDLE)*plVar2);
    }
    *plVar2 = 0;
  }
  param_1[0x32] = 0xffffffffffffffff;
  cVar3 = FUN_180002bf0(2);
  if (cVar3 != '\0') {
    uVar4 = FUN_180002910();
    FUN_180002af0(uVar4,2,"[%s@%d] call ~CMQCommBaseServer() this[%p],mqType[%d]--end",
                  "CMQCommBaseServer::~CMQCommBaseServer",0xb5,param_1,
                  *(undefined4 *)((longlong)param_1 + 0x7c));
  }
  FUN_180033e10(param_1);
  plVar2 = param_1 + 0x3a;
  if (*plVar2 != 0) {
    if (plVar2 != (longlong *)0x0) {
      CloseHandle((HANDLE)*plVar2);
    }
    *plVar2 = 0;
  }
  if ((LPCRITICAL_SECTION)(param_1 + 0x35) != (LPCRITICAL_SECTION)0x0) {
    DeleteCriticalSection((LPCRITICAL_SECTION)(param_1 + 0x35));
  }
  plVar2 = (longlong *)param_1[0x33];
  plVar5 = (longlong *)*plVar2;
  *plVar2 = (longlong)plVar2;
  *(undefined8 *)(param_1[0x33] + 8) = param_1[0x33];
  param_1[0x34] = 0;
  if (plVar5 != (longlong *)param_1[0x33]) {
    do {
      plVar2 = (longlong *)*plVar5;
      operator_delete(plVar5);
      plVar5 = plVar2;
    } while (plVar2 != (longlong *)param_1[0x33]);
  }
  operator_delete((void *)param_1[0x33]);
  FUN_1800303a0(param_1 + 0x2e,&local_res8,*(undefined8 *)param_1[0x2e],(undefined8 *)param_1[0x2e])
  ;
  operator_delete((void *)param_1[0x2e]);
  _Cnd_destroy(param_1 + 0x2d);
  _Cnd_destroy(param_1 + 0x2c);
  _Mtx_destroy(param_1 + 0x2b);
  if (0xf < (ulonglong)param_1[0x27]) {
    operator_delete((void *)*puVar1);
  }
  param_1[0x27] = 0xf;
  param_1[0x26] = 0;
  *(undefined1 *)puVar1 = 0;
  plVar2 = (longlong *)param_1[0x22];
  plVar5 = (longlong *)*plVar2;
  *plVar2 = (longlong)plVar2;
  *(undefined8 *)(param_1[0x22] + 8) = param_1[0x22];
  param_1[0x23] = 0;
  if (plVar5 != (longlong *)param_1[0x22]) {
    do {
      plVar2 = (longlong *)*plVar5;
      operator_delete(plVar5);
      plVar5 = plVar2;
    } while (plVar2 != (longlong *)param_1[0x22]);
  }
  operator_delete((void *)param_1[0x22]);
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    DeleteCriticalSection(lpCriticalSection);
  }
  FUN_18002e840(param_1);
  return;
}

