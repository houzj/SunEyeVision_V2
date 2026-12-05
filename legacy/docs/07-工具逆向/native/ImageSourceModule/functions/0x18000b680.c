// rea decompile_all
// name: FUN_18000b680
// address: 0x18000b680
// body: available
// range: 0x18000b680-0x18000b812 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


ulonglong FUN_18000b680(longlong param_1,char *param_2)

{
  char cVar1;
  char cVar2;
  ulonglong in_RAX;
  longlong lVar3;
  undefined8 *puVar4;
  char *pcVar5;
  char *pcVar6;
  char *pcVar7;
  
  pcVar7 = *(char **)(param_1 + 0x10);
  do {
    if (pcVar7 == *(char **)(param_1 + 0x18)) {
      return in_RAX & 0xffffffffffffff00;
    }
    pcVar6 = pcVar7;
    do {
      cVar1 = *pcVar6;
      cVar2 = pcVar6[(longlong)param_2 - (longlong)pcVar7];
      if (cVar1 != cVar2) break;
      pcVar6 = pcVar6 + 1;
    } while (cVar2 != '\0');
    if (cVar1 == cVar2) {
      lVar3 = FUN_18000b430(param_1,*(int *)(param_1 + 8));
      if (lVar3 == 0) goto LAB_18000b720;
      pcVar6 = param_2;
      break;
    }
    pcVar7 = pcVar7 + 0x310;
  } while( true );
  while (pcVar6 = pcVar6 + 1, cVar2 != '\0') {
    cVar1 = *pcVar6;
    cVar2 = pcVar6[lVar3 - (longlong)param_2];
    if (cVar1 != cVar2) break;
  }
  if (cVar1 == cVar2) {
    *(undefined4 *)(param_1 + 8) = 0xffffffff;
  }
LAB_18000b720:
  for (pcVar6 = *(char **)(param_1 + 0x10); pcVar6 != *(char **)(param_1 + 0x18);
      pcVar6 = pcVar6 + 0x310) {
    pcVar5 = pcVar6;
    do {
      cVar1 = *pcVar5;
      cVar2 = pcVar5[(longlong)param_2 - (longlong)pcVar6];
      if (cVar1 != cVar2) break;
      pcVar5 = pcVar5 + 1;
    } while (cVar2 != '\0');
    if (cVar1 == cVar2) {
      if ((pcVar6 != (char *)0x0) &&
         (lVar3 = FUN_18000b430(param_1,*(int *)(param_1 + 8)), lVar3 != 0)) {
        pcVar6 = *(char **)(param_1 + 0x10);
        goto joined_r0x00018000b78c;
      }
      break;
    }
  }
  goto LAB_18000b7e6;
joined_r0x00018000b78c:
  if (pcVar6 == *(char **)(param_1 + 0x18)) goto LAB_18000b7c3;
  pcVar5 = pcVar6;
  do {
    cVar1 = *pcVar5;
    cVar2 = pcVar5[(longlong)param_2 - (longlong)pcVar6];
    if (cVar1 != cVar2) break;
    pcVar5 = pcVar5 + 1;
  } while (cVar2 != '\0');
  if (cVar1 == cVar2) goto LAB_18000b7c5;
  pcVar6 = pcVar6 + 0x310;
  goto joined_r0x00018000b78c;
LAB_18000b7c3:
  pcVar6 = (char *)0x0;
LAB_18000b7c5:
  lVar3 = FUN_18000b430(param_1,*(int *)(param_1 + 8));
  if (*(int *)(pcVar6 + 0x30c) < *(int *)(lVar3 + 0x30c)) {
    *(int *)(param_1 + 8) = *(int *)(param_1 + 8) + -1;
  }
LAB_18000b7e6:
  puVar4 = FUN_18000c320((undefined8 *)(pcVar7 + 0x310),*(undefined8 **)(param_1 + 0x18),
                         (undefined8 *)pcVar7);
  *(longlong *)(param_1 + 0x18) = *(longlong *)(param_1 + 0x18) + -0x310;
  return CONCAT71((int7)((ulonglong)puVar4 >> 8),1);
}

