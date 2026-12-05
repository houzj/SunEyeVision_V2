
undefined8 FUN_18014868c(longlong param_1,short *param_2)

{
  undefined8 uVar1;
  longlong lVar2;
  undefined4 uStack_18;
  undefined4 uStack_14;
  undefined4 uStack_10;
  undefined4 uStack_c;
  
  if ((*(int *)(param_1 + 0x18) == 0xc) && (*param_2 == 2)) {
    uStack_18 = *(undefined4 *)param_2;
    uStack_14 = *(undefined4 *)(param_2 + 2);
    uStack_10 = *(undefined4 *)(param_2 + 4);
    uStack_c = *(undefined4 *)(param_2 + 6);
    uVar1 = FUN_18014dad4(uStack_18,&uStack_18);
    return uVar1;
  }
  lVar2 = *(longlong *)(param_1 + 0x10);
  uVar1 = func_0x0001801484c0(0x12);
  *(undefined8 *)(lVar2 + 8) = uVar1;
  return 0xffffffff;
}

