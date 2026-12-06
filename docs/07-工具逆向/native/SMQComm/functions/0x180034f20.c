// rea decompile_all
// name: FUN_180034f20
// address: 0x180034f20
// body: available
// range: 0x180034f20-0x180035100 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x1800350fc to 0x180031ce0 FUN_180031ce0 (external=false, thunk=false, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180034f20(undefined8 *param_1)

{
  char cVar1;
  undefined8 uVar2;
  longlong *plVar3;
  undefined8 *local_res8;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  *param_1 = CMQCommPublish::vftable;
  local_res8 = param_1;
  cVar1 = FUN_180002bf0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_180002910();
    FUN_180002af0(uVar2,2,"[%s@%d] call ~CMQCommPublish(), this[%p]",
                  "CMQCommPublish::~CMQCommPublish",0x11,param_1,uVar4);
  }
  plVar3 = param_1 + 0x24;
  if (0xf < (ulonglong)param_1[0x27]) {
    plVar3 = (longlong *)*plVar3;
  }
  FUN_1800324a0(param_1,plVar3);
  FUN_1800282a0(param_1 + 0x40);
  plVar3 = param_1 + 0x46;
  FUN_1800360a0(plVar3,*(undefined8 *)(*plVar3 + 8));
  *(longlong *)(*plVar3 + 8) = *plVar3;
  *(longlong *)*plVar3 = *plVar3;
  *(longlong *)(*plVar3 + 0x10) = *plVar3;
  param_1[0x47] = 0;
  FUN_1800283f0(param_1 + 0x40);
  FUN_1800282a0(param_1 + 0x48);
  FUN_180030330(param_1 + 0x4e);
  FUN_1800283f0(param_1 + 0x48);
  cVar1 = FUN_180002bf0(2);
  if (cVar1 != '\0') {
    uVar4 = FUN_180002910();
    FUN_180002af0(uVar4,2,"[%s@%d] call ~CMQCommPublish(), this[%p]---end",
                  "CMQCommPublish::~CMQCommPublish",0x19,param_1);
  }
  FUN_1800303a0(param_1 + 0x4e,&local_res8,*(undefined8 *)param_1[0x4e],(undefined8 *)param_1[0x4e])
  ;
  operator_delete((void *)param_1[0x4e]);
  _Cnd_destroy(param_1 + 0x4d);
  _Cnd_destroy(param_1 + 0x4c);
  _Mtx_destroy(param_1 + 0x4b);
  FUN_1800361f0(plVar3,&local_res8,*(undefined8 *)*plVar3,(undefined8 *)*plVar3);
  operator_delete((void *)*plVar3);
  _Cnd_destroy(param_1 + 0x45);
  _Cnd_destroy(param_1 + 0x44);
  _Mtx_destroy(param_1 + 0x43);
  FUN_180031ce0(param_1);
  return;
}

