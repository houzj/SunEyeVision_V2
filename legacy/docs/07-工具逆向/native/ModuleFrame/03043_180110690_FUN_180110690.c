
undefined8 FUN_180110690(longlong param_1,int param_2,undefined4 *param_3)

{
  int *piVar1;
  int iVar2;
  longlong *plVar3;
  undefined8 *puVar4;
  longlong lVar5;
  char cVar6;
  undefined8 uVar7;
  undefined8 **ppuVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined4 *puVar12;
  longlong *plVar13;
  undefined4 *puVar14;
  int local_res10 [2];
  undefined4 *local_res18;
  void *local_res20;
  longlong *plStack_88;
  undefined4 *local_80;
  longlong *plStack_78;
  longlong local_70;
  longlong *local_68;
  undefined8 *local_60;
  undefined8 *local_58 [2];
  longlong *local_48;
  undefined8 local_40;
  
  local_40 = 0xfffffffffffffffe;
  if (param_3 == (undefined4 *)0x0) {
    uVar7 = 0xe0000001;
  }
  else {
    local_res10[0] = param_2;
    local_res18 = param_3;
    cVar6 = FUN_180110a00();
    if (cVar6 == '\0') {
      uVar7 = 0xe000031a;
    }
    else {
      puVar9 = *(undefined8 **)(param_1 + 0xb0);
      cVar6 = *(char *)((longlong)puVar9[1] + 0x19);
      puVar4 = puVar9;
      puVar11 = (undefined8 *)puVar9[1];
      while (cVar6 == '\0') {
        if (*(int *)(puVar11 + 4) < local_res10[0]) {
          puVar10 = (undefined8 *)puVar11[2];
          puVar11 = puVar4;
        }
        else {
          puVar10 = (undefined8 *)*puVar11;
        }
        puVar4 = puVar11;
        puVar11 = puVar10;
        cVar6 = *(char *)((longlong)puVar10 + 0x19);
      }
      if ((puVar4 == puVar9) || (local_res10[0] < *(int *)(puVar4 + 4))) {
        local_60 = puVar9;
        ppuVar8 = &local_60;
      }
      else {
        local_58[0] = puVar4;
        ppuVar8 = local_58;
      }
      puVar9 = *ppuVar8;
      if (puVar9 == *(undefined8 **)(param_1 + 0xb0)) {
        local_res20 = operator_new(0x50);
        uVar7 = 0;
        if (local_res20 != (void *)0x0) {
          uVar7 = FUN_18011d7c0(local_res20);
        }
        local_80 = (undefined4 *)0x0;
        plStack_78 = (longlong *)0x0;
        FUN_18011c650(&local_80,uVar7);
        plVar13 = plStack_78;
        puVar12 = local_80;
        plStack_88 = plStack_78;
        puVar9 = (undefined8 *)FUN_1800854d0(param_1 + 0xb0,local_res10);
        puVar14 = puVar12;
        if (plVar13 != (longlong *)0x0) {
          LOCK();
          *(int *)(plVar13 + 1) = (int)plVar13[1] + 1;
          UNLOCK();
          plVar13 = plStack_78;
          puVar14 = local_80;
        }
        plVar3 = (longlong *)puVar9[1];
        puVar9[1] = plVar13;
        *puVar9 = puVar14;
        local_48 = plVar3;
        if (plVar3 != (longlong *)0x0) {
          LOCK();
          plVar13 = plVar3 + 1;
          *(int *)plVar13 = (int)*plVar13 + -1;
          UNLOCK();
          if ((int)*plVar13 == 0) {
            (**(code **)*plVar3)(plVar3);
            LOCK();
            piVar1 = (int *)((longlong)plVar3 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*local_48 + 8))();
            }
          }
        }
      }
      else {
        plStack_88 = (longlong *)puVar9[6];
        puVar12 = (undefined4 *)puVar9[5];
        if (plStack_88 != (longlong *)0x0) {
          LOCK();
          *(int *)(plStack_88 + 1) = (int)plStack_88[1] + 1;
          UNLOCK();
        }
      }
      if (puVar12 == (undefined4 *)0x0) {
        if (plStack_88 != (longlong *)0x0) {
          LOCK();
          plVar13 = plStack_88 + 1;
          lVar5 = *plVar13;
          *(int *)plVar13 = (int)*plVar13 + -1;
          UNLOCK();
          if ((int)lVar5 == 1) {
            (**(code **)*plStack_88)(plStack_88);
            LOCK();
            piVar1 = (int *)((longlong)plStack_88 + 0xc);
            iVar2 = *piVar1;
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (iVar2 == 1) {
              (**(code **)(*plStack_88 + 8))();
            }
          }
        }
        uVar7 = 0xe0000002;
      }
      else {
        *puVar12 = *param_3;
        puVar12[1] = param_3[1];
        puVar12[2] = param_3[2];
        puVar12[3] = param_3[3];
        puVar14 = puVar12 + 4;
        if (puVar14 != param_3 + 4) {
          FUN_180070280(puVar14);
          local_res20 = (void *)((ulonglong)local_res20 & 0xffffffffffffff00);
          FUN_180077c20(puVar14,param_3 + 4,0);
        }
        puVar14 = puVar12 + 8;
        if (puVar14 != param_3 + 8) {
          FUN_180070280(puVar14);
          FUN_180077c20(puVar14,param_3 + 8,0);
        }
        puVar14 = puVar12 + 0xc;
        if (puVar14 != param_3 + 0xc) {
          FUN_180070280(puVar14);
          FUN_180077c20(puVar14,param_3 + 0xc,0);
        }
        puVar12 = puVar12 + 0x10;
        if (puVar12 != param_3 + 0x10) {
          FUN_180070280(puVar12);
          FUN_180077c20(puVar12,param_3 + 0x10,0);
        }
        FUN_180110c70(param_1,&local_70,local_res10[0]);
        if (local_70 != 0) {
          FUN_1801131b0(param_1,*(undefined4 *)(local_70 + 0x28));
        }
        plVar13 = local_68;
        if (local_68 != (longlong *)0x0) {
          LOCK();
          plVar3 = local_68 + 1;
          lVar5 = *plVar3;
          *(int *)plVar3 = (int)*plVar3 + -1;
          UNLOCK();
          if ((int)lVar5 == 1) {
            (**(code **)*local_68)(local_68);
            LOCK();
            piVar1 = (int *)((longlong)plVar13 + 0xc);
            iVar2 = *piVar1;
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (iVar2 == 1) {
              (**(code **)(*local_68 + 8))();
            }
          }
        }
        if (plStack_88 != (longlong *)0x0) {
          LOCK();
          plVar13 = plStack_88 + 1;
          lVar5 = *plVar13;
          *(int *)plVar13 = (int)*plVar13 + -1;
          UNLOCK();
          if ((int)lVar5 == 1) {
            (**(code **)*plStack_88)(plStack_88);
            LOCK();
            piVar1 = (int *)((longlong)plStack_88 + 0xc);
            iVar2 = *piVar1;
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (iVar2 == 1) {
              (**(code **)(*plStack_88 + 8))();
            }
          }
        }
        uVar7 = 0;
      }
    }
  }
  return uVar7;
}

