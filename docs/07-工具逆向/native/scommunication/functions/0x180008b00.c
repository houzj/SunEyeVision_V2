// rea decompile_all
// name: CHKR_CommunicationHkrmq::HKR_SetOption
// address: 0x180008b00
// body: available
// range: 0x180008b00-0x180009000 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x000180008c4d) */
/* WARNING: Removing unreachable block (ram,0x000180008e03) */
/* public: virtual int __cdecl CHKR_CommunicationHkrmq::HKR_SetOption(struct HKR_COMM_OPTION_INFO__
   const * __ptr64 const) __ptr64 */

int __thiscall
CHKR_CommunicationHkrmq::HKR_SetOption
          (CHKR_CommunicationHkrmq *this,HKR_COMM_OPTION_INFO__ *param_1)

{
  char *pcVar1;
  longlong lVar2;
  code *pcVar3;
  undefined4 uVar4;
  int iVar5;
  ulonglong uVar6;
  undefined8 uVar7;
  longlong *plVar8;
  undefined1 *puVar9;
  ulonglong uVar10;
  undefined1 auStackY_1a8 [32];
  uint local_178 [2];
  undefined1 local_170;
  undefined1 uStack_16f;
  undefined1 uStack_16e;
  undefined5 uStack_16d;
  undefined8 local_160;
  ulonglong local_158;
  undefined1 local_150;
  undefined1 uStack_14f;
  undefined1 uStack_14e;
  undefined5 uStack_14d;
  undefined8 local_140;
  ulonglong local_138;
  undefined1 local_130;
  undefined7 uStack_12f;
  undefined8 local_120;
  ulonglong local_118;
  undefined1 local_110;
  undefined7 uStack_10f;
  undefined8 local_100;
  ulonglong local_f8;
  undefined8 local_f0;
  char *local_e8;
  undefined1 local_e0;
  undefined4 local_dc;
  undefined1 local_d8 [128];
  undefined1 local_58;
  undefined7 uStack_57;
  ulonglong local_48;
  ulonglong local_40;
  char local_38 [8];
  ulonglong local_30;
  ulonglong uVar11;
  
                    /* 0x8b00  276
                       ?HKR_SetOption@CHKR_CommunicationHkrmq@@UEAAHQEBUHKR_COMM_OPTION_INFO__@@@Z
                        */
  pcVar3 = DAT_18001d7b8;
  local_f0 = 0xfffffffffffffffe;
  local_30 = DAT_18001c000 ^ (ulonglong)auStackY_1a8;
  if ((param_1 == (HKR_COMM_OPTION_INFO__ *)0x0) ||
     (pcVar1 = *(char **)(param_1 + 8), pcVar1 == (char *)0x0)) {
    return -0x1fffffff;
  }
  lVar2 = *(longlong *)(this + 0x18);
  if (((((lVar2 == 0) || (DAT_18001d7c8 == (code *)0x0)) || (DAT_18001d7c0 == (code *)0x0)) ||
      ((DAT_18001d7b8 == (code *)0x0 || (DAT_18001d7b0 == (code *)0x0)))) ||
     (DAT_18001d7a8 == (code *)0x0)) {
    return -0x1ffffff1;
  }
  switch(*(undefined4 *)param_1) {
  case 1:
    local_40 = 0xf;
    uVar10 = 0;
    local_48 = 0;
    local_58 = 0;
    uVar6 = uVar10;
    if (*pcVar1 != '\0') {
      uVar6 = 0xffffffffffffffff;
      do {
        uVar6 = uVar6 + 1;
      } while (pcVar1[uVar6] != '\0');
    }
    FUN_180006840((ulonglong *)&local_58,pcVar1,uVar6);
    plVar8 = FUN_1800056b0((longlong *)&local_58,(longlong *)&local_110,uVar6,3);
    local_158 = 0xf;
    local_170 = 0x74;
    uStack_16f = 99;
    uStack_16e = 0x70;
    local_160 = 3;
                    /* WARNING: Ignoring partial resolution of indirect */
    uStack_16d._0_1_ = 0;
    uVar6 = FUN_180006440((undefined8 *)&local_170,plVar8);
    if (0xf < local_158) {
      operator_delete((void *)CONCAT53(uStack_16d,
                                       CONCAT12(uStack_16e,CONCAT11(uStack_16f,local_170))));
    }
    local_158 = 0xf;
    local_160 = 0;
    local_170 = 0;
    if (0xf < local_f8) {
      operator_delete((void *)CONCAT71(uStack_10f,local_110));
    }
    local_f8 = 0xf;
    local_100 = 0;
    local_110 = 0;
    if (((int)uVar6 == 0) &&
       (uVar6 = FUN_180005630((longlong *)&local_58,plVar8,local_48), uVar6 != 0xffffffffffffffff))
    {
      local_178[0] = 0;
      uVar7 = FUN_1800047b0(local_178);
      iVar5 = (int)uVar7;
      if (iVar5 != 0) goto LAB_180008d69;
      local_38[1] = '\0';
      local_38[2] = '\0';
      local_38[3] = '\0';
      local_38[4] = '\0';
      local_38[5] = '\0';
      local_38[6] = '\0';
      local_38[7] = 0;
      local_38[0] = (char)uVar7;
      _snprintf_s(local_38,8,7,"%d");
      if (local_38[0] != (char)uVar7) {
        uVar11 = 0xffffffffffffffff;
        do {
          uVar10 = uVar11 + 1;
          lVar2 = uVar11 + 1;
          uVar11 = uVar10;
        } while (local_38[lVar2] != '\0');
      }
      FUN_180005790((ulonglong *)&local_58,uVar6,1,local_38,uVar10);
    }
    puVar9 = &local_58;
    if (0xf < local_40) {
      puVar9 = (undefined1 *)CONCAT71(uStack_57,local_58);
    }
    iVar5 = (*DAT_18001d7c8)(*(undefined8 *)(this + 0x18),puVar9);
    if (iVar5 == 0) {
LAB_180008f23:
      if (0xf < local_40) {
        operator_delete((void *)CONCAT71(uStack_57,local_58));
      }
      return 0;
    }
    iVar5 = FUN_180008580(iVar5);
    goto LAB_180008d69;
  case 2:
    local_40 = 0xf;
    uVar10 = 0;
    local_48 = 0;
    local_58 = 0;
    uVar6 = uVar10;
    if (*pcVar1 != '\0') {
      uVar6 = 0xffffffffffffffff;
      do {
        uVar6 = uVar6 + 1;
      } while (pcVar1[uVar6] != '\0');
    }
    FUN_180006840((ulonglong *)&local_58,pcVar1,uVar6);
    plVar8 = FUN_1800056b0((longlong *)&local_58,(longlong *)&local_130,uVar6,3);
    local_138 = 0xf;
    local_150 = 0x74;
    uStack_14f = 99;
    uStack_14e = 0x70;
    local_140 = 3;
                    /* WARNING: Ignoring partial resolution of indirect */
    uStack_14d._0_1_ = 0;
    uVar6 = FUN_180006440((undefined8 *)&local_150,plVar8);
    if (0xf < local_138) {
      operator_delete((void *)CONCAT53(uStack_14d,
                                       CONCAT12(uStack_14e,CONCAT11(uStack_14f,local_150))));
    }
    local_138 = 0xf;
    local_140 = 0;
    local_150 = 0;
    if (0xf < local_118) {
      operator_delete((void *)CONCAT71(uStack_12f,local_130));
    }
    local_118 = 0xf;
    local_120 = 0;
    local_130 = 0;
    if (((int)uVar6 == 0) &&
       (uVar6 = FUN_180005630((longlong *)&local_58,plVar8,local_48), uVar6 != 0xffffffffffffffff))
    {
      local_178[0] = 0;
      uVar7 = FUN_1800047b0(local_178);
      iVar5 = (int)uVar7;
      if (iVar5 != 0) goto LAB_180008d69;
      local_38[1] = '\0';
      local_38[2] = '\0';
      local_38[3] = '\0';
      local_38[4] = '\0';
      local_38[5] = '\0';
      local_38[6] = '\0';
      local_38[7] = 0;
      local_38[0] = (char)uVar7;
      _snprintf_s(local_38,8,7,"%d");
      if (local_38[0] != (char)uVar7) {
        uVar11 = 0xffffffffffffffff;
        do {
          uVar10 = uVar11 + 1;
          lVar2 = uVar11 + 1;
          uVar11 = uVar10;
        } while (local_38[lVar2] != '\0');
      }
      FUN_180005790((ulonglong *)&local_58,uVar6,1,local_38,uVar10);
    }
    puVar9 = &local_58;
    if (0xf < local_40) {
      puVar9 = (undefined1 *)CONCAT71(uStack_57,local_58);
    }
    iVar5 = (*DAT_18001d7a0)(*(undefined8 *)(this + 0x18),puVar9);
    if (-1 < iVar5) goto LAB_180008f23;
    iVar5 = FUN_180008580(iVar5);
LAB_180008d69:
    if (0xf < local_40) {
      operator_delete((void *)CONCAT71(uStack_57,local_58));
    }
    break;
  case 3:
    uVar4 = (*DAT_18001d7c0)(lVar2,pcVar1,0);
    iVar5 = FUN_180008580(uVar4);
    break;
  case 4:
    uVar4 = (*DAT_18001d7b0)(lVar2,pcVar1);
    iVar5 = FUN_180008580(uVar4);
    break;
  default:
    plVar8 = FUN_1800056f0((longlong *)(this + 8),(int *)param_1);
    uVar4 = (*DAT_18001d7a8)(*(undefined8 *)(this + 0x18),(int)*plVar8,pcVar1,
                             *(undefined4 *)(param_1 + 0x18));
    iVar5 = FUN_180008580(uVar4);
    break;
  case 0x10:
    uVar4 = (*DAT_18001d798)(lVar2,*(undefined4 *)pcVar1);
    iVar5 = FUN_180008580(uVar4);
    break;
  case 0x11:
    memset(local_d8,0,0x80);
    local_e0 = 0;
    local_dc = 0;
    local_e8 = pcVar1;
    uVar4 = (*pcVar3)(lVar2,&local_e8);
    iVar5 = FUN_180008580(uVar4);
  }
  return iVar5;
}

