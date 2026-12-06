
undefined8 FUN_180596dd0(undefined8 param_1,char *param_2,undefined8 param_3)

{
  undefined8 uVar1;
  longlong lVar2;
  
  lVar2 = 0;
  if (*param_2 != '\0') {
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (param_2[lVar2] != '\0');
  }
  uVar1 = FUN_180596e20(param_3,0,param_2,lVar2,0);
  FUN_180581460(param_1,uVar1);
  return param_1;
}

