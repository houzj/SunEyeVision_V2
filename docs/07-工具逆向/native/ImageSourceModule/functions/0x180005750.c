// rea decompile_all
// name: FUN_180005750
// address: 0x180005750
// body: available
// range: 0x180005750-0x18000580b inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x1800057e8 to 0x180005640 FUN_180005640 (external=false, thunk=false, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180005750(longlong *param_1)

{
  longlong *plVar1;
  int iVar2;
  byte *pbVar3;
  
  pbVar3 = (byte *)param_1[0x13];
  plVar1 = param_1 + 0x14;
  *(int *)plVar1 = 1;
  *(undefined4 *)(param_1 + 6) = 1;
  while (((uint)(int)(char)*pbVar3 >> 7 & 1) == 0) {
    iVar2 = isspace((uint)*pbVar3);
    if (iVar2 == 0) break;
    if ((plVar1 != (longlong *)0x0) && (*pbVar3 == 10)) {
      *(int *)plVar1 = (int)*plVar1 + 1;
    }
    pbVar3 = pbVar3 + 1;
  }
  *(undefined1 *)(param_1 + 0xd) = 0;
  if (((*pbVar3 == 0xef) && (pbVar3[1] == 0xbb)) && (pbVar3[2] == 0xbf)) {
    *(undefined1 *)(param_1 + 0xd) = 1;
    pbVar3 = pbVar3 + 3;
  }
  if (*pbVar3 == 0) {
    FUN_180005640((longlong)param_1,0xd,0,(char *)0x0);
    return;
  }
                    /* WARNING: Could not recover jumptable at 0x000180005805. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_1 + 0x80))(param_1,pbVar3,0,plVar1);
  return;
}

