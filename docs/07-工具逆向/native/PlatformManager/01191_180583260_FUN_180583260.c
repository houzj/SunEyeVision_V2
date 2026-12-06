
undefined8 FUN_180583260(undefined8 param_1,undefined8 param_2,char *param_3)

{
  undefined8 uVar1;
  longlong lVar2;
  
  lVar2 = 0;
  if (*param_3 != '\0') {
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (param_3[lVar2] != '\0');
  }
  uVar1 = FUN_180581e20(param_2,param_3,lVar2,param_2,0);
  FUN_180581460(param_1,uVar1);
  return param_1;
}

