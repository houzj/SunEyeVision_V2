// rea decompile_all
// name: FUN_1800228b0
// address: 0x1800228b0
// body: available
// range: 0x1800228b0-0x1800229a9 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 * FUN_1800228b0(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  undefined8 uVar4;
  ulonglong uVar5;
  ushort *puVar6;
  ushort *puVar7;
  int iVar8;
  undefined8 *puVar9;
  
  puVar9 = (undefined8 *)*param_1;
  puVar1 = puVar9 + (ulonglong)*(uint *)(param_1 + 1) * 5;
  if (puVar9 != puVar1) {
    uVar3 = param_3[1];
    do {
      puVar7 = (ushort *)*puVar9;
      uVar2 = puVar9[1];
      uVar5 = uVar3;
      puVar6 = (ushort *)*param_3;
      if (uVar2 < uVar3) {
        uVar5 = uVar2;
      }
      for (; uVar5 != 0; uVar5 = uVar5 - 1) {
        if (*puVar7 != *puVar6) {
          iVar8 = 1;
          if (*puVar7 < *puVar6) {
            iVar8 = -1;
          }
          goto LAB_180022940;
        }
        puVar7 = puVar7 + 1;
        puVar6 = puVar6 + 1;
      }
      iVar8 = 0;
LAB_180022940:
      if (iVar8 == 0) {
        if (uVar2 == uVar3) {
LAB_180022995:
          uVar4 = puVar9[3];
          *param_2 = puVar9[2];
          param_2[1] = uVar4;
          param_2[2] = puVar9[4];
          return param_2;
        }
        iVar8 = 1;
        if (uVar2 < uVar3) {
          iVar8 = -1;
        }
        if (iVar8 == 0) goto LAB_180022995;
      }
      puVar9 = puVar9 + 5;
    } while (puVar9 != puVar1);
  }
  *(undefined4 *)param_2 = 0;
  *(undefined4 *)(param_2 + 2) = 0;
  return param_2;
}

