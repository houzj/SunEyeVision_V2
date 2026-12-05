// rea decompile_all
// name: FUN_180026790
// address: 0x180026790
// body: available
// range: 0x180026790-0x180026811 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18002680d to 0x180026820 FUN_180026820 (external=false, thunk=false, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180026790(longlong param_1,undefined8 *param_2)

{
  undefined2 *puVar1;
  char *pcVar2;
  longlong lVar3;
  longlong lVar4;
  short *psVar5;
  short *psVar6;
  char *pcVar7;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    pcVar7 = *(char **)(param_1 + 8);
    psVar6 = (short *)*param_2;
    pcVar2 = (char *)(*(longlong *)(param_1 + 0x10) + *(longlong *)(param_1 + 8));
    lVar4 = 0;
    lVar3 = (longlong)pcVar2 - (longlong)pcVar7;
    if (pcVar2 < pcVar7) {
      lVar3 = lVar4;
    }
    psVar5 = psVar6;
    if (lVar3 != 0) {
      do {
        lVar4 = lVar4 + 1;
        psVar6 = psVar5 + 1;
        *psVar5 = (short)*pcVar7;
        pcVar7 = pcVar7 + 1;
        psVar5 = psVar6;
      } while (lVar4 != lVar3);
    }
    *param_2 = psVar6;
  }
  puVar1 = (undefined2 *)*param_2;
  for (lVar3 = *(longlong *)(param_1 + 0x20); lVar3 != 0; lVar3 = lVar3 + -1) {
    *puVar1 = *(undefined2 *)(param_1 + 0x18);
    puVar1 = puVar1 + 1;
  }
  *param_2 = puVar1;
  FUN_180026820(param_1 + 0x28,param_2);
  return;
}

