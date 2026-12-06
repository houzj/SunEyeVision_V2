// rea decompile_all
// name: FUN_180027900
// address: 0x180027900
// body: available
// range: 0x180027900-0x180028105 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


int FUN_180027900(longlong param_1,undefined8 *param_2)

{
  byte bVar1;
  int iVar2;
  undefined8 *puVar3;
  undefined1 auVar4 [16];
  undefined1 uVar5;
  char cVar6;
  uint uVar7;
  longlong lVar8;
  byte *pbVar9;
  longlong lVar10;
  _String_val<std::_Simple_types<char>_> *p_Var11;
  undefined8 uVar12;
  __uint64 _Var13;
  void *pvVar14;
  undefined8 in_stack_ffffffffffffff38;
  undefined4 uVar15;
  int local_a4;
  int local_a0;
  
  uVar15 = (undefined4)((ulonglong)in_stack_ffffffffffffff38 >> 0x20);
  local_a4 = 0;
  lVar8 = FUN_180009510(param_2);
  if (*(int *)(lVar8 + 0x450) != 0) {
    uVar5 = VM_M_SetGlobalVarLockStatus
                      (*(undefined4 *)(param_1 + 0x48),*(undefined4 *)(param_1 + 0x48),1);
    lVar8 = FUN_180009510(param_2);
    iVar2 = *(int *)(lVar8 + 0x450);
    lVar8 = FUN_180009510(param_2);
    pbVar9 = (byte *)(lVar8 + 0x129);
    lVar8 = (longlong)&DAT_180057a5c - (longlong)pbVar9;
    do {
      bVar1 = *pbVar9;
      if (bVar1 != pbVar9[lVar8]) {
        uVar7 = -(uint)(bVar1 < pbVar9[lVar8]) | 1;
        goto LAB_1800279ae;
      }
      pbVar9 = pbVar9 + 1;
    } while (bVar1 != 0);
    uVar7 = 0;
LAB_1800279ae:
    if (uVar7 == 0) {
      lVar8 = FUN_180009510(param_2);
      lVar10 = FUN_180009510(param_2);
      local_a4 = VM_M_BatchSetGlobalVarInt
                           (*(undefined8 *)(param_1 + 8),lVar10 + 0x29,
                            *(undefined8 *)(lVar8 + 0x458),iVar2,uVar5);
      if (local_a4 != 0) {
        cVar6 = HSlog_ShouldLog(4);
        if (cVar6 != '\0') {
          p_Var11 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
          uVar12 = FUN_180003ec0(p_Var11);
          HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] VM_M_BatchSetGlobalVarInt is error:[%x]",uVar12
                         ,*(undefined4 *)(param_1 + 0x48),"CVariableModuBase::ChangeVarName",0x662,
                         local_a4);
        }
        FUN_180016480((longlong)param_2);
        return local_a4;
      }
    }
    else {
      lVar8 = FUN_180009510(param_2);
      pbVar9 = (byte *)(lVar8 + 0x129);
      lVar8 = (longlong)"float" - (longlong)pbVar9;
      do {
        bVar1 = *pbVar9;
        if (bVar1 != pbVar9[lVar8]) {
          uVar7 = -(uint)(bVar1 < pbVar9[lVar8]) | 1;
          goto LAB_180027acd;
        }
        pbVar9 = pbVar9 + 1;
      } while (bVar1 != 0);
      uVar7 = 0;
LAB_180027acd:
      if (uVar7 == 0) {
        lVar8 = FUN_180009510(param_2);
        lVar10 = FUN_180009510(param_2);
        local_a4 = VM_M_BatchSetGlobalVarFloat
                             (*(undefined8 *)(param_1 + 8),lVar10 + 0x29,
                              *(undefined8 *)(lVar8 + 0x460),iVar2,uVar5);
        if (local_a4 != 0) {
          cVar6 = HSlog_ShouldLog(4);
          if (cVar6 != '\0') {
            p_Var11 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
            uVar12 = FUN_180003ec0(p_Var11);
            HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] VM_M_BatchSetGlobalVarFloat is error:[%x]",
                           uVar12,*(undefined4 *)(param_1 + 0x48),"CVariableModuBase::ChangeVarName"
                           ,0x66a,local_a4);
          }
          FUN_180016480((longlong)param_2);
          return local_a4;
        }
      }
      else {
        lVar8 = FUN_180009510(param_2);
        pbVar9 = (byte *)(lVar8 + 0x129);
        lVar8 = (longlong)"string" - (longlong)pbVar9;
        do {
          bVar1 = *pbVar9;
          if (bVar1 != pbVar9[lVar8]) {
            uVar7 = -(uint)(bVar1 < pbVar9[lVar8]) | 1;
            goto LAB_180027be6;
          }
          pbVar9 = pbVar9 + 1;
        } while (bVar1 != 0);
        uVar7 = 0;
LAB_180027be6:
        if (uVar7 == 0) {
          lVar8 = FUN_180009510(param_2);
          if (*(longlong *)(lVar8 + 0x468) != 0) {
            auVar4._8_8_ = 0;
            auVar4._0_8_ = (longlong)iVar2;
            _Var13 = SUB168(ZEXT816(0x10) * auVar4,0);
            if (SUB168(ZEXT816(0x10) * auVar4,8) != 0) {
              _Var13 = 0xffffffffffffffff;
            }
            pvVar14 = (void *)thunk_FUN_1800502e4(_Var13);
            if (pvVar14 == (void *)0x0) {
              cVar6 = HSlog_ShouldLog(4);
              if (cVar6 != '\0') {
                p_Var11 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
                uVar12 = FUN_180003ec0(p_Var11);
                HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] STRING_UNIT new memory is error",uVar12,
                               *(undefined4 *)(param_1 + 0x48),"CVariableModuBase::ChangeVarName",
                               0x675);
              }
              FUN_180016480((longlong)param_2);
              return 0;
            }
            for (local_a0 = 0; local_a0 < iVar2; local_a0 = local_a0 + 1) {
              lVar8 = FUN_180009510(param_2);
              *(undefined8 *)((longlong)pvVar14 + (longlong)local_a0 * 0x10) =
                   *(undefined8 *)(*(longlong *)(lVar8 + 0x468) + (longlong)local_a0 * 0x60);
              lVar8 = FUN_180009510(param_2);
              *(undefined4 *)((longlong)pvVar14 + (longlong)local_a0 * 0x10 + 8) =
                   *(undefined4 *)(*(longlong *)(lVar8 + 0x468) + 8 + (longlong)local_a0 * 0x60);
              lVar8 = FUN_180009510(param_2);
              *(undefined4 *)((longlong)pvVar14 + (longlong)local_a0 * 0x10 + 0xc) =
                   *(undefined4 *)(*(longlong *)(lVar8 + 0x468) + 0xc + (longlong)local_a0 * 0x60);
            }
            lVar8 = FUN_180009510(param_2);
            local_a4 = VM_M_BatchSetGlobalVarString
                                 (*(undefined8 *)(param_1 + 8),lVar8 + 0x29,pvVar14,iVar2,uVar5);
            if ((local_a4 != 0) && (cVar6 = HSlog_ShouldLog(4), cVar6 != '\0')) {
              p_Var11 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
              uVar12 = FUN_180003ec0(p_Var11);
              HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] VM_M_BatchSetGlobalVarString is error:[%x]"
                             ,uVar12,*(undefined4 *)(param_1 + 0x48),
                             "CVariableModuBase::ChangeVarName",0x680,local_a4);
            }
            operator_delete__(pvVar14);
          }
        }
        else {
          lVar8 = FUN_180009510(param_2);
          pbVar9 = (byte *)(lVar8 + 0x129);
          lVar8 = (longlong)&DAT_180058694 - (longlong)pbVar9;
          do {
            bVar1 = *pbVar9;
            if (bVar1 != pbVar9[lVar8]) {
              uVar7 = -(uint)(bVar1 < pbVar9[lVar8]) | 1;
              goto LAB_180027e80;
            }
            pbVar9 = pbVar9 + 1;
          } while (bVar1 != 0);
          uVar7 = 0;
LAB_180027e80:
          if (uVar7 == 0) {
            lVar8 = FUN_180009510(param_2);
            if ((*(longlong *)(lVar8 + 0x468) != 0) &&
               (lVar8 = FUN_180009510(param_2), **(longlong **)(lVar8 + 0x468) != 0)) {
              lVar8 = FUN_180009510(param_2);
              lVar8 = *(longlong *)(lVar8 + 0x468);
              lVar10 = FUN_180009510(param_2);
              puVar3 = *(undefined8 **)(lVar10 + 0x468);
              lVar10 = FUN_180009510(param_2);
              local_a4 = VM_M_SetGlobalVarBytes
                                   (*(undefined8 *)(param_1 + 8),lVar10 + 0x29,0,*puVar3,
                                    CONCAT44(uVar15,*(undefined4 *)(lVar8 + 8)),uVar5);
            }
          }
          else {
            lVar8 = FUN_180009510(param_2);
            pbVar9 = (byte *)(lVar8 + 0x129);
            lVar8 = (longlong)"pointset" - (longlong)pbVar9;
            do {
              bVar1 = *pbVar9;
              if (bVar1 != pbVar9[lVar8]) {
                uVar7 = -(uint)(bVar1 < pbVar9[lVar8]) | 1;
                goto LAB_180027fbb;
              }
              pbVar9 = pbVar9 + 1;
            } while (bVar1 != 0);
            uVar7 = 0;
LAB_180027fbb:
            if (((uVar7 == 0) && (lVar8 = FUN_180009510(param_2), *(longlong *)(lVar8 + 0x468) != 0)
                ) && (lVar8 = FUN_180009510(param_2), **(longlong **)(lVar8 + 0x468) != 0)) {
              lVar8 = FUN_180009510(param_2);
              lVar8 = *(longlong *)(lVar8 + 0x468);
              lVar10 = FUN_180009510(param_2);
              puVar3 = *(undefined8 **)(lVar10 + 0x468);
              lVar10 = FUN_180009510(param_2);
              local_a4 = VM_M_SetGlobalVarBytes
                                   (*(undefined8 *)(param_1 + 8),lVar10 + 0x29,0,*puVar3,
                                    CONCAT44(uVar15,*(undefined4 *)(lVar8 + 8)),uVar5);
            }
          }
        }
      }
    }
    VM_M_SetGlobalVarLockStatus(*(undefined4 *)(param_1 + 0x48),*(undefined4 *)(param_1 + 0x48),0);
  }
  FUN_180016480((longlong)param_2);
  return local_a4;
}

