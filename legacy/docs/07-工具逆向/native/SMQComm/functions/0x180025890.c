// rea decompile_all
// name: FUN_180025890
// address: 0x180025890
// body: available
// range: 0x180025890-0x18002595f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180025890(longlong param_1,longlong *param_2)

{
  undefined2 *puVar1;
  char *pcVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  longlong lVar5;
  longlong lVar6;
  short *psVar7;
  short *psVar8;
  char *pcVar9;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    psVar8 = (short *)*param_2;
    pcVar9 = *(char **)(param_1 + 8);
    pcVar2 = (char *)(*(longlong *)(param_1 + 0x10) + *(longlong *)(param_1 + 8));
    lVar5 = 0;
    lVar6 = (longlong)pcVar2 - (longlong)pcVar9;
    if (pcVar2 < pcVar9) {
      lVar6 = lVar5;
    }
    psVar7 = psVar8;
    if (lVar6 != 0) {
      do {
        lVar5 = lVar5 + 1;
        psVar8 = psVar7 + 1;
        *psVar7 = (short)*pcVar9;
        pcVar9 = pcVar9 + 1;
        psVar7 = psVar8;
      } while (lVar5 != lVar6);
    }
    *param_2 = (longlong)psVar8;
  }
  puVar1 = (undefined2 *)*param_2;
  for (lVar6 = *(longlong *)(param_1 + 0x20); lVar6 != 0; lVar6 = lVar6 + -1) {
    *puVar1 = *(undefined2 *)(param_1 + 0x18);
    puVar1 = puVar1 + 1;
  }
  *param_2 = (longlong)puVar1;
  uVar3 = *(ulonglong *)(*(longlong *)(param_1 + 0x28) + 0x10);
  psVar8 = puVar1 + *(int *)(param_1 + 0x30);
  pcVar9 = "0123456789abcdef";
  psVar7 = psVar8;
  if (*(char *)(*(longlong *)(*(longlong *)(param_1 + 0x28) + 8) + 0x11) != 'x') {
    pcVar9 = "0123456789ABCDEF";
  }
  do {
    uVar4 = uVar3 >> 4;
    psVar7[-1] = (short)pcVar9[(uint)uVar3 & 0xf];
    uVar3 = uVar4;
    psVar7 = psVar7 + -1;
  } while (uVar4 != 0);
  *param_2 = (longlong)psVar8;
  return;
}

