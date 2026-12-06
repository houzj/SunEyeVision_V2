// rea decompile_all
// name: FUN_180007a00
// address: 0x180007a00
// body: available
// range: 0x180007a00-0x180007c97 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong * FUN_180007a00(longlong *param_1,longlong *param_2,longlong *param_3)

{
  char cVar1;
  uint uVar2;
  int iVar3;
  longlong lVar4;
  undefined4 uVar5;
  longlong *plVar6;
  longlong *plVar7;
  undefined1 auStack_48 [32];
  longlong *local_28;
  ulonglong local_20;
  
  local_20 = DAT_18005c000 ^ (ulonglong)auStack_48;
  if ((char)*param_1 == '}') {
    return param_1;
  }
  plVar6 = (longlong *)FUN_1800087a0();
  if (plVar6 == param_2) {
    return plVar6;
  }
  cVar1 = (char)*plVar6;
  if (cVar1 == ' ') {
    if (8 < (int)param_3[2] - 1U) {
      FUN_1800023b0();
    }
    uVar2 = *(uint *)(param_3 + 2);
    if ((uVar2 - 1 < 7) && ((7 < uVar2 || ((0x94U >> (uVar2 & 0x1f) & 1) == 0)))) {
      FUN_1800023b0(uVar2,"format specifier requires signed argument");
    }
    *(byte *)(*param_3 + 0x10) = *(byte *)(*param_3 + 0x10) | 1;
LAB_180007b26:
    plVar6 = (longlong *)((longlong)plVar6 + 1);
  }
  else {
    if (cVar1 == '+') {
      if (8 < (int)param_3[2] - 1U) {
        FUN_1800023b0();
      }
      uVar2 = *(uint *)(param_3 + 2);
      if ((uVar2 - 1 < 7) && ((7 < uVar2 || ((0x94U >> (uVar2 & 0x1f) & 1) == 0)))) {
        FUN_1800023b0(uVar2,"format specifier requires signed argument");
      }
      *(byte *)(*param_3 + 0x10) = *(byte *)(*param_3 + 0x10) | 3;
      goto LAB_180007b26;
    }
    if (cVar1 == '-') {
      if (8 < (int)param_3[2] - 1U) {
        FUN_1800023b0();
      }
      uVar2 = *(uint *)(param_3 + 2);
      if ((uVar2 - 1 < 7) && ((7 < uVar2 || ((0x94U >> (uVar2 & 0x1f) & 1) == 0)))) {
        FUN_1800023b0(uVar2,"format specifier requires signed argument");
      }
      *(byte *)(*param_3 + 0x10) = *(byte *)(*param_3 + 0x10) | 4;
      goto LAB_180007b26;
    }
  }
  if (plVar6 == param_2) {
    return plVar6;
  }
  if ((char)*plVar6 == '#') {
    if (8 < (int)param_3[2] - 1U) {
      FUN_1800023b0();
    }
    plVar6 = (longlong *)((longlong)plVar6 + 1);
    *(byte *)(*param_3 + 0x10) = *(byte *)(*param_3 + 0x10) | 8;
    if (plVar6 == param_2) {
      return plVar6;
    }
  }
  if ((char)*plVar6 == '0') {
    if (8 < (int)param_3[2] - 1U) {
      FUN_1800023b0();
    }
    plVar6 = (longlong *)((longlong)plVar6 + 1);
    *(undefined4 *)(*param_3 + 8) = 4;
    *(undefined2 *)(*param_3 + 4) = 0x30;
    if (plVar6 == param_2) {
      return plVar6;
    }
  }
  plVar6 = (longlong *)FUN_180008890(plVar6,param_2,param_3);
  if (plVar6 == param_2) {
    return plVar6;
  }
  if ((char)*plVar6 == '.') {
    plVar7 = (longlong *)((longlong)plVar6 + 1);
    local_28 = plVar7;
    if (plVar7 == param_2) {
LAB_180007c8a:
      FUN_1800023b0();
      return plVar7;
    }
    if ((int)*(char *)plVar7 - 0x30U < 10) {
      uVar5 = FUN_180008990(&local_28,param_2);
      *(undefined4 *)(*param_3 + 0xc) = uVar5;
      plVar6 = local_28;
    }
    else {
      if (*(char *)plVar7 != 0x7b) goto LAB_180007c8a;
      plVar6 = (longlong *)((longlong)plVar6 + 2);
      if (((plVar6 == param_2) ||
          (local_28 = param_3, plVar6 = (longlong *)FUN_180008a10(plVar6,param_2,&local_28),
          plVar6 == param_2)) ||
         (lVar4 = *plVar6, plVar6 = (longlong *)((longlong)plVar6 + 1), (char)lVar4 != '}')) {
        FUN_1800023b0();
        return plVar6;
      }
    }
    iVar3 = (int)param_3[2];
    if ((iVar3 - 1U < 7) || (iVar3 == 0xc)) {
      FUN_1800023b0(iVar3,"precision not allowed for this argument type");
    }
  }
  if ((plVar6 != param_2) && (lVar4 = *plVar6, (char)lVar4 != '}')) {
    plVar6 = (longlong *)((longlong)plVar6 + 1);
    *(char *)(*param_3 + 0x11) = (char)lVar4;
  }
  return plVar6;
}

