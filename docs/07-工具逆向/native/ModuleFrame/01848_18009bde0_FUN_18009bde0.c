
undefined4
FUN_18009bde0(longlong param_1,int param_2,undefined8 *param_3,undefined8 param_4,int *param_5)

{
  longlong *plVar1;
  undefined8 *puVar2;
  longlong lVar3;
  char cVar4;
  int iVar5;
  undefined4 uVar6;
  longlong lVar7;
  longlong *plVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  int *piVar12;
  undefined8 **ppuVar13;
  undefined8 *puVar14;
  longlong *plVar15;
  longlong *plVar16;
  undefined8 in_stack_ffffffffffffff58;
  undefined4 uVar17;
  undefined8 *local_78;
  undefined8 *local_70;
  longlong local_68;
  longlong local_60;
  longlong *local_58;
  undefined8 local_50;
  longlong local_48;
  undefined8 local_40;
  undefined8 uStack_38;
  
  uVar17 = (undefined4)((ulonglong)in_stack_ffffffffffffff58 >> 0x20);
  local_50 = 0xfffffffffffffffe;
  local_48 = param_1;
  iVar5 = _Mtx_lock();
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  puVar14 = *(undefined8 **)(param_1 + 8);
  cVar4 = *(char *)((longlong)puVar14[1] + 0x19);
  puVar2 = puVar14;
  puVar11 = (undefined8 *)puVar14[1];
  while (cVar4 == '\0') {
    if (*(int *)(puVar11 + 4) < param_2) {
      puVar10 = (undefined8 *)puVar11[2];
      puVar11 = puVar2;
    }
    else {
      puVar10 = (undefined8 *)*puVar11;
    }
    puVar2 = puVar11;
    puVar11 = puVar10;
    cVar4 = *(char *)((longlong)puVar10 + 0x19);
  }
  if ((puVar2 == puVar14) || (param_2 < *(int *)(puVar2 + 4))) {
    local_70 = puVar14;
    ppuVar13 = &local_70;
  }
  else {
    local_78 = puVar2;
    ppuVar13 = &local_78;
  }
  puVar2 = *ppuVar13;
  if (puVar2 == puVar14) {
    uVar6 = 0xe0000302;
  }
  else {
    uVar6 = 0;
    plVar16 = puVar2 + 5;
    local_58 = plVar16;
    lVar7 = FUN_1800202d0(plVar16,param_3);
    if ((lVar7 == *plVar16) || (iVar5 = FUN_180020a60(param_3,lVar7 + 0x20), iVar5 < 0)) {
      local_60 = *plVar16;
      plVar15 = &local_60;
    }
    else {
      local_68 = lVar7;
      plVar15 = &local_68;
    }
    lVar7 = *plVar15;
    if (lVar7 == puVar2[5]) {
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        if (0xf < (ulonglong)param_3[3]) {
          param_3 = (undefined8 *)*param_3;
        }
        uVar9 = FUN_18001db50();
        FUN_180015b40(uVar9,4,"[%s@%d] Variable not found, module id=%d, var name=%s",
                      "CGlobalVarBindingMgr::UnBindGlobalVar",CONCAT44(uVar17,0x93),param_2,param_3)
        ;
      }
      uVar6 = 0xe0000001;
    }
    else {
      plVar15 = (longlong *)**(longlong **)(lVar7 + 0x48);
      plVar8 = (longlong *)*plVar15;
      if (plVar8 != plVar15) {
        do {
          plVar1 = plVar8 + 2;
          piVar12 = (int *)*plVar1;
          if (*piVar12 == *param_5) {
            if (*piVar12 != 3) {
LAB_18009bf69:
              local_40 = 0;
              uStack_38 = 0;
              lVar3 = *plVar1;
              if (plVar8[3] != 0) {
                LOCK();
                piVar12 = (int *)(plVar8[3] + 8);
                *piVar12 = *piVar12 + 1;
                UNLOCK();
              }
              FUN_180015c40(&local_40,lVar3);
              puVar14 = &local_40;
              uVar6 = FUN_18009dd80(param_1,param_2,param_3,*(undefined4 *)(lVar7 + 0x40),puVar14);
              uVar17 = (undefined4)((ulonglong)puVar14 >> 0x20);
              cVar4 = FUN_18001dbc0(1);
              if (cVar4 != '\0') {
                lVar3 = *plVar1;
                puVar14 = param_3;
                if (0xf < (ulonglong)param_3[3]) {
                  puVar14 = (undefined8 *)*param_3;
                }
                uVar9 = FUN_18001db50();
                FUN_180015b40(uVar9,1,"[%s@%d] Remove binding info [%d,%s]->[%d,%s]",
                              "CGlobalVarBindingMgr::UnBindGlobalVar",CONCAT44(uVar17,0x85),param_2,
                              puVar14,*(undefined4 *)(lVar3 + 0x8c),lVar3 + 0x90);
                plVar16 = local_58;
              }
              FUN_18009e410(*(undefined8 *)(lVar7 + 0x48),plVar1);
              if (*(longlong *)(*(longlong *)(lVar7 + 0x48) + 8) == 0) {
                FUN_18007dcd0(plVar16,param_3);
              }
              break;
            }
            if (piVar12[0x23] == param_5[0x23]) {
              piVar12 = piVar12 + 0x24;
              lVar3 = 0x90 - (longlong)piVar12;
              do {
                iVar5 = *piVar12;
                cVar4 = *(char *)((longlong)piVar12 + (longlong)param_5 + lVar3);
                if ((char)iVar5 != cVar4) break;
                piVar12 = (int *)((longlong)piVar12 + 1);
              } while (cVar4 != '\0');
              if ((char)iVar5 == cVar4) goto LAB_18009bf69;
            }
          }
          plVar8 = (longlong *)*plVar8;
        } while (plVar8 != plVar15);
      }
    }
  }
  iVar5 = _Mtx_unlock(param_1);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  return uVar6;
}

