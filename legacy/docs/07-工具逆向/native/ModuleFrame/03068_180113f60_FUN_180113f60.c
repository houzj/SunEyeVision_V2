
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8
FUN_180113f60(longlong param_1,undefined4 param_2,undefined4 param_3,longlong param_4,
             longlong param_5)

{
  int *piVar1;
  int iVar2;
  longlong *plVar3;
  char cVar4;
  undefined8 uVar5;
  longlong lVar6;
  longlong *plVar7;
  void *pvVar8;
  undefined1 auStack_c8 [32];
  undefined1 local_a8;
  undefined4 local_98 [2];
  undefined4 local_90 [2];
  void *local_88;
  longlong *plStack_80;
  longlong *local_70;
  undefined8 local_68;
  undefined1 local_60 [16];
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  
  local_68 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  local_98[0] = param_3;
  local_90[0] = param_2;
  cVar4 = FUN_180108eb0();
  if (cVar4 == '\0') {
    uVar5 = 0xe0000316;
  }
  else {
    cVar4 = FUN_180110a80(param_1,local_98[0]);
    if (cVar4 == '\0') {
      local_88 = operator_new(0x268);
      uVar5 = 0;
      if (local_88 != (void *)0x0) {
        uVar5 = FUN_1800a0620(local_88,local_98[0]);
      }
      local_88 = (void *)0x0;
      plStack_80 = (longlong *)0x0;
      FUN_1800eb8d0(&local_88,uVar5);
      pvVar8 = local_88;
      *(undefined4 *)((longlong)local_88 + 0x28) = local_90[0];
      *(undefined4 *)((longlong)local_88 + 0x2c) = local_98[0];
      if ((longlong)local_88 + 0xa8 != param_4) {
        FUN_180006470((longlong)local_88 + 0xa8,param_4,0,0xffffffffffffffff);
      }
      if ((longlong)pvVar8 + 200 != param_5) {
        FUN_180006470((longlong)pvVar8 + 200,param_5,0,0xffffffffffffffff);
      }
      lVar6 = FUN_1800dab80(local_50,&DAT_1802228f8);
      if ((longlong)pvVar8 + 0x88 != lVar6) {
        FUN_180006470((longlong)pvVar8 + 0x88,lVar6,0,0xffffffffffffffff);
      }
      if (0xf < local_38) {
        operator_delete(local_50[0]);
      }
      plVar7 = (longlong *)FUN_1800854d0(param_1 + 0xc0,local_98);
      if (plStack_80 != (longlong *)0x0) {
        LOCK();
        *(int *)(plStack_80 + 1) = (int)plStack_80[1] + 1;
        UNLOCK();
        pvVar8 = local_88;
      }
      plVar3 = (longlong *)plVar7[1];
      plVar7[1] = (longlong)plStack_80;
      *plVar7 = (longlong)pvVar8;
      local_70 = plVar3;
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar7 = plVar3 + 1;
        lVar6 = *plVar7;
        *(int *)plVar7 = (int)*plVar7 + -1;
        UNLOCK();
        if ((int)lVar6 == 1) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar1 = (int *)((longlong)plVar3 + 0xc);
          iVar2 = *piVar1;
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (iVar2 == 1) {
            (**(code **)(*local_70 + 8))();
          }
        }
      }
      plVar7 = plStack_80;
      uVar5 = FUN_18009e380(param_1 + 0x30,local_90);
      local_a8 = DAT_1802b2205;
      FUN_180071bb0(uVar5,local_60,0,local_98);
      plVar3 = plStack_80;
      if (plVar7 != (longlong *)0x0) {
        LOCK();
        plVar7 = plVar7 + 1;
        lVar6 = *plVar7;
        *(int *)plVar7 = (int)*plVar7 + -1;
        UNLOCK();
        if ((int)lVar6 == 1) {
          (**(code **)*plStack_80)(plStack_80);
          LOCK();
          piVar1 = (int *)((longlong)plVar3 + 0xc);
          iVar2 = *piVar1;
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (iVar2 == 1) {
            (**(code **)(*plStack_80 + 8))();
          }
        }
      }
      uVar5 = 0;
    }
    else {
      uVar5 = 0xe0000321;
    }
  }
  return uVar5;
}

