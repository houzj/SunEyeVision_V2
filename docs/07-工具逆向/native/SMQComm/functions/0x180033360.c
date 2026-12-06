// rea decompile_all
// name: FUN_180033360
// address: 0x180033360
// body: available
// range: 0x180033360-0x1800334d5 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180033360(longlong param_1,ulonglong param_2)

{
  longlong lVar1;
  _FILETIME _Var2;
  longlong lVar3;
  char cVar4;
  _FILETIME _Var5;
  undefined8 uVar6;
  _FILETIME _Var7;
  _FILETIME local_28 [2];
  
  lVar1 = param_1 + 0x140;
  FUN_1800282a0(lVar1);
  _Var2 = *(_FILETIME *)(param_1 + 0x170);
  cVar4 = *(char *)((longlong)*(_FILETIME *)((longlong)_Var2 + 8) + 0x19);
  local_28[0] = _Var2;
  _Var7 = *(_FILETIME *)((longlong)_Var2 + 8);
  while (cVar4 == '\0') {
    if (*(ulonglong *)((longlong)_Var7 + 0x20) < param_2) {
      _Var5 = *(_FILETIME *)((longlong)_Var7 + 0x10);
      _Var7 = local_28[0];
    }
    else {
      _Var5 = *(_FILETIME *)_Var7;
    }
    local_28[0] = _Var7;
    _Var7 = _Var5;
    cVar4 = *(char *)((longlong)_Var5 + 0x19);
  }
  if ((local_28[0] == _Var2) || (param_2 < *(ulonglong *)((longlong)local_28[0] + 0x20))) {
    local_28[0] = _Var2;
  }
  _Var7 = local_28[0];
  if (local_28[0] == _Var2) {
    FUN_1800283f0(lVar1);
    cVar4 = FUN_180002bf0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_180002910();
      FUN_180002af0(uVar6,4,"[%s@%d] not find socket id[%d] in map",
                    "CMQCommBaseServer::UpdateConnRegitserInfo",0x24f,param_2);
      return;
    }
  }
  else {
    lVar3 = *(longlong *)((longlong)local_28[0] + 0x28);
    if (lVar3 == 0) {
      cVar4 = FUN_180002bf0(4);
      if (cVar4 != '\0') {
        uVar6 = FUN_180002910();
        FUN_180002af0(uVar6,4,"[%s@%d] pObj  is null","CMQCommBaseServer::UpdateConnRegitserInfo",
                      0x25b);
      }
      FUN_180029030(param_1 + 0x170,local_28,_Var7);
    }
    else {
      GetSystemTimeAsFileTime(local_28);
      *(longlong *)(lVar3 + 0x100) = (longlong)local_28[0] / 10 + -0x295e9648864000;
    }
    FUN_1800283f0(lVar1);
  }
  return;
}

