
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

longlong FUN_18008e7e0(longlong param_1)

{
  int *piVar1;
  char cVar2;
  longlong *plVar3;
  undefined8 uVar4;
  int *piVar5;
  longlong lVar6;
  longlong *plVar7;
  longlong *plVar8;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar9;
  void *local_res10;
  undefined8 local_res18;
  undefined8 *local_res20;
  longlong *local_88;
  undefined8 local_80;
  undefined1 local_78 [8];
  undefined8 local_70;
  longlong *plStack_68;
  longlong local_60;
  undefined8 local_58;
  undefined8 uStack_50;
  longlong local_48 [2];
  longlong *local_38;
  
  local_80 = 0xfffffffffffffffe;
  uVar4 = 0;
  if ((DAT_1802b3b30 & 1) == 0) {
    DAT_1802b3b30 = DAT_1802b3b30 | 1;
    local_res10 = operator_new(0xb0);
    if (local_res10 != (void *)0x0) {
      uVar4 = FUN_1800c92a0(local_res10);
    }
    local_res10 = (void *)((ulonglong)local_res10 & 0xffffffff00000000);
    local_70 = 0;
    plStack_68 = (longlong *)0x0;
    FUN_180091ed0(&local_70,uVar4);
    piVar5 = (int *)FUN_180091a60(local_48,&local_res10,&local_70);
    local_60 = (longlong)*piVar5;
    piVar1 = piVar5 + 2;
    local_58 = 0;
    uStack_50 = 0;
    if ((int *)&local_58 != piVar1) {
      uStack_50 = *(undefined8 *)(piVar5 + 4);
      piVar5[4] = 0;
      piVar5[5] = 0;
      local_58 = *(undefined8 *)piVar1;
      piVar1[0] = 0;
      piVar1[1] = 0;
    }
    if (local_38 != (longlong *)0x0) {
      LOCK();
      plVar8 = local_38 + 1;
      *(int *)plVar8 = (int)*plVar8 + -1;
      UNLOCK();
      if ((int)*plVar8 == 0) {
        (**(code **)*local_38)(local_38);
        LOCK();
        piVar1 = (int *)((longlong)local_38 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*local_38 + 8))(local_38);
        }
      }
    }
    plVar8 = plStack_68;
    if (plStack_68 != (longlong *)0x0) {
      LOCK();
      plVar7 = plStack_68 + 1;
      *(int *)plVar7 = (int)*plVar7 + -1;
      UNLOCK();
      if ((int)*plVar7 == 0) {
        (**(code **)*plStack_68)(plStack_68);
        LOCK();
        piVar1 = (int *)((longlong)plVar8 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plStack_68 + 8))();
        }
      }
    }
    DAT_1802b3b38 = (longlong *)0x0;
    _DAT_1802b3b40 = 0;
    DAT_1802b3b38 = (longlong *)FUN_18003c820();
    plVar8 = &local_60;
    uVar9 = extraout_XMM0_Da;
    do {
      plVar7 = DAT_1802b3b38;
      lVar6 = FUN_180092600(uVar9,plVar8);
      uVar9 = FUN_180091f80(&DAT_1802b3b38,local_78,plVar7,lVar6 + 0x20,lVar6);
      plVar8 = plVar8 + 3;
    } while (plVar8 != local_48);
    _eh_vector_destructor_iterator_(&local_60,0x18,1,FUN_18007d000);
    atexit(FUN_180202ea0);
  }
  if ((DAT_1802b229e == '\0') || (param_1 == 0)) {
    local_res18 = 0;
    cVar2 = *(char *)(DAT_1802b3b38[1] + 0x19);
    plVar8 = (longlong *)DAT_1802b3b38[1];
    plVar7 = DAT_1802b3b38;
    while (plVar3 = plVar8, cVar2 == '\0') {
      plVar8 = (longlong *)*plVar3;
      cVar2 = *(char *)((longlong)plVar8 + 0x19);
      plVar7 = plVar3;
    }
    if ((plVar7 == DAT_1802b3b38) || (plVar7[4] != 0)) {
      local_res20 = &local_res18;
      lVar6 = FUN_180091f40();
      FUN_180091f80(&DAT_1802b3b38,&local_88,plVar7,lVar6 + 0x20,lVar6);
      plVar7 = local_88;
    }
    lVar6 = plVar7[5];
  }
  else {
    if ((DAT_1802b4158 & 1) == 0) {
      DAT_1802b4158 = DAT_1802b4158 | 1;
      FUN_1800e88e0();
      atexit(thunk_FUN_18008ef40);
    }
    lVar6 = FUN_1800eab90(&DAT_1802b4160,param_1);
  }
  return lVar6;
}

