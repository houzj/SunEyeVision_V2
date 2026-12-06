// rea decompile_all
// name: FUN_1800243b0
// address: 0x1800243b0
// body: available
// range: 0x1800243b0-0x180024525 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_1800243b0(ulonglong *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong lVar6;
  
  puVar1 = (undefined8 *)param_1[1];
  if ((param_2 < puVar1) && (puVar4 = (undefined8 *)*param_1, puVar4 <= param_2)) {
    if (puVar1 == (undefined8 *)param_1[2]) {
      FUN_180025b00((longlong *)param_1);
    }
    if ((undefined8 *)param_1[1] != (undefined8 *)0x0) {
      lVar6 = 7;
      puVar1 = (undefined8 *)((((longlong)param_2 - (longlong)puVar4) / 0x3a0) * 0x3a0 + *param_1);
      puVar4 = (undefined8 *)param_1[1];
      do {
        puVar5 = puVar4;
        puVar3 = puVar1;
        uVar2 = puVar3[1];
        *puVar5 = *puVar3;
        puVar5[1] = uVar2;
        uVar2 = puVar3[3];
        puVar5[2] = puVar3[2];
        puVar5[3] = uVar2;
        uVar2 = puVar3[5];
        puVar5[4] = puVar3[4];
        puVar5[5] = uVar2;
        uVar2 = puVar3[7];
        puVar5[6] = puVar3[6];
        puVar5[7] = uVar2;
        uVar2 = puVar3[9];
        puVar5[8] = puVar3[8];
        puVar5[9] = uVar2;
        uVar2 = puVar3[0xb];
        puVar5[10] = puVar3[10];
        puVar5[0xb] = uVar2;
        uVar2 = puVar3[0xd];
        puVar5[0xc] = puVar3[0xc];
        puVar5[0xd] = uVar2;
        uVar2 = puVar3[0xf];
        puVar5[0xe] = puVar3[0xe];
        puVar5[0xf] = uVar2;
        lVar6 = lVar6 + -1;
        puVar1 = puVar3 + 0x10;
        puVar4 = puVar5 + 0x10;
      } while (lVar6 != 0);
      uVar2 = puVar3[0x11];
      puVar5[0x10] = puVar3[0x10];
      puVar5[0x11] = uVar2;
      uVar2 = puVar3[0x13];
      puVar5[0x12] = puVar3[0x12];
      puVar5[0x13] = uVar2;
      param_1[1] = param_1[1] + 0x3a0;
      return;
    }
  }
  else {
    if (puVar1 == (undefined8 *)param_1[2]) {
      FUN_180025b00((longlong *)param_1);
    }
    if ((undefined8 *)param_1[1] != (undefined8 *)0x0) {
      lVar6 = 7;
      puVar1 = (undefined8 *)param_1[1];
      do {
        puVar3 = param_2;
        puVar4 = puVar1;
        uVar2 = puVar3[1];
        *puVar4 = *puVar3;
        puVar4[1] = uVar2;
        uVar2 = puVar3[3];
        puVar4[2] = puVar3[2];
        puVar4[3] = uVar2;
        uVar2 = puVar3[5];
        puVar4[4] = puVar3[4];
        puVar4[5] = uVar2;
        uVar2 = puVar3[7];
        puVar4[6] = puVar3[6];
        puVar4[7] = uVar2;
        uVar2 = puVar3[9];
        puVar4[8] = puVar3[8];
        puVar4[9] = uVar2;
        uVar2 = puVar3[0xb];
        puVar4[10] = puVar3[10];
        puVar4[0xb] = uVar2;
        uVar2 = puVar3[0xd];
        puVar4[0xc] = puVar3[0xc];
        puVar4[0xd] = uVar2;
        uVar2 = puVar3[0xf];
        puVar4[0xe] = puVar3[0xe];
        puVar4[0xf] = uVar2;
        lVar6 = lVar6 + -1;
        puVar1 = puVar4 + 0x10;
        param_2 = puVar3 + 0x10;
      } while (lVar6 != 0);
      uVar2 = puVar3[0x11];
      puVar4[0x10] = puVar3[0x10];
      puVar4[0x11] = uVar2;
      uVar2 = puVar3[0x13];
      puVar4[0x12] = puVar3[0x12];
      puVar4[0x13] = uVar2;
    }
  }
  param_1[1] = param_1[1] + 0x3a0;
  return;
}

