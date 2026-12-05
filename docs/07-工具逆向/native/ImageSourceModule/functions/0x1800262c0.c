// rea decompile_all
// name: FUN_1800262c0
// address: 0x1800262c0
// body: available
// range: 0x1800262c0-0x180026389 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 * FUN_1800262c0(longlong *param_1,ushort *param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  ushort *puVar3;
  ushort *puVar4;
  undefined8 *puVar5;
  uint uVar6;
  ulonglong uVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  
  puVar5 = (undefined8 *)*param_1;
  if (*(char *)((longlong)puVar5[1] + 0x19) == '\0') {
    uVar1 = *(ulonglong *)(param_2 + 8);
    puVar8 = (undefined8 *)puVar5[1];
    do {
      puVar3 = (ushort *)(puVar8 + 4);
      puVar4 = param_2;
      if (7 < *(ulonglong *)(param_2 + 0xc)) {
        puVar4 = *(ushort **)param_2;
      }
      uVar2 = puVar8[6];
      if (7 < (ulonglong)puVar8[7]) {
        puVar3 = *(ushort **)puVar3;
      }
      uVar7 = uVar1;
      if (uVar2 < uVar1) {
        uVar7 = uVar2;
      }
      for (; uVar7 != 0; uVar7 = uVar7 - 1) {
        if (*puVar3 != *puVar4) {
          uVar6 = 1;
          if (*puVar3 < *puVar4) {
            uVar6 = 0xffffffff;
          }
          goto LAB_180026322;
        }
        puVar3 = puVar3 + 1;
        puVar4 = puVar4 + 1;
      }
      uVar6 = 0;
LAB_180026322:
      if (uVar6 == 0) {
        if (uVar1 <= uVar2) {
          uVar6 = (uint)(uVar2 != uVar1);
          goto LAB_180026337;
        }
LAB_180026367:
        puVar9 = (undefined8 *)puVar8[2];
      }
      else {
LAB_180026337:
        if ((int)uVar6 < 0) goto LAB_180026367;
        puVar9 = (undefined8 *)*puVar8;
        puVar5 = puVar8;
      }
      puVar8 = puVar9;
    } while (*(char *)((longlong)puVar9 + 0x19) == '\0');
  }
  return puVar5;
}

