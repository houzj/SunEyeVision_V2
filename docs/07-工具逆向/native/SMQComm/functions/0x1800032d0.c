// rea decompile_all
// name: FUN_1800032d0
// address: 0x1800032d0
// body: available
// range: 0x1800032d0-0x180003516 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180003512 to 0x18002e840 FUN_18002e840 (external=false, thunk=false, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_1800032d0(undefined8 *param_1)

{
  longlong *plVar1;
  undefined8 *puVar2;
  char cVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  
  uVar6 = 0xfffffffffffffffe;
  *param_1 = CMQCommBaseClient::vftable;
  cVar3 = FUN_180002bf0(2);
  if (cVar3 != '\0') {
    uVar4 = FUN_180002910();
    FUN_180002af0(uVar4,2,"[%s@%d] call ~CMQCommBaseClient,this[%p]",
                  "CMQCommBaseClient::~CMQCommBaseClient",0x8f,param_1,uVar6);
  }
  cVar3 = FUN_180002bf0(2);
  if (cVar3 != '\0') {
    uVar4 = FUN_180002910();
    FUN_180002af0(uVar4,2,"[%s@%d] call ~CMQCommBaseClient,this[%p]xxxx",
                  "CMQCommBaseClient::~CMQCommBaseClient",0x91,param_1,uVar6);
  }
  puVar2 = param_1 + 0x22;
  puVar5 = puVar2;
  if (0xf < (ulonglong)param_1[0x25]) {
    puVar5 = (undefined8 *)*puVar2;
  }
  FUN_180003c70(param_1,puVar5);
  plVar1 = param_1 + 5;
  if (*plVar1 != 0) {
    if (plVar1 != (longlong *)0x0) {
      CloseHandle((HANDLE)*plVar1);
    }
    *plVar1 = 0;
  }
  if (param_1[0x1c] != 0) {
    FUN_180003520();
    param_1[0x1c] = 0;
  }
  if ((HANDLE)param_1[0x38] != (HANDLE)0x0) {
    CloseHandle((HANDLE)param_1[0x38]);
    param_1[0x38] = 0;
  }
  plVar1 = param_1 + 0x37;
  if (*plVar1 != 0) {
    if (plVar1 != (longlong *)0x0) {
      CloseHandle((HANDLE)*plVar1);
    }
    *plVar1 = 0;
  }
  cVar3 = FUN_180002bf0(2);
  if (cVar3 != '\0') {
    uVar6 = FUN_180002910();
    FUN_180002af0(uVar6,2,"[%s@%d] call ~CMQCommBaseClient,this[%p]---end",
                  "CMQCommBaseClient::~CMQCommBaseClient",0xb2,param_1);
  }
  if ((LPCRITICAL_SECTION)(param_1 + 0x31) != (LPCRITICAL_SECTION)0x0) {
    DeleteCriticalSection((LPCRITICAL_SECTION)(param_1 + 0x31));
  }
  if (0xf < (ulonglong)param_1[0x2f]) {
    operator_delete((void *)param_1[0x2c]);
  }
  param_1[0x2f] = 0xf;
  param_1[0x2e] = 0;
  *(undefined1 *)(param_1 + 0x2c) = 0;
  if (0xf < (ulonglong)param_1[0x2b]) {
    operator_delete((void *)param_1[0x28]);
  }
  param_1[0x2b] = 0xf;
  param_1[0x2a] = 0;
  *(undefined1 *)(param_1 + 0x28) = 0;
  if (0xf < (ulonglong)param_1[0x25]) {
    operator_delete((void *)*puVar2);
  }
  param_1[0x25] = 0xf;
  param_1[0x24] = 0;
  *(undefined1 *)puVar2 = 0;
  if (0xf < (ulonglong)param_1[0x20]) {
    operator_delete((void *)param_1[0x1d]);
  }
  param_1[0x20] = 0xf;
  param_1[0x1f] = 0;
  *(undefined1 *)(param_1 + 0x1d) = 0;
  FUN_18002e840(param_1);
  return;
}

