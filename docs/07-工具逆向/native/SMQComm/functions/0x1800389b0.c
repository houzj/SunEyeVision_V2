// rea decompile_all
// name: FUN_1800389b0
// address: 0x1800389b0
// body: available
// range: 0x1800389b0-0x180038aa8 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_1800389b0(undefined8 *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  
  puVar2 = (undefined8 *)0x0;
  puVar1 = (undefined8 *)0x0;
  while( true ) {
    if (param_1 == (undefined8 *)0x0) {
      *param_2 = puVar2;
      return 0;
    }
    puVar3 = (undefined8 *)FUN_18003ef84(0x28,&DAT_18005ec89);
    if (puVar3 == (undefined8 *)0x0) break;
    *puVar3 = 0;
    puVar3[1] = 0;
    puVar3[2] = 0;
    puVar3[3] = 0;
    puVar3[4] = 0;
    _snprintf((char *)(puVar3 + 1),0x10,"%s");
    _snprintf((char *)(puVar3 + 3),0x10,"%s");
    puVar4 = puVar3;
    puVar5 = puVar3;
    if ((puVar2 != (undefined8 *)0x0) &&
       (puVar4 = puVar2, puVar5 = (undefined8 *)0x0, puVar1 != (undefined8 *)0x0)) {
      *puVar1 = puVar3;
      puVar5 = puVar3;
    }
    param_1 = (undefined8 *)*param_1;
    puVar2 = puVar4;
    puVar1 = puVar5;
  }
  while (puVar2 != (undefined8 *)0x0) {
    puVar1 = (undefined8 *)*puVar2;
    operator_delete(puVar2);
    puVar2 = puVar1;
  }
  return 0xffffffff;
}

