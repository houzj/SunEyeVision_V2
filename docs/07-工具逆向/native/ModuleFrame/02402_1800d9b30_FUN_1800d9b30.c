
undefined8 * FUN_1800d9b30(longlong *param_1,undefined8 *param_2,undefined8 param_3)

{
  int *piVar1;
  longlong lVar2;
  undefined8 uVar3;
  int iVar4;
  longlong lVar5;
  longlong *plVar6;
  longlong local_res8;
  longlong local_res20;
  
  lVar5 = FUN_1800202d0(param_1,param_3);
  if (lVar5 != *param_1) {
    iVar4 = FUN_180020a60(param_3,lVar5 + 0x20);
    if (-1 < iVar4) {
      local_res8 = lVar5;
      plVar6 = &local_res8;
      goto LAB_1800d9b7e;
    }
  }
  local_res20 = *param_1;
  plVar6 = &local_res20;
LAB_1800d9b7e:
  lVar5 = *plVar6;
  lVar2 = *param_1;
  *param_2 = 0;
  param_2[1] = 0;
  if (lVar5 != lVar2) {
    uVar3 = *(undefined8 *)(lVar5 + 0x40);
    if (*(longlong *)(lVar5 + 0x48) != 0) {
      LOCK();
      piVar1 = (int *)(*(longlong *)(lVar5 + 0x48) + 8);
      *piVar1 = *piVar1 + 1;
      UNLOCK();
    }
    FUN_180015c40(param_2,uVar3);
  }
  return param_2;
}

