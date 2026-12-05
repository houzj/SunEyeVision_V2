// rea decompile_all
// name: FUN_180038ab0
// address: 0x180038ab0
// body: available
// range: 0x180038ab0-0x180038bb8 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_180038ab0(void *param_1,longlong param_2,undefined8 *param_3)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  int iVar7;
  undefined8 *puVar8;
  
  if (param_2 == 0) {
    return 0xffffffff;
  }
  while (iVar7 = memcmp(param_1,(void *)(param_2 + 0x50),(ulonglong)*(uint *)(param_2 + 0x58)),
        iVar7 != 0) {
    param_2 = *(longlong *)(param_2 + 8);
    if (param_2 == 0) {
      return 0;
    }
  }
  lVar1 = *(longlong *)(param_2 + 0x18);
  puVar2 = (undefined8 *)0x0;
  puVar6 = (undefined8 *)0x0;
  while( true ) {
    puVar5 = puVar6;
    puVar4 = puVar2;
    if (lVar1 == 0) {
      *param_3 = puVar5;
      return 0;
    }
    puVar8 = (undefined8 *)FUN_18003ef84(0x28,&DAT_18005ec89);
    if (puVar8 == (undefined8 *)0x0) break;
    *puVar8 = 0;
    puVar8[1] = 0;
    puVar8[2] = 0;
    puVar8[3] = 0;
    puVar8[4] = 0;
    uVar3 = *(undefined8 *)(*(longlong *)(lVar1 + 0x10) + 0x10);
    puVar8[1] = *(undefined8 *)(*(longlong *)(lVar1 + 0x10) + 8);
    puVar8[2] = uVar3;
    lVar1 = *(longlong *)(lVar1 + 8);
    puVar2 = puVar8;
    puVar6 = puVar8;
    if ((puVar5 != (undefined8 *)0x0) &&
       (puVar2 = (undefined8 *)0x0, puVar6 = puVar5, puVar4 != (undefined8 *)0x0)) {
      *puVar4 = puVar8;
      puVar2 = puVar8;
    }
  }
  while (puVar5 != (undefined8 *)0x0) {
    puVar2 = (undefined8 *)*puVar5;
    operator_delete(puVar5);
    puVar5 = puVar2;
  }
  return 0xffffffff;
}

