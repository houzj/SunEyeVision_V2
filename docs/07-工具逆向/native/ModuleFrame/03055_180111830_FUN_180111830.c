
undefined4 FUN_180111830(longlong param_1,int param_2)

{
  int *piVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  longlong lVar6;
  undefined8 **ppuVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  longlong *plVar11;
  undefined4 uVar12;
  int local_res10 [2];
  undefined4 local_res18;
  int local_res20 [2];
  longlong local_98;
  longlong *local_90;
  longlong local_88;
  longlong *local_80;
  undefined8 *local_78;
  undefined8 *local_70;
  undefined8 *local_68;
  longlong local_60;
  undefined8 *local_58;
  undefined8 *local_50;
  int *local_48;
  int *local_40;
  undefined8 *local_38;
  undefined8 local_30;
  
  local_30 = 0xfffffffffffffffe;
  local_60 = param_1 + 0x138;
  local_res10[0] = param_2;
  iVar5 = _Mtx_lock();
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  puVar2 = *(undefined8 **)(param_1 + 0xc0);
  cVar4 = *(char *)((longlong)puVar2[1] + 0x19);
  puVar10 = puVar2;
  puVar9 = (undefined8 *)puVar2[1];
  while (cVar4 == '\0') {
    if (*(int *)(puVar9 + 4) < local_res10[0]) {
      puVar8 = (undefined8 *)puVar9[2];
      puVar9 = puVar10;
    }
    else {
      puVar8 = (undefined8 *)*puVar9;
    }
    puVar10 = puVar9;
    puVar9 = puVar8;
    cVar4 = *(char *)((longlong)puVar8 + 0x19);
  }
  if ((puVar10 == puVar2) || (local_res10[0] < *(int *)(puVar10 + 4))) {
    local_38 = puVar2;
    ppuVar7 = &local_38;
  }
  else {
    local_58 = puVar10;
    ppuVar7 = &local_58;
  }
  if (*ppuVar7 == *(undefined8 **)(param_1 + 0xc0)) {
    uVar12 = 0;
  }
  else {
    local_res20[0] = *(int *)((*ppuVar7)[5] + 0x28);
    FUN_180108f30(param_1,&local_88);
    if ((local_88 == 0) || (cVar4 = FUN_1800dd590(), cVar4 == '\0')) {
      puVar2 = *(undefined8 **)(param_1 + 0x30);
      cVar4 = *(char *)((longlong)puVar2[1] + 0x19);
      puVar10 = puVar2;
      puVar9 = (undefined8 *)puVar2[1];
      while (cVar4 == '\0') {
        if (*(int *)(puVar9 + 4) < local_res20[0]) {
          puVar8 = (undefined8 *)puVar9[2];
          puVar9 = puVar10;
        }
        else {
          puVar8 = (undefined8 *)*puVar9;
        }
        puVar10 = puVar9;
        puVar9 = puVar8;
        cVar4 = *(char *)((longlong)puVar8 + 0x19);
      }
      if ((puVar10 == puVar2) || (local_res20[0] < *(int *)(puVar10 + 4))) {
        local_40 = local_res20;
        lVar6 = FUN_18009f6e0(param_1 + 0x30,local_res20[0],&local_40);
        FUN_18009f760(param_1 + 0x30,&local_68,puVar10,lVar6 + 0x20,lVar6);
        puVar10 = local_68;
      }
      FUN_18006ded0(puVar10 + 5,local_res10);
      FUN_180085560(param_1 + 0xc0,local_res10);
      puVar2 = *(undefined8 **)(param_1 + 0xd0);
      cVar4 = *(char *)((longlong)puVar2[1] + 0x19);
      puVar10 = puVar2;
      puVar9 = (undefined8 *)puVar2[1];
      while (cVar4 == '\0') {
        if (*(int *)(puVar9 + 4) < local_res10[0]) {
          puVar8 = (undefined8 *)puVar9[2];
          puVar9 = puVar10;
        }
        else {
          puVar8 = (undefined8 *)*puVar9;
        }
        puVar10 = puVar9;
        puVar9 = puVar8;
        cVar4 = *(char *)((longlong)puVar8 + 0x19);
      }
      if ((puVar10 == puVar2) || (local_res10[0] < *(int *)(puVar10 + 4))) {
        local_48 = local_res10;
        lVar6 = FUN_18009f6e0(param_1 + 0xd0);
        FUN_18009f760(param_1 + 0xd0,&local_78,puVar10,lVar6 + 0x20,lVar6);
        puVar10 = local_78;
      }
      puVar2 = (undefined8 *)puVar10[5];
      puVar10 = (undefined8 *)*puVar2;
      while (puVar10 != puVar2) {
        local_res18 = *(undefined4 *)((longlong)puVar10 + 0x1c);
        FUN_18010aa90(param_1,&local_98,local_res18);
        plVar11 = local_90;
        if (local_98 == 0) {
          if (local_90 != (longlong *)0x0) {
            LOCK();
            plVar3 = local_90 + 1;
            *(int *)plVar3 = (int)*plVar3 + -1;
            UNLOCK();
            if ((int)*plVar3 == 0) {
              (**(code **)*local_90)(local_90);
              LOCK();
              piVar1 = (int *)((longlong)plVar11 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*local_90 + 8))();
              }
            }
          }
          cVar4 = FUN_180110a00(param_1,local_res18);
          if (cVar4 == '\0') {
            cVar4 = FUN_180110a80(param_1,local_res18);
            if (cVar4 != '\0') {
              FUN_180111830(param_1,local_res18);
            }
          }
          else {
            FUN_180110d00();
          }
        }
        else {
          if (local_90 != (longlong *)0x0) {
            LOCK();
            plVar3 = local_90 + 1;
            *(int *)plVar3 = (int)*plVar3 + -1;
            UNLOCK();
            if ((int)*plVar3 == 0) {
              (**(code **)*local_90)(local_90);
              LOCK();
              piVar1 = (int *)((longlong)plVar11 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*local_90 + 8))();
              }
            }
          }
          FUN_18010ad10(param_1,local_res18);
        }
        if (*(char *)((longlong)puVar10 + 0x19) == '\0') {
          puVar9 = (undefined8 *)puVar10[2];
          if (*(char *)((longlong)puVar9 + 0x19) == '\0') {
            cVar4 = *(char *)((longlong)*puVar9 + 0x19);
            puVar10 = puVar9;
            puVar9 = (undefined8 *)*puVar9;
            while (cVar4 == '\0') {
              cVar4 = *(char *)((longlong)*puVar9 + 0x19);
              puVar10 = puVar9;
              puVar9 = (undefined8 *)*puVar9;
            }
          }
          else {
            cVar4 = *(char *)((longlong)puVar10[1] + 0x19);
            puVar8 = (undefined8 *)puVar10[1];
            puVar9 = puVar10;
            while ((puVar10 = puVar8, cVar4 == '\0' && (puVar9 == (undefined8 *)puVar10[2]))) {
              cVar4 = *(char *)((longlong)puVar10[1] + 0x19);
              puVar8 = (undefined8 *)puVar10[1];
              puVar9 = puVar10;
            }
          }
        }
      }
      puVar2 = *(undefined8 **)(param_1 + 0x80);
      cVar4 = *(char *)((longlong)puVar2[1] + 0x19);
      puVar10 = puVar2;
      puVar9 = (undefined8 *)puVar2[1];
      while (cVar4 == '\0') {
        if (*(int *)((longlong)puVar9 + 0x1c) < local_res10[0]) {
          puVar8 = (undefined8 *)puVar9[2];
          puVar9 = puVar10;
        }
        else {
          puVar8 = (undefined8 *)*puVar9;
        }
        puVar10 = puVar9;
        puVar9 = puVar8;
        cVar4 = *(char *)((longlong)puVar8 + 0x19);
      }
      if ((puVar10 == puVar2) || (local_res10[0] < *(int *)((longlong)puVar10 + 0x1c))) {
        local_70 = puVar2;
        ppuVar7 = &local_70;
      }
      else {
        local_50 = puVar10;
        ppuVar7 = &local_50;
      }
      if (*ppuVar7 != puVar2) {
        FUN_18006ded0(param_1 + 0x80,local_res10);
      }
      FUN_180118780(param_1,local_res10[0]);
      FUN_1800e47f0(param_1 + 0xd0,local_res10);
      FUN_18011a040(param_1,local_res10[0]);
      iVar5 = local_res10[0];
      plVar11 = *(longlong **)(param_1 + 0x100);
      if (plVar11 != *(longlong **)(param_1 + 0x108)) {
        do {
          plVar3 = (longlong *)*plVar11;
          if (plVar3 != (longlong *)0x0) {
            (**(code **)(*plVar3 + 0x18))(plVar3,iVar5);
          }
          plVar11 = plVar11 + 1;
        } while (plVar11 != *(longlong **)(param_1 + 0x108));
      }
      iVar5 = local_res10[0];
      plVar11 = *(longlong **)(param_1 + 0x100);
      if (plVar11 != *(longlong **)(param_1 + 0x108)) {
        do {
          plVar3 = (longlong *)*plVar11;
          if (plVar3 != (longlong *)0x0) {
            (**(code **)(*plVar3 + 0x28))(plVar3,iVar5);
          }
          plVar11 = plVar11 + 1;
        } while (plVar11 != *(longlong **)(param_1 + 0x108));
      }
      FUN_1801131b0(param_1,local_res20[0]);
      uVar12 = 0;
    }
    else {
      uVar12 = 0xe0000300;
    }
    plVar11 = local_80;
    if (local_80 != (longlong *)0x0) {
      LOCK();
      plVar3 = local_80 + 1;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)*plVar3 == 0) {
        (**(code **)*local_80)(local_80);
        LOCK();
        piVar1 = (int *)((longlong)plVar11 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*local_80 + 8))();
        }
      }
    }
  }
  iVar5 = _Mtx_unlock(local_60);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  return uVar12;
}

