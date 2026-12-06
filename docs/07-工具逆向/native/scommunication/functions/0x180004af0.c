// rea decompile_all
// name: CHKR_CommunicationNanomsg::HKR_SetOption
// address: 0x180004af0
// body: available
// range: 0x180004af0-0x180004deb inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x000180004c97) */
/* WARNING: Type propagation algorithm not settling */
/* public: virtual int __cdecl CHKR_CommunicationNanomsg::HKR_SetOption(struct
   HKR_COMM_OPTION_INFO__ const * __ptr64 const) __ptr64 */

int __thiscall
CHKR_CommunicationNanomsg::HKR_SetOption
          (CHKR_CommunicationNanomsg *this,HKR_COMM_OPTION_INFO__ *param_1)

{
  int iVar1;
  char *pcVar2;
  longlong lVar3;
  int iVar4;
  longlong *plVar5;
  longlong *plVar6;
  ulonglong uVar7;
  undefined8 uVar8;
  undefined1 *puVar9;
  ulonglong uVar10;
  undefined1 auStackY_c8 [32];
  uint local_98 [2];
  undefined1 local_90;
  undefined1 uStack_8f;
  undefined1 uStack_8e;
  undefined5 uStack_8d;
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
  ulonglong uVar11;
  
                    /* 0x4af0  277
                       ?HKR_SetOption@CHKR_CommunicationNanomsg@@UEAAHQEBUHKR_COMM_OPTION_INFO__@@@Z
                        */
  local_50 = 0xfffffffffffffffe;
  local_20 = DAT_18001c000 ^ (ulonglong)auStackY_c8;
  if ((param_1 == (HKR_COMM_OPTION_INFO__ *)0x0) ||
     (pcVar2 = *(char **)(param_1 + 8), pcVar2 == (char *)0x0)) {
    return -0x1fffffff;
  }
  iVar4 = *(int *)(this + 8);
  if ((((iVar4 == 0) || (DAT_18001d6a0 == (code *)0x0)) || (DAT_18001d698 == (code *)0x0)) ||
     (DAT_18001d690 == (code *)0x0)) {
    return -0x1ffffff1;
  }
  iVar1 = *(int *)param_1;
  if (iVar1 != 1) {
    if (iVar1 != 2) {
      if (iVar1 == 3) {
        iVar4 = (*DAT_18001d698)(iVar4,pcVar2);
        if (iVar4 < 0) {
          return -0x1ffffefb;
        }
        return iVar4;
      }
      if (iVar1 != 4) {
        if (iVar1 == 0x10) {
          if (*(void **)(this + 0x10) == (void *)0x0) {
            return 0;
          }
          free(*(void **)(this + 0x10));
          *(undefined8 *)(this + 0x10) = 0;
          return 0;
        }
        plVar5 = FUN_1800056f0(&DAT_18001d888,(int *)param_1);
        plVar6 = FUN_1800056f0(&DAT_18001d898,(int *)param_1);
        iVar4 = (*DAT_18001d690)(*(undefined4 *)(this + 8),(int)*plVar6,(int)*plVar5,pcVar2);
        if (-1 < iVar4) {
          return 0;
        }
        return iVar4;
      }
    }
    iVar4 = (*DAT_18001d688)(iVar4,*(undefined4 *)pcVar2);
    if (-1 < iVar4) {
      return 0;
    }
    return -0x1ffffeff;
  }
  local_30 = 0xf;
  uVar10 = 0;
  local_38 = 0;
  local_48[0]._0_1_ = 0;
  uVar7 = uVar10;
  if (*pcVar2 != '\0') {
    uVar7 = 0xffffffffffffffff;
    do {
      uVar7 = uVar7 + 1;
    } while (pcVar2[uVar7] != '\0');
  }
  FUN_180006840(local_48,pcVar2,uVar7);
  plVar5 = FUN_1800056b0((longlong *)local_48,(longlong *)&local_70,uVar7,3);
  local_78 = 0xf;
  local_90 = 0x74;
  uStack_8f = 99;
  uStack_8e = 0x70;
  local_80 = 3;
                    /* WARNING: Ignoring partial resolution of indirect */
  uStack_8d._0_1_ = 0;
  uVar7 = FUN_180006440((undefined8 *)&local_90,plVar5);
  if (0xf < local_78) {
    operator_delete((void *)CONCAT53(uStack_8d,CONCAT12(uStack_8e,CONCAT11(uStack_8f,local_90))));
  }
  local_78 = 0xf;
  local_80 = 0;
  local_90 = 0;
  if (0xf < local_58) {
    operator_delete((void *)CONCAT71(uStack_6f,local_70));
  }
  local_58 = 0xf;
  local_60 = 0;
  local_70 = 0;
  if (((int)uVar7 == 0) &&
     (uVar7 = FUN_180005630((longlong *)local_48,plVar5,local_38), uVar7 != 0xffffffffffffffff)) {
    local_98[0] = 0;
    uVar8 = FUN_1800047b0(local_98);
    iVar4 = (int)uVar8;
    if (iVar4 != 0) goto LAB_180004da7;
    local_28[1] = '\0';
    local_28[2] = '\0';
    local_28[3] = '\0';
    local_28[4] = '\0';
    local_28[5] = '\0';
    local_28[6] = '\0';
    local_28[7] = 0;
    local_28[0] = (char)uVar8;
    _snprintf_s(local_28,8,7,"%d");
    if (local_28[0] != (char)uVar8) {
      uVar11 = 0xffffffffffffffff;
      do {
        uVar10 = uVar11 + 1;
        lVar3 = uVar11 + 1;
        uVar11 = uVar10;
      } while (local_28[lVar3] != '\0');
    }
    FUN_180005790(local_48,uVar7,1,local_28,uVar10);
  }
  puVar9 = (undefined1 *)local_48;
  if (0xf < local_30) {
    puVar9 = (undefined1 *)CONCAT71(local_48[0]._1_7_,(undefined1)local_48[0]);
  }
  iVar4 = (*DAT_18001d6a0)(*(undefined4 *)(this + 8),puVar9);
  if (iVar4 < 0) {
    iVar4 = -0x1ffffeff;
  }
LAB_180004da7:
  if (0xf < local_30) {
    operator_delete((void *)CONCAT71(local_48[0]._1_7_,(undefined1)local_48[0]));
  }
  return iVar4;
}

