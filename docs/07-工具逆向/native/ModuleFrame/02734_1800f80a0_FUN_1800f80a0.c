
undefined8 * FUN_1800f80a0(longlong param_1,undefined8 *param_2,undefined8 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong lVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 uVar7;
  longlong *plVar8;
  longlong local_res8;
  undefined8 *local_res10;
  longlong local_res20;
  undefined8 local_38;
  longlong *plStack_30;
  
  puVar6 = (undefined8 *)0x0;
  *param_2 = 0;
  param_2[1] = 0;
  local_res10 = param_2;
  lVar4 = FUN_1800202d0(param_1 + 0x60,param_3);
  if ((lVar4 == *(longlong *)(param_1 + 0x60)) ||
     (iVar3 = FUN_180020a60(param_3,lVar4 + 0x20), iVar3 < 0)) {
    local_res20 = *(longlong *)(param_1 + 0x60);
    plVar8 = &local_res20;
  }
  else {
    local_res8 = lVar4;
    plVar8 = &local_res8;
  }
  if (*plVar8 == *(longlong *)(param_1 + 0x60)) {
    puVar5 = operator_new(0x88);
    if (puVar5 != (undefined8 *)0x0) {
      puVar5[6] = 0;
      puVar5[10] = 0xf;
      puVar5[9] = 0;
      *(undefined1 *)(puVar5 + 7) = 0;
      puVar5[0xe] = 0xf;
      puVar5[0xd] = 0;
      *(undefined1 *)(puVar5 + 0xb) = 0;
      *(undefined4 *)(puVar5 + 1) = 0;
      puVar5[2] = 0;
      *(undefined1 *)(puVar5 + 0xf) = 1;
      puVar5[0x10] = 0;
      *puVar5 = CModuleByteArrayRst::vftable;
      puVar6 = puVar5;
    }
    local_38 = 0;
    plStack_30 = (longlong *)0x0;
    FUN_1800fa570(&local_38,puVar6);
    FUN_18001d870(param_2,&local_38);
    plVar8 = plStack_30;
    if (plStack_30 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_30 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_30)(plStack_30);
        LOCK();
        piVar2 = (int *)((longlong)plVar8 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_30 + 8))();
        }
      }
    }
    uVar7 = FUN_1800d9cb0(param_1 + 0x60,param_3);
    FUN_18007dd70(uVar7,param_2);
    if (0xf < (ulonglong)param_3[3]) {
      param_3 = (undefined8 *)*param_3;
    }
    FUN_1800f4190(*param_2,param_3,"bytearray",param_1 + 0x118);
  }
  else {
    FUN_18007dd70(param_2,*plVar8 + 0x40);
  }
  return param_2;
}

