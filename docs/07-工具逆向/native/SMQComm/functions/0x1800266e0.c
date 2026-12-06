// rea decompile_all
// name: FUN_1800266e0
// address: 0x1800266e0
// body: available
// range: 0x1800266e0-0x18002678e inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_1800266e0(longlong param_1,longlong *param_2)

{
  int iVar1;
  uint uVar2;
  undefined2 *puVar3;
  uint uVar4;
  char *pcVar5;
  longlong lVar6;
  longlong lVar7;
  char *pcVar8;
  short *psVar9;
  short *psVar10;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    psVar10 = (short *)*param_2;
    pcVar8 = *(char **)(param_1 + 8);
    pcVar5 = (char *)(*(longlong *)(param_1 + 0x10) + *(longlong *)(param_1 + 8));
    lVar6 = 0;
    lVar7 = (longlong)pcVar5 - (longlong)pcVar8;
    if (pcVar5 < pcVar8) {
      lVar7 = lVar6;
    }
    psVar9 = psVar10;
    if (lVar7 != 0) {
      do {
        lVar6 = lVar6 + 1;
        psVar10 = psVar9 + 1;
        *psVar9 = (short)*pcVar8;
        pcVar8 = pcVar8 + 1;
        psVar9 = psVar10;
      } while (lVar6 != lVar7);
    }
    *param_2 = (longlong)psVar10;
  }
  puVar3 = (undefined2 *)*param_2;
  for (lVar7 = *(longlong *)(param_1 + 0x20); lVar7 != 0; lVar7 = lVar7 + -1) {
    *puVar3 = *(undefined2 *)(param_1 + 0x18);
    puVar3 = puVar3 + 1;
  }
  *param_2 = (longlong)puVar3;
  iVar1 = *(int *)(param_1 + 0x2c);
  psVar10 = puVar3 + iVar1;
  uVar4 = *(uint *)(param_1 + 0x28);
  do {
    psVar10 = psVar10 + -1;
    *psVar10 = (short)(char)(((byte)uVar4 & 7) + 0x30);
    uVar2 = uVar4 >> 3;
    uVar4 = uVar4 >> 3;
  } while (uVar2 != 0);
  *param_2 = (longlong)(puVar3 + iVar1);
  return;
}

