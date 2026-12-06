// rea decompile_all
// name: FUN_18000ee60
// address: 0x18000ee60
// body: available
// range: 0x18000ee60-0x18000f013 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18000f00f to 0x1800032d0 FUN_1800032d0 (external=false, thunk=false, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18000ee60(undefined8 *param_1)

{
  longlong *plVar1;
  char cVar2;
  undefined8 uVar3;
  longlong *plVar4;
  longlong *plVar5;
  char *pcVar6;
  undefined8 *local_res8;
  undefined4 uVar7;
  undefined8 uVar8;
  
  uVar8 = 0xfffffffffffffffe;
  *param_1 = CMQCommSubject::vftable;
  local_res8 = param_1;
  cVar2 = FUN_180002bf0(2);
  if (cVar2 != '\0') {
    uVar3 = FUN_180002910();
    FUN_180002af0(uVar3,2,"[%s@%d] call ~CMQCommSubject,this[%p]","CMQCommSubject::~CMQCommSubject",
                  0xe,param_1,uVar8);
  }
  plVar1 = param_1 + 0x3e;
  FUN_18000fe60(plVar1,*(undefined8 *)(*plVar1 + 8));
  *(longlong *)(*plVar1 + 8) = *plVar1;
  *(longlong *)*plVar1 = *plVar1;
  *(longlong *)(*plVar1 + 0x10) = *plVar1;
  param_1[0x3f] = 0;
  plVar5 = param_1 + 0x22;
  plVar4 = plVar5;
  if (0xf < (ulonglong)param_1[0x25]) {
    plVar4 = (longlong *)*plVar5;
  }
  if (plVar4 == (longlong *)0x0) {
    if (0xf < (ulonglong)param_1[0x25]) {
      plVar5 = (longlong *)*plVar5;
    }
    cVar2 = FUN_180002bf0(2);
    if (cVar2 == '\0') goto LAB_18000ef83;
    uVar8 = FUN_180002910();
    uVar7 = 0x40;
    pcVar6 = "[%s@%d] call disconnect server [%s]--default";
  }
  else {
    cVar2 = FUN_180002bf0(2);
    plVar5 = plVar4;
    if (cVar2 == '\0') goto LAB_18000ef83;
    uVar8 = FUN_180002910();
    uVar7 = 0x3a;
    pcVar6 = "[%s@%d] call disconnect server [%s]--inter";
  }
  FUN_180002af0(uVar8,2,pcVar6,"CMQCommSubject::Disconnect",uVar7,plVar5);
LAB_18000ef83:
  FUN_180003c70(param_1,plVar5);
  cVar2 = FUN_180002bf0(2);
  if (cVar2 != '\0') {
    uVar8 = FUN_180002910();
    FUN_180002af0(uVar8,2,"[%s@%d] call ~CMQCommSubject,this[%p]---end",
                  "CMQCommSubject::~CMQCommSubject",0x11,param_1);
  }
  FUN_18000ffb0(plVar1,&local_res8,*(undefined8 *)*plVar1,(undefined8 *)*plVar1);
  operator_delete((void *)*plVar1);
  if ((LPCRITICAL_SECTION)(param_1 + 0x39) != (LPCRITICAL_SECTION)0x0) {
    DeleteCriticalSection((LPCRITICAL_SECTION)(param_1 + 0x39));
  }
  FUN_1800032d0(param_1);
  return;
}

