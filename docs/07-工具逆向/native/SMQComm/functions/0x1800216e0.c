// rea decompile_all
// name: FUN_1800216e0
// address: 0x1800216e0
// body: available
// range: 0x1800216e0-0x180021985 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ushort * FUN_1800216e0(ushort *param_1,ushort *param_2,ushort *param_3)

{
  char cVar1;
  ushort uVar2;
  uint uVar3;
  int iVar4;
  undefined4 uVar5;
  ushort *puVar6;
  ushort *puVar7;
  undefined1 auStack_48 [32];
  ushort *local_28;
  ulonglong local_20;
  
  local_20 = DAT_18005c000 ^ (ulonglong)auStack_48;
  if (*param_1 == 0x7d) {
    return param_1;
  }
  puVar6 = (ushort *)FUN_180022420();
  if (puVar6 == param_2) {
    return puVar6;
  }
  cVar1 = (char)*puVar6;
  if (cVar1 == ' ') {
    if (8 < *(int *)(param_3 + 8) - 1U) {
      FUN_1800023b0();
    }
    uVar3 = *(uint *)(param_3 + 8);
    if ((uVar3 - 1 < 7) && ((7 < uVar3 || ((0x94U >> (uVar3 & 0x1f) & 1) == 0)))) {
      FUN_1800023b0(uVar3,"format specifier requires signed argument");
    }
    *(byte *)(*(longlong *)param_3 + 0x10) = *(byte *)(*(longlong *)param_3 + 0x10) | 1;
LAB_180021807:
    puVar6 = puVar6 + 1;
  }
  else {
    if (cVar1 == '+') {
      if (8 < *(int *)(param_3 + 8) - 1U) {
        FUN_1800023b0();
      }
      uVar3 = *(uint *)(param_3 + 8);
      if ((uVar3 - 1 < 7) && ((7 < uVar3 || ((0x94U >> (uVar3 & 0x1f) & 1) == 0)))) {
        FUN_1800023b0(uVar3,"format specifier requires signed argument");
      }
      *(byte *)(*(longlong *)param_3 + 0x10) = *(byte *)(*(longlong *)param_3 + 0x10) | 3;
      goto LAB_180021807;
    }
    if (cVar1 == '-') {
      if (8 < *(int *)(param_3 + 8) - 1U) {
        FUN_1800023b0();
      }
      uVar3 = *(uint *)(param_3 + 8);
      if ((uVar3 - 1 < 7) && ((7 < uVar3 || ((0x94U >> (uVar3 & 0x1f) & 1) == 0)))) {
        FUN_1800023b0(uVar3,"format specifier requires signed argument");
      }
      *(byte *)(*(longlong *)param_3 + 0x10) = *(byte *)(*(longlong *)param_3 + 0x10) | 4;
      goto LAB_180021807;
    }
  }
  if (puVar6 == param_2) {
    return puVar6;
  }
  if (*puVar6 == 0x23) {
    if (8 < *(int *)(param_3 + 8) - 1U) {
      FUN_1800023b0();
    }
    puVar6 = puVar6 + 1;
    *(byte *)(*(longlong *)param_3 + 0x10) = *(byte *)(*(longlong *)param_3 + 0x10) | 8;
    if (puVar6 == param_2) {
      return puVar6;
    }
  }
  if (*puVar6 == 0x30) {
    if (8 < *(int *)(param_3 + 8) - 1U) {
      FUN_1800023b0();
    }
    puVar6 = puVar6 + 1;
    *(undefined4 *)(*(longlong *)param_3 + 8) = 4;
    *(undefined2 *)(*(longlong *)param_3 + 4) = 0x30;
    if (puVar6 == param_2) {
      return puVar6;
    }
  }
  puVar6 = (ushort *)FUN_180022510(puVar6,param_2,param_3);
  if (puVar6 == param_2) {
    return puVar6;
  }
  if (*puVar6 == 0x2e) {
    puVar7 = puVar6 + 1;
    local_28 = puVar7;
    if (puVar7 == param_2) {
LAB_180021978:
      FUN_1800023b0();
      return puVar7;
    }
    if (*puVar7 - 0x30 < 10) {
      uVar5 = FUN_1800225c0(&local_28,param_2);
      *(undefined4 *)(*(longlong *)param_3 + 0xc) = uVar5;
      puVar6 = local_28;
    }
    else {
      if (*puVar7 != 0x7b) goto LAB_180021978;
      puVar6 = puVar6 + 2;
      if (((puVar6 == param_2) ||
          (local_28 = param_3, puVar6 = (ushort *)FUN_180022640(puVar6,param_2,&local_28),
          puVar6 == param_2)) || (uVar2 = *puVar6, puVar6 = puVar6 + 1, uVar2 != 0x7d)) {
        FUN_1800023b0();
        return puVar6;
      }
    }
    iVar4 = *(int *)(param_3 + 8);
    if ((iVar4 - 1U < 7) || (iVar4 == 0xc)) {
      FUN_1800023b0(iVar4,"precision not allowed for this argument type");
    }
  }
  if ((puVar6 != param_2) && (uVar2 = *puVar6, uVar2 != 0x7d)) {
    puVar6 = puVar6 + 1;
    *(char *)(*(longlong *)param_3 + 0x11) = (char)uVar2;
  }
  return puVar6;
}

