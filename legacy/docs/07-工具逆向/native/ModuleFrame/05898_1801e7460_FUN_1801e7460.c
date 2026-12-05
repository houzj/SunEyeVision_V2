
undefined4 * FUN_1801e7460(undefined4 *param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  HANDLE pvVar3;
  undefined4 local_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  undefined8 local_28;
  undefined8 uStack_20;
  undefined1 local_18 [16];
  
  uStack_30 = 0;
  plVar1 = (longlong *)FUN_1801e7e50(local_18);
  plVar2 = (longlong *)*plVar1;
  uStack_20 = plVar1[1];
  if (plVar2 == (longlong *)0x0) {
    local_28 = plVar2;
    plVar2 = calloc(1,0x1b0);
    if (plVar2 != (longlong *)0x0) {
      plVar2[2] = (longlong)plVar2;
      *(undefined4 *)(plVar2 + 3) = 0;
      uStack_20 = uStack_20 & 0xffffffff00000000;
      goto LAB_1801e74bf;
    }
  }
  else {
LAB_1801e74bf:
    DAT_1802b19c0 = DAT_1802b19c0 + 1;
    *plVar2 = DAT_1802b19c0;
    *(undefined8 *)((longlong)plVar2 + 0x184) = 0;
    *(undefined4 *)((longlong)plVar2 + 0x18c) = 0;
    *(undefined4 *)(plVar2 + 0x32) = 1;
    plVar2[7] = 0;
    plVar2[6] = 0;
    plVar2[0x2e] = 0;
    plVar2[0x2f] = 0;
    local_28 = plVar2;
    pvVar3 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCSTR)0x0);
    plVar2[8] = (longlong)pvVar3;
    if (pvVar3 != (HANDLE)0x0) {
      local_38 = (undefined4)local_28;
      uStack_34 = local_28._4_4_;
      uStack_30 = (undefined4)uStack_20;
      uStack_2c = uStack_20._4_4_;
      goto LAB_1801e753a;
    }
    local_28 = (longlong *)plVar2[2];
    uStack_20 = plVar2[3];
    FUN_1801e7fa0(&local_28);
  }
  local_38 = 0;
  uStack_34 = 0;
LAB_1801e753a:
  *param_1 = local_38;
  param_1[1] = uStack_34;
  param_1[2] = uStack_30;
  param_1[3] = uStack_2c;
  return param_1;
}

