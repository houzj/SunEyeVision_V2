// rea decompile_all
// name: FUN_180008bf0
// address: 0x180008bf0
// body: available
// range: 0x180008bf0-0x180008cb2 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180008bf0(longlong *param_1,char param_2)

{
  ulonglong uVar1;
  uint uVar2;
  longlong lVar3;
  undefined8 *puVar4;
  ulonglong _Size;
  char *_Src;
  char *local_28;
  ulonglong local_20;
  
  _Src = "false";
  if (param_2 != '\0') {
    _Src = "true";
  }
  if (*_Src == '\0') {
    _Size = 0;
  }
  else {
    _Size = 0xffffffffffffffff;
    do {
      _Size = _Size + 1;
    } while (_Src[_Size] != '\0');
  }
  lVar3 = param_1[2];
  if (lVar3 != 0) {
    uVar2 = *(uint *)(lVar3 + 0xc);
    local_20 = _Size;
    if ((-1 < (int)uVar2) && (uVar2 < _Size)) {
      local_20 = (ulonglong)uVar2;
    }
    local_28 = _Src;
    FUN_18000a770(param_1,lVar3,&local_28);
    return;
  }
  puVar4 = (undefined8 *)*param_1;
  lVar3 = puVar4[2];
  uVar1 = lVar3 + _Size;
  if ((ulonglong)puVar4[3] < uVar1) {
    (**(code **)*puVar4)(puVar4,uVar1);
  }
  puVar4[2] = uVar1;
                    /* WARNING: Could not recover jumptable at 0x000180008cac. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  memmove((void *)(puVar4[1] + lVar3),_Src,_Size);
  return;
}

