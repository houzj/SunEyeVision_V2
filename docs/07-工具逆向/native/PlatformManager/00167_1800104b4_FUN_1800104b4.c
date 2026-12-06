
undefined8 FUN_1800104b4(int *param_1,int *param_2)

{
  undefined8 uVar1;
  uint uVar2;
  
  uVar2 = 0;
  if ((param_1 != param_2) && (uVar1 = FUN_18000dce4(), (int)uVar1 != 0)) {
    return uVar1;
  }
  if (*param_2 != 0) {
    uVar2 = (uint)(param_1[2] == 0);
  }
  param_2[2] = uVar2;
  return 0;
}

