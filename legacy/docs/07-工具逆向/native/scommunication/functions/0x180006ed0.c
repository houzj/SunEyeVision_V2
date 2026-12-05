// rea decompile_all
// name: CHKR_CommunicationPCIEMq::HKR_SetOption
// address: 0x180006ed0
// body: available
// range: 0x180006ed0-0x1800073bc inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x000180006ffd) */
/* WARNING: Removing unreachable block (ram,0x0001800071b7) */
/* WARNING: Type propagation algorithm not settling */
/* public: virtual int __cdecl CHKR_CommunicationPCIEMq::HKR_SetOption(struct HKR_COMM_OPTION_INFO__
   const * __ptr64 const) __ptr64 */

int __thiscall
CHKR_CommunicationPCIEMq::HKR_SetOption
          (CHKR_CommunicationPCIEMq *this,HKR_COMM_OPTION_INFO__ *param_1)

{
  char *_Str;
  longlong lVar1;
  int iVar2;
  ulonglong uVar3;
  undefined8 uVar4;
  longlong *plVar5;
  undefined1 *puVar6;
  ulonglong uVar7;
  undefined1 auStackY_108 [32];
  uint local_d8 [2];
  undefined1 local_d0;
  undefined1 uStack_cf;
  undefined1 uStack_ce;
  undefined5 uStack_cd;
  undefined8 local_c0;
  ulonglong local_b8;
  undefined1 local_b0;
  undefined1 uStack_af;
  undefined1 uStack_ae;
  undefined5 uStack_ad;
  undefined8 local_a0;
  ulonglong local_98;
  undefined1 local_90;
  undefined7 uStack_8f;
  undefined8 local_80;
  ulonglong local_78;
  undefined1 local_70;
  undefined7 uStack_6f;
  undefined8 local_60;
  ulonglong local_58;
  undefined8 local_50;
  ulonglong local_48 [2];
  ulonglong local_38;
  ulonglong local_30;
  char local_28 [8];
  ulonglong local_20;
  ulonglong uVar8;
  
                    /* 0x6ed0  278
                       ?HKR_SetOption@CHKR_CommunicationPCIEMq@@UEAAHQEBUHKR_COMM_OPTION_INFO__@@@Z
                        */
  local_50 = 0xfffffffffffffffe;
  local_20 = DAT_18001c000 ^ (ulonglong)auStackY_108;
  if ((param_1 == (HKR_COMM_OPTION_INFO__ *)0x0) ||
     (_Str = *(char **)(param_1 + 8), _Str == (char *)0x0)) {
    return -0x1fffffff;
  }
  lVar1 = *(longlong *)(this + 0x18);
  if ((((lVar1 == 0) || (DAT_18001d740 == (code *)0x0)) || (DAT_18001d738 == (code *)0x0)) ||
     ((DAT_18001d730 == (code *)0x0 || (DAT_18001d728 == (code *)0x0)))) {
    return -0x1ffffff1;
  }
  switch(*(undefined4 *)param_1) {
  case 1:
    local_30 = 0xf;
    uVar7 = 0;
    local_38 = 0;
    local_48[0]._0_1_ = 0;
    uVar3 = uVar7;
    if (*_Str != '\0') {
      uVar3 = 0xffffffffffffffff;
      do {
        uVar3 = uVar3 + 1;
      } while (_Str[uVar3] != '\0');
    }
    FUN_180006840(local_48,_Str,uVar3);
    plVar5 = FUN_1800056b0((longlong *)local_48,(longlong *)&local_70,uVar3,3);
    local_b8 = 0xf;
    local_d0 = 0x74;
    uStack_cf = 99;
    uStack_ce = 0x70;
    local_c0 = 3;
                    /* WARNING: Ignoring partial resolution of indirect */
    uStack_cd._0_1_ = 0;
    uVar3 = FUN_180006440((undefined8 *)&local_d0,plVar5);
    if (0xf < local_b8) {
      operator_delete((void *)CONCAT53(uStack_cd,CONCAT12(uStack_ce,CONCAT11(uStack_cf,local_d0))));
    }
    local_b8 = 0xf;
    local_c0 = 0;
    local_d0 = 0;
    if (0xf < local_58) {
      operator_delete((void *)CONCAT71(uStack_6f,local_70));
    }
    local_58 = 0xf;
    local_60 = 0;
    local_70 = 0;
    if (((int)uVar3 == 0) &&
       (uVar3 = FUN_180005630((longlong *)local_48,plVar5,local_38), uVar3 != 0xffffffffffffffff)) {
      local_d8[0] = 0;
      uVar4 = FUN_1800047b0(local_d8);
      iVar2 = (int)uVar4;
      if (iVar2 != 0) goto LAB_180007103;
      local_28[0] = (char)uVar4;
      local_28[1] = '\0';
      local_28[2] = '\0';
      local_28[3] = '\0';
      local_28[4] = '\0';
      local_28[5] = '\0';
      local_28[6] = '\0';
      local_28[7] = 0;
      _snprintf_s(local_28,8,7,"%d");
      if (local_28[0] != '\0') {
        uVar8 = 0xffffffffffffffff;
        do {
          uVar7 = uVar8 + 1;
          lVar1 = uVar8 + 1;
          uVar8 = uVar7;
        } while (local_28[lVar1] != '\0');
      }
      FUN_180005790(local_48,uVar3,1,local_28,uVar7);
    }
    puVar6 = (undefined1 *)local_48;
    if (0xf < local_30) {
      puVar6 = (undefined1 *)CONCAT71(local_48[0]._1_7_,(undefined1)local_48[0]);
    }
    iVar2 = (*DAT_18001d740)(*(undefined8 *)(this + 0x18),puVar6);
    if (iVar2 != 0) {
LAB_180007103:
      iVar2 = FUN_180006940(iVar2);
      if (local_30 < 0x10) {
        return iVar2;
      }
      operator_delete((void *)CONCAT71(local_48[0]._1_7_,(undefined1)local_48[0]));
      return iVar2;
    }
    goto LAB_180007124;
  case 2:
    local_30 = 0xf;
    uVar7 = 0;
    local_38 = 0;
    local_48[0]._0_1_ = 0;
    uVar3 = uVar7;
    if (*_Str != '\0') {
      uVar3 = 0xffffffffffffffff;
      do {
        uVar3 = uVar3 + 1;
      } while (_Str[uVar3] != '\0');
    }
    FUN_180006840(local_48,_Str,uVar3);
    plVar5 = FUN_1800056b0((longlong *)local_48,(longlong *)&local_90,uVar3,3);
    local_98 = 0xf;
    local_b0 = 0x74;
    uStack_af = 99;
    uStack_ae = 0x70;
    local_a0 = 3;
                    /* WARNING: Ignoring partial resolution of indirect */
    uStack_ad._0_1_ = 0;
    uVar3 = FUN_180006440((undefined8 *)&local_b0,plVar5);
    if (0xf < local_98) {
      operator_delete((void *)CONCAT53(uStack_ad,CONCAT12(uStack_ae,CONCAT11(uStack_af,local_b0))));
    }
    local_98 = 0xf;
    local_a0 = 0;
    local_b0 = 0;
    if (0xf < local_78) {
      operator_delete((void *)CONCAT71(uStack_8f,local_90));
    }
    local_78 = 0xf;
    local_80 = 0;
    local_90 = 0;
    if (((int)uVar3 == 0) &&
       (uVar3 = FUN_180005630((longlong *)local_48,plVar5,local_38), uVar3 != 0xffffffffffffffff)) {
      local_d8[0] = 0;
      uVar4 = FUN_1800047b0(local_d8);
      iVar2 = (int)uVar4;
      if (iVar2 != 0) goto LAB_1800072c9;
      local_28[1] = '\0';
      local_28[2] = '\0';
      local_28[3] = '\0';
      local_28[4] = '\0';
      local_28[5] = '\0';
      local_28[6] = '\0';
      local_28[7] = 0;
      local_28[0] = (char)uVar4;
      _snprintf_s(local_28,8,7,"%d");
      if (local_28[0] != (char)uVar4) {
        uVar8 = 0xffffffffffffffff;
        do {
          uVar7 = uVar8 + 1;
          lVar1 = uVar8 + 1;
          uVar8 = uVar7;
        } while (local_28[lVar1] != '\0');
      }
      FUN_180005790(local_48,uVar3,1,local_28,uVar7);
    }
    puVar6 = (undefined1 *)local_48;
    if (0xf < local_30) {
      puVar6 = (undefined1 *)CONCAT71(local_48[0]._1_7_,(undefined1)local_48[0]);
    }
    iVar2 = (*DAT_18001d720)(*(undefined8 *)(this + 0x18),puVar6);
    if (iVar2 != 0) {
      iVar2 = FUN_180006940(iVar2);
LAB_1800072c9:
      if (local_30 < 0x10) {
        return iVar2;
      }
      operator_delete((void *)CONCAT71(local_48[0]._1_7_,(undefined1)local_48[0]));
      return iVar2;
    }
LAB_180007124:
    if (0xf < local_30) {
      operator_delete((void *)CONCAT71(local_48[0]._1_7_,(undefined1)local_48[0]));
    }
    break;
  case 3:
    iVar2 = (*DAT_18001d738)(lVar1,_Str,0,1);
    if (iVar2 != 0) {
      iVar2 = FUN_180006940(iVar2);
      return iVar2;
    }
    break;
  case 4:
    iVar2 = (*DAT_18001d730)(lVar1,_Str);
    if (iVar2 != 0) {
      iVar2 = FUN_180006940(iVar2);
      return iVar2;
    }
    break;
  default:
    plVar5 = FUN_1800056f0((longlong *)(this + 8),(int *)param_1);
    iVar2 = (*DAT_18001d728)(*(undefined8 *)(this + 0x18),(int)*plVar5,_Str,
                             *(undefined4 *)(param_1 + 0x18));
    if (iVar2 != 0) {
      iVar2 = FUN_180006940(iVar2);
      return iVar2;
    }
    break;
  case 0x10:
    iVar2 = atoi(_Str);
    iVar2 = (*DAT_18001d718)(*(undefined8 *)(this + 0x18),iVar2);
    if (iVar2 != 0) {
      iVar2 = FUN_180006940(iVar2);
      return iVar2;
    }
    break;
  case 0x11:
    iVar2 = (*DAT_18001d738)(lVar1,_Str,0,0);
    if (iVar2 != 0) {
      iVar2 = FUN_180006940(iVar2);
      return iVar2;
    }
  }
  return 0;
}

