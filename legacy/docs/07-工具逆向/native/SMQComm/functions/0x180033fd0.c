// rea decompile_all
// name: FUN_180033fd0
// address: 0x180033fd0
// body: available
// range: 0x180033fd0-0x18003416d inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_180033fd0(longlong *param_1,ulonglong *param_2)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  longlong lVar7;
  undefined8 *puVar8;
  undefined1 auStack_38 [32];
  undefined1 local_18 [8];
  ulonglong local_10;
  
  local_10 = DAT_18005c000 ^ (ulonglong)auStack_38;
  puVar6 = (undefined8 *)*param_1;
  puVar2 = (undefined8 *)puVar6[1];
  puVar5 = puVar6;
  puVar8 = puVar6;
  if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
    puVar3 = puVar2;
    do {
      if ((ulonglong)puVar3[4] < *param_2) {
        puVar4 = (undefined8 *)puVar3[2];
      }
      else {
        if ((*(char *)((longlong)puVar8 + 0x19) != '\0') && (*param_2 < (ulonglong)puVar3[4])) {
          puVar8 = puVar3;
        }
        puVar4 = (undefined8 *)*puVar3;
        puVar5 = puVar3;
      }
      puVar3 = puVar4;
    } while (*(char *)((longlong)puVar4 + 0x19) == '\0');
  }
  if (*(char *)((longlong)puVar8 + 0x19) == '\0') {
    puVar2 = (undefined8 *)*puVar8;
  }
  if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
    do {
      if (*param_2 < (ulonglong)puVar2[4]) {
        puVar3 = (undefined8 *)*puVar2;
        puVar8 = puVar2;
      }
      else {
        puVar3 = (undefined8 *)puVar2[2];
      }
      puVar2 = puVar3;
    } while (*(char *)((longlong)puVar3 + 0x19) == '\0');
  }
  lVar7 = 0;
  puVar2 = puVar5;
  while (puVar2 != puVar8) {
    lVar7 = lVar7 + 1;
    if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
      puVar3 = (undefined8 *)puVar2[2];
      if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)*puVar3 + 0x19);
        puVar2 = puVar3;
        puVar3 = (undefined8 *)*puVar3;
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)*puVar3 + 0x19);
          puVar2 = puVar3;
          puVar3 = (undefined8 *)*puVar3;
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
        puVar4 = (undefined8 *)puVar2[1];
        puVar3 = puVar2;
        while ((puVar2 = puVar4, cVar1 == '\0' && (puVar3 == (undefined8 *)puVar2[2]))) {
          cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
          puVar4 = (undefined8 *)puVar2[1];
          puVar3 = puVar2;
        }
      }
    }
  }
  if ((puVar5 == (undefined8 *)*puVar6) && (puVar8 == puVar6)) {
    FUN_180030330(param_1);
  }
  else {
    while (puVar5 != puVar8) {
      puVar6 = puVar5;
      if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
        puVar6 = (undefined8 *)puVar5[2];
        if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
          cVar1 = *(char *)((longlong)*puVar6 + 0x19);
          puVar2 = (undefined8 *)*puVar6;
          while (cVar1 == '\0') {
            cVar1 = *(char *)((longlong)*puVar2 + 0x19);
            puVar6 = puVar2;
            puVar2 = (undefined8 *)*puVar2;
          }
        }
        else {
          cVar1 = *(char *)((longlong)puVar5[1] + 0x19);
          puVar3 = (undefined8 *)puVar5[1];
          puVar2 = puVar5;
          while ((puVar6 = puVar3, cVar1 == '\0' && (puVar2 == (undefined8 *)puVar6[2]))) {
            cVar1 = *(char *)((longlong)puVar6[1] + 0x19);
            puVar3 = (undefined8 *)puVar6[1];
            puVar2 = puVar6;
          }
        }
      }
      FUN_180029030(param_1,local_18,puVar5);
      puVar5 = puVar6;
    }
  }
  return lVar7;
}

