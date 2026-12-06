
undefined8 FUN_18010ad10(longlong param_1,int param_2)

{
  int *piVar1;
  undefined4 uVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  char cVar7;
  int iVar8;
  undefined8 uVar9;
  undefined8 **ppuVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  longlong *plVar13;
  longlong lVar14;
  int local_res10 [2];
  longlong local_res18;
  undefined8 *local_res20;
  undefined8 *local_68;
  undefined8 *local_60;
  undefined8 *local_58;
  undefined8 local_50;
  longlong local_48;
  longlong *local_40;
  
  local_50 = 0xfffffffffffffffe;
  lVar14 = param_1 + 0x138;
  local_res10[0] = param_2;
  local_res18 = lVar14;
  iVar8 = _Mtx_lock(lVar14);
  if (iVar8 != 0) {
    std::_Throw_C_error(iVar8);
  }
  puVar3 = *(undefined8 **)(param_1 + 0x40);
  cVar7 = *(char *)((longlong)puVar3[1] + 0x19);
  puVar5 = puVar3;
  puVar12 = (undefined8 *)puVar3[1];
  while (cVar7 == '\0') {
    if (*(int *)(puVar12 + 4) < param_2) {
      puVar11 = (undefined8 *)puVar12[2];
      puVar12 = puVar5;
    }
    else {
      puVar11 = (undefined8 *)*puVar12;
    }
    puVar5 = puVar12;
    puVar12 = puVar11;
    cVar7 = *(char *)((longlong)puVar11 + 0x19);
  }
  if ((puVar5 == puVar3) || (param_2 < *(int *)(puVar5 + 4))) {
    local_68 = puVar3;
    ppuVar10 = &local_68;
  }
  else {
    ppuVar10 = &local_res20;
    local_res20 = puVar5;
  }
  if (*ppuVar10 == *(undefined8 **)(param_1 + 0x40)) {
    cVar7 = FUN_18001dbc0(4);
    if (cVar7 != '\0') {
      uVar9 = FUN_18001db50();
      FUN_180015b40(uVar9,4,"[%s@%d] Delete module failed, not found, id=%d",
                    "CTopoDataMgr::DeleteModule",0x1b8,param_2);
    }
    uVar9 = 0;
  }
  else {
    uVar2 = *(undefined4 *)((*ppuVar10)[5] + 0x28);
    FUN_180108f30(param_1,&local_48,uVar2);
    if ((local_48 == 0) || (cVar7 = FUN_1800dd590(), cVar7 == '\0')) {
      plVar13 = (longlong *)**(longlong **)(param_1 + 0x10);
      if (plVar13 != *(longlong **)(param_1 + 0x10)) {
        do {
          FUN_18006ded0(plVar13 + 5,local_res10);
          if (*(char *)((longlong)plVar13 + 0x19) == '\0') {
            plVar4 = (longlong *)plVar13[2];
            if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
              cVar7 = *(char *)(*plVar4 + 0x19);
              plVar13 = plVar4;
              plVar4 = (longlong *)*plVar4;
              while (cVar7 == '\0') {
                cVar7 = *(char *)(*plVar4 + 0x19);
                plVar13 = plVar4;
                plVar4 = (longlong *)*plVar4;
              }
            }
            else {
              cVar7 = *(char *)(plVar13[1] + 0x19);
              plVar6 = (longlong *)plVar13[1];
              plVar4 = plVar13;
              while ((plVar13 = plVar6, cVar7 == '\0' && (plVar4 == (longlong *)plVar13[2]))) {
                cVar7 = *(char *)(plVar13[1] + 0x19);
                plVar6 = (longlong *)plVar13[1];
                plVar4 = plVar13;
              }
            }
          }
        } while (plVar13 != *(longlong **)(param_1 + 0x10));
      }
      puVar3 = *(undefined8 **)(param_1 + 0x80);
      cVar7 = *(char *)((longlong)puVar3[1] + 0x19);
      puVar5 = puVar3;
      puVar12 = (undefined8 *)puVar3[1];
      while (cVar7 == '\0') {
        if (*(int *)((longlong)puVar12 + 0x1c) < param_2) {
          puVar11 = (undefined8 *)puVar12[2];
          puVar12 = puVar5;
        }
        else {
          puVar11 = (undefined8 *)*puVar12;
        }
        puVar5 = puVar12;
        puVar12 = puVar11;
        cVar7 = *(char *)((longlong)puVar11 + 0x19);
      }
      if ((puVar5 == puVar3) || (param_2 < *(int *)((longlong)puVar5 + 0x1c))) {
        local_58 = puVar3;
        ppuVar10 = &local_58;
      }
      else {
        local_60 = puVar5;
        ppuVar10 = &local_60;
      }
      if (*ppuVar10 != puVar3) {
        FUN_18006ded0(param_1 + 0x80,local_res10);
      }
      FUN_180118780(param_1,param_2);
      FUN_180085560(param_1 + 0x40,local_res10);
      FUN_18006ded0(param_1 + 0x70,local_res10);
      plVar13 = *(longlong **)(param_1 + 0x100);
      if (plVar13 != *(longlong **)(param_1 + 0x108)) {
        do {
          plVar4 = (longlong *)*plVar13;
          if (plVar4 != (longlong *)0x0) {
            (**(code **)(*plVar4 + 0x18))(plVar4,param_2);
          }
          plVar13 = plVar13 + 1;
        } while (plVar13 != *(longlong **)(param_1 + 0x108));
      }
      FUN_1801131b0(param_1,uVar2);
      FUN_1801e5810(&DAT_1802b2178);
      FUN_18003c420();
      FUN_1801e5770(&DAT_1802b2178);
      uVar9 = 0;
    }
    else {
      uVar9 = 0xe0000300;
    }
    plVar13 = local_40;
    if (local_40 != (longlong *)0x0) {
      LOCK();
      plVar4 = local_40 + 1;
      *(int *)plVar4 = (int)*plVar4 + -1;
      UNLOCK();
      lVar14 = local_res18;
      if ((int)*plVar4 == 0) {
        (**(code **)*local_40)(local_40);
        LOCK();
        piVar1 = (int *)((longlong)plVar13 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        lVar14 = local_res18;
        if (*piVar1 == 0) {
          (**(code **)(*local_40 + 8))();
          lVar14 = local_res18;
        }
      }
    }
  }
  iVar8 = _Mtx_unlock(lVar14);
  if (iVar8 != 0) {
    std::_Throw_C_error(iVar8);
  }
  return uVar9;
}

