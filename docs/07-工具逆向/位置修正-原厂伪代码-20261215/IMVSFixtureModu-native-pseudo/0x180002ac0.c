// rea decompile_all
// name: FUN_180002ac0
// address: 0x180002ac0
// body: available
// range: 0x180002ac0-0x180002b93 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB IMVSFixtureModu.pdb (GUID 0055d3ea-4489-4db4-a921-2bd583f9f9cb, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

char * FUN_180002ac0(longlong param_1,byte *param_2,char param_3,int *param_4)

{
  int iVar1;
  byte *pbVar2;
  char *pcVar3;
  undefined1 auStackY_58 [32];
  byte local_28 [8];
  ulonglong local_20;
  
  local_20 = DAT_180013000 ^ (ulonglong)auStackY_58;
  pbVar2 = FUN_180001520((uint *)(param_1 + 8),param_2);
  if ((pbVar2 != (byte *)0x0) && (*pbVar2 != 0)) {
    while ((((uint)(int)(char)*pbVar2 >> 7 & 1) == 0 && (iVar1 = isspace((uint)*pbVar2), iVar1 != 0)
           )) {
      if ((param_4 != (int *)0x0) && (*pbVar2 == 10)) {
        *param_4 = *param_4 + 1;
      }
      pbVar2 = pbVar2 + 1;
    }
    if (*pbVar2 == 0x3d) {
      pbVar2 = FUN_180001140(pbVar2 + 1,param_4);
      local_28[0] = *pbVar2;
      if ((local_28[0] == 0x22) || (local_28[0] == 0x27)) {
        local_28[1] = 0;
        pcVar3 = FUN_180001450((uint *)(param_1 + 0x20),(char *)(pbVar2 + 1),(char *)local_28,
                               (param_3 != '\0') + 2,param_4);
        return pcVar3;
      }
    }
  }
  return (char *)0x0;
}

