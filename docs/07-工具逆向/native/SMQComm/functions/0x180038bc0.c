// rea decompile_all
// name: FUN_180038bc0
// address: 0x180038bc0
// body: available
// range: 0x180038bc0-0x180038c78 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_180038bc0(longlong param_1,undefined8 *param_2)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  
  puVar2 = (undefined8 *)0x0;
  puVar6 = (undefined8 *)0x0;
  do {
    if (param_1 == 0) {
      *param_2 = puVar6;
      return 0;
    }
    puVar8 = puVar2;
    puVar9 = puVar6;
    if (*(longlong *)(param_1 + 0x10) != 0) {
      puVar7 = (undefined8 *)FUN_18003ef84(0x28,&DAT_18005ec89);
      if (puVar7 == (undefined8 *)0x0) {
        while (puVar6 != (undefined8 *)0x0) {
          puVar2 = (undefined8 *)*puVar6;
          operator_delete(puVar6);
          puVar6 = puVar2;
        }
        return 0xffffffff;
      }
      *puVar7 = 0;
      puVar7[1] = 0;
      puVar7[2] = 0;
      puVar7[3] = 0;
      puVar7[4] = 0;
      lVar1 = *(longlong *)(param_1 + 0x10);
      uVar3 = *(undefined4 *)(lVar1 + 0xc);
      uVar4 = *(undefined4 *)(lVar1 + 0x10);
      uVar5 = *(undefined4 *)(lVar1 + 0x14);
      *(undefined4 *)(puVar7 + 1) = *(undefined4 *)(lVar1 + 8);
      *(undefined4 *)((longlong)puVar7 + 0xc) = uVar3;
      *(undefined4 *)(puVar7 + 2) = uVar4;
      *(undefined4 *)((longlong)puVar7 + 0x14) = uVar5;
      puVar8 = puVar7;
      puVar9 = puVar7;
      if ((puVar6 != (undefined8 *)0x0) &&
         (puVar8 = puVar2, puVar9 = puVar6, puVar2 != (undefined8 *)0x0)) {
        *puVar2 = puVar7;
        puVar8 = puVar7;
      }
    }
    param_1 = *(longlong *)(param_1 + 8);
    puVar2 = puVar8;
    puVar6 = puVar9;
  } while( true );
}

