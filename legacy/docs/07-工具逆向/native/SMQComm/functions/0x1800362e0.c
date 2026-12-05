// rea decompile_all
// name: FUN_1800362e0
// address: 0x1800362e0
// body: available
// range: 0x1800362e0-0x18003638e inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 * FUN_1800362e0(longlong *param_1,undefined8 *param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  uint uVar4;
  undefined8 *puVar5;
  undefined8 *_Buf2;
  undefined8 *puVar6;
  undefined8 *puVar7;
  ulonglong _Size;
  
  puVar7 = (undefined8 *)*param_1;
  if (*(char *)((longlong)puVar7[1] + 0x19) == '\0') {
    uVar1 = param_2[2];
    uVar2 = param_2[3];
    puVar6 = (undefined8 *)puVar7[1];
    do {
      puVar5 = puVar6 + 4;
      _Buf2 = param_2;
      if (0xf < uVar2) {
        _Buf2 = (undefined8 *)*param_2;
      }
      uVar3 = puVar6[6];
      if (0xf < (ulonglong)puVar6[7]) {
        puVar5 = (undefined8 *)*puVar5;
      }
      _Size = uVar1;
      if (uVar3 < uVar1) {
        _Size = uVar3;
      }
      if (_Size == 0) {
        uVar4 = 0;
      }
      else {
        uVar4 = memcmp(puVar5,_Buf2,_Size);
      }
      if (uVar4 == 0) {
        if (uVar1 <= uVar3) {
          uVar4 = (uint)(uVar3 != uVar1);
          goto LAB_18003635e;
        }
LAB_18003636a:
        puVar5 = (undefined8 *)puVar6[2];
      }
      else {
LAB_18003635e:
        if ((int)uVar4 < 0) goto LAB_18003636a;
        puVar5 = (undefined8 *)*puVar6;
        puVar7 = puVar6;
      }
      puVar6 = puVar5;
    } while (*(char *)((longlong)puVar5 + 0x19) == '\0');
  }
  return puVar7;
}

