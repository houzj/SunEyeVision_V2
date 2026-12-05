
undefined8 FUN_1801e42d0(longlong *param_1,undefined4 *param_2,undefined4 *param_3)

{
  undefined8 uVar1;
  undefined4 local_18;
  undefined4 uStack_14;
  undefined4 uStack_10;
  undefined4 uStack_c;
  
  local_18 = (undefined4)*param_1;
  uStack_14 = *(undefined4 *)((longlong)param_1 + 4);
  uStack_10 = (undefined4)param_1[1];
  uStack_c = *(undefined4 *)((longlong)param_1 + 0xc);
  uVar1 = FUN_1801e47a0(&local_18,0);
  if ((int)uVar1 == 0) {
    if (((undefined4 *)0x2 < param_2) && (param_3 != (undefined4 *)0x0)) {
      *param_2 = 0;
      *param_3 = *(undefined4 *)(*param_1 + 0x188);
      return 0;
    }
    uVar1 = 0x16;
  }
  return uVar1;
}

