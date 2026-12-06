// rea decompile_all
// name: FUN_180035530
// address: 0x180035530
// body: available
// range: 0x180035530-0x180035790 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_180035530(longlong param_1,char *param_2,int param_3,longlong param_4)

{
  char cVar1;
  ulonglong uVar2;
  undefined1 *puVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  uint uVar6;
  uint uVar7;
  longlong *plVar8;
  undefined1 *puVar9;
  longlong *plVar10;
  longlong *plVar11;
  longlong lVar12;
  ulonglong uVar13;
  longlong *plVar14;
  longlong local_res20;
  longlong *local_78;
  longlong *local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  ulonglong local_58;
  ulonglong local_50;
  longlong local_48;
  
  local_res20 = param_4;
  if (param_3 == 0) {
    FUN_1800282a0(param_1 + 0x240);
    FUN_180033fd0(param_1 + 0x270,&local_res20);
    lVar12 = param_1 + 0x240;
    goto LAB_18003577e;
  }
  local_48 = param_1 + 0x200;
  FUN_1800282a0(local_48);
  lVar12 = 0;
  local_50 = 0xf;
  local_58 = 0;
  local_68 = 0;
  uVar7 = 0;
  if (*param_2 != '\0') {
    lVar12 = -1;
    do {
      lVar12 = lVar12 + 1;
    } while (param_2[lVar12] != '\0');
  }
  FUN_180006430(&local_68,param_2,lVar12);
  uVar5 = local_50;
  uVar4 = local_58;
  puVar3 = (undefined1 *)CONCAT71(uStack_67,local_68);
  plVar14 = *(longlong **)(param_1 + 0x230);
  cVar1 = *(char *)(plVar14[1] + 0x19);
  plVar8 = (longlong *)(param_1 + 0x230);
  local_70 = plVar14;
  plVar10 = (longlong *)plVar14[1];
  while (local_78 = plVar8, cVar1 == '\0') {
    uVar2 = plVar10[6];
    plVar8 = plVar10 + 4;
    puVar9 = &local_68;
    if (0xf < uVar5) {
      puVar9 = puVar3;
    }
    if (0xf < (ulonglong)plVar10[7]) {
      plVar8 = (longlong *)*plVar8;
    }
    uVar13 = uVar4;
    if (uVar2 < uVar4) {
      uVar13 = uVar2;
    }
    uVar6 = uVar7;
    if (uVar13 != 0) {
      uVar6 = memcmp(plVar8,puVar9,uVar13);
    }
    if (uVar6 == 0) {
      if (uVar4 <= uVar2) {
        uVar6 = (uint)(uVar2 != uVar4);
        goto LAB_180035668;
      }
LAB_180035674:
      plVar11 = (longlong *)plVar10[2];
    }
    else {
LAB_180035668:
      if ((int)uVar6 < 0) goto LAB_180035674;
      plVar11 = (longlong *)*plVar10;
      plVar14 = plVar10;
    }
    plVar8 = local_78;
    plVar10 = plVar11;
    cVar1 = *(char *)((longlong)plVar11 + 0x19);
  }
  if (plVar14 == local_70) {
LAB_1800356e4:
    local_78 = local_70;
  }
  else {
    uVar2 = plVar14[6];
    plVar10 = plVar14 + 4;
    if (0xf < (ulonglong)plVar14[7]) {
      plVar10 = (longlong *)*plVar10;
    }
    puVar9 = &local_68;
    if (0xf < uVar5) {
      puVar9 = puVar3;
    }
    uVar13 = uVar2;
    if (uVar4 < uVar2) {
      uVar13 = uVar4;
    }
    if (uVar13 != 0) {
      uVar7 = memcmp(puVar9,plVar10,uVar13);
    }
    if (uVar7 == 0) {
      if (uVar4 < uVar2) goto LAB_1800356e4;
      uVar7 = (uint)(uVar4 != uVar2);
    }
    local_78 = plVar14;
    if ((int)uVar7 < 0) goto LAB_1800356e4;
  }
  plVar14 = local_78;
  if (0xf < uVar5) {
    operator_delete(puVar3);
  }
  lVar12 = local_48;
  if (plVar14 != (longlong *)*plVar8) {
    for (plVar10 = (longlong *)plVar14[9]; plVar10 != (longlong *)plVar14[10]; plVar10 = plVar10 + 1
        ) {
      if (*plVar10 == param_4) {
        memmove(plVar10,plVar10 + 1,plVar14[10] - (longlong)(plVar10 + 1) & 0xfffffffffffffff8);
        plVar14[10] = plVar14[10] + -8;
        break;
      }
    }
    lVar12 = local_48;
    if ((plVar14[10] - plVar14[9] & 0xfffffffffffffff8U) == 0) {
      FUN_180035ba0(plVar8,&local_78,plVar14);
      lVar12 = local_48;
    }
  }
LAB_18003577e:
  FUN_1800283f0(lVar12);
  return 0;
}

