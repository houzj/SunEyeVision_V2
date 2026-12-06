// rea decompile_all
// name: FUN_180011cb0
// address: 0x180011cb0
// body: available
// range: 0x180011cb0-0x180011e8f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180011cb0(longlong param_1,int param_2,undefined4 param_3,char *param_4)

{
  char *pcVar1;
  undefined *puVar2;
  longlong local_48;
  longlong local_40;
  
  *(int *)(param_1 + 0x6c) = param_2;
  *(undefined4 *)(param_1 + 0x90) = param_3;
  FUN_18000dd50((uint *)(param_1 + 0x78));
  pcVar1 = operator_new(1000);
  puVar2 = FUN_180011e90(param_2);
  FUN_18000dbf0(pcVar1,1000,"Error=%s ErrorID=%d (0x%x) Line number=%d",puVar2);
  if (param_4 != (char *)0x0) {
    local_48 = -1;
    do {
      local_48 = local_48 + 1;
    } while (pcVar1[local_48] != '\0');
    FUN_18000dbf0(pcVar1 + local_48,1000 - local_48,": ",puVar2);
    local_40 = -1;
    do {
      local_40 = local_40 + 1;
    } while (pcVar1[local_40] != '\0');
    FUN_18000dc50(pcVar1 + local_40,1000 - local_40,param_4,&stack0x00000028);
  }
  FUN_18000ddb0((uint *)(param_1 + 0x78),pcVar1,0);
  operator_delete__(pcVar1);
  return;
}

