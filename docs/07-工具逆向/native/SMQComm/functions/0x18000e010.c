// rea decompile_all
// name: FUN_18000e010
// address: 0x18000e010
// body: available
// range: 0x18000e010-0x18000e0f2 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18000e0ee to 0x1800032d0 FUN_1800032d0 (external=false, thunk=false, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18000e010(undefined8 *param_1)

{
  char cVar1;
  undefined8 uVar2;
  longlong *plVar3;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  *param_1 = CMQCommRequire::vftable;
  cVar1 = FUN_180002bf0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_180002910();
    FUN_180002af0(uVar2,2,"[%s@%d] call ~CMQCommRequire,this[%p]","CMQCommRequire::~CMQCommRequire",
                  0x13,param_1,uVar4);
  }
  plVar3 = param_1 + 0x22;
  if (0xf < (ulonglong)param_1[0x25]) {
    plVar3 = (longlong *)*plVar3;
  }
  FUN_18000e8a0(param_1,plVar3);
  cVar1 = FUN_180002bf0(2);
  if (cVar1 != '\0') {
    uVar4 = FUN_180002910();
    FUN_180002af0(uVar4,2,"[%s@%d] call ~CMQCommRequire,this[%p]---end",
                  "CMQCommRequire::~CMQCommRequire",0x15,param_1);
  }
  if ((LPCRITICAL_SECTION)(param_1 + 0x41) != (LPCRITICAL_SECTION)0x0) {
    DeleteCriticalSection((LPCRITICAL_SECTION)(param_1 + 0x41));
  }
  if ((LPCRITICAL_SECTION)(param_1 + 0x3a) != (LPCRITICAL_SECTION)0x0) {
    DeleteCriticalSection((LPCRITICAL_SECTION)(param_1 + 0x3a));
  }
  FUN_1800032d0(param_1);
  return;
}

