// rea decompile_all
// name: FUN_1800257e0
// address: 0x1800257e0
// body: available
// range: 0x1800257e0-0x180025884 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_1800257e0(longlong param_1,undefined8 *param_2)

{
  undefined2 *puVar1;
  char *pcVar2;
  longlong lVar3;
  undefined8 uVar4;
  longlong lVar5;
  char *pcVar6;
  short *psVar7;
  short *psVar8;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    psVar8 = (short *)*param_2;
    pcVar6 = *(char **)(param_1 + 8);
    pcVar2 = (char *)(*(longlong *)(param_1 + 0x10) + *(longlong *)(param_1 + 8));
    lVar5 = 0;
    lVar3 = (longlong)pcVar2 - (longlong)pcVar6;
    if (pcVar2 < pcVar6) {
      lVar3 = lVar5;
    }
    psVar7 = psVar8;
    if (lVar3 != 0) {
      do {
        lVar5 = lVar5 + 1;
        psVar8 = psVar7 + 1;
        *psVar7 = (short)*pcVar6;
        pcVar6 = pcVar6 + 1;
        psVar7 = psVar8;
      } while (lVar5 != lVar3);
    }
    *param_2 = psVar8;
  }
  puVar1 = (undefined2 *)*param_2;
  for (lVar3 = *(longlong *)(param_1 + 0x20); lVar3 != 0; lVar3 = lVar3 + -1) {
    *puVar1 = *(undefined2 *)(param_1 + 0x18);
    puVar1 = puVar1 + 1;
  }
  *param_2 = puVar1;
  uVar4 = FUN_180024d90(puVar1,*(undefined8 *)(param_1 + 0x28),*(undefined4 *)(param_1 + 0x30),0);
  *param_2 = uVar4;
  return;
}

