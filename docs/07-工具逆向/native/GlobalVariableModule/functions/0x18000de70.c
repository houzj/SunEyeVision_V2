// rea decompile_all
// name: FUN_18000de70
// address: 0x18000de70
// body: available
// range: 0x18000de70-0x18000df34 inclusive
// range: 0x18000df37-0x18000df72 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


char * FUN_18000de70(uint *param_1,char *param_2,char *param_3,uint param_4,int *param_5)

{
  char cVar1;
  int iVar2;
  char *local_res10;
  size_t local_30;
  
  cVar1 = *param_3;
  local_30 = 0xffffffffffffffff;
  do {
    local_30 = local_30 + 1;
    local_res10 = param_2;
  } while (param_3[local_30] != '\0');
  while( true ) {
    if (*local_res10 == '\0') {
      return (char *)0x0;
    }
    if ((*local_res10 == cVar1) && (iVar2 = strncmp(local_res10,param_3,local_30), iVar2 == 0))
    break;
    if (*local_res10 == '\n') {
      *param_5 = *param_5 + 1;
    }
    local_res10 = local_res10 + 1;
  }
  FUN_18000d220(param_1,param_2,local_res10,param_4);
  return local_res10 + local_30;
}

